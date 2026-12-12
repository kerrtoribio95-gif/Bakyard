using Microsoft.EntityFrameworkCore;

namespace Backyard_Mech.Data;

/// <summary>Applies additive schema changes needed by the hosted build without seeding demo data.</summary>
public static class HostedSchemaUpgrade
{
    public static async Task ApplyAsync(ApplicationDbContext db)
    {
        await db.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.Payment', N'U') IS NULL
                THROW 50000, 'The Payment table is missing. Restore the prepared database before starting the app.', 1;

            IF COL_LENGTH(N'dbo.Payment', N'AmountTendered') IS NULL
                ALTER TABLE dbo.Payment ADD AmountTendered decimal(18,2) NULL;
            IF COL_LENGTH(N'dbo.Payment', N'ChangeGiven') IS NULL
                ALTER TABLE dbo.Payment ADD ChangeGiven decimal(18,2) NULL;
            IF COL_LENGTH(N'dbo.Payment', N'ReceiptNumber') IS NULL
                ALTER TABLE dbo.Payment ADD ReceiptNumber nvarchar(160) NULL;

            EXEC(N'UPDATE dbo.Payment SET ReceiptNumber = CONCAT(N''RCP-'', PaymentId) WHERE ReceiptNumber IS NULL AND Amount > 0;');
            """);

        await db.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.VehicleOdometerHistory', N'U') IS NULL
                THROW 50001, 'The VehicleOdometerHistory table is missing. Restore the prepared database before starting the app.', 1;

            IF COL_LENGTH(N'dbo.VehicleOdometerHistory', N'IsCorrection') IS NULL
                ALTER TABLE dbo.VehicleOdometerHistory ADD IsCorrection bit NOT NULL
                    CONSTRAINT DF_VehicleOdometerHistory_IsCorrection DEFAULT (0) WITH VALUES;
            IF COL_LENGTH(N'dbo.VehicleOdometerHistory', N'CorrectionReason') IS NULL
                ALTER TABLE dbo.VehicleOdometerHistory ADD CorrectionReason nvarchar(500) NULL;
            """);
    }
}
