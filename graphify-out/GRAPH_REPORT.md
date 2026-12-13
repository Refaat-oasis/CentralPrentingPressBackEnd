# Graph Report - CentralPrentingPressBackEnd  (2026-12-07)

## Corpus Check
- 235 files · ~90,125 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 3 file(s) not represented in the graph (top: (none) 1, .docx# 1, .config 1)

## Summary
- 2393 nodes · 5688 edges · 133 communities (110 shown, 23 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 358 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `1cabc500`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- IActionResult
- WordExportService
- MoqaysaDetailViewModel
- MachineryViewModel
- Moqaysa
- AuditBacklogViewModel
- DateTime
- AdminUserService
- CustomerViewModel
- MoqaysaCalculationResult
- List
- CentralPress.API.ViewModels
- MoqaysaDetailedItemViewModel
- MoqaysaSummaryViewModel
- CentralPress.API.Services
- MoqaysaCalculationResultViewModel
- HttpGet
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
- Program.cs
- MoqaysaSaveDto
- UnpaidTasweyaViewModel
- CentralPress.API.Services
- ApplicationDbContext
- RolePermission
- DocxTemplateFiller
- ApplicationUser
- CustomerSummaryViewModel
- MoqaysaCalculationInput
- PaymentOrderSummaryViewModel
- TasweyaSummaryViewModel
- AuthController.VerifyResetCode
- TasweyaCreateResultViewModel
- MoqaysaCalculationRequestDto
- PaymentOrderOperationResultViewModel
- PermissionAuthorizeAttribute
- ApplicationDbContext.OnModelCreating
- MoqaysatDetailedTotalsViewModel
- TasweyaService
- MoqaysaService
- PdfExportService.cs
- AccountSummaryViewModel
- AuditBacklog
- Customer
- RefreshToken
- JobTitleService
- AccountViewModel
- AuthController.Login
- PdfConverter
- CustomerDto
- TasweyaPrintData
- MoqaysaMachineryItem
- TasweyaCalculatedTotals
- ModulePermissionViewModel
- CentralPress.API
- EfPrintDataSource.LoadTasweyaAsync
- UserProfileViewModel
- MoqaysaAccountShareViewModel
- MoqaysaMachineryItemViewModel
- PaymentOrderRegisterItemViewModel
- CancellationToken
- DocumentService
- CreateMultiAccountTasweyaDto
- MoqaysaAccountShare
- TasweyaMoqaysaItemViewModel
- HangfireJobItemViewModel
- AuthController
- PaymentOrderTasweyaLinkViewModel
- AuthController.ForgotPassword
- UserPermissionOverride
- http
- BudgetValidationResultViewModel
- PdfExportService
- CreatePaymentOrderDto
- CreateTasweyaDto
- UpdatePaymentOrderDto
- TokenService
- MoqaysaMaterialItemViewModel
- UserPermissionOverrideViewModel
- CreateEmployeeDto
- MachineryItemInputDto
- EmployeeDetailViewModel
- PaymentOrderTasweyaLink
- AuditBacklogQueryDto
- PaymentOrderStatus
- ITafqeetService.ToWords
- EmployeeSummaryViewModel
- CostingFormulaConfig
- ModuleEffectivePermissionViewModel
- PagedResultViewModel
- CustomerTasweyaSummaryViewModel
- DeveloperHangfireAuthorizationFilter.cs
- DraftDocumentRequests.cs
- PermissionOverrideInputDto
- RolePermissionInputDto
- HealthStatusViewModel
- JobTitleSummaryViewModel
- CancellationToken
- AccountSaveDto
- AccountEntity
- ReportsService
- ArabicTlvQrHelper.GenerateTlvBase64
- TasweyaAccountShareViewModel
- OperationStatusViewModel
- AuthTokenViewModel
- PaginationRequestDto
- README.md
- MaterialDto
- UpdateTasweyaDto
- ApplicationDbContext.OnModelCreating
- MoqaysatDetailedFilterDto
- CustomerMoqaysaSummaryViewModel
- IAuditLogService.LogStatusTransitionAsync
- AuthService
- MoqaysatDetailedReportViewModel
- MaterialItemInputDto
- PdfMerger.cs
- MoqaysaTokens.Build

## God Nodes (most connected - your core abstractions)
1. `CentralPress.API.ViewModels` - 89 edges
2. `CentralPress.API.DTOs` - 78 edges
3. `Moqaysa` - 67 edges
4. `MoqaysaDetailViewModel` - 66 edges
5. `ApplicationDbContext` - 63 edges
6. `CentralPress.API.Services` - 60 edges
7. `Tasweya` - 49 edges
8. `MoqaysaSummaryViewModel` - 46 edges
9. `PaymentOrder` - 44 edges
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

## Communities (133 total, 23 thin omitted)

### Community 0 - "IActionResult"
Cohesion: 0.08
Nodes (8): AdminUsersController, CustomersController, DocumentsController, JobTitlesController, MachineriesController, MaterialsController, MoqaysaController, PaymentOrdersController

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
Nodes (11): InitialCreate, M1_DatabaseConstraintsAndRefreshTokens, M2_MachineryMaintenanceAndCostingOverhead, M3_PaymentOrdersBudgetAndTasweyaConstraints, M4_MoqaysatJobOrderNumberNonUnique, AddSessionAndMoqaysaUpdates, M5_TasweyaSettlementNumberNonUnique, M6_MoqaysaAccountShares (+3 more)

### Community 7 - "AdminUserService"
Cohesion: 0.12
Nodes (4): SaveOverridesDto, Overrides, AdminUserService, IAdminUserService

### Community 8 - "CustomerViewModel"
Cohesion: 0.13
Nodes (13): CustomerViewModel, AccountCode, AccountId, AccountNameAr, Address, BudgetCeiling, CustomerId, CustomerNameAr (+5 more)

### Community 9 - "MoqaysaCalculationResult"
Cohesion: 0.05
Nodes (41): MoqaysaCalculationResult, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee (+33 more)

### Community 10 - "List"
Cohesion: 0.13
Nodes (3): DocumentBundleRequest, FormulaConfigsController, IFormulaConfigService

### Community 11 - "CentralPress.API.ViewModels"
Cohesion: 0.08
Nodes (4): CentralPress.API.Models, CentralPress.API.DTOs, CentralPress.API.ViewModels, ModuleEffectivePermissionDto

### Community 12 - "MoqaysaDetailedItemViewModel"
Cohesion: 0.10
Nodes (20): MoqaysaDetailedItemViewModel, AccountNameAr, AdminExpenses, CreatedAtUtc, CustomerNameAr, FinalGrandTotal, IsIncludedInTasweya, IsPaid (+12 more)

### Community 13 - "MoqaysaSummaryViewModel"
Cohesion: 0.05
Nodes (38): MoqaysaSummaryViewModel, AccountCode, AccountShares, AdminExpenses, ApplyOther, ApplyVat, CreatedAtUtc, CustomerId (+30 more)

### Community 14 - "CentralPress.API.Services"
Cohesion: 0.18
Nodes (3): CentralPress.API.Filters, CentralPress.API.Controllers, CentralPress.API.Middleware

### Community 15 - "MoqaysaCalculationResultViewModel"
Cohesion: 0.06
Nodes (35): MoqaysaCalculationResultViewModel, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee (+27 more)

### Community 17 - "PaperCuttingCalculationResultViewModel"
Cohesion: 0.06
Nodes (30): PaperCuttingCalculationRequestDto, CutItemHeightMm, CutItemWidthMm, ParentSheetHeightMm, ParentSheetWidthMm, RequiredItemCopies, RunSpoilagePercent, SetupSpoilageSheets (+22 more)

### Community 18 - "TasweyaUnsettledMoqaysaViewModel"
Cohesion: 0.06
Nodes (33): TasweyaUnsettledMoqaysaViewModel, AccountId, AccountNameAr, AccountShares, AdminExpenses, ApplyMarkup, ApplyOther, ApplyVat (+25 more)

### Community 19 - "MaterialViewModel"
Cohesion: 0.16
Nodes (9): IMaterialService, MaterialService, MaterialViewModel, CategoryAr, IsActive, MaterialId, MaterialNameAr, StandardUnitPrice (+1 more)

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
Cohesion: 0.14
Nodes (12): FormulaConfigService, FormulaConfigViewModel, AllowedOptionsCsv, DefaultPercentage, FieldKey, FieldLabelAr, FormulaConfigId, FormulaExpressionDescriptionAr (+4 more)

### Community 26 - "Tasweya"
Cohesion: 0.07
Nodes (29): Tasweya, Account, AccountId, AdminExpensesSum, ClaimNumber, CreatedAtUtc, CreatedByUserId, Customer (+21 more)

### Community 27 - "system_componentmodel_dataannotations"
Cohesion: 0.18
Nodes (3): CentralPress.API.Entities, TestSmtpRequestDto, RecipientEmail

### Community 28 - "Program.cs"
Cohesion: 0.07
Nodes (4): PermissionActions, PermissionModules, CentralPress.API.Common, Program

### Community 29 - "MoqaysaSaveDto"
Cohesion: 0.08
Nodes (24): MoqaysaAccountShareDto, AccountId, SharePercentage, MoqaysaSaveDto, AccountShares, ApplyAdminExpenses, ApplyMarkup, ApplyOther (+16 more)

### Community 30 - "UnpaidTasweyaViewModel"
Cohesion: 0.08
Nodes (25): UnpaidTasweyaViewModel, AccountId, AccountNameAr, AdminExpensesSum, ClaimNumber, CreatedAtUtc, CustomerId, CustomerNameAr (+17 more)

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
Cohesion: 0.15
Nodes (13): CustomerSummaryViewModel, AccountId, AccountNameAr, CustomerId, CustomerNameAr, Moqaysat, MoqaysatCount, PaidTasweyatCount (+5 more)

### Community 37 - "MoqaysaCalculationInput"
Cohesion: 0.11
Nodes (18): MoqaysaCalculationInput, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee, MaterialProcessingPercent (+10 more)

### Community 38 - "PaymentOrderSummaryViewModel"
Cohesion: 0.11
Nodes (19): PaymentOrderSummaryViewModel, AccountId, AccountNameAr, ConfirmedAtUtc, ConfirmedByUserId, CreatedAtUtc, CustomerId, CustomerNameAr (+11 more)

### Community 39 - "TasweyaSummaryViewModel"
Cohesion: 0.11
Nodes (19): TasweyaSummaryViewModel, AccountId, AccountNameAr, ActivePaymentOrderId, ActivePaymentOrderNumber, ClaimNumber, CreatedAtUtc, CustomerId (+11 more)

### Community 40 - "AuthController.VerifyResetCode"
Cohesion: 0.38
Nodes (3): VerifyResetCodeDto, Code, Email

### Community 41 - "TasweyaCreateResultViewModel"
Cohesion: 0.12
Nodes (17): BatchTasweyaCreateResultViewModel, CreatedCount, Items, Message, TasweyaCreateResultViewModel, AccountId, AccountNameAr, Message (+9 more)

### Community 43 - "MoqaysaCalculationRequestDto"
Cohesion: 0.12
Nodes (17): MoqaysaCalculationRequestDto, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee, MachineryItems, MaterialItems (+9 more)

### Community 44 - "PaymentOrderOperationResultViewModel"
Cohesion: 0.14
Nodes (14): CancelPaymentOrderDto, Reason, UpdatePaymentOrderStatusDto, NewStatus, Notes, Reason, Status, PaymentOrderOperationResultViewModel (+6 more)

### Community 45 - "PermissionAuthorizeAttribute"
Cohesion: 0.22
Nodes (4): PermissionConstants, PermissionAuthorizeAttribute, ActionType, ModuleKey

### Community 46 - "ApplicationDbContext.OnModelCreating"
Cohesion: 0.12
Nodes (15): Material, IsActive, MaterialId, MaterialNameAr, UnitNameAr, MoqaysaMaterialItem, ItemId, Material (+7 more)

### Community 47 - "MoqaysatDetailedTotalsViewModel"
Cohesion: 0.12
Nodes (15): MoqaysatDetailedTotalsViewModel, Count, FinalGrandTotal, TotalAdminExpenses, TotalFinalGrandTotal, TotalMachineCosts, TotalMarkupAmount, TotalMaterialProcessingFee (+7 more)

### Community 48 - "TasweyaService"
Cohesion: 0.26
Nodes (3): FinancialYearHelper, FinancialYearInfo, TasweyaService

### Community 51 - "AccountSummaryViewModel"
Cohesion: 0.13
Nodes (14): AccountSummaryViewModel, AccountCode, AccountId, AccountNameAr, DebitHeaderTextAr, MoqaysatCount, PaidTasweyatCount, TasweyatCount (+6 more)

### Community 52 - "AuditBacklog"
Cohesion: 0.06
Nodes (23): AuditBacklog, ActionType, AuditId, EmployeeName, EntityName, ErrorMessage, IpAddress, IsSuccess (+15 more)

### Community 53 - "Customer"
Cohesion: 0.14
Nodes (14): Customer, Account, AccountId, Address, BudgetCeiling, CustomerId, CustomerNameAr, Email (+6 more)

### Community 54 - "RefreshToken"
Cohesion: 0.14
Nodes (14): RefreshToken, CreatedAtUtc, CreatedByIp, ExpiresAtUtc, Id, IsActive, IsExpired, IsRevoked (+6 more)

### Community 55 - "JobTitleService"
Cohesion: 0.13
Nodes (5): JobTitleDto, Description, TitleNameAr, IJobTitleService, JobTitleService

### Community 56 - "AccountViewModel"
Cohesion: 0.19
Nodes (8): CustomerService, AccountViewModel, AccountCode, AccountId, AccountNameAr, BudgetCeiling, DebitHeaderTextAr, IsActive

### Community 57 - "AuthController.Login"
Cohesion: 0.21
Nodes (8): LoginDto, Identifier, Password, LoginResponseViewModel, Permissions, RefreshToken, Token, User

### Community 58 - "PdfConverter"
Cohesion: 0.15
Nodes (7): DocumentOptions, PdfTimeoutSeconds, ProfileFolder, SofficePath, TemplatesFolder, LibreOfficeWarmService, PdfConverter

### Community 59 - "CustomerDto"
Cohesion: 0.18
Nodes (10): CustomerDto, AccountId, Address, BudgetCeiling, CustomerId, CustomerNameAr, Email, IsActive (+2 more)

### Community 60 - "TasweyaPrintData"
Cohesion: 0.12
Nodes (5): CentralPress.API.Documents, IAmountInWords, PrintDataException, TafqeetAmountInWords, TasweyaTokens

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
Cohesion: 0.11
Nodes (17): CentralPress.API, net9.0, DocumentFormat.OpenXml (3.1.1), Hangfire.AspNetCore (1.8.17), Hangfire.Core (1.8.17), Hangfire.MemoryStorage (1.8.1.1), Hangfire.SqlServer (1.8.17), MailKit (5.0.0) (+9 more)

### Community 65 - "EfPrintDataSource.LoadTasweyaAsync"
Cohesion: 0.26
Nodes (7): AccountLine, EfPrintDataSource, IPrintDataSource, MachineryLine, MaterialLine, MoqaysaPrintData, TasweyaPrintData

### Community 66 - "UserProfileViewModel"
Cohesion: 0.14
Nodes (12): UpdateProfileDto, FullName, UserProfileViewModel, Email, EmployeeCode, FullName, Id, IsDeveloper (+4 more)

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
Cohesion: 0.18
Nodes (11): AccountSettlementEntryDto, AccountId, ClaimNumber, MoqaysaIds, SettlementNumber, CreateMultiAccountTasweyaDto, Accounts, CustomerId (+3 more)

### Community 73 - "MoqaysaAccountShare"
Cohesion: 0.18
Nodes (11): MoqaysaAccountShare, Account, AccountId, AllocatedAmount, IsIncludedInTasweya, IsPaid, Moqaysa, MoqaysaId (+3 more)

### Community 74 - "TasweyaMoqaysaItemViewModel"
Cohesion: 0.20
Nodes (9): TasweyaMoqaysaItemViewModel, AllocatedAmount, ApplyVat, FinalGrandTotal, JobOrderNumber, LinkId, MoqaysaId, SharePercentage (+1 more)

### Community 75 - "HangfireJobItemViewModel"
Cohesion: 0.07
Nodes (25): SuperAdminController, ISuperAdminService, SuperAdminService, HangfireJobItemViewModel, CreatedAtUtc, ErrorMessage, JobId, JobType (+17 more)

### Community 76 - "AuthController"
Cohesion: 0.14
Nodes (6): AuthController, RefreshTokenRequestDto, RefreshToken, RevokeTokenRequestDto, RefreshToken, IAuthService

### Community 77 - "PaymentOrderTasweyaLinkViewModel"
Cohesion: 0.18
Nodes (11): PaymentOrderTasweyaLinkViewModel, ClaimNumber, CustomerNameAr, IsActive, JobOrderNumbersText, PaymentLinkId, PaymentOrderId, SettlementDate (+3 more)

### Community 78 - "AuthController.ForgotPassword"
Cohesion: 0.18
Nodes (6): ForgotPasswordDto, Email, ResetPasswordDto, Code, Email, NewPassword

### Community 79 - "UserPermissionOverride"
Cohesion: 0.20
Nodes (10): UserPermissionOverride, CanAccess, CanCreate, CanToggleActive, CanUpdate, Module, ModuleId, OverrideId (+2 more)

### Community 80 - "http"
Cohesion: 0.20
Nodes (9): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, profiles, http (+1 more)

### Community 81 - "BudgetValidationResultViewModel"
Cohesion: 0.25
Nodes (7): BudgetValidationResultViewModel, BudgetCeiling, IsValid, Message, RemainingBudget, RequestedAmount, TotalAllocated

### Community 83 - "CreatePaymentOrderDto"
Cohesion: 0.25
Nodes (8): CreatePaymentOrderDto, AccountId, ConfirmImmediately, CustomerId, Notes, PaymentDate, PaymentOrderNumber, TasweyaIds

### Community 84 - "CreateTasweyaDto"
Cohesion: 0.25
Nodes (8): CreateTasweyaDto, AccountId, ClaimNumber, CustomerId, MoqaysaIds, OverrideMarkupPercent, SettlementDate, SettlementNumber

### Community 85 - "UpdatePaymentOrderDto"
Cohesion: 0.29
Nodes (7): UpdatePaymentOrderDto, AccountId, CustomerId, Notes, PaymentDate, PaymentOrderNumber, TasweyaIds

### Community 86 - "TokenService"
Cohesion: 0.15
Nodes (4): DbInitializer, UserSessionValidationMiddleware, PermissionService, TokenService

### Community 87 - "MoqaysaMaterialItemViewModel"
Cohesion: 0.22
Nodes (8): MoqaysaMaterialItemViewModel, ItemId, MaterialId, MaterialNameSnapshot, MoqaysaId, Quantity, TotalPrice, UnitPrice

### Community 88 - "UserPermissionOverrideViewModel"
Cohesion: 0.22
Nodes (8): UserPermissionOverrideViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId, OverrideId, UserId

### Community 90 - "CreateEmployeeDto"
Cohesion: 0.09
Nodes (18): CreateEmployeeDto, DummyPassword, Email, EmployeeCode, FullName, JobTitleId, PhotoUrl, UpdateEmployeeDto (+10 more)

### Community 91 - "MachineryItemInputDto"
Cohesion: 0.25
Nodes (7): MachineryItemInputDto, Hours, MachineHourlyRateSnapshot, MachineHours, MachineryId, MachineryNameSnapshot, WorkerHourlyRateSnapshot

### Community 92 - "EmployeeDetailViewModel"
Cohesion: 0.18
Nodes (11): EmployeeDetailViewModel, CreatedAtUtc, Email, EmployeeCode, FullName, Id, IsActive, JobTitleId (+3 more)

### Community 93 - "PaymentOrderTasweyaLink"
Cohesion: 0.25
Nodes (8): PaymentOrderTasweyaLink, IsActive, PaymentLinkId, PaymentOrder, PaymentOrderId, SnapshotTasweyaAmount, Tasweya, TasweyaId

### Community 94 - "AuditBacklogQueryDto"
Cohesion: 0.22
Nodes (9): AuditBacklogQueryDto, ActionType, FromDateUtc, ModuleName, Page, PageSize, Search, Status (+1 more)

### Community 95 - "PaymentOrderStatus"
Cohesion: 0.23
Nodes (8): PaymentOrderStatus, Approved, Cancelled, Draft, Paid, Rejected, UnderReview, PaymentOrderService

### Community 96 - "ITafqeetService.ToWords"
Cohesion: 0.21
Nodes (3): ArabicTafqeetService, ITafqeetService, TafqeetService

### Community 97 - "EmployeeSummaryViewModel"
Cohesion: 0.18
Nodes (11): EmployeeSummaryViewModel, CreatedAtUtc, Email, EmployeeCode, FullName, Id, IsActive, JobTitleId (+3 more)

### Community 98 - "CostingFormulaConfig"
Cohesion: 0.18
Nodes (11): CostingFormulaConfig, AllowedOptionsCsv, DefaultPercentage, FieldKey, FieldLabelAr, FormulaConfigId, FormulaExpressionDescriptionAr, IsActive (+3 more)

### Community 99 - "ModuleEffectivePermissionViewModel"
Cohesion: 0.25
Nodes (7): ModuleEffectivePermissionViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleKey, ModuleNameAr

### Community 100 - "PagedResultViewModel"
Cohesion: 0.09
Nodes (13): ReportsController, PaymentOrdersRegisterFilterDto, AccountId, IsConfirmed, IReportsService, PagedResultViewModel, ActiveCount, InactiveCount (+5 more)

### Community 101 - "CustomerTasweyaSummaryViewModel"
Cohesion: 0.25
Nodes (8): CustomerTasweyaSummaryViewModel, ClaimNumber, IsPaid, PaidAtUtc, SettlementDate, SettlementGrandTotal, SettlementNumber, TasweyaId

### Community 103 - "DraftDocumentRequests.cs"
Cohesion: 0.53
Nodes (5): DraftAccountShareDto, DraftMachineryItemDto, DraftMaterialItemDto, MoqaysaDraftPreviewRequest, TasweyaDraftPreviewRequest

### Community 104 - "PermissionOverrideInputDto"
Cohesion: 0.29
Nodes (6): PermissionOverrideInputDto, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId

### Community 105 - "RolePermissionInputDto"
Cohesion: 0.29
Nodes (6): RolePermissionInputDto, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId

### Community 106 - "HealthStatusViewModel"
Cohesion: 0.29
Nodes (5): HealthController, HealthStatusViewModel, Service, Status, TimestampUtc

### Community 107 - "JobTitleSummaryViewModel"
Cohesion: 0.29
Nodes (6): JobTitleSummaryViewModel, Description, EmployeesCount, IsActive, JobTitleId, TitleNameAr

### Community 109 - "AccountSaveDto"
Cohesion: 0.25
Nodes (7): AccountSaveDto, AccountCode, AccountId, AccountNameAr, BudgetCeiling, DebitHeaderTextAr, IsActive

### Community 110 - "AccountEntity"
Cohesion: 0.18
Nodes (10): AccountEntity, AccountCode, AccountId, AccountNameAr, BudgetCeiling, Customers, DebitHeaderTextAr, IsActive (+2 more)

### Community 111 - "ReportsService"
Cohesion: 0.36
Nodes (4): CustomerSummaryFilterDto, AccountId, CustomerId, ReportsService

### Community 113 - "TasweyaAccountShareViewModel"
Cohesion: 0.29
Nodes (5): TasweyaAccountShareViewModel, AccountId, AccountNameAr, AllocatedAmount, SharePercentage

### Community 114 - "OperationStatusViewModel"
Cohesion: 0.40
Nodes (4): OperationStatusViewModel, Data, Message, Success

### Community 115 - "AuthTokenViewModel"
Cohesion: 0.25
Nodes (4): AuthTokenViewModel, AccessToken, ExpiresAtUtc, RefreshToken

### Community 116 - "PaginationRequestDto"
Cohesion: 0.50
Nodes (3): PaginationRequestDto, Page, PageSize

### Community 120 - "MaterialDto"
Cohesion: 0.25
Nodes (7): MaterialDto, CategoryAr, IsActive, MaterialId, MaterialNameAr, StandardUnitPrice, UnitNameAr

### Community 123 - "UpdateTasweyaDto"
Cohesion: 0.25
Nodes (8): UpdateTasweyaDto, AccountId, ClaimNumber, CustomerId, MoqaysaIds, OverrideMarkupPercent, SettlementDate, SettlementNumber

### Community 124 - "ApplicationDbContext.OnModelCreating"
Cohesion: 0.29
Nodes (6): TasweyaMoqaysaLink, LinkId, Moqaysa, MoqaysaId, Tasweya, TasweyaId

### Community 125 - "MoqaysatDetailedFilterDto"
Cohesion: 0.24
Nodes (4): MoqaysatDetailedFilterDto, CustomerId, FromDate, ToDate

### Community 126 - "CustomerMoqaysaSummaryViewModel"
Cohesion: 0.29
Nodes (7): CustomerMoqaysaSummaryViewModel, CreatedAtUtc, FinalGrandTotal, IsIncludedInTasweya, IsPaid, JobOrderNumber, MoqaysaId

### Community 128 - "AuthService"
Cohesion: 0.19
Nodes (5): ChangePasswordDto, CurrentPassword, NewPassword, AuthService, ITokenService

### Community 129 - "MoqaysatDetailedReportViewModel"
Cohesion: 0.29
Nodes (7): MoqaysatDetailedReportViewModel, Items, Page, PageSize, TotalCount, TotalPages, Totals

### Community 130 - "MaterialItemInputDto"
Cohesion: 0.33
Nodes (5): MaterialItemInputDto, MaterialId, MaterialNameSnapshot, Quantity, UnitPrice

## Knowledge Gaps
- **1188 isolated node(s):** `net9.0`, `MailKit (5.0.0)`, `Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2)`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore (9.0.2)`, `Microsoft.EntityFrameworkCore.Design (9.0.2)` (+1183 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1292 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **23 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationDbContext` connect `ApplicationDbContext` to `AuthService`, `MachineryViewModel`, `Moqaysa`, `AdminUserService`, `MaterialViewModel`, `CentralPress.API.Data`, `PaymentOrder`, `FormulaConfigViewModel`, `Tasweya`, `RolePermission`, `ApplicationUser`, `ApplicationDbContext.OnModelCreating`, `TasweyaService`, `MoqaysaService`, `AuditBacklog`, `Customer`, `RefreshToken`, `JobTitleService`, `AccountViewModel`, `MoqaysaMachineryItem`, `EfPrintDataSource.LoadTasweyaAsync`, `MoqaysaAccountShare`, `HangfireJobItemViewModel`, `UserPermissionOverride`, `TokenService`, `PaymentOrderTasweyaLink`, `PaymentOrderStatus`, `CostingFormulaConfig`, `AccountEntity`, `ReportsService`, `ApplicationDbContext.OnModelCreating`, `IAuditLogService.LogStatusTransitionAsync`?**
  _High betweenness centrality (0.082) - this node is a cross-community bridge._
- **What connects `net9.0`, `MailKit (5.0.0)`, `Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2)` to the rest of the system?**
  _1188 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IActionResult` be split into smaller, more focused modules?**
  _Cohesion score 0.07963089542036911 - nodes in this community are weakly interconnected._
- **Why does `Tasweya` connect `Tasweya` to `ApplicationDbContext`, `RolePermission`, `WordExportService`, `DateTime`, `List`, `PaymentOrderOperationResultViewModel`, `AccountEntity`, `TasweyaService`, `PdfExportService`, `Customer`, `MoqaysatDetailedFilterDto`, `system_componentmodel_dataannotations`, `ApplicationDbContext.OnModelCreating`, `PaymentOrderTasweyaLink`?**
  _High betweenness centrality (0.058) - this node is a cross-community bridge._
- **Should `MoqaysaDetailViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.038461538461538464 - nodes in this community are weakly interconnected._
- **Why does `CentralPress.API.ViewModels` connect `CentralPress.API.ViewModels` to `MachineryViewModel`, `CustomerViewModel`, `CentralPress.API.Services`, `MoqaysaCalculationResultViewModel`, `PaperCuttingCalculationResultViewModel`, `MaterialViewModel`, `CentralPress.API.Data`, `FormulaConfigViewModel`, `CentralPress.API.Services`, `MoqaysatDetailedTotalsViewModel`, `PdfExportService.cs`, `AccountSummaryViewModel`, `AccountViewModel`, `ModulePermissionViewModel`, `UserProfileViewModel`, `MoqaysaMachineryItemViewModel`, `TasweyaMoqaysaItemViewModel`, `HangfireJobItemViewModel`, `BudgetValidationResultViewModel`, `MoqaysaMaterialItemViewModel`, `UserPermissionOverrideViewModel`, `ModuleEffectivePermissionViewModel`, `JobTitleSummaryViewModel`, `TasweyaAccountShareViewModel`, `OperationStatusViewModel`?**
  _High betweenness centrality (0.056) - this node is a cross-community bridge._
- **Should `MachineryViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.05319148936170213 - nodes in this community are weakly interconnected._