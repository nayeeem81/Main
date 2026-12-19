using MailKit.Net.Smtp;
using Main.Infrastructure.DatabaseContext;
using Main.Model.Log;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace OutboxEmailSender.WorkerService;

public class Worker: BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly TimeSpan _checkInterval = TimeSpan.FromSeconds(30);

    public Worker (ILogger<Worker> logger,IServiceScopeFactory scopeFactory,IConfiguration configuration)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync (CancellationToken stoppingToken)
    {
        while ( !stoppingToken.IsCancellationRequested )
        {
            _logger.LogInformation ("Worker running at: {time}",DateTimeOffset.Now);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<LogDbContext>();

                // 1. Get unsent emails that haven't exceeded 3 retries
                var pendingEmails = await dbContext.EmailOutboxMessages
                    .Where(e => e.ProcessedOnUtc == null && (e.RetryCount ?? 0) < 3)
                    .ToListAsync(stoppingToken);

                if ( pendingEmails.Any () )
                {
                    _logger.LogInformation ("Found {count} emails to send.",pendingEmails.Count);

                    foreach ( var email in pendingEmails )
                    {
                        var (success,error) = await SendSmtpEmailAsync (email);

                        if ( success )
                        {
                            email.ProcessedOnUtc = DateTime.UtcNow;
                            email.Error = null;
                        }
                        else
                        {
                            email.RetryCount = ( email.RetryCount ?? 0 ) + 1;
                            email.Error = error;
                        }
                    }

                    _ = await dbContext.SaveChangesAsync (stoppingToken);
                }
            }
            catch ( Exception ex )
            {
                _logger.LogError (ex,"An error occurred while processing emails.");
            }

            await Task.Delay (_checkInterval,stoppingToken);
        }
    }

    private async Task<(bool Success,string? Error)> SendSmtpEmailAsync (EmailOutboxMessage email)
    {
        var smtpSection = _configuration.GetSection("SmtpSettings");
        var message = new MimeMessage();

        var senderName = smtpSection["SenderName"] ?? string.Empty;
        var senderEmail = smtpSection["SenderEmail"];

        if ( string.IsNullOrWhiteSpace (senderEmail) )
        {
            var err = "SMTP SenderEmail missing in configuration.";
            _logger.LogWarning ("{err} Skipping email send for recipient '{recipient}'",err,email.ReceiverEmail);
            return (false,err);
        }

        message.From.Add (new MailboxAddress (senderName,senderEmail));

        var recipientEmail = email.ReceiverEmail?.ToString();
        if ( string.IsNullOrWhiteSpace (recipientEmail) )
        {
            var err = "Recipient email missing for Outbox message.";
            _logger.LogWarning ("{err} Skipping.",err);
            return (false,err);
        }

        message.To.Add (new MailboxAddress ("Store User",recipientEmail));
        message.Subject = email.Subject?.ToString () ?? string.Empty;
        message.Body = new TextPart ("html")
        {
            Text = email.Body?.ToString () ?? string.Empty
        };

        var server = smtpSection["Server"];
        if ( string.IsNullOrWhiteSpace (server) )
        {
            var err = "SMTP Server missing in configuration.";
            _logger.LogWarning ("{err} Skipping email send for recipient '{recipient}'",err,email.ReceiverEmail);
            return (false,err);
        }

        var portStr = smtpSection["Port"] ?? string.Empty;
        if ( !int.TryParse (portStr,out var port) )
        {
            _logger.LogWarning ("SMTP Port is missing or invalid in configuration. Using default port 587.");
            port = 587;
        }

        using var client = new SmtpClient();

        try
        {
            await client.ConnectAsync (server,port,MailKit.Security.SecureSocketOptions.StartTls);
        }
        catch ( Exception ex )
        {
            _logger.LogError (ex,"Failed to connect to SMTP server '{server}'",server);
            return (false,$"SMTP connect failed: {ex.Message}");
        }

        var username = smtpSection["Username"];
        var password = smtpSection["Password"];

        if ( !string.IsNullOrWhiteSpace (username) && !string.IsNullOrWhiteSpace (password) )
        {
            try
            {
                await client.AuthenticateAsync (username,password);
            }
            catch ( Exception ex )
            {
                _logger.LogError (ex,"SMTP authentication failed for user '{user}'",username);
                await client.DisconnectAsync (true);
                return (false,$"SMTP auth failed: {ex.Message}");
            }
        }

        try
        {
            _ = await client.SendAsync (message);
            _logger.LogInformation ("Email sent successfully to {recipient}",email.ReceiverEmail);
            return (true,null);
        }
        catch ( Exception ex )
        {
            _logger.LogError (ex,"Failed to send email to '{recipient}'",recipientEmail);
            return (false,$"SMTP send failed: {ex.Message}");
        }
        finally
        {
            if ( client.IsConnected )
            {
                await client.DisconnectAsync (true);
            }
        }
    }
}
