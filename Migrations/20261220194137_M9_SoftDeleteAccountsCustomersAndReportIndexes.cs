using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentralPress.API.Migrations
{
    /// <inheritdoc />
    public partial class M9_SoftDeleteAccountsCustomersAndReportIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MoqaysaMachineryItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMachineryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_MoqaysaMaterialItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMaterialItems");

            migrationBuilder.DropIndex(
                name: "IX_Tasweyat_AccountId",
                table: "Tasweyat");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Accounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Tasweyat_AccountId_IsActive",
                table: "Tasweyat",
                columns: new[] { "AccountId", "IsActive" })
                .Annotation("SqlServer:Include", new[] { "SettlementGrandTotal", "IsPaid" });

            migrationBuilder.CreateIndex(
                name: "IX_Moqaysat_Active_DetailedReport",
                table: "Moqaysat",
                columns: new[] { "MoqaysaId", "CreatedAtUtc", "CustomerId" },
                filter: "[IsActive] = 1")
                .Annotation("SqlServer:Include", new[] { "JobOrderNumber", "RawMaterials", "MaterialProcessingFee", "TotalMaterials", "TotalWorkerWages", "TotalMachineCosts", "AdminExpenses", "MarkupAmount", "MinistryOfFinanceFee", "WorkersSyndicateFund", "OtherAmount", "VatAmount", "FinalGrandTotal", "IsIncludedInTasweya", "IsPaid" });

            migrationBuilder.AddForeignKey(
                name: "FK_MoqaysaMachineryItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMachineryItems",
                column: "MoqaysaId",
                principalTable: "Moqaysat",
                principalColumn: "MoqaysaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MoqaysaMaterialItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMaterialItems",
                column: "MoqaysaId",
                principalTable: "Moqaysat",
                principalColumn: "MoqaysaId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MoqaysaMachineryItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMachineryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_MoqaysaMaterialItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMaterialItems");

            migrationBuilder.DropIndex(
                name: "IX_Tasweyat_AccountId_IsActive",
                table: "Tasweyat");

            migrationBuilder.DropIndex(
                name: "IX_Moqaysat_Active_DetailedReport",
                table: "Moqaysat");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Accounts");

            migrationBuilder.CreateIndex(
                name: "IX_Tasweyat_AccountId",
                table: "Tasweyat",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_MoqaysaMachineryItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMachineryItems",
                column: "MoqaysaId",
                principalTable: "Moqaysat",
                principalColumn: "MoqaysaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MoqaysaMaterialItems_Moqaysat_MoqaysaId",
                table: "MoqaysaMaterialItems",
                column: "MoqaysaId",
                principalTable: "Moqaysat",
                principalColumn: "MoqaysaId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
