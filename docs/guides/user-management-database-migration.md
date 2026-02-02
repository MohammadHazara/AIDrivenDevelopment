# Database Migration Instructions - User Management

## Overview
This migration adds user management fields to the existing Users table.

## New Fields Added
- `IsActive` (bit, NOT NULL, default: 1) - User account status
- `DeactivatedAt` (datetime2, NULL) - Timestamp when user was deactivated
- `DeactivationReason` (nvarchar(500), NULL) - Reason for deactivation

## New Indexes Added
- `IX_Users_Role` - Index on Role column for filtering
- `IX_Users_IsActive` - Index on IsActive column for filtering
- `IX_Users_CreatedAt` - Index on CreatedAt column for sorting

## Migration Commands

### 1. Create Migration
```bash
cd c:\Users\cdkmoha1338\source\repos\AIDrivenDevelopment

dotnet ef migrations add AddUserManagementFields \
  --project src/Collectia.AIDD.Infrastructure \
  --startup-project src/Collectia.AIDD.Api \
  --output-dir Persistence/Migrations
```

### 2. Review Migration
Check the generated migration file in:
`src/Collectia.AIDD.Infrastructure/Persistence/Migrations/[Timestamp]_AddUserManagementFields.cs`

### 3. Apply Migration (Development)
```bash
dotnet ef database update \
  --project src/Collectia.AIDD.Infrastructure \
  --startup-project src/Collectia.AIDD.Api
```

### 4. Apply Migration (Production)
Generate SQL script for manual review and execution:
```bash
dotnet ef migrations script \
  --project src/Collectia.AIDD.Infrastructure \
  --startup-project src/Collectia.AIDD.Api \
  --idempotent \
  --output migration.sql
```

## Expected Migration Content

The migration should include:

### Up Migration
```sql
-- Add new columns
ALTER TABLE Users ADD IsActive bit NOT NULL DEFAULT 1;
ALTER TABLE Users ADD DeactivatedAt datetime2 NULL;
ALTER TABLE Users ADD DeactivationReason nvarchar(500) NULL;

-- Create indexes
CREATE INDEX IX_Users_Role ON Users (Role);
CREATE INDEX IX_Users_IsActive ON Users (IsActive);
CREATE INDEX IX_Users_CreatedAt ON Users (CreatedAt);
```

### Down Migration
```sql
-- Drop indexes
DROP INDEX IX_Users_CreatedAt ON Users;
DROP INDEX IX_Users_IsActive ON Users;
DROP INDEX IX_Users_Role ON Users;

-- Drop columns
ALTER TABLE Users DROP COLUMN DeactivationReason;
ALTER TABLE Users DROP COLUMN DeactivatedAt;
ALTER TABLE Users DROP COLUMN IsActive;
```

## Data Migration

### Set Existing Users as Active
All existing users will automatically be set as active (IsActive = 1) due to the default value.

No manual data migration required.

## Verification Queries

After migration, verify the changes:

```sql
-- Check new columns exist
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Users'
  AND COLUMN_NAME IN ('IsActive', 'DeactivatedAt', 'DeactivationReason');

-- Check indexes exist
SELECT name, type_desc
FROM sys.indexes
WHERE object_id = OBJECT_ID('Users')
  AND name IN ('IX_Users_Role', 'IX_Users_IsActive', 'IX_Users_CreatedAt');

-- Check all existing users are active
SELECT COUNT(*) as TotalUsers,
       SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) as ActiveUsers
FROM Users;
```

## Rollback Instructions

If you need to rollback the migration:

### Development
```bash
dotnet ef database update [PreviousMigrationName] \
  --project src/Collectia.AIDD.Infrastructure \
  --startup-project src/Collectia.AIDD.Api
```

### Production
Execute the Down migration SQL script manually.

## Troubleshooting

### Issue: Migration already applied
**Solution**: Check current migration status
```bash
dotnet ef migrations list \
  --project src/Collectia.AIDD.Infrastructure \
  --startup-project src/Collectia.AIDD.Api
```

### Issue: Connection string not found
**Solution**: Ensure appsettings.json or User Secrets contains valid connection string
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=...;User Id=...;Password=..."
  }
}
```

### Issue: EF Core tools not installed
**Solution**: Install EF Core CLI tools
```bash
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef
```

## Performance Impact

- **Minimal impact** - New indexes improve query performance
- **No data migration** required
- **Default values** prevent NULL checks
- **Indexes** speed up filtering by role and status

## Testing After Migration

1. ✅ Verify all users have `IsActive = 1`
2. ✅ Test user deactivation sets fields correctly
3. ✅ Test user activation clears fields correctly
4. ✅ Verify indexes are being used in queries
5. ✅ Test performance of user search endpoint

## Checklist

- [ ] Create migration
- [ ] Review generated migration file
- [ ] Apply migration to development database
- [ ] Run verification queries
- [ ] Test user management endpoints
- [ ] Generate SQL script for production
- [ ] Apply migration to staging environment
- [ ] Verify staging environment
- [ ] Apply migration to production
- [ ] Monitor application logs
- [ ] Verify production data

---

**Migration Status**: ⚠️ Pending Execution  
**Last Updated**: February 2, 2026
