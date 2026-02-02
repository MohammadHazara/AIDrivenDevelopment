# User Management Guide

**Audience**: End Users, Administrators, API Consumers  
**Version**: 1.0  
**Last Updated**: February 2, 2026

---

## 📋 Table of Contents

1. [Overview](#overview)
2. [Getting Started](#getting-started)
3. [User Self-Service](#user-self-service)
4. [Administrator Guide](#administrator-guide)
5. [Manager Guide](#manager-guide)
6. [Common Use Cases](#common-use-cases)
7. [Troubleshooting](#troubleshooting)
8. [FAQ](#faq)

---

## 📖 Overview

The User Management module allows users to manage their profiles and provides administrators with comprehensive user administration capabilities.

### Who Can Do What?

| Feature | Regular User | Manager | Admin |
|---------|--------------|---------|-------|
| View/edit own profile | ✅ | ✅ | ✅ |
| Change own password | ✅ | ✅ | ✅ |
| View all users | ❌ | ✅ | ✅ |
| Search users | ❌ | ✅ | ✅ |
| Edit other users | ❌ | ❌ | ✅ |
| Change user roles | ❌ | ❌ | ✅ |
| Deactivate/activate users | ❌ | ❌ | ✅ |

---

## 🚀 Getting Started

### Authentication Required

All user management features require authentication. You must first:

1. **Register** an account (if you don't have one)
2. **Log in** to receive an authentication token
3. Include the token in all requests

### API Base URL

```
https://api.example.com/api/v1/users
```

### Authentication Header

```http
Authorization: Bearer YOUR_JWT_TOKEN
```

---

## 👤 User Self-Service

### View Your Profile

**Endpoint**: `GET /api/v1/users/me`

**cURL Example**:
```bash
curl -X GET "https://api.example.com/api/v1/users/me" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

**Response**:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "role": "User",
  "isActive": true,
  "deactivatedAt": null,
  "createdAt": "2026-01-15T10:00:00Z",
  "updatedAt": "2026-02-01T14:30:00Z"
}
```

---

### Update Your Profile

**Endpoint**: `PUT /api/v1/users/me`

**What You Can Change**:
- First name
- Last name

**What You Cannot Change**:
- Email address
- Role
- Account status

**cURL Example**:
```bash
curl -X PUT "https://api.example.com/api/v1/users/me" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Smith"
  }'
```

**Response**: `200 OK` with updated profile

**Validation Rules**:
- ✅ First name: Required, max 100 characters
- ✅ Last name: Required, max 100 characters
- ✅ Names are automatically trimmed

---

### Change Your Password

**Endpoint**: `PUT /api/v1/users/me/password`

**cURL Example**:
```bash
curl -X PUT "https://api.example.com/api/v1/users/me/password" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "currentPassword": "OldPassword123!",
    "newPassword": "NewSecurePass456!",
    "confirmNewPassword": "NewSecurePass456!"
  }'
```

**Response**: `204 No Content` (Success)

**Password Requirements**:
- ✅ Minimum 8 characters
- ✅ At least 1 uppercase letter (A-Z)
- ✅ At least 1 lowercase letter (a-z)
- ✅ At least 1 number (0-9)
- ✅ At least 1 special character (!@#$%^&*)
- ✅ New password must match confirmation

**Example Valid Passwords**:
- `SecurePass123!`
- `MyP@ssw0rd2026`
- `C0mpl3x!Pass`

**Example Invalid Passwords**:
- `password` ❌ (no uppercase, no digit, no special char)
- `Pass123` ❌ (too short, no special char)
- `PASSWORD123!` ❌ (no lowercase)

**Common Errors**:
```json
{
  "message": "Current password is incorrect"
}
```

```json
{
  "message": "One or more validation errors occurred",
  "errors": {
    "NewPassword": ["Password must contain at least one uppercase letter"]
  }
}
```

---

## 👨‍💼 Administrator Guide

Administrators have full control over user accounts.

### List All Users

**Endpoint**: `GET /api/v1/users`

**Query Parameters**:
- `pageNumber` (default: 1) - Page number
- `pageSize` (default: 20) - Results per page
- `includeInactive` (default: false) - Include deactivated users

**cURL Example**:
```bash
curl -X GET "https://api.example.com/api/v1/users?pageNumber=1&pageSize=20" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Response**:
```json
{
  "items": [
    {
      "id": "...",
      "email": "user1@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "role": "User",
      "isActive": true,
      "deactivatedAt": null,
      "createdAt": "2026-01-15T10:00:00Z",
      "updatedAt": null
    },
    {
      "id": "...",
      "email": "user2@example.com",
      "firstName": "Jane",
      "lastName": "Smith",
      "role": "Manager",
      "isActive": true,
      "deactivatedAt": null,
      "createdAt": "2026-01-20T14:30:00Z",
      "updatedAt": null
    }
  ],
  "totalCount": 150,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 8,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

**Best Practices**:
- Use reasonable page sizes (20-50 items)
- Maximum recommended page size: 100
- Implement pagination in your UI

---

### Search Users

**Endpoint**: `GET /api/v1/users/search`

**Query Parameters**:
- `searchTerm` - Search in first name, last name, email
- `role` - Filter by role (Admin, Manager, User)
- `isActive` - Filter by status (true, false)
- `pageNumber` - Page number
- `pageSize` - Results per page

**Example 1: Search by name**
```bash
curl -X GET "https://api.example.com/api/v1/users/search?searchTerm=john" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Example 2: Filter by role**
```bash
curl -X GET "https://api.example.com/api/v1/users/search?role=Manager" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Example 3: Find inactive users**
```bash
curl -X GET "https://api.example.com/api/v1/users/search?isActive=false" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Example 4: Combined filters**
```bash
curl -X GET "https://api.example.com/api/v1/users/search?searchTerm=john&role=User&isActive=true" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Search Behavior**:
- Search term matches **first name**, **last name**, or **email**
- Search is **case-insensitive**
- Partial matches are returned

---

### Get Specific User

**Endpoint**: `GET /api/v1/users/{userId}`

**cURL Example**:
```bash
curl -X GET "https://api.example.com/api/v1/users/3fa85f64-5717-4562-b3fc-2c963f66afa6" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Response**: `200 OK` with UserResponse

**Use Cases**:
- View detailed user information
- Check user status before deactivation
- Verify user role

---

### Update User Profile

**Endpoint**: `PUT /api/v1/users/{userId}`

**cURL Example**:
```bash
curl -X PUT "https://api.example.com/api/v1/users/{userId}" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Updated",
    "lastName": "Name"
  }'
```

**Response**: `200 OK` with updated UserResponse

**Note**: Admins can update any user's profile, but cannot change:
- Email address
- Password (users must change their own)
- Role (use separate endpoint)
- Account status (use activate/deactivate endpoints)

---

### Change User Role

**Endpoint**: `PUT /api/v1/users/{userId}/role`

**Available Roles**:
- `Admin` - Full system access
- `Manager` - Can view and search users, manage bookings
- `User` - Standard user access

**cURL Example**:
```bash
curl -X PUT "https://api.example.com/api/v1/users/{userId}/role" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "role": "Manager"
  }'
```

**Response**: `204 No Content` (Success)

**Important Notes**:
- ✅ Role changes are audited
- ✅ Role change events include who made the change
- ⚠️ Changing role affects user permissions immediately
- ⚠️ User may need to log out and log back in for changes to take effect

**Common Errors**:
```json
{
  "message": "User already has this role"
}
```

```json
{
  "message": "Invalid role specified"
}
```

---

### Deactivate User Account

**Endpoint**: `POST /api/v1/users/{userId}/deactivate`

**Purpose**: Temporarily suspend a user account without deleting it.

**cURL Example**:
```bash
curl -X POST "https://api.example.com/api/v1/users/{userId}/deactivate" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "reason": "Policy violation - unauthorized access attempt"
  }'
```

**Response**: `204 No Content` (Success)

**What Happens When You Deactivate a User**:
1. ✅ User account is marked as inactive (`isActive = false`)
2. ✅ Deactivation timestamp is recorded
3. ✅ Deactivation reason is saved for audit trail
4. ❌ User cannot log in
5. ❌ Existing tokens remain valid until expiration
6. ✅ User data is preserved (soft delete)
7. ✅ User can be reactivated later

**Required Information**:
- ✅ Deactivation reason (max 500 characters)
- ✅ Reason is stored for compliance and audit purposes

**Business Rules**:
- ⚠️ **Cannot deactivate the last administrator** in the system
- ⚠️ Already deactivated users cannot be deactivated again

**Example Deactivation Reasons**:
- "Policy violation - multiple failed access attempts"
- "User requested account suspension"
- "Security concern - suspicious activity detected"
- "Employment termination"
- "Contract ended"

**Common Errors**:
```json
{
  "message": "Cannot deactivate the last admin"
}
```

```json
{
  "message": "User is already deactivated"
}
```

---

### Activate User Account

**Endpoint**: `POST /api/v1/users/{userId}/activate`

**Purpose**: Reactivate a previously deactivated user account.

**cURL Example**:
```bash
curl -X POST "https://api.example.com/api/v1/users/{userId}/activate" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

**Response**: `204 No Content` (Success)

**What Happens When You Activate a User**:
1. ✅ User account is marked as active (`isActive = true`)
2. ✅ Deactivation timestamp is cleared
3. ✅ Deactivation reason is cleared
4. ✅ User can log in again
5. ✅ All permissions restored

**Common Errors**:
```json
{
  "message": "User is already active"
}
```

---

## 👔 Manager Guide

Managers can view and search users but cannot modify them.

### View All Users

Managers can use the same endpoints as administrators for viewing:
- `GET /api/v1/users` - List all users (read-only)
- `GET /api/v1/users/search` - Search users (read-only)

**Use Cases**:
- Find users to assign to bookings
- View team member information
- Generate reports

**What Managers Cannot Do**:
- ❌ Edit user profiles
- ❌ Change user roles
- ❌ Deactivate or activate users
- ❌ View specific user by ID (admin only)

---

## 💡 Common Use Cases

### Use Case 1: New Employee Onboarding

**Steps**:
1. HR registers new employee account (via registration endpoint)
2. Admin assigns appropriate role (User/Manager)
3. New employee receives welcome email with login credentials
4. Employee logs in and updates profile
5. Employee sets up secure password

---

### Use Case 2: Employee Role Change (Promotion)

**Steps**:
1. Admin searches for employee: `GET /api/v1/users/search?searchTerm=john.doe@example.com`
2. Admin changes role to Manager: `PUT /api/v1/users/{id}/role`
3. Employee logs out and logs back in
4. Employee now has Manager permissions

---

### Use Case 3: Employee Offboarding

**Steps**:
1. Admin locates employee account
2. Admin deactivates account with reason:
   ```bash
   POST /api/v1/users/{id}/deactivate
   {
     "reason": "Employment terminated - last day 2026-02-15"
   }
   ```
3. Employee cannot log in
4. Account preserved for audit/compliance
5. Bookings history remains intact

---

### Use Case 4: Password Reset by User

**Steps**:
1. User logs in with current password
2. User navigates to password change
3. User submits:
   - Current password
   - New password (meeting complexity requirements)
   - Password confirmation
4. System validates current password
5. System validates new password requirements
6. Password updated
7. User continues session with new password

---

### Use Case 5: Bulk User Review (Admin Task)

**Steps**:
1. Admin gets all inactive users:
   ```bash
   GET /api/v1/users/search?isActive=false&pageSize=100
   ```
2. Admin reviews each deactivated user
3. Admin decides to reactivate or keep deactivated
4. Admin activates specific users:
   ```bash
   POST /api/v1/users/{id}/activate
   ```

---

### Use Case 6: Finding Users for Booking Assignment

**Steps** (Manager):
1. Manager searches for team members:
   ```bash
   GET /api/v1/users/search?searchTerm=engineering&role=User
   ```
2. Manager views list of engineering users
3. Manager assigns meeting room booking to selected user

---

## 🔧 Troubleshooting

### Problem: Cannot Update Profile

**Symptom**: Receiving 400 Bad Request when updating profile

**Possible Causes**:
1. ❌ First name or last name empty
2. ❌ Name exceeds 100 characters
3. ❌ Invalid characters in names

**Solution**:
- Ensure names are not empty
- Check name length (max 100 characters)
- Review error response for specific validation messages

---

### Problem: Password Change Fails

**Symptom**: Receiving "Current password is incorrect"

**Possible Causes**:
1. ❌ Typing error in current password
2. ❌ Copy-paste including extra spaces
3. ❌ Password was recently changed

**Solution**:
- Double-check current password
- Ensure no leading/trailing spaces
- Try logging out and logging back in

---

**Symptom**: Receiving "Password must contain..."

**Solution**: Review password requirements:
- ✅ At least 8 characters
- ✅ Uppercase letter
- ✅ Lowercase letter
- ✅ Number
- ✅ Special character

**Examples of Valid Passwords**:
- `SecureP@ss123`
- `MyP@ssw0rd!`
- `C0mpl3x!Pass`

---

### Problem: Search Returns No Results

**Possible Causes**:
1. ❌ Search term too specific
2. ❌ Filters too restrictive
3. ❌ No users match criteria

**Solution**:
- Broaden search term
- Remove some filters
- Try searching by email instead of name
- Check if `isActive` filter is correct

---

### Problem: Cannot Deactivate User

**Symptom**: Receiving "Cannot deactivate the last admin"

**Cause**: System prevents deactivating the last administrator

**Solution**:
1. Promote another user to Admin role first
2. Verify there are multiple active admins
3. Then deactivate the target user

**Check Admin Count**:
```bash
GET /api/v1/users/search?role=Admin&isActive=true
```

---

### Problem: 403 Forbidden Error

**Symptom**: Receiving 403 Forbidden when trying to access endpoint

**Cause**: Insufficient permissions for your role

**Solution**: Check the authorization matrix:
- Regular users can only access `/me` endpoints
- Managers can access `/users` and `/users/search` (read-only)
- Admins have full access

**Verify Your Role**:
```bash
GET /api/v1/users/me
```

Check the `role` field in response.

---

### Problem: Token Expired

**Symptom**: Receiving 401 Unauthorized

**Cause**: JWT token has expired (default: 15 minutes)

**Solution**:
1. Use refresh token to get new access token
2. Or log in again to get new tokens

---

## ❓ FAQ

### Q: Can I change my email address?

**A**: No, email addresses cannot be changed after registration. This is for security and audit purposes. If you need a different email, contact your administrator to create a new account.

---

### Q: How long is my password valid?

**A**: Passwords do not expire in the system. However, we recommend changing your password every 90 days for security.

---

### Q: What happens to my data when my account is deactivated?

**A**: Your data is preserved (soft delete). Your profile information, booking history, and audit trail remain in the system. Your account can be reactivated by an administrator.

---

### Q: Can I see who changed my role?

**A**: Yes, role changes are audited and include the ID of the administrator who made the change. Contact your administrator to view audit logs.

---

### Q: How do I know if I'm the last admin?

**A**: If you try to deactivate your account and you're the last admin, the system will prevent it with an error message: "Cannot deactivate the last admin."

---

### Q: Can I search for users by department?

**A**: Currently, the system searches by name and email only. Department-based searching is not implemented. You can use partial name searches to find team members.

---

### Q: What's the difference between Manager and Admin roles?

**A**: 
- **Managers** can *view* and *search* users (read-only access)
- **Admins** can *create*, *update*, *deactivate*, and manage all aspects of user accounts

---

### Q: How do I reactivate my own account if it's deactivated?

**A**: You cannot reactivate your own account. Contact an administrator to reactivate your account.

---

### Q: Can I see inactive users?

**A**: 
- **Regular users**: No
- **Managers**: Yes, using `includeInactive=true` parameter
- **Admins**: Yes, using `includeInactive=true` or filtering with `isActive=false`

---

### Q: What's the maximum number of users the system supports?

**A**: There is no hard limit. The system uses pagination to handle large user bases efficiently. For optimal performance, use reasonable page sizes (20-50 items).

---

### Q: Can I bulk update multiple users?

**A**: No, bulk operations are not currently supported. Each user must be updated individually through the API.

---

### Q: How secure is password storage?

**A**: Passwords are hashed using BCrypt with a work factor of 12. We never store plain-text passwords. Even administrators cannot see user passwords.

---

## 📞 Support

### For Regular Users
- Contact your system administrator for account issues
- Refer to this guide for self-service features
- Report issues to your IT helpdesk

### For Administrators
- Review [Technical Architecture Documentation](../architecture/user-management-architecture.md)
- Check [API Quick Reference](../api/user-management-api.md)
- Consult [Database Migration Guide](user-management-migration.md)

### Technical Support
- API documentation: [user-management-api.md](../api/user-management-api.md)
- Architecture guide: [.github/copilot-instructions.md](../../.github/copilot-instructions.md)
- GitHub Issues: Report bugs and feature requests

---

## 📚 Related Resources

- [API Quick Reference](../api/user-management-api.md)
- [Technical Architecture](../architecture/user-management-architecture.md)
- [Database Migration Guide](user-management-migration.md)
- [Authentication Guide](authentication-guide.md)

---

**Guide Version**: 1.0  
**Last Updated**: February 2, 2026  
**Status**: ✅ Complete

---

*Need help? Contact your system administrator or refer to the technical documentation.*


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
