using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorManagmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class InsertToDoctors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Dr. John Smith', 'doctor1.jpg', 2),('Dr. Emily Davis', 'doctor2.jpg', 3),('Dr. Michael Lee', 'doctor3.jpg', 5),('Dr. Sarah Johnson', 'doctor4.jpg', 5),('Dr. David Kim', 'doctor5.jpg', 5),('Dr. Laura Martinez', 'doctor6.jpg', 5),('Dr. Robert Brown', 'doctor1.jpg', 7),('Dr. Angela Wilson', 'doctor2.jpg', 8),('Dr. Steven Clark', 'doctor3.jpg', 9),('Dr. Lisa Adams', 'doctor4.jpg', 10),('Dr. John Smith', 'doctor1.jpg', 1),('Dr. Emily Davis', 'doctor2.jpg', 2),('Dr. Michael Lee', 'doctor3.jpg', 3),('Dr. Sarah Johnson', 'doctor4.jpg', 4),('Dr. David Kim', 'doctor5.jpg', 5),('Dr. Laura Martinez', 'doctor6.jpg', 6),('Dr. Robert Brown', 'doctor1.jpg', 7),('Dr. Angela Wilson', 'doctor2.jpg', 8),('Dr. Steven Clark', 'doctor3.jpg', 9),('Dr. Lisa Adams', 'doctor4.jpg', 10),('Dr. John Smith', 'doctor1.jpg', 1),('Dr. Emily Davis', 'doctor2.jpg', 2),('Dr. Michael Lee', 'doctor3.jpg', 3),('Dr. Sarah Johnson', 'doctor4.jpg', 4),('Dr. David Kim', 'doctor5.jpg', 5),('Dr. Laura Martinez', 'doctor6.jpg', 6),('Dr. Robert Brown', 'doctor1.jpg', 7),('Dr. Angela Wilson', 'doctor2.jpg', 8),('Dr. Steven Clark', 'doctor3.jpg', 9),('Dr. Lisa Adams', 'doctor4.jpg', 10),('Dr. John Smith', 'doctor1.jpg', 1),('Dr. Emily Davis', 'doctor2.jpg', 2),('Dr. Michael Lee', 'doctor3.jpg', 3),('Dr. Sarah Johnson', 'doctor4.jpg', 4),('Dr. David Kim', 'doctor5.jpg', 5),('Dr. Laura Martinez', 'doctor6.jpg', 6),('Dr. Robert Brown', 'doctor1.jpg', 7),('Dr. Angela Wilson', 'doctor2.jpg', 8),('Dr. Steven Clark', 'doctor3.jpg', 9),('Dr. Lisa Adams', 'doctor4.jpg', 10);");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Doctors");
        }
    }
}
