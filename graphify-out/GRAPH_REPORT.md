# Graph Report - CentralPrentingPressBackEnd  (2026-12-20)

## Corpus Check
- 238 files · ~93,228 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 3 file(s) not represented in the graph (top: (none) 1, .docx# 1, .config 1)

## Summary
- 2439 nodes · 5851 edges · 129 communities (106 shown, 23 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 375 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `2e973457`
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
- HttpPut
- PaperCuttingCalculationResultViewModel
- TasweyaUnsettledMoqaysaViewModel
- MaterialViewModel
- PaymentOrderDetailViewModel
- TasweyaDetailViewModel
- PaymentOrder
- CentralPress.API.Data
- FormulaConfigViewModel
- Tasweya
- CentralPress.API.DTOs
- Program.cs
- MoqaysaSaveDto
- UnpaidTasweyaViewModel
- DocumentsController
- ApplicationDbContext
- RolePermission
- DocxTemplateFiller
- ApplicationUser
- CustomerSummaryViewModel
- MoqaysaCalculationInput
- PaymentOrderSummaryViewModel
- TasweyaSummaryViewModel
- IReadOnlyList
- TasweyaCreateResultViewModel
- MoqaysaCalculationRequestDto
- PaymentOrderOperationResultViewModel
- PermissionAuthorizeAttribute
- ApplicationDbContext.OnModelCreating
- MoqaysatDetailedTotalsViewModel
- TasweyaService.CreateUnifiedTasweyaInternalAsync
- MoqaysaService
- PdfExportService.cs
- AccountSummaryViewModel
- AuditBacklog
- Customer
- RefreshToken
- JobTitleService
- HangfireJobItemViewModel
- MoqaysaDeleteImpactViewModel
- PdfConverter
- CustomerDto
- CentralPress.API.Documents
- MoqaysaMachineryItem
- TasweyaCalculatedTotals
- ModulePermissionViewModel
- CentralPress.API
- EfPrintDataSource.LoadTasweyaAsync
- UserProfileViewModel
- MoqaysaAccountShareViewModel
- MoqaysaMachineryItemViewModel
- PaymentOrderRegisterItemViewModel
- Task
- DocumentService
- CreateMultiAccountTasweyaDto
- MoqaysaAccountShare
- TasweyaMoqaysaItemViewModel
- SuperAdminService
- AuthService
- PaymentOrderTasweyaLinkViewModel
- ResetPasswordDto
- UserPermissionOverride
- http
- BudgetValidationResultViewModel
- PdfExportService
- CreatePaymentOrderDto
- HangfireStatsViewModel
- PaymentOrderService.CreateAsync
- SystemModule
- MoqaysaMaterialItemViewModel
- UserPermissionOverrideViewModel
- CreateEmployeeDto
- MachineryItemInputDto
- EmployeeDetailViewModel
- PaymentOrderTasweyaLink
- AuditBacklogQueryDto
- PaymentOrderStatus
- TafqeetService
- EmployeeSummaryViewModel
- IAmountInWords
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
- IReportsService.GetPaymentOrdersRegisterAsync
- AccountEntity
- ReportsService
- ArabicTlvQrHelper.GenerateTlvBase64
- TasweyaService
- OperationStatusViewModel
- AuthTokenViewModel
- PaginationRequestDto
- README.md
- UpdatePaymentOrderStatusDto
- RefreshTokenRequestDto
- UpdateTasweyaDto
- ApplicationDbContext.OnModelCreating
- MoqaysatDetailedReportViewModel
- CustomerMoqaysaSummaryViewModel
- IAuditLogService.LogStatusTransitionAsync
- ApplicationDbContextModelSnapshot

## God Nodes (most connected - your core abstractions)
1. `CentralPress.API.ViewModels` - 90 edges
2. `CentralPress.API.DTOs` - 78 edges
3. `Moqaysa` - 68 edges
4. `MoqaysaDetailViewModel` - 66 edges
5. `ApplicationDbContext` - 63 edges
6. `CentralPress.API.Services` - 61 edges
7. `Tasweya` - 50 edges
8. `MoqaysaSummaryViewModel` - 46 edges
9. `PaymentOrder` - 44 edges
10. `MoqaysaCalculationResult` - 43 edges

## Surprising Connections (you probably didn't know these)
- `AdminUsersController` --references--> `IAdminUserService`  [EXTRACTED]
  Controllers/AdminUsersController.cs → Services/IAdminUserService.cs
- `AdminUsersController` --references--> `IEmailService`  [EXTRACTED]
  Controllers/AdminUsersController.cs → Services/IEmailService.cs
- `DocumentsController` --references--> `DocumentService`  [EXTRACTED]
  Controllers/DocumentsController.cs → Documents/DocumentService.cs
- `MoqaysaController` --references--> `IMoqaysaService`  [EXTRACTED]
  Controllers/MoqaysaController.cs → Services/IMoqaysaService.cs
- `MoqaysaController` --references--> `IPaperCuttingCalculationService`  [EXTRACTED]
  Controllers/MoqaysaController.cs → Services/IPaperCuttingCalculationService.cs

## Import Cycles
- None detected.

## Communities (129 total, 23 thin omitted)

### Community 0 - "IActionResult"
Cohesion: 0.09
Nodes (6): AdminUsersController, MoqaysaController, PaymentOrdersController, ReportsController, SuperAdminController, TasweyaController

### Community 2 - "MoqaysaDetailViewModel"
Cohesion: 0.04
Nodes (52): MoqaysaDetailViewModel, AccountCode, AccountShares, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther (+44 more)

### Community 3 - "MachineryViewModel"
Cohesion: 0.06
Nodes (38): MachineryDto, DepreciationHourlyRate, DisplayOrder, IsActive, MachineOperatingHourlyFee, MachineryId, MachineryNameAr, MaintenanceHourlyRate (+30 more)

### Community 4 - "Moqaysa"
Cohesion: 0.04
Nodes (47): Moqaysa, AccountShares, AdminExpenses, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, AreMachineryHoursLinked (+39 more)

### Community 5 - "AuditBacklogViewModel"
Cohesion: 0.12
Nodes (17): AuditBacklogViewModel, ActionType, AuditId, EmployeeName, EntityName, ErrorMessage, IpAddress, IsSuccess (+9 more)

### Community 6 - "DateTime"
Cohesion: 0.09
Nodes (11): InitialCreate, M1_DatabaseConstraintsAndRefreshTokens, M2_MachineryMaintenanceAndCostingOverhead, M3_PaymentOrdersBudgetAndTasweyaConstraints, M4_MoqaysatJobOrderNumberNonUnique, AddSessionAndMoqaysaUpdates, M5_TasweyaSettlementNumberNonUnique, M6_MoqaysaAccountShares (+3 more)

### Community 7 - "AdminUserService"
Cohesion: 0.09
Nodes (10): SaveOverridesDto, Overrides, UpdateEmployeeDto, Email, EmployeeCode, FullName, JobTitleId, PhotoUrl (+2 more)

### Community 8 - "CustomerViewModel"
Cohesion: 0.14
Nodes (13): CustomerViewModel, AccountCode, AccountId, AccountNameAr, Address, BudgetCeiling, CustomerId, CustomerNameAr (+5 more)

### Community 9 - "MoqaysaCalculationResult"
Cohesion: 0.05
Nodes (41): MoqaysaCalculationResult, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee (+33 more)

### Community 10 - "List"
Cohesion: 0.14
Nodes (8): DocumentBundleRequest, FormulaConfigsController, UpdateFormulaConfigDto, AllowedOptionsCsv, DefaultPercentage, FormulaConfigId, WorkersFundBaseMode, IFormulaConfigService

### Community 12 - "MoqaysaDetailedItemViewModel"
Cohesion: 0.10
Nodes (20): MoqaysaDetailedItemViewModel, AccountNameAr, AdminExpenses, CreatedAtUtc, CustomerNameAr, FinalGrandTotal, IsIncludedInTasweya, IsPaid (+12 more)

### Community 13 - "MoqaysaSummaryViewModel"
Cohesion: 0.05
Nodes (38): MoqaysaSummaryViewModel, AccountCode, AccountShares, AdminExpenses, ApplyOther, ApplyVat, CreatedAtUtc, CustomerId (+30 more)

### Community 14 - "CentralPress.API.Services"
Cohesion: 0.14
Nodes (3): CentralPress.API.Filters, CentralPress.API.Controllers, CentralPress.API.Services

### Community 15 - "MoqaysaCalculationResultViewModel"
Cohesion: 0.06
Nodes (35): MoqaysaCalculationResultViewModel, AdminExpenses, AdminExpensesPercent, ApplyAdminExpenses, ApplyMarkup, ApplyOther, ApplyVat, FilmsProcessingFee (+27 more)

### Community 17 - "PaperCuttingCalculationResultViewModel"
Cohesion: 0.07
Nodes (30): PaperCuttingCalculationRequestDto, CutItemHeightMm, CutItemWidthMm, ParentSheetHeightMm, ParentSheetWidthMm, RequiredItemCopies, RunSpoilagePercent, SetupSpoilageSheets (+22 more)

### Community 18 - "TasweyaUnsettledMoqaysaViewModel"
Cohesion: 0.06
Nodes (33): TasweyaUnsettledMoqaysaViewModel, AccountId, AccountNameAr, AccountShares, AdminExpenses, ApplyMarkup, ApplyOther, ApplyVat (+25 more)

### Community 19 - "MaterialViewModel"
Cohesion: 0.11
Nodes (20): MaterialDto, CategoryAr, IsActive, MaterialId, MaterialNameAr, StandardUnitPrice, UnitNameAr, Material (+12 more)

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

### Community 27 - "CentralPress.API.DTOs"
Cohesion: 0.07
Nodes (7): CentralPress.API.Entities, CentralPress.API.DTOs, ModuleEffectivePermissionDto, RevokeTokenRequestDto, RefreshToken, TestSmtpRequestDto, RecipientEmail

### Community 29 - "MoqaysaSaveDto"
Cohesion: 0.08
Nodes (24): MoqaysaAccountShareDto, AccountId, SharePercentage, MoqaysaSaveDto, AccountShares, ApplyAdminExpenses, ApplyMarkup, ApplyOther (+16 more)

### Community 30 - "UnpaidTasweyaViewModel"
Cohesion: 0.08
Nodes (25): UnpaidTasweyaViewModel, AccountId, AccountNameAr, AdminExpensesSum, ClaimNumber, CreatedAtUtc, CustomerId, CustomerNameAr (+17 more)

### Community 32 - "ApplicationDbContext"
Cohesion: 0.07
Nodes (21): ApplicationDbContext, Accounts, AuditBacklogs, CostingFormulaConfigs, Customers, JobTitles, Machineries, Materials (+13 more)

### Community 33 - "RolePermission"
Cohesion: 0.10
Nodes (18): DbInitializer, JobTitle, Description, IsActive, JobTitleId, RolePermissions, TitleNameAr, Users (+10 more)

### Community 35 - "ApplicationUser"
Cohesion: 0.10
Nodes (18): ApplicationUser, CreatedAtUtc, CurrentSessionId, EmployeeCode, FullName, IsActive, JobTitle, JobTitleId (+10 more)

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

### Community 40 - "IReadOnlyList"
Cohesion: 0.24
Nodes (3): PermissionActions, PermissionModules, CentralPress.API.Common

### Community 41 - "TasweyaCreateResultViewModel"
Cohesion: 0.09
Nodes (21): CreateTasweyaDto, AccountId, ClaimNumber, CustomerId, MoqaysaIds, OverrideMarkupPercent, SettlementDate, SettlementNumber (+13 more)

### Community 43 - "MoqaysaCalculationRequestDto"
Cohesion: 0.09
Nodes (22): MaterialItemInputDto, MaterialId, MaterialNameSnapshot, Quantity, UnitPrice, MoqaysaCalculationRequestDto, ApplyAdminExpenses, ApplyMarkup (+14 more)

### Community 44 - "PaymentOrderOperationResultViewModel"
Cohesion: 0.22
Nodes (9): CancelPaymentOrderDto, Reason, PaymentOrderOperationResultViewModel, Message, PaymentOrderId, RemainingBudget, Status, Success (+1 more)

### Community 45 - "PermissionAuthorizeAttribute"
Cohesion: 0.22
Nodes (4): PermissionConstants, PermissionAuthorizeAttribute, ActionType, ModuleKey

### Community 46 - "ApplicationDbContext.OnModelCreating"
Cohesion: 0.20
Nodes (10): MoqaysaMaterialItem, ItemId, Material, MaterialId, MaterialNameSnapshot, Moqaysa, MoqaysaId, Quantity (+2 more)

### Community 47 - "MoqaysatDetailedTotalsViewModel"
Cohesion: 0.12
Nodes (15): MoqaysatDetailedTotalsViewModel, Count, FinalGrandTotal, TotalAdminExpenses, TotalFinalGrandTotal, TotalMachineCosts, TotalMarkupAmount, TotalMaterialProcessingFee (+7 more)

### Community 48 - "TasweyaService.CreateUnifiedTasweyaInternalAsync"
Cohesion: 0.13
Nodes (8): FinancialYearHelper, FinancialYearInfo, ArabicTafqeetService, ITafqeetService, MoqaysaDeleteResultViewModel, DeletedMoqaysaId, DeletedTasweyaIds, RecalculatedTasweyaIds

### Community 49 - "MoqaysaService"
Cohesion: 0.21
Nodes (3): MoqaysaCalculationService, MoqaysaDeletePlan, MoqaysaService

### Community 51 - "AccountSummaryViewModel"
Cohesion: 0.13
Nodes (14): AccountSummaryViewModel, AccountCode, AccountId, AccountNameAr, DebitHeaderTextAr, MoqaysatCount, PaidTasweyatCount, TasweyatCount (+6 more)

### Community 52 - "AuditBacklog"
Cohesion: 0.06
Nodes (23): AuditBacklog, ActionType, AuditId, EmployeeName, EntityName, ErrorMessage, IpAddress, IsSuccess (+15 more)

### Community 53 - "Customer"
Cohesion: 0.13
Nodes (15): Customer, Account, AccountId, Address, BudgetCeiling, CustomerId, CustomerNameAr, Email (+7 more)

### Community 54 - "RefreshToken"
Cohesion: 0.14
Nodes (14): RefreshToken, CreatedAtUtc, CreatedByIp, ExpiresAtUtc, Id, IsActive, IsExpired, IsRevoked (+6 more)

### Community 55 - "JobTitleService"
Cohesion: 0.11
Nodes (6): JobTitlesController, JobTitleDto, Description, TitleNameAr, IJobTitleService, JobTitleService

### Community 56 - "HangfireJobItemViewModel"
Cohesion: 0.18
Nodes (11): HangfireJobItemViewModel, CreatedAtUtc, ErrorMessage, JobId, JobType, LastStateChangedAtUtc, NextExecutionUtc, RecipientEmail (+3 more)

### Community 57 - "MoqaysaDeleteImpactViewModel"
Cohesion: 0.20
Nodes (10): MoqaysaDeleteImpactViewModel, BlockedReason, CanDelete, CascadeDeletedSettlementNumbers, CascadeDeletedTasweyatCount, JobOrderNumber, LinkedTasweyatCount, MoqaysaId (+2 more)

### Community 58 - "PdfConverter"
Cohesion: 0.14
Nodes (7): DocumentOptions, PdfTimeoutSeconds, ProfileFolder, SofficePath, TemplatesFolder, LibreOfficeWarmService, PdfConverter

### Community 59 - "CustomerDto"
Cohesion: 0.20
Nodes (10): CustomerDto, AccountId, Address, BudgetCeiling, CustomerId, CustomerNameAr, Email, IsActive (+2 more)

### Community 60 - "CentralPress.API.Documents"
Cohesion: 0.09
Nodes (5): CentralPress.API.Documents, MoqaysaTokens, PdfMerger, PrintDataException, TasweyaTokens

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
Cohesion: 0.24
Nodes (7): AccountLine, EfPrintDataSource, IPrintDataSource, MachineryLine, MaterialLine, MoqaysaPrintData, TasweyaPrintData

### Community 66 - "UserProfileViewModel"
Cohesion: 0.12
Nodes (15): LoginResponseViewModel, Permissions, RefreshToken, Token, User, UserProfileViewModel, Email, EmployeeCode (+7 more)

### Community 67 - "MoqaysaAccountShareViewModel"
Cohesion: 0.17
Nodes (12): MoqaysaAccountShareViewModel, AccountId, AccountNameAr, AllocatedAmount, DebitHeaderTextAr, IsIncludedInTasweya, IsPaid, PaidAtUtc (+4 more)

### Community 68 - "MoqaysaMachineryItemViewModel"
Cohesion: 0.17
Nodes (11): MoqaysaMachineryItemViewModel, Hours, ItemId, MachineHourlyRateSnapshot, MachineHours, MachineryId, MachineryNameSnapshot, MoqaysaId (+3 more)

### Community 69 - "PaymentOrderRegisterItemViewModel"
Cohesion: 0.17
Nodes (12): PaymentOrderRegisterItemViewModel, AccountNameAr, ConfirmedAtUtc, CustomerNameAr, IsConfirmed, Notes, PaymentDate, PaymentOrderId (+4 more)

### Community 70 - "Task"
Cohesion: 0.08
Nodes (4): MachineriesController, IMachineryService, IPaymentOrderService, ITasweyaService

### Community 71 - "DocumentService"
Cohesion: 0.29
Nodes (5): DocFormat, Docx, Pdf, DocumentService, RenderedDocument

### Community 72 - "CreateMultiAccountTasweyaDto"
Cohesion: 0.13
Nodes (15): AccountSettlementEntryDto, AccountId, ClaimNumber, MoqaysaIds, SettlementNumber, CreateMultiAccountTasweyaDto, Accounts, CustomerId (+7 more)

### Community 73 - "MoqaysaAccountShare"
Cohesion: 0.18
Nodes (11): MoqaysaAccountShare, Account, AccountId, AllocatedAmount, IsIncludedInTasweya, IsPaid, Moqaysa, MoqaysaId (+3 more)

### Community 74 - "TasweyaMoqaysaItemViewModel"
Cohesion: 0.18
Nodes (9): TasweyaMoqaysaItemViewModel, AllocatedAmount, ApplyVat, FinalGrandTotal, JobOrderNumber, LinkId, MoqaysaId, SharePercentage (+1 more)

### Community 75 - "SuperAdminService"
Cohesion: 0.23
Nodes (5): ISuperAdminService, SuperAdminService, HangfireOverviewViewModel, Jobs, Stats

### Community 76 - "AuthService"
Cohesion: 0.07
Nodes (16): AuthController, ChangePasswordDto, CurrentPassword, NewPassword, ForgotPasswordDto, Email, LoginDto, Identifier (+8 more)

### Community 77 - "PaymentOrderTasweyaLinkViewModel"
Cohesion: 0.18
Nodes (11): PaymentOrderTasweyaLinkViewModel, ClaimNumber, CustomerNameAr, IsActive, JobOrderNumbersText, PaymentLinkId, PaymentOrderId, SettlementDate (+3 more)

### Community 78 - "ResetPasswordDto"
Cohesion: 0.50
Nodes (4): ResetPasswordDto, Code, Email, NewPassword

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

### Community 84 - "HangfireStatsViewModel"
Cohesion: 0.22
Nodes (8): HangfireStatsViewModel, Deleted, Enqueued, Failed, Processing, Scheduled, ServersCount, Succeeded

### Community 85 - "PaymentOrderService.CreateAsync"
Cohesion: 0.17
Nodes (7): UpdatePaymentOrderDto, AccountId, CustomerId, Notes, PaymentDate, PaymentOrderNumber, TasweyaIds

### Community 86 - "SystemModule"
Cohesion: 0.25
Nodes (7): SystemModule, IsActive, ModuleId, ModuleKey, ModuleNameAr, RolePermissions, UserOverrides

### Community 87 - "MoqaysaMaterialItemViewModel"
Cohesion: 0.22
Nodes (8): MoqaysaMaterialItemViewModel, ItemId, MaterialId, MaterialNameSnapshot, MoqaysaId, Quantity, TotalPrice, UnitPrice

### Community 88 - "UserPermissionOverrideViewModel"
Cohesion: 0.22
Nodes (8): UserPermissionOverrideViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleId, OverrideId, UserId

### Community 90 - "CreateEmployeeDto"
Cohesion: 0.29
Nodes (7): CreateEmployeeDto, DummyPassword, Email, EmployeeCode, FullName, JobTitleId, PhotoUrl

### Community 91 - "MachineryItemInputDto"
Cohesion: 0.29
Nodes (7): MachineryItemInputDto, Hours, MachineHourlyRateSnapshot, MachineHours, MachineryId, MachineryNameSnapshot, WorkerHourlyRateSnapshot

### Community 92 - "EmployeeDetailViewModel"
Cohesion: 0.18
Nodes (11): EmployeeDetailViewModel, CreatedAtUtc, Email, EmployeeCode, FullName, Id, IsActive, JobTitleId (+3 more)

### Community 93 - "PaymentOrderTasweyaLink"
Cohesion: 0.22
Nodes (8): PaymentOrderTasweyaLink, IsActive, PaymentLinkId, PaymentOrder, PaymentOrderId, SnapshotTasweyaAmount, Tasweya, TasweyaId

### Community 94 - "AuditBacklogQueryDto"
Cohesion: 0.20
Nodes (9): AuditBacklogQueryDto, ActionType, FromDateUtc, ModuleName, Page, PageSize, Search, Status (+1 more)

### Community 95 - "PaymentOrderStatus"
Cohesion: 0.23
Nodes (8): PaymentOrderStatus, Approved, Cancelled, Draft, Paid, Rejected, UnderReview, PaymentOrderService

### Community 97 - "EmployeeSummaryViewModel"
Cohesion: 0.18
Nodes (11): EmployeeSummaryViewModel, CreatedAtUtc, Email, EmployeeCode, FullName, Id, IsActive, JobTitleId (+3 more)

### Community 99 - "ModuleEffectivePermissionViewModel"
Cohesion: 0.25
Nodes (7): ModuleEffectivePermissionViewModel, CanAccess, CanCreate, CanToggleActive, CanUpdate, ModuleKey, ModuleNameAr

### Community 100 - "PagedResultViewModel"
Cohesion: 0.20
Nodes (8): PagedResultViewModel, ActiveCount, InactiveCount, Items, Page, PageSize, TotalCount, TotalPages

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

### Community 108 - "CancellationToken"
Cohesion: 0.06
Nodes (18): CustomersController, AccountSaveDto, AccountCode, AccountId, AccountNameAr, BudgetCeiling, DebitHeaderTextAr, IsActive (+10 more)

### Community 109 - "IReportsService.GetPaymentOrdersRegisterAsync"
Cohesion: 0.40
Nodes (3): PaymentOrdersRegisterFilterDto, AccountId, IsConfirmed

### Community 110 - "AccountEntity"
Cohesion: 0.18
Nodes (11): AccountEntity, AccountCode, AccountId, AccountNameAr, BudgetCeiling, Customers, DebitHeaderTextAr, IsActive (+3 more)

### Community 111 - "ReportsService"
Cohesion: 0.29
Nodes (5): CustomerSummaryFilterDto, AccountId, CustomerId, IReportsService, ReportsService

### Community 113 - "TasweyaService"
Cohesion: 0.19
Nodes (6): TasweyaService, TasweyaAccountShareViewModel, AccountId, AccountNameAr, AllocatedAmount, SharePercentage

### Community 114 - "OperationStatusViewModel"
Cohesion: 0.40
Nodes (4): OperationStatusViewModel, Data, Message, Success

### Community 115 - "AuthTokenViewModel"
Cohesion: 0.20
Nodes (6): ITokenService, TokenService, AuthTokenViewModel, AccessToken, ExpiresAtUtc, RefreshToken

### Community 116 - "PaginationRequestDto"
Cohesion: 0.50
Nodes (3): PaginationRequestDto, Page, PageSize

### Community 119 - "UpdatePaymentOrderStatusDto"
Cohesion: 0.40
Nodes (5): UpdatePaymentOrderStatusDto, NewStatus, Notes, Reason, Status

### Community 123 - "UpdateTasweyaDto"
Cohesion: 0.25
Nodes (8): UpdateTasweyaDto, AccountId, ClaimNumber, CustomerId, MoqaysaIds, OverrideMarkupPercent, SettlementDate, SettlementNumber

### Community 124 - "ApplicationDbContext.OnModelCreating"
Cohesion: 0.33
Nodes (6): TasweyaMoqaysaLink, LinkId, Moqaysa, MoqaysaId, Tasweya, TasweyaId

### Community 125 - "MoqaysatDetailedReportViewModel"
Cohesion: 0.15
Nodes (11): MoqaysatDetailedFilterDto, CustomerId, FromDate, ToDate, MoqaysatDetailedReportViewModel, Items, Page, PageSize (+3 more)

### Community 126 - "CustomerMoqaysaSummaryViewModel"
Cohesion: 0.29
Nodes (7): CustomerMoqaysaSummaryViewModel, CreatedAtUtc, FinalGrandTotal, IsIncludedInTasweya, IsPaid, JobOrderNumber, MoqaysaId

## Knowledge Gaps
- **1202 isolated node(s):** `net9.0`, `MailKit (5.0.0)`, `Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2)`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore (9.0.2)`, `Microsoft.EntityFrameworkCore.Design (9.0.2)` (+1197 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1308 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **23 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationDbContext` connect `ApplicationDbContext` to `MachineryViewModel`, `Moqaysa`, `AdminUserService`, `MaterialViewModel`, `PaymentOrder`, `FormulaConfigViewModel`, `Tasweya`, `Program.cs`, `RolePermission`, `ApplicationUser`, `ApplicationDbContext.OnModelCreating`, `MoqaysaService`, `AuditBacklog`, `Customer`, `RefreshToken`, `JobTitleService`, `MoqaysaMachineryItem`, `EfPrintDataSource.LoadTasweyaAsync`, `MoqaysaAccountShare`, `SuperAdminService`, `AuthService`, `UserPermissionOverride`, `SystemModule`, `PaymentOrderTasweyaLink`, `PaymentOrderStatus`, `CancellationToken`, `AccountEntity`, `ReportsService`, `TasweyaService`, `AuthTokenViewModel`, `ApplicationDbContext.OnModelCreating`, `IAuditLogService.LogStatusTransitionAsync`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **What connects `net9.0`, `MailKit (5.0.0)`, `Microsoft.AspNetCore.Authentication.JwtBearer (9.0.2)` to the rest of the system?**
  _1202 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IActionResult` be split into smaller, more focused modules?**
  _Cohesion score 0.08713850837138508 - nodes in this community are weakly interconnected._
- **Why does `MoqaysaDetailViewModel` connect `MoqaysaDetailViewModel` to `IActionResult`, `MoqaysaAccountShareViewModel`, `MoqaysaMachineryItemViewModel`, `CustomerViewModel`, `List`, `CentralPress.API.ViewModels`, `CancellationToken`, `MoqaysaService`, `DateTime`, `MoqaysaMaterialItemViewModel`?**
  _High betweenness centrality (0.057) - this node is a cross-community bridge._
- **Should `MoqaysaDetailViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.038461538461538464 - nodes in this community are weakly interconnected._
- **Why does `Tasweya` connect `Tasweya` to `ApplicationDbContext`, `WordExportService`, `AccountEntity`, `TasweyaService.CreateUnifiedTasweyaInternalAsync`, `MoqaysaService`, `PdfExportService`, `TasweyaService`, `Customer`, `DateTime`, `SystemModule`, `PaymentOrderService.CreateAsync`, `CentralPress.API.DTOs`, `ApplicationDbContext.OnModelCreating`, `PaymentOrderTasweyaLink`?**
  _High betweenness centrality (0.055) - this node is a cross-community bridge._
- **Should `MachineryViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.056429232192414434 - nodes in this community are weakly interconnected._