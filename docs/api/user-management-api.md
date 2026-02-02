# User Management API - Quick Reference

## Authentication
All endpoints require Bearer token authentication:
```
Authorization: Bearer {your-jwt-token}
```

## Endpoints

### 1. Get Current User Profile
```http
GET /api/v1/users/me
```
**Authorization**: Authenticated user  
**Response**: `200 OK` with UserResponse

---

### 2. Update Own Profile
```http
PUT /api/v1/users/me
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe"
}
```
**Authorization**: Authenticated user  
**Response**: `200 OK` with updated UserResponse

---

### 3. Change Own Password
```http
PUT /api/v1/users/me/password
Content-Type: application/json

{
  "currentPassword": "OldPass123!",
  "newPassword": "NewPass123!",
  "confirmNewPassword": "NewPass123!"
}
```
**Authorization**: Authenticated user  
**Response**: `204 No Content`

**Password Requirements:**
- Minimum 8 characters
- At least 1 uppercase letter
- At least 1 lowercase letter
- At least 1 number
- At least 1 special character

---

### 4. List All Users (Paginated)
```http
GET /api/v1/users?pageNumber=1&pageSize=20&includeInactive=false
```
**Authorization**: Manager or Admin  
**Response**: `200 OK` with PagedUsersResponse

**Query Parameters:**
- `pageNumber` (default: 1)
- `pageSize` (default: 20)
- `includeInactive` (default: false)

---

### 5. Search Users
```http
GET /api/v1/users/search?searchTerm=john&role=User&isActive=true&pageNumber=1&pageSize=20
```
**Authorization**: Manager or Admin  
**Response**: `200 OK` with PagedUsersResponse

**Query Parameters:**
- `searchTerm` - Search in name/email
- `role` - Filter by role (Admin, Manager, User)
- `isActive` - Filter by status (true/false)
- `pageNumber` (default: 1)
- `pageSize` (default: 20)

---

### 6. Get User By ID
```http
GET /api/v1/users/{userId}
```
**Authorization**: Admin only  
**Response**: `200 OK` with UserResponse

---

### 7. Update User (Admin)
```http
PUT /api/v1/users/{userId}
Content-Type: application/json

{
  "firstName": "Jane",
  "lastName": "Smith"
}
```
**Authorization**: Admin only  
**Response**: `200 OK` with updated UserResponse

---

### 8. Change User Role
```http
PUT /api/v1/users/{userId}/role
Content-Type: application/json

{
  "role": "Manager"
}
```
**Authorization**: Admin only  
**Response**: `204 No Content`

**Valid Roles:** `Admin`, `Manager`, `User`

---

### 9. Deactivate User
```http
POST /api/v1/users/{userId}/deactivate
Content-Type: application/json

{
  "reason": "Policy violation"
}
```
**Authorization**: Admin only  
**Response**: `204 No Content`

**Note**: Cannot deactivate the last admin in the system.

---

### 10. Activate User
```http
POST /api/v1/users/{userId}/activate
```
**Authorization**: Admin only  
**Response**: `204 No Content`

---

## Response Models

### UserResponse
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "role": "User",
  "isActive": true,
  "deactivatedAt": null,
  "createdAt": "2026-02-01T10:00:00Z",
  "updatedAt": "2026-02-02T15:30:00Z"
}
```

### PagedUsersResponse
```json
{
  "items": [
    { /* UserResponse objects */ }
  ],
  "totalCount": 50,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 3,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

### ErrorResponse
```json
{
  "message": "Error description"
}
```

---

## Authorization Matrix

| Endpoint | User | Manager | Admin |
|----------|------|---------|-------|
| GET /me | ✅ | ✅ | ✅ |
| PUT /me | ✅ | ✅ | ✅ |
| PUT /me/password | ✅ | ✅ | ✅ |
| GET /users | ❌ | ✅ | ✅ |
| GET /users/search | ❌ | ✅ | ✅ |
| GET /users/{id} | ❌ | ❌ | ✅ |
| PUT /users/{id} | ❌ | ❌ | ✅ |
| PUT /users/{id}/role | ❌ | ❌ | ✅ |
| POST /users/{id}/deactivate | ❌ | ❌ | ✅ |
| POST /users/{id}/activate | ❌ | ❌ | ✅ |

---

## HTTP Status Codes

- `200 OK` - Success with response body
- `204 No Content` - Success without response body
- `400 Bad Request` - Validation error or business rule violation
- `401 Unauthorized` - Missing or invalid authentication token
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found

---

## Common Error Messages

- `"User not found"` - User ID doesn't exist
- `"Current password is incorrect"` - Password verification failed
- `"New password and confirmation do not match"` - Password mismatch
- `"User already has this role"` - Role is already assigned
- `"Cannot deactivate the last admin"` - Business rule violation
- `"User is already deactivated"` - Already inactive
- `"User is already active"` - Already active
- `"Invalid role specified"` - Role must be Admin, Manager, or User

---

## Testing with cURL

### Get Current User
```bash
curl -X GET "https://localhost:5001/api/v1/users/me" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Update Profile
```bash
curl -X PUT "https://localhost:5001/api/v1/users/me" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Doe"}'
```

### Search Users (Admin)
```bash
curl -X GET "https://localhost:5001/api/v1/users/search?searchTerm=john&pageNumber=1&pageSize=20" \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

---

## Rate Limiting
Currently no rate limiting implemented. Consider adding for production.

## Pagination Best Practices
- Default page size: 20
- Maximum page size: 100 (recommended)
- Always include totalCount for UI pagination

---

**Last Updated**: February 2, 2026
