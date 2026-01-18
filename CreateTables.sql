CREATE TABLE [dbo].[AdminNotifications] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [Type]          NVARCHAR (50)  NOT NULL,
    [Message]       NVARCHAR (500) NOT NULL,
    [UserEmail]     NVARCHAR (200) DEFAULT (N'') NOT NULL,
    [TripPackageId] INT            NULL,
    [IsRead]        BIT            NOT NULL,
    [CreatedAt]     DATETIME2 (7)  NOT NULL,
    CONSTRAINT [PK_AdminNotifications] PRIMARY KEY CLUSTERED ([Id] ASC)
);


CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [RoleId]     NVARCHAR (450) NOT NULL,
    [ClaimType]  NVARCHAR (MAX) NULL,
    [ClaimValue] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetRoleClaims_RoleId]
    ON [dbo].[AspNetRoleClaims]([RoleId] ASC);

CREATE TABLE [dbo].[Cities] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [Name]             NVARCHAR (80)  NOT NULL,
    [Country]          NVARCHAR (80)  NOT NULL,
    [Category]         NVARCHAR (30)  NOT NULL,
    [ImageUrl]         NVARCHAR (300) NOT NULL,
    [ShortDescription] NVARCHAR (250) DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[CartItems] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [UserId]        NVARCHAR (MAX) NOT NULL,
    [TripPackageId] INT            NOT NULL,
    [Quantity]      INT            NOT NULL,
    [CreatedAt]     DATETIME2 (7)  NOT NULL,
    CONSTRAINT [PK_CartItems] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CartItems_TripPackages_TripPackageId] FOREIGN KEY ([TripPackageId]) REFERENCES [dbo].[TripPackages] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_CartItems_TripPackageId]
    ON [dbo].[CartItems]([TripPackageId] ASC);

CREATE TABLE [dbo].[Bookings] (
    [Id]            INT             IDENTITY (1, 1) NOT NULL,
    [TripPackageId] INT             NOT NULL,
    [UserId]        NVARCHAR (450)  NOT NULL,
    [CheckIn]       DATETIME2 (7)   NOT NULL,
    [CheckOut]      DATETIME2 (7)   NOT NULL,
    [CreatedAt]     DATETIME2 (7)   NOT NULL,
    [PricePaid]     DECIMAL (18, 2) NOT NULL,
    [Status]        NVARCHAR (20)   DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Bookings_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Bookings_TripPackages_TripPackageId] FOREIGN KEY ([TripPackageId]) REFERENCES [dbo].[TripPackages] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_Bookings_TripPackageId]
    ON [dbo].[Bookings]([TripPackageId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Bookings_UserId]
    ON [dbo].[Bookings]([UserId] ASC);

CREATE TABLE [dbo].[BookingRules] (
    [Id]                                 INT IDENTITY (1, 1) NOT NULL,
    [LatestBookingDaysBeforeStart]       INT NOT NULL,
    [CancellationAllowedDaysBeforeStart] INT NOT NULL,
    [ReminderDaysBeforeStart]            INT NOT NULL,
    CONSTRAINT [PK_BookingRules] PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[AspNetUserTokens] (
    [UserId]        NVARCHAR (450) NOT NULL,
    [LoginProvider] NVARCHAR (128) NOT NULL,
    [Name]          NVARCHAR (128) NOT NULL,
    [Value]         NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED ([UserId] ASC, [LoginProvider] ASC, [Name] ASC),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[AspNetUsers] (
    [Id]                   NVARCHAR (450)     NOT NULL,
    [UserName]             NVARCHAR (256)     NULL,
    [NormalizedUserName]   NVARCHAR (256)     NULL,
    [Email]                NVARCHAR (256)     NULL,
    [NormalizedEmail]      NVARCHAR (256)     NULL,
    [EmailConfirmed]       BIT                NOT NULL,
    [PasswordHash]         NVARCHAR (MAX)     NULL,
    [SecurityStamp]        NVARCHAR (MAX)     NULL,
    [ConcurrencyStamp]     NVARCHAR (MAX)     NULL,
    [PhoneNumber]          NVARCHAR (MAX)     NULL,
    [PhoneNumberConfirmed] BIT                NOT NULL,
    [TwoFactorEnabled]     BIT                NOT NULL,
    [LockoutEnd]           DATETIMEOFFSET (7) NULL,
    [LockoutEnabled]       BIT                NOT NULL,
    [AccessFailedCount]    INT                NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE NONCLUSTERED INDEX [EmailIndex]
    ON [dbo].[AspNetUsers]([NormalizedEmail] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex]
    ON [dbo].[AspNetUsers]([NormalizedUserName] ASC) WHERE ([NormalizedUserName] IS NOT NULL);

CREATE TABLE [dbo].[AspNetUserRoles] (
    [UserId] NVARCHAR (450) NOT NULL,
    [RoleId] NVARCHAR (450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetUserRoles_RoleId]
    ON [dbo].[AspNetUserRoles]([RoleId] ASC);

CREATE TABLE [dbo].[AspNetUserLogins] (
    [LoginProvider]       NVARCHAR (128) NOT NULL,
    [ProviderKey]         NVARCHAR (128) NOT NULL,
    [ProviderDisplayName] NVARCHAR (MAX) NULL,
    [UserId]              NVARCHAR (450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED ([LoginProvider] ASC, [ProviderKey] ASC),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetUserLogins_UserId]
    ON [dbo].[AspNetUserLogins]([UserId] ASC);

CREATE TABLE [dbo].[AspNetUserClaims] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [UserId]     NVARCHAR (450) NOT NULL,
    [ClaimType]  NVARCHAR (MAX) NULL,
    [ClaimValue] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetUserClaims_UserId]
    ON [dbo].[AspNetUserClaims]([UserId] ASC);

CREATE TABLE [dbo].[EmailLogs] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [ToEmail]       NVARCHAR (MAX) NOT NULL,
    [Subject]       NVARCHAR (MAX) NOT NULL,
    [Body]          NVARCHAR (MAX) NOT NULL,
    [SentAt]        DATETIME2 (7)  NOT NULL,
    [TripPackageId] INT            NULL,
    CONSTRAINT [PK_EmailLogs] PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[HotelFeedbacks] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [TripPackageId] INT            NOT NULL,
    [UserEmail]     NVARCHAR (MAX) NOT NULL,
    [Stars]         INT            NOT NULL,
    [Comment]       NVARCHAR (800) NOT NULL,
    [CreatedAt]     DATETIME2 (7)  NOT NULL,
    CONSTRAINT [PK_HotelFeedbacks] PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[Hotels] (
    [Id]               INT             IDENTITY (1, 1) NOT NULL,
    [Name]             NVARCHAR (120)  NOT NULL,
    [Stars]            INT             NOT NULL,
    [PricePerNight]    DECIMAL (18, 2) NOT NULL,
    [ImageUrl]         NVARCHAR (300)  NOT NULL,
    [Description]      NVARCHAR (2000) DEFAULT (N'') NOT NULL,
    [LocationText]     NVARCHAR (200)  DEFAULT (N'') NOT NULL,
    [CityId]           INT             NOT NULL,
    [AvailableRooms]   INT             DEFAULT ((0)) NOT NULL,
    [GalleryImagesCsv] NVARCHAR (2000) NULL,
    CONSTRAINT [PK_Hotels] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Hotels_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Cities] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_Hotels_CityId]
    ON [dbo].[Hotels]([CityId] ASC);

CREATE TABLE [dbo].[TripPackages] (
    [Id]               INT             IDENTITY (1, 1) NOT NULL,
    [Title]            NVARCHAR (120)  NOT NULL,
    [Country]          NVARCHAR (60)   NOT NULL,
    [Destination]      NVARCHAR (60)   NOT NULL,
    [Category]         NVARCHAR (30)   NOT NULL,
    [PackageType]      NVARCHAR (30)   NOT NULL,
    [StartDate]        DATETIME2 (7)   NOT NULL,
    [EndDate]          DATETIME2 (7)   NOT NULL,
    [Nights]           INT             NOT NULL,
    [PricePerPerson]   DECIMAL (18, 2) NOT NULL,
    [OldPrice]         DECIMAL (18, 2) NULL,
    [DiscountPrice]    DECIMAL (18, 2) NULL,
    [DiscountUntil]    DATETIME2 (7)   NULL,
    [AvailableRooms]   INT             NOT NULL,
    [MinAge]           INT             NULL,
    [Description]      NVARCHAR (2000) NULL,
    [MainImageUrl]     NVARCHAR (300)  NOT NULL,
    [GalleryImagesCsv] NVARCHAR (2000) NULL,
    [IsVisible]        BIT             NOT NULL,
    [CityId]           INT             NULL,
    CONSTRAINT [PK_TripPackages] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_TripPackages_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Cities] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_TripPackages_CityId]
    ON [dbo].[TripPackages]([CityId] ASC);

CREATE TABLE [dbo].[TripReviews] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [TripPackageId] INT            NOT NULL,
    [Name]          NVARCHAR (60)  NOT NULL,
    [Rating]        INT            NOT NULL,
    [Comment]       NVARCHAR (500) NOT NULL,
    [CreatedAt]     DATETIME2 (7)  NOT NULL,
    CONSTRAINT [PK_TripReviews] PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[UserNotifications] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [UserEmail]     NVARCHAR (MAX) NOT NULL,
    [Title]         NVARCHAR (MAX) NOT NULL,
    [Message]       NVARCHAR (MAX) NOT NULL,
    [IsRead]        BIT            NOT NULL,
    [CreatedAt]     DATETIME2 (7)  NOT NULL,
    [TripPackageId] INT            NULL,
    CONSTRAINT [PK_UserNotifications] PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[WaitingListEntries] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [TripPackageId] INT            NOT NULL,
    [UserId]        NVARCHAR (MAX) NOT NULL,
    [UserEmail]     NVARCHAR (MAX) NOT NULL,
    [CreatedAt]     DATETIME2 (7)  NOT NULL,
    [Notified]      BIT            NOT NULL,
    [NotifiedAt]    DATETIME2 (7)  NULL,
    CONSTRAINT [PK_WaitingListEntries] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WaitingListEntries_TripPackages_TripPackageId] FOREIGN KEY ([TripPackageId]) REFERENCES [dbo].[TripPackages] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_WaitingListEntries_TripPackageId]
    ON [dbo].[WaitingListEntries]([TripPackageId] ASC);

