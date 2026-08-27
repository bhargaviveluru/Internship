using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Data.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeSchemaChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Employee_ManagerID",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeProject_Project_ProjectID",
                table: "EmployeeProject");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeRole_Role_RoleID",
                table: "EmployeeRole");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationDepartment_Department_DepartmentID",
                table: "LocationDepartment");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationDepartment_Location_LocationID",
                table: "LocationDepartment");

            migrationBuilder.DropForeignKey(
                name: "FK_Role_LocationDepartment_LocationDepartmentID",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "EmployeeRole");

            migrationBuilder.RenameColumn(
                name: "LocationDepartmentID",
                table: "Role",
                newName: "LocationDepartmentId");

            migrationBuilder.RenameColumn(
                name: "RoleID",
                table: "Role",
                newName: "RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_Role_RoleName_LocationDepartmentID",
                table: "Role",
                newName: "IX_Role_RoleName_LocationDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Role_LocationDepartmentID",
                table: "Role",
                newName: "IX_Role_LocationDepartmentId");

            migrationBuilder.RenameColumn(
                name: "ProjectID",
                table: "Project",
                newName: "ProjectId");

            migrationBuilder.RenameColumn(
                name: "LocationID",
                table: "LocationDepartment",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "DepartmentID",
                table: "LocationDepartment",
                newName: "DepartmentId");

            migrationBuilder.RenameColumn(
                name: "LocationDepartmentID",
                table: "LocationDepartment",
                newName: "LocationDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationDepartment_LocationID_DepartmentID",
                table: "LocationDepartment",
                newName: "IX_LocationDepartment_LocationId_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationDepartment_DepartmentID",
                table: "LocationDepartment",
                newName: "IX_LocationDepartment_DepartmentId");

            migrationBuilder.RenameColumn(
                name: "LocationID",
                table: "Location",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "RoleID",
                table: "EmployeeRole",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "EmployeeRoleID",
                table: "EmployeeRole",
                newName: "EmployeeRoleId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeRole_RoleID",
                table: "EmployeeRole",
                newName: "IX_EmployeeRole_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeRole_EmployeeNumber_RoleID",
                table: "EmployeeRole",
                newName: "IX_EmployeeRole_EmployeeNumber_RoleId");

            migrationBuilder.RenameColumn(
                name: "ProjectID",
                table: "EmployeeProject",
                newName: "ProjectId");

            migrationBuilder.RenameColumn(
                name: "EmployeeProjectID",
                table: "EmployeeProject",
                newName: "EmployeeProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeProject_ProjectID",
                table: "EmployeeProject",
                newName: "IX_EmployeeProject_ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeProject_EmployeeNumber_ProjectID",
                table: "EmployeeProject",
                newName: "IX_EmployeeProject_EmployeeNumber_ProjectId");

            migrationBuilder.RenameColumn(
                name: "ManagerID",
                table: "Employee",
                newName: "ManagerId");

            migrationBuilder.RenameIndex(
                name: "IX_Employee_ManagerID",
                table: "Employee",
                newName: "IX_Employee_ManagerId");

            migrationBuilder.RenameColumn(
                name: "DepartmentID",
                table: "Department",
                newName: "DepartmentId");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Role",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Project",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LocationDepartment",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Location",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAt",
                table: "EmployeeRole",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAt",
                table: "EmployeeProject",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "JoiningDate",
                table: "Employee",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employee",
                type: "varchar(150)",
                unicode: false,
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DOB",
                table: "Employee",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Employee",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Department",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Employee_ManagerId",
                table: "Employee",
                column: "ManagerId",
                principalTable: "Employee",
                principalColumn: "EmployeeNumber",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeProject_Project_ProjectId",
                table: "EmployeeProject",
                column: "ProjectId",
                principalTable: "Project",
                principalColumn: "ProjectId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeRole_Role_RoleId",
                table: "EmployeeRole",
                column: "RoleId",
                principalTable: "Role",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationDepartment_Department_DepartmentId",
                table: "LocationDepartment",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationDepartment_Location_LocationId",
                table: "LocationDepartment",
                column: "LocationId",
                principalTable: "Location",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Role_LocationDepartment_LocationDepartmentId",
                table: "Role",
                column: "LocationDepartmentId",
                principalTable: "LocationDepartment",
                principalColumn: "LocationDepartmentId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Employee_ManagerId",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeProject_Project_ProjectId",
                table: "EmployeeProject");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeRole_Role_RoleId",
                table: "EmployeeRole");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationDepartment_Department_DepartmentId",
                table: "LocationDepartment");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationDepartment_Location_LocationId",
                table: "LocationDepartment");

            migrationBuilder.DropForeignKey(
                name: "FK_Role_LocationDepartment_LocationDepartmentId",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Project");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "LocationDepartment");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Location");

            migrationBuilder.DropColumn(
                name: "AssignedAt",
                table: "EmployeeRole");

            migrationBuilder.DropColumn(
                name: "AssignedAt",
                table: "EmployeeProject");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Department");

            migrationBuilder.RenameColumn(
                name: "LocationDepartmentId",
                table: "Role",
                newName: "LocationDepartmentID");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "Role",
                newName: "RoleID");

            migrationBuilder.RenameIndex(
                name: "IX_Role_RoleName_LocationDepartmentId",
                table: "Role",
                newName: "IX_Role_RoleName_LocationDepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Role_LocationDepartmentId",
                table: "Role",
                newName: "IX_Role_LocationDepartmentID");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "Project",
                newName: "ProjectID");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "LocationDepartment",
                newName: "LocationID");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                table: "LocationDepartment",
                newName: "DepartmentID");

            migrationBuilder.RenameColumn(
                name: "LocationDepartmentId",
                table: "LocationDepartment",
                newName: "LocationDepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_LocationDepartment_LocationId_DepartmentId",
                table: "LocationDepartment",
                newName: "IX_LocationDepartment_LocationID_DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_LocationDepartment_DepartmentId",
                table: "LocationDepartment",
                newName: "IX_LocationDepartment_DepartmentID");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Location",
                newName: "LocationID");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "EmployeeRole",
                newName: "RoleID");

            migrationBuilder.RenameColumn(
                name: "EmployeeRoleId",
                table: "EmployeeRole",
                newName: "EmployeeRoleID");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeRole_RoleId",
                table: "EmployeeRole",
                newName: "IX_EmployeeRole_RoleID");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeRole_EmployeeNumber_RoleId",
                table: "EmployeeRole",
                newName: "IX_EmployeeRole_EmployeeNumber_RoleID");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "EmployeeProject",
                newName: "ProjectID");

            migrationBuilder.RenameColumn(
                name: "EmployeeProjectId",
                table: "EmployeeProject",
                newName: "EmployeeProjectID");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeProject_ProjectId",
                table: "EmployeeProject",
                newName: "IX_EmployeeProject_ProjectID");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeProject_EmployeeNumber_ProjectId",
                table: "EmployeeProject",
                newName: "IX_EmployeeProject_EmployeeNumber_ProjectID");

            migrationBuilder.RenameColumn(
                name: "ManagerId",
                table: "Employee",
                newName: "ManagerID");

            migrationBuilder.RenameIndex(
                name: "IX_Employee_ManagerId",
                table: "Employee",
                newName: "IX_Employee_ManagerID");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                table: "Department",
                newName: "DepartmentID");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "EmployeeRole",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<DateTime>(
                name: "JoiningDate",
                table: "Employee",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employee",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldUnicode: false,
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DOB",
                table: "Employee",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Employee_ManagerID",
                table: "Employee",
                column: "ManagerID",
                principalTable: "Employee",
                principalColumn: "EmployeeNumber",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeProject_Project_ProjectID",
                table: "EmployeeProject",
                column: "ProjectID",
                principalTable: "Project",
                principalColumn: "ProjectID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeRole_Role_RoleID",
                table: "EmployeeRole",
                column: "RoleID",
                principalTable: "Role",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationDepartment_Department_DepartmentID",
                table: "LocationDepartment",
                column: "DepartmentID",
                principalTable: "Department",
                principalColumn: "DepartmentID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationDepartment_Location_LocationID",
                table: "LocationDepartment",
                column: "LocationID",
                principalTable: "Location",
                principalColumn: "LocationID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Role_LocationDepartment_LocationDepartmentID",
                table: "Role",
                column: "LocationDepartmentID",
                principalTable: "LocationDepartment",
                principalColumn: "LocationDepartmentID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
