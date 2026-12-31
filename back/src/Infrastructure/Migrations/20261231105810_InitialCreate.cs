using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261231105810_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,")
            .Annotation("Npgsql:PostgresExtension:unaccent", ",,");

        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Status = table.Column<int>(type: "integer", nullable: false),
                Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Accounts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DataProtectionKeys",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FriendlyName = table.Column<string>(type: "text", nullable: true),
                Xml = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Patients",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Birthday = table.Column<DateOnly>(type: "date", nullable: false),
                Gender = table.Column<short>(type: "smallint", nullable: false),
                ContactPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                ContactEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Idnp = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                BloodType = table.Column<short>(type: "smallint", nullable: true),
                InsurancePolicy = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                IsInsured = table.Column<bool>(type: "boolean", nullable: true),
                StreetAddress = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Country = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Patients", x => x.Id);
                table.CheckConstraint("CK_Patients_Birthday_Min", "\"Birthday\" >= DATE '1900-01-01'");
                table.CheckConstraint("CK_Patients_Country_Iso", "\"Country\" IS NULL OR \"Country\" ~ '^[A-Z]{2}$'");
                table.CheckConstraint("CK_Patients_Idnp_Digits", "\"Idnp\" IS NULL OR \"Idnp\" ~ '^[0-9]{13}$'");
            });

        migrationBuilder.CreateTable(
            name: "Templates",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Titles = table.Column<List<List<string>>>(type: "jsonb", nullable: false),
                RequireTriage = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Templates", x => x.Id);
                table.CheckConstraint("CK_VisitTemplate_Name_NotEmpty", "char_length(\"Name\") >= 1");
            });

        migrationBuilder.CreateTable(
            name: "AccountClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<int>(type: "integer", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccountClaims_Accounts_UserId",
                    column: x => x.UserId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccountLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AccountLogins_Accounts_UserId",
                    column: x => x.UserId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccountTokens",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AccountTokens_Accounts_UserId",
                    column: x => x.UserId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "StaffProfiles",
            columns: table => new
            {
                AccountId = table.Column<int>(type: "integer", nullable: false),
                FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Discriminator = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                Specialty = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StaffProfiles", x => x.AccountId);
                table.ForeignKey(
                    name: "FK_StaffProfiles_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PatientLinks",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PatientId = table.Column<int>(type: "integer", nullable: false),
                AccountId = table.Column<int>(type: "integer", nullable: false),
                Relationship = table.Column<short>(type: "smallint", nullable: false),
                EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                PatientId1 = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PatientLinks", x => x.Id);
                table.ForeignKey(
                    name: "FK_PatientLinks_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_PatientLinks_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_PatientLinks_Patients_PatientId1",
                    column: x => x.PatientId1,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Triages",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PatientId = table.Column<int>(type: "integer", nullable: false),
                Temperature = table.Column<float>(type: "real", nullable: false),
                SystolicPressure = table.Column<int>(type: "integer", nullable: false),
                DiastolicPressure = table.Column<int>(type: "integer", nullable: false),
                HeartRate = table.Column<int>(type: "integer", nullable: false),
                RespiratoryRate = table.Column<int>(type: "integer", nullable: false),
                Weight = table.Column<float>(type: "real", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                WaistCircumference = table.Column<float>(type: "real", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Triages", x => x.Id);
                table.ForeignKey(
                    name: "FK_Triages_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Visits",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PatientId = table.Column<int>(type: "integer", nullable: false),
                Fields = table.Column<Dictionary<string, string>>(type: "jsonb", nullable: false),
                TemplateId = table.Column<int>(type: "integer", nullable: false),
                MedicId = table.Column<int>(type: "integer", nullable: false),
                TriageId = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Visits", x => x.Id);
                table.ForeignKey(
                    name: "FK_Visits_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Visits_StaffProfiles_MedicId",
                    column: x => x.MedicId,
                    principalTable: "StaffProfiles",
                    principalColumn: "AccountId");
                table.ForeignKey(
                    name: "FK_Visits_Templates_TemplateId",
                    column: x => x.TemplateId,
                    principalTable: "Templates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Visits_Triages_TriageId",
                    column: x => x.TriageId,
                    principalTable: "Triages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Suggestions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                VisitId = table.Column<int>(type: "integer", nullable: false),
                TemplateId = table.Column<int>(type: "integer", nullable: false),
                TitlePath = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suggestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Suggestions_Templates_TemplateId",
                    column: x => x.TemplateId,
                    principalTable: "Templates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Suggestions_Visits_VisitId",
                    column: x => x.VisitId,
                    principalTable: "Visits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AccountClaims_UserId",
            table: "AccountClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AccountLogins_UserId",
            table: "AccountLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "Accounts",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "Accounts",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PatientLinks_AccountId",
            table: "PatientLinks",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_PatientLinks_PatientId_AccountId_Active",
            table: "PatientLinks",
            columns: new[] { "PatientId", "AccountId" },
            unique: true,
            filter: "\"EndedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PatientLinks_PatientId1",
            table: "PatientLinks",
            column: "PatientId1");

        migrationBuilder.CreateIndex(
            name: "IX_Patients_Idnp",
            table: "Patients",
            column: "Idnp",
            unique: true,
            filter: "\"Idnp\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Suggestions_TemplateId",
            table: "Suggestions",
            column: "TemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_Suggestions_TitlePath_Value",
            table: "Suggestions",
            columns: new[] { "TitlePath", "Value" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Suggestions_VisitId",
            table: "Suggestions",
            column: "VisitId");

        migrationBuilder.CreateIndex(
            name: "IX_Templates_Name",
            table: "Templates",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Triages_PatientId",
            table: "Triages",
            column: "PatientId");

        migrationBuilder.CreateIndex(
            name: "IX_Visits_MedicId",
            table: "Visits",
            column: "MedicId");

        migrationBuilder.CreateIndex(
            name: "IX_Visits_PatientId",
            table: "Visits",
            column: "PatientId");

        migrationBuilder.CreateIndex(
            name: "IX_Visits_TemplateId",
            table: "Visits",
            column: "TemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_Visits_TriageId",
            table: "Visits",
            column: "TriageId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccountClaims");

        migrationBuilder.DropTable(
            name: "AccountLogins");

        migrationBuilder.DropTable(
            name: "AccountTokens");

        migrationBuilder.DropTable(
            name: "DataProtectionKeys");

        migrationBuilder.DropTable(
            name: "PatientLinks");

        migrationBuilder.DropTable(
            name: "Suggestions");

        migrationBuilder.DropTable(
            name: "Visits");

        migrationBuilder.DropTable(
            name: "StaffProfiles");

        migrationBuilder.DropTable(
            name: "Templates");

        migrationBuilder.DropTable(
            name: "Triages");

        migrationBuilder.DropTable(
            name: "Accounts");

        migrationBuilder.DropTable(
            name: "Patients");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:PostgresExtension:pg_trgm", ",,")
            .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");
    }
}
