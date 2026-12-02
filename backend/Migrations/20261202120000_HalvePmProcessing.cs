using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VayuVata.Migrations
{
    /// <summary>New readings: dbo.ProcessSensorData stores PM2.5 / PM10 divided by 2 and calculates the AQI from them. dbo.SensorData and old processed rows are not touched.</summary>
    [DbContext(typeof(VayuVata.Data.VayuVataDbContext))]
    [Migration("20261202120000_HalvePmProcessing")]
    public partial class HalvePmProcessing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
            => migrationBuilder.Sql(VayuVata.Data.SqlObjects.Read("02_ProcessSensorData.sql"));

        protected override void Down(MigrationBuilder migrationBuilder) { /* the previous procedure text is in git (CREATE OR ALTER); nothing is dropped */ }
    }
}
