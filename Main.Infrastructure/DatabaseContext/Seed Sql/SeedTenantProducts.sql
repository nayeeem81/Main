SET IDENTITY_INSERT [dbo].[Products] ON;
GO

INSERT [dbo].[Products] ([ProductID], [PostType], [ProductName], [Description], [CategoryID], [SubCategoryID], [Price], [Discount], [SaleCommission], [SearchTag], [TenantContinent], [MyTenantId], [TenantCountry], [CreatedBy], [ModifiedBy], [DeletedBy], [CreatedDate], [ModifiedDate], [DeletedDate], [IsActive])
VALUES (
    1, 4,
    N'A macaw is a type of large, long-tailed New World parrot belonging to the tribe Arini. Famous for their vibrant, colorful plumage and exceptional intelligence, these birds are native to the tropical regions of Central and South America, as well as Mexico.',
    N'🎨 Macaws are among the most celebrated subjects in wildlife art due to their explosive, naturally vivid color palettes and expressive features. Artists utilize various mediums to capture their tropical majesty, each bringing a unique texture and mood to the canvas.',
    5, 18, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(5, 2)), CAST(5.00 AS Decimal(5, 2)),
    N'Oil & Acrylic, Watercolor paintings, wildlife art',
    NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000',
    NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1
);
GO

INSERT [dbo].[Products] ([ProductID], [PostType], [ProductName], [Description], [CategoryID], [SubCategoryID], [Price], [Discount], [SaleCommission], [SearchTag], [TenantContinent], [MyTenantId], [TenantCountry], [CreatedBy], [ModifiedBy], [DeletedBy], [CreatedDate], [ModifiedDate], [DeletedDate], [IsActive])
VALUES (
    2, 4,
    N'🏔️ Fine Art Landscape Paintings Professional oil and acrylic landscape paintings capture the grand scale of nature.',
    N'Fine art landscape paintings of macaws on cliffs and rocks capture a breath-taking contrast between the harsh, textured stone and the vibrant, elegant feathers of the birds.',
    5, 18, CAST(5200.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)),
    N'search tags',
    NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000',
    NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1
);
GO

INSERT [dbo].[Products] ([ProductID], [PostType], [ProductName], [Description], [CategoryID], [SubCategoryID], [Price], [Discount], [SaleCommission], [SearchTag], [TenantContinent], [MyTenantId], [TenantCountry], [CreatedBy], [ModifiedBy], [DeletedBy], [CreatedDate], [ModifiedDate], [DeletedDate], [IsActive])
VALUES
    (3, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 5, 18, CAST(7000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (4, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 5, 18, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (5, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (6, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (7, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (8, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (9, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (10, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (11, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (12, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (13, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (14, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (15, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (16, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (17, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (18, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (19, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (20, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
    (21, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),


	(22, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
(23, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1),
(24, 4, N'Wall painting frame 🐦 a Scarlet Macaw', N'Wall painting frame 🐦 a Scarlet Macaw', 18, NULL, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'search tags', NULL, N'00000001-0000-0000-0000-000000000000', 1, N'00000006-0000-0000-0000-000000000000', NULL, NULL, CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), NULL, NULL, 1);

GO
SET IDENTITY_INSERT [dbo].[Products] OFF;
GO