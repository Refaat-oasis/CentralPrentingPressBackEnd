IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Accounts] (
    [AccountId] int NOT NULL,
    [AccountCode] nvarchar(50) NOT NULL,
    [AccountNameAr] nvarchar(200) NOT NULL,
    [DebitHeaderTextAr] nvarchar(250) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Accounts] PRIMARY KEY ([AccountId])
);

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AuditBacklogs] (
    [AuditId] bigint NOT NULL IDENTITY,
    [UserId] nvarchar(450) NULL,
    [EmployeeName] nvarchar(250) NULL,
    [JobTitleName] nvarchar(150) NULL,
    [ActionType] nvarchar(100) NOT NULL,
    [ModuleName] nvarchar(100) NULL,
    [EntityName] nvarchar(150) NULL,
    [RecordId] nvarchar(100) NULL,
    [RequestPath] nvarchar(500) NULL,
    [OldValuesJson] nvarchar(max) NULL,
    [NewValuesJson] nvarchar(max) NULL,
    [IpAddress] nvarchar(100) NULL,
    [TimestampUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_AuditBacklogs] PRIMARY KEY ([AuditId])
);

CREATE TABLE [CostingFormulaConfigs] (
    [FormulaConfigId] int NOT NULL IDENTITY,
    [StepOrder] int NOT NULL,
    [FieldKey] nvarchar(50) NOT NULL,
    [FieldLabelAr] nvarchar(150) NOT NULL,
    [DefaultPercentage] decimal(8,4) NOT NULL,
    [AllowedOptionsCsv] nvarchar(100) NULL,
    [IsOptional] bit NOT NULL,
    [WorkersFundBaseMode] nvarchar(50) NOT NULL,
    [FormulaExpressionDescriptionAr] nvarchar(300) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_CostingFormulaConfigs] PRIMARY KEY ([FormulaConfigId])
);

CREATE TABLE [JobTitles] (
    [JobTitleId] int NOT NULL IDENTITY,
    [TitleNameAr] nvarchar(150) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_JobTitles] PRIMARY KEY ([JobTitleId])
);

CREATE TABLE [Machineries] (
    [MachineryId] int NOT NULL IDENTITY,
    [MachineryNameAr] nvarchar(150) NOT NULL,
    [DisplayOrder] int NOT NULL,
    [WorkerHourlyFee] decimal(18,2) NOT NULL,
    [MachineOperatingHourlyFee] decimal(18,2) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Machineries] PRIMARY KEY ([MachineryId])
);

CREATE TABLE [Materials] (
    [MaterialId] int NOT NULL IDENTITY,
    [MaterialNameAr] nvarchar(200) NOT NULL,
    [UnitNameAr] nvarchar(50) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Materials] PRIMARY KEY ([MaterialId])
);

CREATE TABLE [SystemModules] (
    [ModuleId] int NOT NULL IDENTITY,
    [ModuleKey] nvarchar(100) NOT NULL,
    [ModuleNameAr] nvarchar(150) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_SystemModules] PRIMARY KEY ([ModuleId])
);

CREATE TABLE [Customers] (
    [CustomerId] int NOT NULL IDENTITY,
    [CustomerNameAr] nvarchar(250) NOT NULL,
    [AccountId] int NOT NULL,
    [Phone] nvarchar(50) NULL,
    [Email] nvarchar(150) NULL,
    [Address] nvarchar(300) NULL,
    [Notes] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_Customers_Accounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [Accounts] ([AccountId]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [EmployeeCode] nvarchar(50) NOT NULL,
    [FullName] nvarchar(250) NOT NULL,
    [PhotoUrl] nvarchar(500) NULL,
    [JobTitleId] int NULL,
    [MustChangePassword] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [PasswordResetCode] nvarchar(10) NULL,
    [PasswordResetCodeExpiryUtc] datetime2 NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUsers_JobTitles_JobTitleId] FOREIGN KEY ([JobTitleId]) REFERENCES [JobTitles] ([JobTitleId]) ON DELETE NO ACTION
);

CREATE TABLE [RolePermissions] (
    [RolePermissionId] int NOT NULL IDENTITY,
    [JobTitleId] int NOT NULL,
    [ModuleId] int NOT NULL,
    [CanAccess] bit NOT NULL,
    [CanCreate] bit NOT NULL,
    [CanUpdate] bit NOT NULL,
    [CanToggleActive] bit NOT NULL,
    CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RolePermissionId]),
    CONSTRAINT [FK_RolePermissions_JobTitles_JobTitleId] FOREIGN KEY ([JobTitleId]) REFERENCES [JobTitles] ([JobTitleId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RolePermissions_SystemModules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [SystemModules] ([ModuleId]) ON DELETE NO ACTION
);

CREATE TABLE [Moqaysat] (
    [MoqaysaId] int NOT NULL IDENTITY,
    [JobOrderNumber] nvarchar(100) NOT NULL,
    [CustomerId] int NOT NULL,
    [RequiredQuantityText] nvarchar(500) NOT NULL,
    [SpecificationsText] nvarchar(2000) NOT NULL,
    [RawMaterials] decimal(18,2) NOT NULL,
    [MaterialProcessingFee] decimal(18,2) NOT NULL,
    [FilmsProcessingFee] decimal(18,2) NOT NULL,
    [TotalMaterials] decimal(18,2) NOT NULL,
    [TotalWorkerWages] decimal(18,2) NOT NULL,
    [TotalMachineCosts] decimal(18,2) NOT NULL,
    [SubTotal1] decimal(18,2) NOT NULL,
    [ApplyAdminExpenses] bit NOT NULL,
    [AdminExpenses] decimal(18,2) NOT NULL,
    [TotalExpenses] decimal(18,2) NOT NULL,
    [ApplyMarkup] bit NOT NULL,
    [SelectedMarkupPercent] decimal(18,2) NOT NULL,
    [MarkupAmount] decimal(18,2) NOT NULL,
    [TotalAfterMarkup] decimal(18,2) NOT NULL,
    [MinistryOfFinanceFee] decimal(18,2) NOT NULL,
    [WorkersSyndicateFund] decimal(18,2) NOT NULL,
    [SubTotal2] decimal(18,2) NOT NULL,
    [ApplyOther] bit NOT NULL,
    [OtherAmount] decimal(18,2) NOT NULL,
    [SubTotal3] decimal(18,2) NOT NULL,
    [ApplyVat] bit NOT NULL,
    [VatAmount] decimal(18,2) NOT NULL,
    [FinalGrandTotal] decimal(18,2) NOT NULL,
    [IsIncludedInTasweya] bit NOT NULL,
    [IsPaid] bit NOT NULL,
    [PaidAtUtc] datetime2 NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [CreatedByUserId] nvarchar(450) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Moqaysat] PRIMARY KEY ([MoqaysaId]),
    CONSTRAINT [FK_Moqaysat_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE NO ACTION
);

CREATE TABLE [PaymentOrders] (
    [PaymentOrderId] int NOT NULL IDENTITY,
    [PaymentOrderNumber] nvarchar(100) NOT NULL,
    [PaymentDate] date NOT NULL,
    [AccountId] int NOT NULL,
    [CustomerId] int NULL,
    [TotalPaidAmount] decimal(18,2) NOT NULL,
    [TotalAmountInWordsAr] nvarchar(1000) NOT NULL,
    [IsConfirmed] bit NOT NULL,
    [ConfirmedAtUtc] datetime2 NULL,
    [ConfirmedByUserId] nvarchar(450) NULL,
    [Notes] nvarchar(1000) NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_PaymentOrders] PRIMARY KEY ([PaymentOrderId]),
    CONSTRAINT [FK_PaymentOrders_Accounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [Accounts] ([AccountId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PaymentOrders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE NO ACTION
);

CREATE TABLE [Tasweyat] (
    [TasweyaId] int NOT NULL IDENTITY,
    [SettlementNumber] nvarchar(100) NOT NULL,
    [SettlementDate] date NOT NULL,
    [AccountId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [JobOrderNumbersText] nvarchar(500) NOT NULL,
    [ClaimNumber] nvarchar(100) NOT NULL,
    [TotalMaterialsSum] decimal(18,2) NOT NULL,
    [TotalWorkerWagesSum] decimal(18,2) NOT NULL,
    [TotalMachineCostsSum] decimal(18,2) NOT NULL,
    [AdminExpensesSum] decimal(18,2) NOT NULL,
    [MarkupAmountSum] decimal(18,2) NOT NULL,
    [MinistryOfFinanceSum] decimal(18,2) NOT NULL,
    [WorkersFundSum] decimal(18,2) NOT NULL,
    [OtherAmountSum] decimal(18,2) NOT NULL,
    [RevenuesTotal] decimal(18,2) NOT NULL,
    [VatTotal] decimal(18,2) NOT NULL,
    [SettlementGrandTotal] decimal(18,2) NOT NULL,
    [TotalAmountInWordsAr] nvarchar(1000) NOT NULL,
    [IsPaid] bit NOT NULL,
    [PaidAtUtc] datetime2 NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [CreatedByUserId] nvarchar(450) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Tasweyat] PRIMARY KEY ([TasweyaId]),
    CONSTRAINT [FK_Tasweyat_Accounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [Accounts] ([AccountId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Tasweyat_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [UserPermissionOverrides] (
    [OverrideId] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ModuleId] int NOT NULL,
    [CanAccess] bit NULL,
    [CanCreate] bit NULL,
    [CanUpdate] bit NULL,
    [CanToggleActive] bit NULL,
    CONSTRAINT [PK_UserPermissionOverrides] PRIMARY KEY ([OverrideId]),
    CONSTRAINT [FK_UserPermissionOverrides_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_UserPermissionOverrides_SystemModules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [SystemModules] ([ModuleId]) ON DELETE NO ACTION
);

CREATE TABLE [MoqaysaMachineryItems] (
    [OperationId] int NOT NULL IDENTITY,
    [MoqaysaId] int NOT NULL,
    [MachineryId] int NOT NULL,
    [MachineryNameSnapshot] nvarchar(150) NOT NULL,
    [Hours] decimal(18,2) NOT NULL,
    [WorkerHourlyRateSnapshot] decimal(18,2) NOT NULL,
    [TotalWorkerWages] decimal(18,2) NOT NULL,
    [MachineHourlyRateSnapshot] decimal(18,2) NOT NULL,
    [TotalMachineOperatingCost] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_MoqaysaMachineryItems] PRIMARY KEY ([OperationId]),
    CONSTRAINT [FK_MoqaysaMachineryItems_Machineries_MachineryId] FOREIGN KEY ([MachineryId]) REFERENCES [Machineries] ([MachineryId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MoqaysaMachineryItems_Moqaysat_MoqaysaId] FOREIGN KEY ([MoqaysaId]) REFERENCES [Moqaysat] ([MoqaysaId]) ON DELETE NO ACTION
);

CREATE TABLE [MoqaysaMaterialItems] (
    [ItemId] int NOT NULL IDENTITY,
    [MoqaysaId] int NOT NULL,
    [MaterialId] int NULL,
    [MaterialNameSnapshot] nvarchar(200) NOT NULL,
    [Quantity] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_MoqaysaMaterialItems] PRIMARY KEY ([ItemId]),
    CONSTRAINT [FK_MoqaysaMaterialItems_Materials_MaterialId] FOREIGN KEY ([MaterialId]) REFERENCES [Materials] ([MaterialId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MoqaysaMaterialItems_Moqaysat_MoqaysaId] FOREIGN KEY ([MoqaysaId]) REFERENCES [Moqaysat] ([MoqaysaId]) ON DELETE NO ACTION
);

CREATE TABLE [PaymentOrderTasweyaLinks] (
    [PaymentLinkId] int NOT NULL IDENTITY,
    [PaymentOrderId] int NOT NULL,
    [TasweyaId] int NOT NULL,
    [SnapshotTasweyaAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_PaymentOrderTasweyaLinks] PRIMARY KEY ([PaymentLinkId]),
    CONSTRAINT [FK_PaymentOrderTasweyaLinks_PaymentOrders_PaymentOrderId] FOREIGN KEY ([PaymentOrderId]) REFERENCES [PaymentOrders] ([PaymentOrderId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PaymentOrderTasweyaLinks_Tasweyat_TasweyaId] FOREIGN KEY ([TasweyaId]) REFERENCES [Tasweyat] ([TasweyaId]) ON DELETE NO ACTION
);

CREATE TABLE [TasweyaMoqaysaLinks] (
    [LinkId] int NOT NULL IDENTITY,
    [TasweyaId] int NOT NULL,
    [MoqaysaId] int NOT NULL,
    CONSTRAINT [PK_TasweyaMoqaysaLinks] PRIMARY KEY ([LinkId]),
    CONSTRAINT [FK_TasweyaMoqaysaLinks_Moqaysat_MoqaysaId] FOREIGN KEY ([MoqaysaId]) REFERENCES [Moqaysat] ([MoqaysaId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TasweyaMoqaysaLinks_Tasweyat_TasweyaId] FOREIGN KEY ([TasweyaId]) REFERENCES [Tasweyat] ([TasweyaId]) ON DELETE NO ACTION
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [IX_AspNetUsers_EmployeeCode] ON [AspNetUsers] ([EmployeeCode]);

CREATE INDEX [IX_AspNetUsers_JobTitleId] ON [AspNetUsers] ([JobTitleId]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

CREATE INDEX [IX_Customers_AccountId] ON [Customers] ([AccountId]);

CREATE INDEX [IX_MoqaysaMachineryItems_MachineryId] ON [MoqaysaMachineryItems] ([MachineryId]);

CREATE INDEX [IX_MoqaysaMachineryItems_MoqaysaId] ON [MoqaysaMachineryItems] ([MoqaysaId]);

CREATE INDEX [IX_MoqaysaMaterialItems_MaterialId] ON [MoqaysaMaterialItems] ([MaterialId]);

CREATE INDEX [IX_MoqaysaMaterialItems_MoqaysaId] ON [MoqaysaMaterialItems] ([MoqaysaId]);

CREATE INDEX [IX_Moqaysat_CustomerId] ON [Moqaysat] ([CustomerId]);

CREATE INDEX [IX_PaymentOrders_AccountId] ON [PaymentOrders] ([AccountId]);

CREATE INDEX [IX_PaymentOrders_CustomerId] ON [PaymentOrders] ([CustomerId]);

CREATE UNIQUE INDEX [IX_PaymentOrders_PaymentOrderNumber] ON [PaymentOrders] ([PaymentOrderNumber]);

CREATE INDEX [IX_PaymentOrderTasweyaLinks_PaymentOrderId] ON [PaymentOrderTasweyaLinks] ([PaymentOrderId]);

CREATE INDEX [IX_PaymentOrderTasweyaLinks_TasweyaId] ON [PaymentOrderTasweyaLinks] ([TasweyaId]);

CREATE INDEX [IX_RolePermissions_JobTitleId] ON [RolePermissions] ([JobTitleId]);

CREATE INDEX [IX_RolePermissions_ModuleId] ON [RolePermissions] ([ModuleId]);

CREATE INDEX [IX_TasweyaMoqaysaLinks_MoqaysaId] ON [TasweyaMoqaysaLinks] ([MoqaysaId]);

CREATE INDEX [IX_TasweyaMoqaysaLinks_TasweyaId] ON [TasweyaMoqaysaLinks] ([TasweyaId]);

CREATE INDEX [IX_Tasweyat_AccountId] ON [Tasweyat] ([AccountId]);

CREATE INDEX [IX_Tasweyat_CustomerId] ON [Tasweyat] ([CustomerId]);

CREATE INDEX [IX_UserPermissionOverrides_ModuleId] ON [UserPermissionOverrides] ([ModuleId]);

CREATE INDEX [IX_UserPermissionOverrides_UserId] ON [UserPermissionOverrides] ([UserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261031014557_InitialCreate', N'9.0.2');

ALTER TABLE [AspNetRoleClaims] DROP CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId];

ALTER TABLE [AspNetUserClaims] DROP CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId];

ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId];

ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId];

ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId];

ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId];

DROP INDEX [IX_UserPermissionOverrides_UserId] ON [UserPermissionOverrides];

DROP INDEX [IX_TasweyaMoqaysaLinks_TasweyaId] ON [TasweyaMoqaysaLinks];

DROP INDEX [IX_RolePermissions_JobTitleId] ON [RolePermissions];

DROP INDEX [IX_PaymentOrderTasweyaLinks_PaymentOrderId] ON [PaymentOrderTasweyaLinks];

DECLARE @var sysname;
SELECT @var = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'PasswordResetCode');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var + '];');
ALTER TABLE [AspNetUsers] DROP COLUMN [PasswordResetCode];

EXEC sp_rename N'[PaymentOrders].[IX_PaymentOrders_PaymentOrderNumber]', N'IX_PaymentOrders_PaymentOrderNumber_Unique', 'INDEX';

EXEC sp_rename N'[AspNetUsers].[IX_AspNetUsers_EmployeeCode]', N'IX_AspNetUsers_EmployeeCode_Unique', 'INDEX';

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MoqaysaMaterialItems]') AND [c].[name] = N'UnitPrice');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [MoqaysaMaterialItems] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [MoqaysaMaterialItems] ALTER COLUMN [UnitPrice] decimal(18,4) NOT NULL;

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MoqaysaMachineryItems]') AND [c].[name] = N'WorkerHourlyRateSnapshot');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [MoqaysaMachineryItems] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [MoqaysaMachineryItems] ALTER COLUMN [WorkerHourlyRateSnapshot] decimal(18,4) NOT NULL;

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MoqaysaMachineryItems]') AND [c].[name] = N'MachineHourlyRateSnapshot');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [MoqaysaMachineryItems] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [MoqaysaMachineryItems] ALTER COLUMN [MachineHourlyRateSnapshot] decimal(18,4) NOT NULL;

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Machineries]') AND [c].[name] = N'WorkerHourlyFee');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Machineries] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Machineries] ALTER COLUMN [WorkerHourlyFee] decimal(18,4) NOT NULL;

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Machineries]') AND [c].[name] = N'MachineOperatingHourlyFee');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Machineries] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Machineries] ALTER COLUMN [MachineOperatingHourlyFee] decimal(18,4) NOT NULL;

ALTER TABLE [AspNetUsers] ADD [PasswordResetCodeHash] nvarchar(128) NULL;

ALTER TABLE [AspNetUsers] ADD [PasswordResetFailedAttempts] int NOT NULL DEFAULT 0;

CREATE TABLE [RefreshTokens] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [Token] nvarchar(200) NOT NULL,
    [ExpiresAtUtc] datetime2 NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [CreatedByIp] nvarchar(100) NULL,
    [RevokedAtUtc] datetime2 NULL,
    [RevokedByIp] nvarchar(100) NULL,
    [ReplacedByToken] nvarchar(200) NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_UserPermissionOverrides_User_Module_Unique] ON [UserPermissionOverrides] ([UserId], [ModuleId]);

CREATE INDEX [IX_Tasweyat_CreatedByUserId] ON [Tasweyat] ([CreatedByUserId]);

CREATE UNIQUE INDEX [IX_Tasweyat_SettlementNumber_Unique] ON [Tasweyat] ([SettlementNumber]);

CREATE UNIQUE INDEX [IX_TasweyaMoqaysaLinks_Tasweya_Moqaysa_Unique] ON [TasweyaMoqaysaLinks] ([TasweyaId], [MoqaysaId]);

CREATE UNIQUE INDEX [IX_RolePermissions_JobTitle_Module_Unique] ON [RolePermissions] ([JobTitleId], [ModuleId]);

CREATE UNIQUE INDEX [IX_PaymentOrderTasweyaLinks_Order_Tasweya_Unique] ON [PaymentOrderTasweyaLinks] ([PaymentOrderId], [TasweyaId]);

CREATE INDEX [IX_PaymentOrders_ConfirmedByUserId] ON [PaymentOrders] ([ConfirmedByUserId]);

CREATE INDEX [IX_Moqaysat_CreatedByUserId] ON [Moqaysat] ([CreatedByUserId]);

CREATE UNIQUE INDEX [IX_Moqaysat_JobOrderNumber_Unique] ON [Moqaysat] ([JobOrderNumber]);

CREATE INDEX [IX_AuditBacklogs_Module_Timestamp] ON [AuditBacklogs] ([ModuleName], [TimestampUtc]);

CREATE INDEX [IX_AuditBacklogs_ModuleName] ON [AuditBacklogs] ([ModuleName]);

CREATE INDEX [IX_AuditBacklogs_TimestampUtc] ON [AuditBacklogs] ([TimestampUtc]);

CREATE INDEX [IX_AuditBacklogs_UserId] ON [AuditBacklogs] ([UserId]);

CREATE UNIQUE INDEX [IX_Accounts_AccountCode_Unique] ON [Accounts] ([AccountCode]);

CREATE UNIQUE INDEX [IX_RefreshTokens_Token_Unique] ON [RefreshTokens] ([Token]);

CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);

ALTER TABLE [AspNetRoleClaims] ADD CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserClaims] ADD CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserLogins] ADD CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserRoles] ADD CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserRoles] ADD CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserTokens] ADD CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261109113504_M1_DatabaseConstraintsAndRefreshTokens', N'9.0.2');

ALTER TABLE [Machineries] ADD [DepreciationHourlyRate] decimal(18,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Machineries] ADD [MaintenanceHourlyRate] decimal(18,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Machineries] ADD [MaintenanceNotes] nvarchar(500) NULL;

ALTER TABLE [Machineries] ADD [MaintenanceStatus] nvarchar(50) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261109134541_M2_MachineryMaintenanceAndCostingOverhead', N'9.0.2');

DROP INDEX [IX_PaymentOrderTasweyaLinks_TasweyaId] ON [PaymentOrderTasweyaLinks];

ALTER TABLE [PaymentOrderTasweyaLinks] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [PaymentOrders] ADD [CancellationReason] nvarchar(1000) NULL;

ALTER TABLE [PaymentOrders] ADD [CancelledAtUtc] datetime2 NULL;

ALTER TABLE [PaymentOrders] ADD [CancelledByUserId] nvarchar(450) NULL;

ALTER TABLE [PaymentOrders] ADD [CreatedByUserId] nvarchar(450) NULL;

ALTER TABLE [PaymentOrders] ADD [PaidAtUtc] datetime2 NULL;

ALTER TABLE [PaymentOrders] ADD [PaidByUserId] nvarchar(450) NULL;

ALTER TABLE [PaymentOrders] ADD [RejectedAtUtc] datetime2 NULL;

ALTER TABLE [PaymentOrders] ADD [RejectedByUserId] nvarchar(450) NULL;

ALTER TABLE [PaymentOrders] ADD [RejectionReason] nvarchar(1000) NULL;

ALTER TABLE [PaymentOrders] ADD [ReviewedAtUtc] datetime2 NULL;

ALTER TABLE [PaymentOrders] ADD [ReviewedByUserId] nvarchar(450) NULL;

ALTER TABLE [PaymentOrders] ADD [RowVersion] rowversion NULL;

ALTER TABLE [PaymentOrders] ADD [Status] int NOT NULL DEFAULT 0;

ALTER TABLE [Customers] ADD [BudgetCeiling] decimal(18,2) NULL;

ALTER TABLE [Accounts] ADD [BudgetCeiling] decimal(18,2) NULL;

CREATE UNIQUE INDEX [IX_PaymentOrderTasweyaLinks_TasweyaId_Active_Unique] ON [PaymentOrderTasweyaLinks] ([TasweyaId]) WHERE [IsActive] = 1;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261109173615_M3_PaymentOrdersBudgetAndTasweyaConstraints', N'9.0.2');

DROP INDEX [IX_Moqaysat_JobOrderNumber_Unique] ON [Moqaysat];

CREATE INDEX [IX_Moqaysat_JobOrderNumber] ON [Moqaysat] ([JobOrderNumber]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261110034331_M4_MoqaysatJobOrderNumberNonUnique', N'9.0.2');

ALTER TABLE [Moqaysat] ADD [AreMachineryHoursLinked] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Moqaysat] ADD [SelectedAdminExpensesPercent] decimal(8,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Moqaysat] ADD [SelectedMaterialProcessingPercent] decimal(8,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Moqaysat] ADD [SelectedMinistryOfFinancePercent] decimal(8,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Moqaysat] ADD [SelectedOtherPercent] decimal(8,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Moqaysat] ADD [SelectedVatPercent] decimal(8,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [Moqaysat] ADD [SelectedWorkersFundPercent] decimal(8,4) NOT NULL DEFAULT 0.0;

ALTER TABLE [MoqaysaMachineryItems] ADD [MachineHours] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [AspNetUsers] ADD [CurrentSessionId] nvarchar(100) NULL;

ALTER TABLE [AspNetUsers] ADD [LastActivityUtc] datetime2 NULL;

ALTER TABLE [AspNetUsers] ADD [SessionStartedUtc] datetime2 NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261110231318_AddSessionAndMoqaysaUpdates', N'9.0.2');

DROP INDEX [IX_Tasweyat_SettlementNumber_Unique] ON [Tasweyat];

CREATE INDEX [IX_Tasweyat_SettlementNumber] ON [Tasweyat] ([SettlementNumber]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261111203332_M5_TasweyaSettlementNumberNonUnique', N'9.0.2');

CREATE TABLE [MoqaysaAccountShares] (
    [ShareId] int NOT NULL IDENTITY,
    [MoqaysaId] int NOT NULL,
    [AccountId] int NOT NULL,
    [SharePercentage] decimal(5,2) NOT NULL,
    [AllocatedAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_MoqaysaAccountShares] PRIMARY KEY ([ShareId]),
    CONSTRAINT [FK_MoqaysaAccountShares_Accounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [Accounts] ([AccountId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MoqaysaAccountShares_Moqaysat_MoqaysaId] FOREIGN KEY ([MoqaysaId]) REFERENCES [Moqaysat] ([MoqaysaId]) ON DELETE CASCADE
);

CREATE INDEX [IX_MoqaysaAccountShares_AccountId] ON [MoqaysaAccountShares] ([AccountId]);

CREATE UNIQUE INDEX [IX_MoqaysaAccountShares_MoqaysaId_AccountId] ON [MoqaysaAccountShares] ([MoqaysaId], [AccountId]);


                INSERT INTO MoqaysaAccountShares (MoqaysaId, AccountId, SharePercentage, AllocatedAmount)
                SELECT m.MoqaysaId, c.AccountId, 100.00, m.FinalGrandTotal
                FROM Moqaysat m
                INNER JOIN Customers c ON m.CustomerId = c.CustomerId
                WHERE NOT EXISTS (SELECT 1 FROM MoqaysaAccountShares s WHERE s.MoqaysaId = m.MoqaysaId);
            

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261112034848_M6_MoqaysaAccountShares', N'9.0.2');

ALTER TABLE [MoqaysaAccountShares] ADD [IsIncludedInTasweya] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MoqaysaAccountShares] ADD [IsPaid] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MoqaysaAccountShares] ADD [PaidAtUtc] datetime2 NULL;


                UPDATE s
                SET s.IsIncludedInTasweya = 1,
                    s.IsPaid = t.IsPaid,
                    s.PaidAtUtc = t.PaidAtUtc
                FROM MoqaysaAccountShares s
                INNER JOIN TasweyaMoqaysaLinks l ON l.MoqaysaId = s.MoqaysaId
                INNER JOIN Tasweyat t ON t.TasweyaId = l.TasweyaId
                WHERE t.IsActive = 1 AND t.AccountId = s.AccountId;

                UPDATE s
                SET s.IsIncludedInTasweya = m.IsIncludedInTasweya,
                    s.IsPaid = m.IsPaid,
                    s.PaidAtUtc = m.PaidAtUtc
                FROM MoqaysaAccountShares s
                INNER JOIN Moqaysat m ON m.MoqaysaId = s.MoqaysaId
                WHERE s.IsIncludedInTasweya = 0
                  AND m.IsIncludedInTasweya = 1
                  AND s.SharePercentage = 100.00
                  AND NOT EXISTS (
                      SELECT 1
                      FROM TasweyaMoqaysaLinks l
                      INNER JOIN Tasweyat t ON t.TasweyaId = l.TasweyaId
                      WHERE l.MoqaysaId = m.MoqaysaId AND t.IsActive = 1
                  );

                UPDATE m
                SET m.IsIncludedInTasweya = CASE
                        WHEN EXISTS (SELECT 1 FROM MoqaysaAccountShares s WHERE s.MoqaysaId = m.MoqaysaId AND s.IsIncludedInTasweya = 0)
                        THEN 0 ELSE m.IsIncludedInTasweya END,
                    m.IsPaid = CASE
                        WHEN EXISTS (SELECT 1 FROM MoqaysaAccountShares s WHERE s.MoqaysaId = m.MoqaysaId AND s.IsPaid = 0)
                        THEN 0 ELSE m.IsPaid END
                FROM Moqaysat m
                WHERE EXISTS (SELECT 1 FROM MoqaysaAccountShares s WHERE s.MoqaysaId = m.MoqaysaId);
            

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261112193913_M7_MoqaysaAccountShareSettlements', N'9.0.2');

ALTER TABLE [AuditBacklogs] ADD [ErrorMessage] nvarchar(1000) NULL;

ALTER TABLE [AuditBacklogs] ADD [IsSuccess] bit NOT NULL DEFAULT CAST(1 AS bit);

ALTER TABLE [AuditBacklogs] ADD [StatusCode] int NOT NULL DEFAULT 200;

CREATE INDEX [IX_AuditBacklogs_ActionType_Timestamp] ON [AuditBacklogs] ([ActionType], [TimestampUtc]);

CREATE INDEX [IX_AuditBacklogs_IsSuccess_Timestamp] ON [AuditBacklogs] ([IsSuccess], [TimestampUtc]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261124013500_M8_AuditBacklogStatusAndErrorTracking', N'9.0.2');

COMMIT;
GO

