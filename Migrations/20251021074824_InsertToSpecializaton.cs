using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorManagmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class InsertToSpecializaton : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Specializations (Name) VALUES('Cardiology'),  ('Dermatology'),('Neurology'),('Pediatrics'),   ('Orthopedics'),('General Surgery'),('Ophthalmology'),   ('Psychiatry'),('Oncology'),('Endocrinology'),   ('Gastroenterology'),('Pulmonology'),('Urology'),   ('Rheumatology'),('Nephrology');");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Truncate Specializations Table");

        }
    }
}
