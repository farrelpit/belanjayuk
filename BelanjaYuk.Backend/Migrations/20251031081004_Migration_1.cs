using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BelanjaYukAPI.Migrations
{
    /// <inheritdoc />
    public partial class Migration_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MsProducts_LtCategories_IdCategory",
                table: "MsProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_MsProducts_MsUserSellers_IdUserSeller",
                table: "MsProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_MsUserPasswords_MsUsers_IdUser",
                table: "MsUserPasswords");

            migrationBuilder.DropForeignKey(
                name: "FK_MsUsers_LtGenders_IdGender",
                table: "MsUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_MsUserSellers_MsUsers_IdUser",
                table: "MsUserSellers");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerCarts_MsProducts_IdProduct",
                table: "TrBuyerCarts");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerCarts_MsUsers_IdUser",
                table: "TrBuyerCarts");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerTransactionDetails_MsProducts_IdProduct",
                table: "TrBuyerTransactionDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerTransactionDetails_TrBuyerTransactions_IdBuyerTransaction",
                table: "TrBuyerTransactionDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerTransactions_LtPayments_IdPayment",
                table: "TrBuyerTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerTransactions_MsUsers_IdUser",
                table: "TrBuyerTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_TrHomeAddresses_MsUsers_IdUser",
                table: "TrHomeAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_TrProductImages_MsProducts_IdProduct",
                table: "TrProductImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrHomeAddresses",
                table: "TrHomeAddresses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrBuyerTransactions",
                table: "TrBuyerTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrBuyerTransactionDetails",
                table: "TrBuyerTransactionDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrBuyerCarts",
                table: "TrBuyerCarts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsUserSellers",
                table: "MsUserSellers");

            migrationBuilder.DropIndex(
                name: "IX_MsUserSellers_IdUser",
                table: "MsUserSellers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsUsers",
                table: "MsUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsUserPasswords",
                table: "MsUserPasswords");

            migrationBuilder.DropIndex(
                name: "IX_MsUserPasswords_IdUser",
                table: "MsUserPasswords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsProducts",
                table: "MsProducts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LtPayments",
                table: "LtPayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LtGenders",
                table: "LtGenders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LtCategories",
                table: "LtCategories");

            migrationBuilder.DropColumn(
                name: "IdUser",
                table: "TrBuyerTransactionDetails");

            migrationBuilder.DropColumn(
                name: "SellerCode",
                table: "MsUserSellers");

            migrationBuilder.DropColumn(
                name: "SellerName",
                table: "MsUserSellers");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "MsUserPasswords");

            migrationBuilder.DropColumn(
                name: "Qty",
                table: "MsProducts");

            migrationBuilder.RenameTable(
                name: "TrHomeAddresses",
                newName: "TrHomeAddress");

            migrationBuilder.RenameTable(
                name: "TrBuyerTransactions",
                newName: "TrBuyerTransaction");

            migrationBuilder.RenameTable(
                name: "TrBuyerTransactionDetails",
                newName: "TrBuyerTransactionDetail");

            migrationBuilder.RenameTable(
                name: "TrBuyerCarts",
                newName: "TrBuyerCart");

            migrationBuilder.RenameTable(
                name: "MsUserSellers",
                newName: "MsUserSeller");

            migrationBuilder.RenameTable(
                name: "MsUsers",
                newName: "MsUser");

            migrationBuilder.RenameTable(
                name: "MsUserPasswords",
                newName: "MsUserPassword");

            migrationBuilder.RenameTable(
                name: "MsProducts",
                newName: "MsProduct");

            migrationBuilder.RenameTable(
                name: "LtPayments",
                newName: "LtPayment");

            migrationBuilder.RenameTable(
                name: "LtGenders",
                newName: "LtGender");

            migrationBuilder.RenameTable(
                name: "LtCategories",
                newName: "LtCategory");

            migrationBuilder.RenameIndex(
                name: "IX_TrHomeAddresses_IdUser",
                table: "TrHomeAddress",
                newName: "IX_TrHomeAddress_IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerTransactions_IdUser",
                table: "TrBuyerTransaction",
                newName: "IX_TrBuyerTransaction_IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerTransactions_IdPayment",
                table: "TrBuyerTransaction",
                newName: "IX_TrBuyerTransaction_IdPayment");

            migrationBuilder.RenameColumn(
                name: "PriceProduct",
                table: "TrBuyerTransactionDetail",
                newName: "PriceOfProduct");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerTransactionDetails_IdProduct",
                table: "TrBuyerTransactionDetail",
                newName: "IX_TrBTD_IdProduct");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerTransactionDetails_IdBuyerTransaction",
                table: "TrBuyerTransactionDetail",
                newName: "IX_TrBTD_IdBuyerTransaction");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerCarts_IdUser",
                table: "TrBuyerCart",
                newName: "IX_TrBuyerCart_IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerCarts_IdProduct",
                table: "TrBuyerCart",
                newName: "IX_TrBuyerCart_IdProduct");

            migrationBuilder.RenameIndex(
                name: "IX_MsUsers_IdGender",
                table: "MsUser",
                newName: "IX_MsUser_IdGender");

            migrationBuilder.RenameIndex(
                name: "IX_MsProducts_IdUserSeller",
                table: "MsProduct",
                newName: "IX_MsProduct_IdUserSeller");

            migrationBuilder.RenameIndex(
                name: "IX_MsProducts_IdCategory",
                table: "MsProduct",
                newName: "IX_MsProduct_IdCategory");

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrProductImages",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrProductImages",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "ProductImage",
                table: "TrProductImages",
                type: "nvarchar(MAX)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrProductImages",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdProduct",
                table: "TrProductImages",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrHomeAddress",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrHomeAddress",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "Provinsi",
                table: "TrHomeAddress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "KotaKabupaten",
                table: "TrHomeAddress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "KodePos",
                table: "TrHomeAddress",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Kecamatan",
                table: "TrHomeAddress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<bool>(
                name: "IsPrimaryAddress",
                table: "TrHomeAddress",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrHomeAddress",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "TrHomeAddress",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "HomeAddressDesc",
                table: "TrHomeAddress",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrBuyerTransaction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrBuyerTransaction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "RatingComment",
                table: "TrBuyerTransaction",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrBuyerTransaction",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "TrBuyerTransaction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrBuyerTransactionDetail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrBuyerTransactionDetail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "RatingComment",
                table: "TrBuyerTransactionDetail",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrBuyerTransactionDetail",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdProduct",
                table: "TrBuyerTransactionDetail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "IdBuyerTransaction",
                table: "TrBuyerTransactionDetail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrBuyerCart",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrBuyerCart",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrBuyerCart",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "TrBuyerCart",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "IdProduct",
                table: "TrBuyerCart",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsUserSeller",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsUserSeller",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "SellerDesc",
                table: "MsUserSeller",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "MsUserSeller",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsUserSeller",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "MsUserSeller",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "MsUserSeller",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "MsUserSeller",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StoreName",
                table: "MsUserSeller",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsUser",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "MsUser",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsUser",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "MsUser",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "MsUser",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsUser",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdGender",
                table: "MsUser",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "MsUser",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "MsUser",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsUserPassword",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsUserPassword",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsUserPassword",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "MsUserPassword",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHashed",
                table: "MsUserPassword",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsProduct",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsProduct",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "ProductName",
                table: "MsProduct",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ProductDesc",
                table: "MsProduct",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsProduct",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "IdUserSeller",
                table: "MsProduct",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "LtPayment",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "LtPayment",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentName",
                table: "LtPayment",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "LtPayment",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "LtGender",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "LtGender",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "LtGender",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "GenderName",
                table: "LtGender",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "LtCategory",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "LtCategory",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "LtCategory",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "CategoryName",
                table: "LtCategory",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrHomeAddress",
                table: "TrHomeAddress",
                column: "IdHomeAddress");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrBuyerTransaction",
                table: "TrBuyerTransaction",
                column: "IdBuyerTransaction");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrBuyerTransactionDetail",
                table: "TrBuyerTransactionDetail",
                column: "IdBuyerTransactionDetail");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrBuyerCart",
                table: "TrBuyerCart",
                column: "IdBuyerCart");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsUserSeller",
                table: "MsUserSeller",
                column: "IdUserSeller");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsUser",
                table: "MsUser",
                column: "IdUser");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsUserPassword",
                table: "MsUserPassword",
                column: "IdUserPassword");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsProduct",
                table: "MsProduct",
                column: "IdProduct");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LtPayment",
                table: "LtPayment",
                column: "IdPayment");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LtGender",
                table: "LtGender",
                column: "IdGender");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LtCategory",
                table: "LtCategory",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserSeller_IdUser",
                table: "MsUserSeller",
                column: "IdUser",
                unique: true,
                filter: "[IdUser] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserPassword_IdUser",
                table: "MsUserPassword",
                column: "IdUser",
                unique: true,
                filter: "[IdUser] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_MsProduct_LtCategory",
                table: "MsProduct",
                column: "IdCategory",
                principalTable: "LtCategory",
                principalColumn: "IdCategory");

            migrationBuilder.AddForeignKey(
                name: "FK_MsProduct_MsUserSeller",
                table: "MsProduct",
                column: "IdUserSeller",
                principalTable: "MsUserSeller",
                principalColumn: "IdUserSeller");

            migrationBuilder.AddForeignKey(
                name: "FK_MsUser_LtGender",
                table: "MsUser",
                column: "IdGender",
                principalTable: "LtGender",
                principalColumn: "IdGender");

            migrationBuilder.AddForeignKey(
                name: "FK_MsUserPassword_MsUser",
                table: "MsUserPassword",
                column: "IdUser",
                principalTable: "MsUser",
                principalColumn: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_MsUserSeller_MsUser",
                table: "MsUserSeller",
                column: "IdUser",
                principalTable: "MsUser",
                principalColumn: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerCart_MsProduct",
                table: "TrBuyerCart",
                column: "IdProduct",
                principalTable: "MsProduct",
                principalColumn: "IdProduct");

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerCart_MsUser",
                table: "TrBuyerCart",
                column: "IdUser",
                principalTable: "MsUser",
                principalColumn: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerTransaction_LtPayment",
                table: "TrBuyerTransaction",
                column: "IdPayment",
                principalTable: "LtPayment",
                principalColumn: "IdPayment");

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerTransaction_MsUser",
                table: "TrBuyerTransaction",
                column: "IdUser",
                principalTable: "MsUser",
                principalColumn: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_TrBTD_MsProduct",
                table: "TrBuyerTransactionDetail",
                column: "IdProduct",
                principalTable: "MsProduct",
                principalColumn: "IdProduct");

            migrationBuilder.AddForeignKey(
                name: "FK_TrBTD_TrBuyerTransaction",
                table: "TrBuyerTransactionDetail",
                column: "IdBuyerTransaction",
                principalTable: "TrBuyerTransaction",
                principalColumn: "IdBuyerTransaction");

            migrationBuilder.AddForeignKey(
                name: "FK_TrHomeAddress_MsUser",
                table: "TrHomeAddress",
                column: "IdUser",
                principalTable: "MsUser",
                principalColumn: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_TrProductImages_MsProduct",
                table: "TrProductImages",
                column: "IdProduct",
                principalTable: "MsProduct",
                principalColumn: "IdProduct");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MsProduct_LtCategory",
                table: "MsProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_MsProduct_MsUserSeller",
                table: "MsProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_MsUser_LtGender",
                table: "MsUser");

            migrationBuilder.DropForeignKey(
                name: "FK_MsUserPassword_MsUser",
                table: "MsUserPassword");

            migrationBuilder.DropForeignKey(
                name: "FK_MsUserSeller_MsUser",
                table: "MsUserSeller");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerCart_MsProduct",
                table: "TrBuyerCart");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerCart_MsUser",
                table: "TrBuyerCart");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerTransaction_LtPayment",
                table: "TrBuyerTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBuyerTransaction_MsUser",
                table: "TrBuyerTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBTD_MsProduct",
                table: "TrBuyerTransactionDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_TrBTD_TrBuyerTransaction",
                table: "TrBuyerTransactionDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_TrHomeAddress_MsUser",
                table: "TrHomeAddress");

            migrationBuilder.DropForeignKey(
                name: "FK_TrProductImages_MsProduct",
                table: "TrProductImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrHomeAddress",
                table: "TrHomeAddress");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrBuyerTransactionDetail",
                table: "TrBuyerTransactionDetail");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrBuyerTransaction",
                table: "TrBuyerTransaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrBuyerCart",
                table: "TrBuyerCart");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsUserSeller",
                table: "MsUserSeller");

            migrationBuilder.DropIndex(
                name: "IX_MsUserSeller_IdUser",
                table: "MsUserSeller");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsUserPassword",
                table: "MsUserPassword");

            migrationBuilder.DropIndex(
                name: "IX_MsUserPassword_IdUser",
                table: "MsUserPassword");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsUser",
                table: "MsUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MsProduct",
                table: "MsProduct");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LtPayment",
                table: "LtPayment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LtGender",
                table: "LtGender");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LtCategory",
                table: "LtCategory");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "MsUserSeller");

            migrationBuilder.DropColumn(
                name: "StoreName",
                table: "MsUserSeller");

            migrationBuilder.DropColumn(
                name: "PasswordHashed",
                table: "MsUserPassword");

            migrationBuilder.RenameTable(
                name: "TrHomeAddress",
                newName: "TrHomeAddresses");

            migrationBuilder.RenameTable(
                name: "TrBuyerTransactionDetail",
                newName: "TrBuyerTransactionDetails");

            migrationBuilder.RenameTable(
                name: "TrBuyerTransaction",
                newName: "TrBuyerTransactions");

            migrationBuilder.RenameTable(
                name: "TrBuyerCart",
                newName: "TrBuyerCarts");

            migrationBuilder.RenameTable(
                name: "MsUserSeller",
                newName: "MsUserSellers");

            migrationBuilder.RenameTable(
                name: "MsUserPassword",
                newName: "MsUserPasswords");

            migrationBuilder.RenameTable(
                name: "MsUser",
                newName: "MsUsers");

            migrationBuilder.RenameTable(
                name: "MsProduct",
                newName: "MsProducts");

            migrationBuilder.RenameTable(
                name: "LtPayment",
                newName: "LtPayments");

            migrationBuilder.RenameTable(
                name: "LtGender",
                newName: "LtGenders");

            migrationBuilder.RenameTable(
                name: "LtCategory",
                newName: "LtCategories");

            migrationBuilder.RenameIndex(
                name: "IX_TrHomeAddress_IdUser",
                table: "TrHomeAddresses",
                newName: "IX_TrHomeAddresses_IdUser");

            migrationBuilder.RenameColumn(
                name: "PriceOfProduct",
                table: "TrBuyerTransactionDetails",
                newName: "PriceProduct");

            migrationBuilder.RenameIndex(
                name: "IX_TrBTD_IdProduct",
                table: "TrBuyerTransactionDetails",
                newName: "IX_TrBuyerTransactionDetails_IdProduct");

            migrationBuilder.RenameIndex(
                name: "IX_TrBTD_IdBuyerTransaction",
                table: "TrBuyerTransactionDetails",
                newName: "IX_TrBuyerTransactionDetails_IdBuyerTransaction");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerTransaction_IdUser",
                table: "TrBuyerTransactions",
                newName: "IX_TrBuyerTransactions_IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerTransaction_IdPayment",
                table: "TrBuyerTransactions",
                newName: "IX_TrBuyerTransactions_IdPayment");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerCart_IdUser",
                table: "TrBuyerCarts",
                newName: "IX_TrBuyerCarts_IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_TrBuyerCart_IdProduct",
                table: "TrBuyerCarts",
                newName: "IX_TrBuyerCarts_IdProduct");

            migrationBuilder.RenameIndex(
                name: "IX_MsUser_IdGender",
                table: "MsUsers",
                newName: "IX_MsUsers_IdGender");

            migrationBuilder.RenameIndex(
                name: "IX_MsProduct_IdUserSeller",
                table: "MsProducts",
                newName: "IX_MsProducts_IdUserSeller");

            migrationBuilder.RenameIndex(
                name: "IX_MsProduct_IdCategory",
                table: "MsProducts",
                newName: "IX_MsProducts_IdCategory");

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrProductImages",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrProductImages",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProductImage",
                table: "TrProductImages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(MAX)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrProductImages",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdProduct",
                table: "TrProductImages",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrHomeAddresses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrHomeAddresses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Provinsi",
                table: "TrHomeAddresses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KotaKabupaten",
                table: "TrHomeAddresses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KodePos",
                table: "TrHomeAddresses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Kecamatan",
                table: "TrHomeAddresses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsPrimaryAddress",
                table: "TrHomeAddresses",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrHomeAddresses",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "TrHomeAddresses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HomeAddressDesc",
                table: "TrHomeAddresses",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrBuyerTransactionDetails",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrBuyerTransactionDetails",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RatingComment",
                table: "TrBuyerTransactionDetails",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrBuyerTransactionDetails",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdProduct",
                table: "TrBuyerTransactionDetails",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdBuyerTransaction",
                table: "TrBuyerTransactionDetails",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdUser",
                table: "TrBuyerTransactionDetails",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrBuyerTransactions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrBuyerTransactions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RatingComment",
                table: "TrBuyerTransactions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrBuyerTransactions",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "TrBuyerTransactions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "TrBuyerCarts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "TrBuyerCarts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TrBuyerCarts",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "TrBuyerCarts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdProduct",
                table: "TrBuyerCarts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsUserSellers",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsUserSellers",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SellerDesc",
                table: "MsUserSellers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "MsUserSellers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsUserSellers",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "MsUserSellers",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "MsUserSellers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SellerCode",
                table: "MsUserSellers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SellerName",
                table: "MsUserSellers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsUserPasswords",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsUserPasswords",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsUserPasswords",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "MsUserPasswords",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "MsUserPasswords",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsUsers",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "MsUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsUsers",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "MsUsers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "MsUsers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsUsers",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdGender",
                table: "MsUsers",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "MsUsers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "MsUsers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "MsProducts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "MsProducts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProductName",
                table: "MsProducts",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProductDesc",
                table: "MsProducts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "MsProducts",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUserSeller",
                table: "MsProducts",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Qty",
                table: "MsProducts",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "LtPayments",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "LtPayments",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentName",
                table: "LtPayments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "LtPayments",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "LtGenders",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "LtGenders",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "LtGenders",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GenderName",
                table: "LtGenders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserUp",
                table: "LtCategories",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserIn",
                table: "LtCategories",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "LtCategories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CategoryName",
                table: "LtCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrHomeAddresses",
                table: "TrHomeAddresses",
                column: "IdHomeAddress");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrBuyerTransactionDetails",
                table: "TrBuyerTransactionDetails",
                column: "IdBuyerTransactionDetail");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrBuyerTransactions",
                table: "TrBuyerTransactions",
                column: "IdBuyerTransaction");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrBuyerCarts",
                table: "TrBuyerCarts",
                column: "IdBuyerCart");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsUserSellers",
                table: "MsUserSellers",
                column: "IdUserSeller");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsUserPasswords",
                table: "MsUserPasswords",
                column: "IdUserPassword");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsUsers",
                table: "MsUsers",
                column: "IdUser");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MsProducts",
                table: "MsProducts",
                column: "IdProduct");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LtPayments",
                table: "LtPayments",
                column: "IdPayment");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LtGenders",
                table: "LtGenders",
                column: "IdGender");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LtCategories",
                table: "LtCategories",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserSellers_IdUser",
                table: "MsUserSellers",
                column: "IdUser",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsUserPasswords_IdUser",
                table: "MsUserPasswords",
                column: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_MsProducts_LtCategories_IdCategory",
                table: "MsProducts",
                column: "IdCategory",
                principalTable: "LtCategories",
                principalColumn: "IdCategory",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MsProducts_MsUserSellers_IdUserSeller",
                table: "MsProducts",
                column: "IdUserSeller",
                principalTable: "MsUserSellers",
                principalColumn: "IdUserSeller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MsUserPasswords_MsUsers_IdUser",
                table: "MsUserPasswords",
                column: "IdUser",
                principalTable: "MsUsers",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MsUsers_LtGenders_IdGender",
                table: "MsUsers",
                column: "IdGender",
                principalTable: "LtGenders",
                principalColumn: "IdGender",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MsUserSellers_MsUsers_IdUser",
                table: "MsUserSellers",
                column: "IdUser",
                principalTable: "MsUsers",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerCarts_MsProducts_IdProduct",
                table: "TrBuyerCarts",
                column: "IdProduct",
                principalTable: "MsProducts",
                principalColumn: "IdProduct",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerCarts_MsUsers_IdUser",
                table: "TrBuyerCarts",
                column: "IdUser",
                principalTable: "MsUsers",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerTransactionDetails_MsProducts_IdProduct",
                table: "TrBuyerTransactionDetails",
                column: "IdProduct",
                principalTable: "MsProducts",
                principalColumn: "IdProduct",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerTransactionDetails_TrBuyerTransactions_IdBuyerTransaction",
                table: "TrBuyerTransactionDetails",
                column: "IdBuyerTransaction",
                principalTable: "TrBuyerTransactions",
                principalColumn: "IdBuyerTransaction",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerTransactions_LtPayments_IdPayment",
                table: "TrBuyerTransactions",
                column: "IdPayment",
                principalTable: "LtPayments",
                principalColumn: "IdPayment",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_TrBuyerTransactions_MsUsers_IdUser",
                table: "TrBuyerTransactions",
                column: "IdUser",
                principalTable: "MsUsers",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrHomeAddresses_MsUsers_IdUser",
                table: "TrHomeAddresses",
                column: "IdUser",
                principalTable: "MsUsers",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrProductImages_MsProducts_IdProduct",
                table: "TrProductImages",
                column: "IdProduct",
                principalTable: "MsProducts",
                principalColumn: "IdProduct",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
