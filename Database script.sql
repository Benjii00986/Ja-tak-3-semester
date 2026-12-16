/****** Object:  Table [dbo].[JaTakCategories]    Script Date: 16-12-2026 09:56:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JaTakCategories](
	[CategoryId] [int] IDENTITY(1,1) NOT NULL,
	[CategoryName] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[CategoryName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JaTakOffers]    Script Date: 16-12-2026 09:56:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JaTakOffers](
	[OfferId] [int] IDENTITY(1,1) NOT NULL,
	[ProductName] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](500) NULL,
	[ImageUrl] [nvarchar](500) NULL,
	[ShopName] [nvarchar](100) NOT NULL,
	[Price] [decimal](10, 2) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[PickupPoint] [nvarchar](100) NOT NULL,
	[OriginalPrice] [decimal](10, 2) NOT NULL,
	[Quantity] [int] NOT NULL,
	[QuantityLeft] [int] NOT NULL,
	[PickupStartDateTime] [datetime2](0) NULL,
	[PickupEndDateTime] [datetime2](0) NULL,
	[ShopAddress] [nvarchar](200) NULL,
	[ShopOwnerId] [int] NULL,
	[CategoryId] [int] NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[City] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[OfferId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JaTakReservations]    Script Date: 16-12-2026 09:56:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JaTakReservations](
	[ReservationId] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[OfferId] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[ReservedAt] [datetime2](7) NOT NULL,
	[PickupCode] [nvarchar](10) NULL,
PRIMARY KEY CLUSTERED 
(
	[ReservationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JaTakUsers]    Script Date: 16-12-2026 09:56:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JaTakUsers](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[KeycloakId] [nvarchar](255) NOT NULL,
	[Email] [nvarchar](256) NOT NULL,
	[PhoneNumber] [nvarchar](32) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[KeycloakId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[JaTakOffers] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[JaTakOffers] ADD  CONSTRAINT [DF_JaTakOffers_CreatedAt]  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[JaTakReservations] ADD  DEFAULT (sysutcdatetime()) FOR [ReservedAt]
GO
ALTER TABLE [dbo].[JaTakUsers] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[JaTakOffers]  WITH CHECK ADD  CONSTRAINT [FK_JaTakOffers_JaTakCategories] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[JaTakCategories] ([CategoryId])
GO
ALTER TABLE [dbo].[JaTakOffers] CHECK CONSTRAINT [FK_JaTakOffers_JaTakCategories]
GO
ALTER TABLE [dbo].[JaTakOffers]  WITH CHECK ADD  CONSTRAINT [FK_JaTakOffers_JaTakUsers] FOREIGN KEY([ShopOwnerId])
REFERENCES [dbo].[JaTakUsers] ([UserId])
GO
ALTER TABLE [dbo].[JaTakOffers] CHECK CONSTRAINT [FK_JaTakOffers_JaTakUsers]
GO
ALTER TABLE [dbo].[JaTakReservations]  WITH CHECK ADD  CONSTRAINT [FK_JaTakReservations_Offer] FOREIGN KEY([OfferId])
REFERENCES [dbo].[JaTakOffers] ([OfferId])
GO
ALTER TABLE [dbo].[JaTakReservations] CHECK CONSTRAINT [FK_JaTakReservations_Offer]
GO
ALTER TABLE [dbo].[JaTakReservations]  WITH CHECK ADD  CONSTRAINT [FK_JaTakReservations_User] FOREIGN KEY([UserId])
REFERENCES [dbo].[JaTakUsers] ([UserId])
GO
ALTER TABLE [dbo].[JaTakReservations] CHECK CONSTRAINT [FK_JaTakReservations_User]
GO
ALTER TABLE [dbo].[JaTakOffers]  WITH CHECK ADD  CONSTRAINT [CK_JaTakOffers_QuantityLeft] CHECK  (([QuantityLeft]>=(0)))
GO
ALTER TABLE [dbo].[JaTakOffers] CHECK CONSTRAINT [CK_JaTakOffers_QuantityLeft]
GO
ALTER TABLE [dbo].[JaTakReservations]  WITH CHECK ADD  CONSTRAINT [CK_JaTakReservations_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[JaTakReservations] CHECK CONSTRAINT [CK_JaTakReservations_Quantity]
GO
