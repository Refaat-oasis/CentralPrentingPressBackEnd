# Graph Report - CentralPrentingPressBackEnd  (2026-11-30)

## Corpus Check
- 233 files · ~83,476 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 3 file(s) not represented in the graph (top: (none) 1, .docx# 1, .config 1)

## Summary
- 2336 nodes · 5459 edges · 128 communities (100 shown, 28 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 336 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `89454d24`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- PermissionAuthorize
- WordExportService
- MoqaysaDetailViewModel
- MachineryViewModel
- Moqaysa
- AuditBacklogViewModel
- DateTime
- CancellationToken
- AccountViewModel
- MoqaysaCalculationResult
- Task
- CentralPress.API.ViewModels
- MoqaysaDetailedItemViewModel
- MoqaysaSummaryViewModel
- CentralPress.API.Services
- MoqaysaCalculationResultViewModel
- ITasweyaService
- PaperCuttingCalculationResultViewModel
- TasweyaUnsettledMoqaysaViewModel
- MaterialViewModel
- PaymentOrderDetailViewModel
- TasweyaDetailViewModel
- CentralPress.API.Data
- PaymentOrder
- CentralPress.API.Data
- FormulaConfigViewModel
- Tasweya
- system_componentmodel_dataannotations
- AuthController.cs
- MoqaysaSaveDto
- UnpaidTasweyaViewModel
- AdminUserService
- ApplicationDbContext
- RolePermission
- TokenService
- ApplicationUser
- CustomerSummaryViewModel
- MoqaysaCalculationInput
- PaymentOrderSummaryViewModel
- TasweyaSummaryViewModel
- AuthService
- TasweyaCreateResultViewModel
- MoqaysaCalculationRequestDto
- PaymentOrderService
- PermissionAuthorizeAttribute
- ApplicationDbContext.OnModelCreating
- ReportsController.GetCustomersSummary
- TasweyaService
- MoqaysaService
- PdfExportService.cs
- AccountSummaryViewModel
- AuditBacklog
- Customer
- RefreshToken
- CancellationToken
- DbInitializer.InitializeAsync
- CustomerViewModel
- PdfConverter
- DateTime
- CentralPress.API.Documents
- MoqaysaMachineryItem
- TasweyaCalculatedTotals
- ModulePermissionViewModel
- CentralPress.API
- EfPrintDataSource.LoadTasweyaAsync
- AccountSaveDto
- MoqaysaAccountShareViewModel
- MoqaysaMachineryItemViewModel
- PaymentOrderRegisterItemViewModel
- DocumentsController
- DocumentService
- CreateMultiAccountTasweyaDto
- MoqaysaAccountShare
- TasweyaMoqaysaItemViewModel
- HangfireJobItemViewModel
- AuthController
- PaymentOrderTasweyaLinkViewModel
- CustomerDto
- UserPermissionOverride
- http
- BudgetValidationResultViewModel
- PdfExportService
- CustomerTasweyaSummaryViewModel
- CreateTasweyaDto
- HealthStatusViewModel
- MaterialsController.GetById
- MoqaysaMaterialItemViewModel
- UserPermissionOverrideViewModel
- CreateEmployeeDto
- MachineryItemInputDto
- UpdateTasweyaDto
- PaymentOrderTasweyaLink
- AuditBacklogQueryDto
- UpdateEmployeeDto
- ITafqeetService.ToWords
- TafqeetService
- DocxTemplateFiller
- ModuleEffectivePermissionViewModel
- PagedResultViewModel
- AuthController.Login
- DeveloperHangfireAuthorizationFilter.cs
- DraftDocumentRequests.cs
- PermissionOverrideInputDto
- RolePermissionInputDto
- EmployeeDetailViewModel
- JobTitleSummaryViewModel
- CentralPress.API.Common
- EmployeeSummaryViewModel
- AccountEntity
- TasweyaMoqaysaLink
- ArabicTlvQrHelper.GenerateTlvBase64
- TasweyaAccountShareViewModel
- OperationStatusViewModel
- AuthTokenViewModel
- CentralPress.API.DTOs
- README.md
- UpdateFormulaConfigDto
- VerifyResetCodeDto
- PdfMerger.cs
- MoqaysaAccountShareDto
- MaterialItemInputDto
- MoqaysatDetailedFilterDto

## God Nodes (most connected - your core abstractions)
1. `CentralPress.API.ViewModels` - 89 edges
2. `CentralPress.API.DTOs` - 78 edges
3. `MoqaysaDetailViewModel` - 66 edges
4. `Moqaysa` - 65 edges
5. `ApplicationDbContext` - 63 edges
6. `CentralPress.API.Services` - 59 edges
7. `Tasweya` - 47 edges
8. `MoqaysaSummaryViewModel` - 44 edges
9. `PaymentOrder` - 43 edges
10. `MoqaysaCalculationResult` - 43 edges

## Surprising Connections (you probably didn't know these)
- `AdminUsersController` --references--> `IAdminUserService`  [EXTRACTED]
  Controllers/AdminUsersController.cs → Services/IAdminUserService.cs
- `AdminUsersController` --references--> `IEmailService`  [EXTRACTED]
  Controllers/AdminUsersController.cs → Services/IEmailService.cs
- `CustomersController` --references--> `ICustomerService`  [EXTRACTED]
  Controllers/CustomersController.cs → Services/ICustomerService.cs
- `DocumentsController` --references--> `DocumentService`  [EXTRACTED]
  Controllers/DocumentsController.cs → Documents/DocumentService.cs
- `JobTitlesController` --references--> `IJobTitleService`  [EXTRACTED]
  Controllers/JobTitlesController.cs → Services/IJobTitleService.cs

## Import Cycles
- None detected.

## Communities (128 total, 28 thin omitted)

### Community 0 - "PermissionAuthorize"
Cohesion: 0.09
Nodes (9): AdminUsersController, CustomersController, JobTitlesController, MachineriesController, MaterialsController, MoqaysaController, PaymentOrdersController, SuperAdminController (+1 more)

### Community 2 - "MoqaysaDetailViewModel"
Cohesion: 0.04
Nodes (52): MoqaysaDetailViewModel, AccountCode, AccountShares, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther (+44 more)

### Community 3 - "MachineryViewModel"
Cohesion: 0.05
Nodes (38): MachineryDto, DepreciationHourlyRate, DisplayOrder, IsActive, MachineOperatingHourlyFee, MachineryId, MachineryNameAr, MaintenanceHourlyRate (+30 more)

### Community 4 - "Moqaysa"
Cohesion: 0.04
Nodes (47): Moqaysa, AccountShares, AdminExpenses, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, AreMachineryHoursLinked (+39 more)

### Community 5 - "AuditBacklogViewModel"
Cohesion: 0.12
Nodes (17): AuditBacklogViewModel, ActionType, AuditId, EmployeeName, EntityName, ErrorMessage, IpAddress, IsSuccess (+9 more)

### Community 6 - "DateTime"
Cohesion: 0.10
Nodes (10): InitialCreate, M1_DatabaseConstraintsAndRefreshTokens, M2_MachineryMaintenanceAndCostingOverhead, M3_PaymentOrdersBudgetAndTasweyaConstraints, M4_MoqaysatJobOrderNumberNonUnique, AddSessionAndMoqaysaUpdates, M5_TasweyaSettlementNumberNonUnique, M6_MoqaysaAccountShares (+2 more)

### Community 7 - "CancellationToken"
Cohesion: 0.12
Nodes (5): JobTitleDto, Description, TitleNameAr, IJobTitleService, JobTitleService

### Community 8 - "AccountViewModel"
Cohesion: 0.20
Nodes (8): CustomerService, AccountViewModel, AccountCode, AccountId, AccountNameAr, BudgetCeiling, DebitHeaderTextAr, IsActive

### Community 9 - "MoqaysaCalculationResult"
Cohesion: 0.05
Nodes (41): MoqaysaCalculationResult, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee (+33 more)

### Community 10 - "Task"
Cohesion: 0.08
Nodes (4): DocumentBundleRequest, FormulaConfigsController, ICustomerService, IFormulaConfigService

### Community 12 - "MoqaysaDetailedItemViewModel"
Cohesion: 0.05
Nodes (38): MoqaysaDetailedItemViewModel, AccountNameAr, AdminExpenses, CreatedAtUtc, CustomerNameAr, FinalGrandTotal, IsIncludedInTasweya, IsPaid (+30 more)

### Community 13 - "MoqaysaSummaryViewModel"
Cohesion: 0.05
Nodes (38): MoqaysaSummaryViewModel, AccountCode, AccountShares, AdminExpenses, ApplyOther, ApplyVat, CreatedAtUtc, CustomerId (+30 more)

### Community 15 - "MoqaysaCalculationResultViewModel"
Cohesion: 0.06
Nodes (35): MoqaysaCalculationResultViewModel, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee (+27 more)

### Community 17 - "PaperCuttingCalculationResultViewModel"
Cohesion: 0.07
Nodes (28): PaperCuttingCalculationRequestDto, CutItemHeightMm, CutItemWidthMm, ParentSheetHeightMm, ParentSheetWidthMm, RequiredItemCopies, RunSpoilagePercent, SetupSpoilageSheets (+20 more)

### Community 18 - "TasweyaUnsettledMoqaysaViewModel"
Cohesion: 0.06
Nodes (33): TasweyaUnsettledMoqaysaViewModel, AccountId, AccountNameAr, AccountShares, AdminExpenses, ApplyMarkup, ApplyOther, ApplyVat (+25 more)

### Community 19 - "MaterialViewModel"
Cohesion: 0.13
Nodes (15): MaterialDto, CategoryAr, IsActive, MaterialId, MaterialNameAr, StandardUnitPrice, UnitNameAr, MaterialService (+7 more)

### Community 20 - "PaymentOrderDetailViewModel"
Cohesion: 0.06
Nodes (32): PaymentOrderDetailViewModel, Account, AccountId, CancellationReason, CancelledAtUtc, CancelledByUserId, ConfirmedAtUtc, ConfirmedByUserId (+24 more)

### Community 21 - "TasweyaDetailViewModel"
Cohesion: 0.06
Nodes (31): TasweyaDetailViewModel, Account, AccountId, AccountShares, ActivePaymentOrderId, ActivePaymentOrderNumber, AdminExpensesSum, ClaimNumber (+23 more)

### Community 23 - "PaymentOrder"
Cohesion: 0.07
Nodes (30): PaymentOrder, Account, AccountId, CancellationReason, CancelledAtUtc, CancelledByUserId, ConfirmedAtUtc, ConfirmedByUserId (+22 more)

### Community 25 - "FormulaConfigViewModel"
Cohesion: 0.08
Nodes (23): CostingFormulaConfig, AllowedOptionsCsv, DefaultPercentage, FieldKey, FieldLabelAr, FormulaConfigId, FormulaExpressionDescriptionAr, IsActive (+15 more)

### Community 26 - "Tasweya"
Cohesion: 0.07
Nodes (29): Tasweya, Account, AccountId, AdminExpensesSum, ClaimNumber, CreatedAtUtc, CreatedByUserId, Customer (+21 more)

### Community 28 - "AuthController.cs"
Cohesion: 0.18
Nodes (3): CentralPress.API.Filters, CentralPress.API.Controllers, CentralPress.API.Middleware

### Community 29 - "MoqaysaSaveDto"
Cohesion: 0.10
Nodes (21): MoqaysaSaveDto, AccountShares, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, AreMachineryHoursLinked, CustomerId (+13 more)

### Community 30 - "UnpaidTasweyaViewModel"
Cohesion: 0.08
Nodes (25): UnpaidTasweyaViewModel, AccountId, AccountNameAr, AdminExpensesSum, ClaimNumber, CreatedAtUtc, CustomerId, CustomerNameAr (+17 more)

### Community 31 - "AdminUserService"
Cohesion: 0.13
Nodes (4): SaveOverridesDto, Overrides, AdminUserService, IAdminUserService

### Community 32 - "ApplicationDbContext"
Cohesion: 0.09
Nodes (20): ApplicationDbContext, Accounts, AuditBacklogs, CostingFormulaConfigs, Customers, JobTitles, Machineries, Materials (+12 more)

### Community 33 - "RolePermission"
Cohesion: 0.08
Nodes (24): JobTitle, Description, IsActive, JobTitleId, RolePermissions, TitleNameAr, Users, RolePermission (+16 more)

### Community 35 - "ApplicationUser"
Cohesion: 0.11
Nodes (17): ApplicationUser, CreatedAtUtc, CurrentSessionId, EmployeeCode, FullName, IsActive, JobTitle, JobTitleId (+9 more)

### Community 36 - "CustomerSummaryViewModel"
Cohesion: 0.10
Nodes (20): CustomerMoqaysaSummaryViewModel, CreatedAtUtc, FinalGrandTotal, IsIncludedInTasweya, IsPaid, JobOrderNumber, MoqaysaId, CustomerSummaryViewModel (+12 more)

### Community 37 - "MoqaysaCalculationInput"
Cohesion: 0.11
Nodes (18): MoqaysaCalculationInput, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee, MaterialProcessingPercent (+10 more)

### Community 38 - "PaymentOrderSummaryViewModel"
Cohesion: 0.11
Nodes (19): PaymentOrderSummaryViewModel, AccountId, AccountNameAr, ConfirmedAtUtc, ConfirmedByUserId, CreatedAtUtc, CustomerId, CustomerNameAr (+11 more)

### Community 39 - "TasweyaSummaryViewModel"
Cohesion: 0.11
Nodes (19): TasweyaSummaryViewModel, AccountId, AccountNameAr, ActivePaymentOrderId, ActivePaymentOrderNumber, ClaimNumber, CreatedAtUtc, CustomerId (+11 more)

### Community 40 - "AuthService"
Cohesion: 0.14
Nodes (8): ForgotPasswordDto, Email, ResetPasswordDto, Code, Email, NewPassword, AuthService, PermissionService

### Community 41 - "TasweyaCreateResultViewModel"
Cohesion: 0.15
Nodes (13): TasweyaCreateResultViewModel, AccountId, AccountNameAr, Message, RevenuesTotal, SettlementGrandTotal, SettlementNumber, TasweyaId (+5 more)

### Community 43 - "MoqaysaCalculationRequestDto"
Cohesion: 0.12
Nodes (17): MoqaysaCalculationRequestDto, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee, MachineryItems, MaterialItems (+9 more)

### Community 44 - "PaymentOrderService"
Cohesion: 0.06
Nodes (39): CancelPaymentOrderDto, Reason, CreatePaymentOrderDto, AccountId, ConfirmImmediately, CustomerId, Notes, PaymentDate (+31 more)

### Community 45 - "PermissionAuthorizeAttribute"
Cohesion: 0.22
Nodes (4): PermissionConstants, PermissionAuthorizeAttribute, ActionType, ModuleKey

### Community 46 - "ApplicationDbContext.OnModelCreating"
Cohesion: 0.13
Nodes (15): Material, IsActive, MaterialId, MaterialNameAr, UnitNameAr, MoqaysaMaterialItem, ItemId, Material (+7 more)

### Community 47 - "ReportsController.GetCustomersSummary"
Cohesion: 0.15
Nodes (9): ReportsController, CustomerSummaryFilterDto, AccountId, CustomerId, PaymentOrdersRegisterFilterDto, AccountId, IsConfirmed, IReportsService (+1 more)

### Community 48 - "TasweyaService"
Cohesion: 0.27
Nodes (3): FinancialYearHelper, FinancialYearInfo, TasweyaService

### Community 51 - "AccountSummaryViewModel"
Cohesion: 0.13
Nodes (14): AccountSummaryViewModel, AccountCode, AccountId, AccountNameAr, DebitHeaderTextAr, MoqaysatCount, PaidTasweyatCount, TasweyatCount (+6 more)

### Community 52 - "AuditBacklog"
Cohesion: 0.06
Nodes (22): AuditBacklog, ActionType, AuditId, EmployeeName, EntityName, ErrorMessage, IpAddress, IsSuccess (+14 more)

### Community 53 - "Customer"
Cohesion: 0.14
Nodes (14): Customer, Account, AccountId, Address, BudgetCeiling, CustomerId, CustomerNameAr, Email (+6 more)

### Community 54 - "RefreshToken"
Cohesion: 0.14
Nodes (14): RefreshToken, CreatedAtUtc, CreatedByIp, ExpiresAtUtc, Id, IsActive, IsExpired, IsRevoked (+6 more)

### Community 55 - "CancellationToken"
Cohesion: 0.09
Nodes (3): IMachineryService, IMoqaysaService, IPaymentOrderService

### Community 57 - "CustomerViewModel"
Cohesion: 0.14
Nodes (13): CustomerViewModel, AccountCode, AccountId, AccountNameAr, Address, BudgetCeiling, CustomerId, CustomerNameAr (+5 more)

### Community 58 - "PdfConverter"
Cohesion: 0.14
Nodes (7): DocumentOptions, PdfTimeoutSeconds, ProfileFolder, SofficePath, TemplatesFolder, LibreOfficeWarmService, PdfConverter

### Community 60 - "CentralPress.API.Documents"
Cohesion: 0.11
Nodes (6): CentralPress.API.Documents, IAmountInWords, MoqaysaTokens, PrintDataException, TafqeetAmountInWords, TasweyaTokens

### Community 61 - "MoqaysaMachineryItem"
Cohesion: 0.15
Nodes (13): MoqaysaMachineryItem, Hours, MachineHourlyRateSnapshot, MachineHours, Machinery, MachineryId, MachineryNameSnapshot, Moqaysa (+5 more)

### Community 62 - "TasweyaCalculatedTotals"
Cohesion: 0.15
Nodes (12): TasweyaCalculatedTotals, AdminExpensesSum, MarkupAmountSum, MinistryOfFinanceSum, OtherAmountSum, RevenuesTotal, SettlementGrandTotal, TotalMachineCostsSum (+4 more)

### Community 63 - "ModulePermissionViewModel"
Cohesion: 0.15
Nodes (12): ModulePermissionViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId, ModuleKey, ModuleNameAr (+4 more)

### Community 64 - "CentralPress.API"
Cohesion: 0.12
Nodes (16): CentralPress.API, net9.0, DocumentFormat.OpenXml (3.1.1), Hangfire.AspNetCore (1.8.17), Hangfire.Core (1.8.17), Hangfire.MemoryStorage (1.8.1.1), Hangfire.SqlServer (1.8.17), Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2) (+8 more)

### Community 65 - "EfPrintDataSource.LoadTasweyaAsync"
Cohesion: 0.24
Nodes (7): AccountLine, EfPrintDataSource, IPrintDataSource, MachineryLine, MaterialLine, MoqaysaPrintData, TasweyaPrintData

### Community 66 - "AccountSaveDto"
Cohesion: 0.25
Nodes (7): AccountSaveDto, AccountCode, AccountId, AccountNameAr, BudgetCeiling, DebitHeaderTextAr, IsActive

### Community 67 - "MoqaysaAccountShareViewModel"
Cohesion: 0.17
Nodes (12): MoqaysaAccountShareViewModel, AccountId, AccountNameAr, AllocatedAmount, DebitHeaderTextAr, IsIncludedInTasweya, IsPaid, PaidAtUtc (+4 more)

### Community 68 - "MoqaysaMachineryItemViewModel"
Cohesion: 0.17
Nodes (11): MoqaysaMachineryItemViewModel, Hours, ItemId, MachineHourlyRateSnapshot, MachineHours, MachineryId, MachineryNameSnapshot, MoqaysaId (+3 more)

### Community 69 - "PaymentOrderRegisterItemViewModel"
Cohesion: 0.17
Nodes (12): PaymentOrderRegisterItemViewModel, AccountNameAr, ConfirmedAtUtc, CustomerNameAr, IsConfirmed, Notes, PaymentDate, PaymentOrderId (+4 more)

### Community 71 - "DocumentService"
Cohesion: 0.32
Nodes (5): DocFormat, Docx, Pdf, DocumentService, RenderedDocument

### Community 72 - "CreateMultiAccountTasweyaDto"
Cohesion: 0.12
Nodes (15): AccountSettlementEntryDto, AccountId, ClaimNumber, MoqaysaIds, SettlementNumber, CreateMultiAccountTasweyaDto, Accounts, CustomerId (+7 more)

### Community 73 - "MoqaysaAccountShare"
Cohesion: 0.18
Nodes (11): MoqaysaAccountShare, Account, AccountId, AllocatedAmount, IsIncludedInTasweya, IsPaid, Moqaysa, MoqaysaId (+3 more)

### Community 74 - "TasweyaMoqaysaItemViewModel"
Cohesion: 0.18
Nodes (9): TasweyaMoqaysaItemViewModel, AllocatedAmount, ApplyVat, FinalGrandTotal, JobOrderNumber, LinkId, MoqaysaId, SharePercentage (+1 more)

### Community 75 - "HangfireJobItemViewModel"
Cohesion: 0.07
Nodes (24): ISuperAdminService, SuperAdminService, HangfireJobItemViewModel, CreatedAtUtc, ErrorMessage, JobId, JobType, LastStateChangedAtUtc (+16 more)

### Community 76 - "AuthController"
Cohesion: 0.11
Nodes (7): AuthController, ChangePasswordDto, CurrentPassword, NewPassword, UpdateProfileDto, FullName, IAuthService

### Community 77 - "PaymentOrderTasweyaLinkViewModel"
Cohesion: 0.18
Nodes (11): PaymentOrderTasweyaLinkViewModel, ClaimNumber, CustomerNameAr, IsActive, JobOrderNumbersText, PaymentLinkId, PaymentOrderId, SettlementDate (+3 more)

### Community 78 - "CustomerDto"
Cohesion: 0.18
Nodes (10): CustomerDto, AccountId, Address, BudgetCeiling, CustomerId, CustomerNameAr, Email, IsActive (+2 more)

### Community 79 - "UserPermissionOverride"
Cohesion: 0.20
Nodes (10): UserPermissionOverride, CanAccess, CanCreate, CanToggleActive, CanUpdate, Module, ModuleId, OverrideId (+2 more)

### Community 80 - "http"
Cohesion: 0.20
Nodes (9): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, profiles, http (+1 more)

### Community 81 - "BudgetValidationResultViewModel"
Cohesion: 0.25
Nodes (7): BudgetValidationResultViewModel, BudgetCeiling, IsValid, Message, RemainingBudget, RequestedAmount, TotalAllocated

### Community 83 - "CustomerTasweyaSummaryViewModel"
Cohesion: 0.25
Nodes (8): CustomerTasweyaSummaryViewModel, ClaimNumber, IsPaid, PaidAtUtc, SettlementDate, SettlementGrandTotal, SettlementNumber, TasweyaId

### Community 84 - "CreateTasweyaDto"
Cohesion: 0.22
Nodes (8): CreateTasweyaDto, AccountId, ClaimNumber, CustomerId, MoqaysaIds, OverrideMarkupPercent, SettlementDate, SettlementNumber

### Community 85 - "HealthStatusViewModel"
Cohesion: 0.29
Nodes (5): HealthController, HealthStatusViewModel, Service, Status, TimestampUtc

### Community 87 - "MoqaysaMaterialItemViewModel"
Cohesion: 0.22
Nodes (8): MoqaysaMaterialItemViewModel, ItemId, MaterialId, MaterialNameSnapshot, MoqaysaId, Quantity, TotalPrice, UnitPrice

### Community 88 - "UserPermissionOverrideViewModel"
Cohesion: 0.22
Nodes (8): UserPermissionOverrideViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId, OverrideId, UserId

### Community 90 - "CreateEmployeeDto"
Cohesion: 0.25
Nodes (7): CreateEmployeeDto, DummyPassword, Email, EmployeeCode, FullName, JobTitleId, PhotoUrl

### Community 91 - "MachineryItemInputDto"
Cohesion: 0.25
Nodes (7): MachineryItemInputDto, Hours, MachineHourlyRateSnapshot, MachineHours, MachineryId, MachineryNameSnapshot, WorkerHourlyRateSnapshot

### Community 92 - "UpdateTasweyaDto"
Cohesion: 0.25
Nodes (8): UpdateTasweyaDto, AccountId, ClaimNumber, CustomerId, MoqaysaIds, OverrideMarkupPercent, SettlementDate, SettlementNumber

### Community 93 - "PaymentOrderTasweyaLink"
Cohesion: 0.25
Nodes (8): PaymentOrderTasweyaLink, IsActive, PaymentLinkId, PaymentOrder, PaymentOrderId, SnapshotTasweyaAmount, Tasweya, TasweyaId

### Community 94 - "AuditBacklogQueryDto"
Cohesion: 0.22
Nodes (9): AuditBacklogQueryDto, ActionType, FromDateUtc, ModuleName, Page, PageSize, Search, Status (+1 more)

### Community 95 - "UpdateEmployeeDto"
Cohesion: 0.29
Nodes (6): UpdateEmployeeDto, Email, EmployeeCode, FullName, JobTitleId, PhotoUrl

### Community 99 - "ModuleEffectivePermissionViewModel"
Cohesion: 0.25
Nodes (7): ModuleEffectivePermissionViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleKey, ModuleNameAr

### Community 100 - "PagedResultViewModel"
Cohesion: 0.33
Nodes (6): PagedResultViewModel, Items, Page, PageSize, TotalCount, TotalPages

### Community 101 - "AuthController.Login"
Cohesion: 0.10
Nodes (18): LoginDto, Identifier, Password, LoginResponseViewModel, Permissions, RefreshToken, Token, User (+10 more)

### Community 103 - "DraftDocumentRequests.cs"
Cohesion: 0.53
Nodes (5): DraftAccountShareDto, DraftMachineryItemDto, DraftMaterialItemDto, MoqaysaDraftPreviewRequest, TasweyaDraftPreviewRequest

### Community 104 - "PermissionOverrideInputDto"
Cohesion: 0.29
Nodes (6): PermissionOverrideInputDto, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId

### Community 105 - "RolePermissionInputDto"
Cohesion: 0.29
Nodes (6): RolePermissionInputDto, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId

### Community 106 - "EmployeeDetailViewModel"
Cohesion: 0.18
Nodes (11): EmployeeDetailViewModel, CreatedAtUtc, Email, EmployeeCode, FullName, Id, IsActive, JobTitleId (+3 more)

### Community 107 - "JobTitleSummaryViewModel"
Cohesion: 0.29
Nodes (6): JobTitleSummaryViewModel, Description, EmployeesCount, IsActive, JobTitleId, TitleNameAr

### Community 108 - "CentralPress.API.Common"
Cohesion: 0.33
Nodes (3): PermissionActions, PermissionModules, CentralPress.API.Common

### Community 109 - "EmployeeSummaryViewModel"
Cohesion: 0.18
Nodes (11): EmployeeSummaryViewModel, CreatedAtUtc, Email, EmployeeCode, FullName, Id, IsActive, JobTitleId (+3 more)

### Community 110 - "AccountEntity"
Cohesion: 0.20
Nodes (10): AccountEntity, AccountCode, AccountId, AccountNameAr, BudgetCeiling, Customers, DebitHeaderTextAr, IsActive (+2 more)

### Community 111 - "TasweyaMoqaysaLink"
Cohesion: 0.33
Nodes (6): TasweyaMoqaysaLink, LinkId, Moqaysa, MoqaysaId, Tasweya, TasweyaId

### Community 113 - "TasweyaAccountShareViewModel"
Cohesion: 0.33
Nodes (5): TasweyaAccountShareViewModel, AccountId, AccountNameAr, AllocatedAmount, SharePercentage

### Community 114 - "OperationStatusViewModel"
Cohesion: 0.40
Nodes (4): OperationStatusViewModel, Data, Message, Success

### Community 115 - "AuthTokenViewModel"
Cohesion: 0.31
Nodes (4): AuthTokenViewModel, AccessToken, ExpiresAtUtc, RefreshToken

### Community 116 - "CentralPress.API.DTOs"
Cohesion: 0.07
Nodes (13): CentralPress.API.DTOs, ModuleEffectivePermissionDto, PaginationRequestDto, Page, PageSize, RefreshTokenRequestDto, RefreshToken, RevokeTokenRequestDto (+5 more)

### Community 120 - "UpdateFormulaConfigDto"
Cohesion: 0.33
Nodes (5): UpdateFormulaConfigDto, AllowedOptionsCsv, DefaultPercentage, FormulaConfigId, WorkersFundBaseMode

### Community 123 - "VerifyResetCodeDto"
Cohesion: 0.40
Nodes (3): VerifyResetCodeDto, Code, Email

### Community 125 - "MoqaysaAccountShareDto"
Cohesion: 0.50
Nodes (3): MoqaysaAccountShareDto, AccountId, SharePercentage

### Community 126 - "MaterialItemInputDto"
Cohesion: 0.33
Nodes (5): MaterialItemInputDto, MaterialId, MaterialNameSnapshot, Quantity, UnitPrice

### Community 127 - "MoqaysatDetailedFilterDto"
Cohesion: 0.50
Nodes (4): MoqaysatDetailedFilterDto, CustomerId, FromDate, ToDate

## Knowledge Gaps
- **1181 isolated node(s):** `net9.0`, `Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2)`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore (9.0.2)`, `Microsoft.EntityFrameworkCore.Design (9.0.2)`, `Microsoft.EntityFrameworkCore.SqlServer (9.0.2)` (+1176 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1282 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **28 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationDbContext` connect `ApplicationDbContext` to `MachineryViewModel`, `Moqaysa`, `CancellationToken`, `AccountViewModel`, `MaterialViewModel`, `CentralPress.API.Data`, `PaymentOrder`, `FormulaConfigViewModel`, `Tasweya`, `AdminUserService`, `RolePermission`, `TokenService`, `ApplicationUser`, `AuthService`, `PaymentOrderService`, `ApplicationDbContext.OnModelCreating`, `ReportsController.GetCustomersSummary`, `TasweyaService`, `MoqaysaService`, `AuditBacklog`, `Customer`, `RefreshToken`, `DbInitializer.InitializeAsync`, `MoqaysaMachineryItem`, `EfPrintDataSource.LoadTasweyaAsync`, `MoqaysaAccountShare`, `HangfireJobItemViewModel`, `UserPermissionOverride`, `PaymentOrderTasweyaLink`, `AccountEntity`, `TasweyaMoqaysaLink`?**
  _High betweenness centrality (0.069) - this node is a cross-community bridge._
- **What connects `net9.0`, `Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2)`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore (9.0.2)` to the rest of the system?**
  _1181 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `PermissionAuthorize` be split into smaller, more focused modules?**
  _Cohesion score 0.09164535379369139 - nodes in this community are weakly interconnected._
- **Why does `Tasweya` connect `Tasweya` to `ApplicationDbContext`, `RolePermission`, `WordExportService`, `DateTime`, `PaymentOrderService`, `AccountEntity`, `ApplicationDbContext.OnModelCreating`, `TasweyaMoqaysaLink`, `TasweyaService`, `PdfExportService`, `Customer`, `system_componentmodel_dataannotations`, `PaymentOrderTasweyaLink`?**
  _High betweenness centrality (0.058) - this node is a cross-community bridge._
- **Should `MoqaysaDetailViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.038461538461538464 - nodes in this community are weakly interconnected._
- **Why does `MoqaysaSummaryViewModel` connect `MoqaysaSummaryViewModel` to `MoqaysaAccountShareViewModel`, `DateTime`, `Task`, `CentralPress.API.ViewModels`?**
  _High betweenness centrality (0.046) - this node is a cross-community bridge._
- **Should `MachineryViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.05365402405180388 - nodes in this community are weakly interconnected._