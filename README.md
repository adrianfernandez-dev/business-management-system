## Database Configuration

To run this project locally, you must update the SQL Server connection settings in the following files:

- `TopCabinetsDbContext.cs`
- `appsettings.json`

### Required Changes
Replace the SQL Server/computer name with your local SQL Server instance.

Example connection string:

```json id="s3vh7y"
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_COMPUTER_NAME;Database=TopCabinetsDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
