# Authentication API Documentation

## Overview

The Authentication API provides secure user authentication and authorization using JWT (JSON Web Tokens) with refresh token rotation. This API follows RESTful principles and implements industry-standard security practices.

**Base URL**: `/api/v1/auth`

**Authentication Method**: JWT Bearer Token (for protected endpoints)

**Token Expiration**:
- Access Token: 15 minutes
- Refresh Token: 7 days

---

## Table of Contents

1. [Register](#1-register-new-user)
2. [Login](#2-login)
3. [Refresh Token](#3-refresh-token)
4. [Logout](#4-logout)
5. [Get Current User](#5-get-current-user)
6. [Error Codes](#error-codes)
7. [Security Considerations](#security-considerations)

---

## 1. Register New User

Creates a new user account with email and password authentication.

### Endpoint
```
POST /api/v1/auth/register
```

### Authentication
None required (public endpoint)

### Request Body
```json
{
  "email": "john.doe@example.com",
  "password": "SecureP@ssw0rd!",
  "firstName": "John",
  "lastName": "Doe"
}
```

### Request Parameters

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| email | string | Yes | Valid email address (unique) |
| password | string | Yes | Password meeting security requirements |
| firstName | string | Yes | User's first name |
| lastName | string | Yes | User's last name |

### Password Requirements
- Minimum 8 characters
- At least one uppercase letter (A-Z)
- At least one lowercase letter (a-z)
- At least one digit (0-9)
- At least one special character (!@#$%^&*()_+-=[]{}|;:,.<>?)

### Success Response

**Status Code**: `201 Created`

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI3NDk4MzJkYi0xYzQ2LTRmYjctOGE3My1mZTU0YzZkOTg3YjEiLCJlbWFpbCI6ImpvaG4uZG9lQGV4YW1wbGUuY29tIiwicm9sZSI6IlVzZXIiLCJuYmYiOjE3Mzg1MjgwMDAsImV4cCI6MTczODUyODkwMCwiaWF0IjoxNzM4NTI4MDAwfQ.xyz123...",
  "refreshToken": "a5f8e3d9c2b1a4f6e8d7c9b2a1f3e5d8",
  "expiresIn": 900,
  "user": {
    "id": "749832db-1c46-4fb7-8a73-fe54c6d987b1",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

### Response Fields

| Field | Type | Description |
|-------|------|-------------|
| accessToken | string | JWT access token for API authentication |
| refreshToken | string | Refresh token for obtaining new access tokens |
| expiresIn | integer | Access token expiration time in seconds (900 = 15 minutes) |
| user | object | User profile information |
| user.id | string (GUID) | Unique user identifier |
| user.email | string | User's email address |
| user.firstName | string | User's first name |
| user.lastName | string | User's last name |
| user.role | string | User role (User, Admin, Manager) |

### Error Responses

**Status Code**: `400 Bad Request`

```json
{
  "message": "Email is already in use",
  "path": "/api/v1/auth/register"
}
```

**Common Error Messages**:
- "Email is already in use"
- "Password does not meet security requirements"
- "Email format is invalid"
- "First name is required"
- "Last name is required"

### Business Rules
1. Email addresses must be unique across all users
2. Email format validation follows RFC 5322 standard
3. New users are assigned the "User" role by default
4. Passwords are hashed using BCrypt with cost factor 12
5. User account is immediately active upon registration

### cURL Example

```bash
curl -X POST https://api.example.com/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecureP@ssw0rd!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

---

## 2. Login

Authenticates a user with email and password, returning access and refresh tokens.

### Endpoint
```
POST /api/v1/auth/login
```

### Authentication
None required (public endpoint)

### Request Body
```json
{
  "email": "john.doe@example.com",
  "password": "SecureP@ssw0rd!"
}
```

### Request Parameters

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| email | string | Yes | User's registered email address |
| password | string | Yes | User's password |

### Success Response

**Status Code**: `200 OK`

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI3NDk4MzJkYi0xYzQ2LTRmYjctOGE3My1mZTU0YzZkOTg3YjEiLCJlbWFpbCI6ImpvaG4uZG9lQGV4YW1wbGUuY29tIiwicm9sZSI6IlVzZXIiLCJuYmYiOjE3Mzg1MjgwMDAsImV4cCI6MTczODUyODkwMCwiaWF0IjoxNzM4NTI4MDAwfQ.xyz123...",
  "refreshToken": "b6g9f4e0d3c2b5g7f9e8d0c3b2g4f6e9",
  "expiresIn": 900,
  "user": {
    "id": "749832db-1c46-4fb7-8a73-fe54c6d987b1",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

### Error Responses

**Status Code**: `401 Unauthorized`

**Invalid Credentials**:
```json
{
  "message": "Invalid email or password",
  "path": "/api/v1/auth/login"
}
```

**Account Locked**:
```json
{
  "message": "Account is locked due to too many failed login attempts. Try again after 30 minutes",
  "path": "/api/v1/auth/login"
}
```

**User Not Found**:
```json
{
  "message": "Invalid email or password",
  "path": "/api/v1/auth/login"
}
```

### Business Rules
1. **Account Lockout**: After 5 consecutive failed login attempts, the account is locked for 30 minutes
2. **Failed Attempt Counter**: Increments with each failed login, resets to 0 on successful login
3. **Time-Based Unlock**: Account automatically unlocks after 30 minutes from the lockout time
4. **Password Verification**: Uses BCrypt for secure password comparison
5. **Token Rotation**: Each login generates a new refresh token; previous refresh tokens remain valid until expiration
6. **Case Sensitivity**: Email comparison is case-insensitive

### Security Features
- Generic error message for invalid credentials (prevents user enumeration)
- Automatic account lockout after repeated failed attempts
- Secure password comparison using constant-time algorithm (BCrypt)
- Failed login attempts are tracked per user

### cURL Example

```bash
curl -X POST https://api.example.com/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecureP@ssw0rd!"
  }'
```

---

## 3. Refresh Token

Obtains a new access token using a valid refresh token. This implements token rotation where each refresh returns a new access token and a new refresh token, invalidating the old refresh token.

### Endpoint
```
POST /api/v1/auth/refresh
```

### Authentication
None required (uses refresh token in request body)

### Request Body
```json
{
  "refreshToken": "b6g9f4e0d3c2b5g7f9e8d0c3b2g4f6e9"
}
```

### Request Parameters

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| refreshToken | string | Yes | Valid refresh token from login or previous refresh |

### Success Response

**Status Code**: `200 OK`

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI3NDk4MzJkYi0xYzQ2LTRmYjctOGE3My1mZTU0YzZkOTg3YjEiLCJlbWFpbCI6ImpvaG4uZG9lQGV4YW1wbGUuY29tIiwicm9sZSI6IlVzZXIiLCJuYmYiOjE3Mzg1MjkwMDAsImV4cCI6MTczODUyOTkwMCwiaWF0IjoxNzM4NTI5MDAwfQ.abc456...",
  "refreshToken": "c7h0g5f1e4d3c6h8g0f9e1d4c3h5g7f0",
  "expiresIn": 900,
  "user": {
    "id": "749832db-1c46-4fb7-8a73-fe54c6d987b1",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

### Error Responses

**Status Code**: `401 Unauthorized`

**Invalid Token**:
```json
{
  "message": "Invalid refresh token",
  "path": "/api/v1/auth/refresh"
}
```

**Expired Token**:
```json
{
  "message": "Refresh token has expired",
  "path": "/api/v1/auth/refresh"
}
```

**Revoked Token**:
```json
{
  "message": "Refresh token has been revoked",
  "path": "/api/v1/auth/refresh"
}
```

### Business Rules
1. **Token Rotation**: Each successful refresh generates a new access token AND a new refresh token
2. **Old Token Revocation**: The old refresh token is revoked (marked as used) immediately after a successful refresh
3. **Single Use**: Refresh tokens can only be used once
4. **Expiration Check**: Refresh tokens expire after 7 days from creation
5. **Revocation Check**: Tokens that have been manually revoked (via logout) cannot be used
6. **User Validation**: The user associated with the refresh token must still exist and be active

### Token Rotation Flow
1. Client sends refresh token
2. Server validates token (exists, not expired, not revoked)
3. Server generates new access token and new refresh token
4. Server marks old refresh token as revoked
5. Server returns new tokens to client
6. Client stores new tokens and discards old ones

### Security Features
- **Automatic Token Rotation**: Prevents token replay attacks
- **One-Time Use**: Each refresh token can only be used once
- **Theft Detection**: If an old token is reused, it indicates potential token theft
- **Limited Lifetime**: 7-day expiration reduces attack window

### cURL Example

```bash
curl -X POST https://api.example.com/api/v1/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "b6g9f4e0d3c2b5g7f9e8d0c3b2g4f6e9"
  }'
```

---

## 4. Logout

Revokes a refresh token, effectively logging the user out. The access token remains valid until its natural expiration (15 minutes).

### Endpoint
```
POST /api/v1/auth/logout
```

### Authentication
None required (uses refresh token in request body)

### Request Body
```json
{
  "refreshToken": "c7h0g5f1e4d3c6h8g0f9e1d4c3h5g7f0"
}
```

### Request Parameters

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| refreshToken | string | Yes | Refresh token to revoke |

### Success Response

**Status Code**: `204 No Content`

No response body.

### Error Responses

**Status Code**: `400 Bad Request`

**Invalid Token**:
```json
{
  "message": "Invalid refresh token",
  "path": "/api/v1/auth/logout"
}
```

**Already Revoked**:
```json
{
  "message": "Refresh token has already been revoked",
  "path": "/api/v1/auth/logout"
}
```

### Business Rules
1. **Refresh Token Revocation**: Marks the refresh token as revoked, preventing future use
2. **Access Token**: The current access token remains valid until its expiration (15 minutes)
3. **Idempotency**: Attempting to revoke an already revoked token returns an error
4. **No Authentication Required**: Can be called with just the refresh token (no access token needed)
5. **Multiple Sessions**: Only revokes the specific refresh token provided, not all tokens for the user

### Security Considerations
- **Access Token Validity**: The access token remains valid for up to 15 minutes after logout
  - For immediate revocation, implement an access token blacklist (not included in this version)
  - Client should discard the access token immediately
- **Best Practice**: Client applications should:
  1. Call logout endpoint with refresh token
  2. Immediately discard both access token and refresh token from local storage
  3. Redirect user to login page

### cURL Example

```bash
curl -X POST https://api.example.com/api/v1/auth/logout \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "c7h0g5f1e4d3c6h8g0f9e1d4c3h5g7f0"
  }'
```

---

## 5. Get Current User

Retrieves the profile information of the currently authenticated user.

### Endpoint
```
GET /api/v1/auth/me
```

### Authentication
**Required**: Bearer Token (JWT access token)

### Request Headers
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Request Body
None (GET request)

### Success Response

**Status Code**: `200 OK`

```json
{
  "id": "749832db-1c46-4fb7-8a73-fe54c6d987b1",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "role": "User"
}
```

### Response Fields

| Field | Type | Description |
|-------|------|-------------|
| id | string (GUID) | Unique user identifier |
| email | string | User's email address |
| firstName | string | User's first name |
| lastName | string | User's last name |
| role | string | User role (User, Admin, Manager) |

### Error Responses

**Status Code**: `401 Unauthorized`

**No Token Provided**:
```json
{
  "message": "Authorization header is missing",
  "path": "/api/v1/auth/me"
}
```

**Invalid or Expired Token**:
```json
{
  "message": "Invalid or expired token",
  "path": "/api/v1/auth/me"
}
```

**Status Code**: `404 Not Found`

**User Not Found** (rare case where user was deleted after token issued):
```json
{
  "message": "User not found",
  "path": "/api/v1/auth/me"
}
```

### Business Rules
1. **Token Validation**: Requires valid, non-expired JWT access token
2. **User Extraction**: User ID is extracted from the JWT "sub" (subject) claim
3. **Real-Time Data**: Returns current user data from database (not from token)
4. **No Caching**: User profile is fetched fresh on each request

### Use Cases
- Display user profile information in UI
- Verify user is still authenticated
- Check current user's role and permissions
- Get user details after token refresh

### cURL Example

```bash
curl -X GET https://api.example.com/api/v1/auth/me \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

---

## Error Codes

### HTTP Status Codes

| Status Code | Description | When It Occurs |
|-------------|-------------|----------------|
| 200 OK | Request successful | Login, Refresh Token, Get Current User (successful) |
| 201 Created | Resource created successfully | Register (successful) |
| 204 No Content | Request successful, no content to return | Logout (successful) |
| 400 Bad Request | Invalid request data | Validation errors, invalid input |
| 401 Unauthorized | Authentication failed | Invalid credentials, expired token, account locked |
| 404 Not Found | Resource not found | User not found (rare) |
| 500 Internal Server Error | Server error | Unexpected server errors |

### Error Response Format

All error responses follow this consistent format:

```json
{
  "message": "Descriptive error message",
  "path": "/api/v1/auth/endpoint"
}
```

### Common Error Messages

| Error Message | Status Code | Cause | Solution |
|---------------|-------------|-------|----------|
| "Email is already in use" | 400 | Email already registered | Use a different email or login instead |
| "Password does not meet security requirements" | 400 | Weak password | Use password meeting all requirements |
| "Invalid email or password" | 401 | Wrong credentials | Check email and password |
| "Account is locked due to too many failed login attempts" | 401 | 5+ failed logins | Wait 30 minutes or contact support |
| "Invalid refresh token" | 401 | Token not found or invalid | Login again to get new tokens |
| "Refresh token has expired" | 401 | Token older than 7 days | Login again to get new tokens |
| "Refresh token has been revoked" | 401 | Token was logged out | Login again to get new tokens |
| "Invalid or expired token" | 401 | Access token invalid/expired | Use refresh token to get new access token |
| "Authorization header is missing" | 401 | No token in request | Include Bearer token in Authorization header |

---

## Security Considerations

### Password Security
- **Hashing Algorithm**: BCrypt with cost factor 12
- **Salt**: Automatically generated per password
- **Validation**: Strong password requirements enforced
- **Storage**: Only hashed passwords are stored, never plain text

### Token Security
- **Algorithm**: HMAC SHA-256 (HS256)
- **Secret Key**: Strong, randomly generated secret stored securely
- **Access Token Lifetime**: 15 minutes (short-lived to limit exposure)
- **Refresh Token Lifetime**: 7 days (long-lived but securely stored)
- **Token Rotation**: Refresh tokens are rotated on each use
- **Single Use**: Each refresh token can only be used once

### Account Protection
- **Failed Login Tracking**: Counts failed attempts per user
- **Account Lockout**: Automatic lockout after 5 failed attempts
- **Lockout Duration**: 30 minutes (time-based, automatic unlock)
- **Generic Error Messages**: Prevents user enumeration attacks

### Transport Security
- **HTTPS Required**: All authentication endpoints should use HTTPS in production
- **Secure Headers**: Implement security headers (HSTS, CSP, etc.)
- **CORS Configuration**: Restrict allowed origins in production

### Token Storage Best Practices
- **Access Token**: Store in memory or secure HttpOnly cookie
- **Refresh Token**: Store in secure HttpOnly cookie or encrypted local storage
- **Never**: Store tokens in plain text local storage for production apps
- **Transmission**: Always send tokens over HTTPS only

### Additional Recommendations
1. **Rate Limiting**: Implement rate limiting on authentication endpoints
2. **Logging**: Log all authentication events (success and failures)
3. **Monitoring**: Monitor for suspicious patterns (multiple failed logins, etc.)
4. **Token Blacklist**: Consider implementing access token blacklist for immediate revocation
5. **Multi-Factor Authentication**: Consider adding 2FA for enhanced security
6. **Session Management**: Implement ability to view and revoke all active sessions

---

## Authentication Flow Diagrams

### Registration Flow
```
Client                          Server
  |                               |
  |-- POST /api/v1/auth/register ->|
  |    (email, password, name)    |
  |                               |
  |                               |-- Validate Input
  |                               |-- Check Email Uniqueness
  |                               |-- Hash Password (BCrypt)
  |                               |-- Create User (Role: User)
  |                               |-- Generate JWT Access Token
  |                               |-- Generate Refresh Token
  |                               |-- Store Refresh Token
  |                               |
  |<-- 201 Created ---------------|
  |    (accessToken, refreshToken, user)
```

### Login Flow
```
Client                          Server
  |                               |
  |-- POST /api/v1/auth/login --->|
  |    (email, password)          |
  |                               |
  |                               |-- Find User by Email
  |                               |-- Check Account Lock Status
  |                               |-- Verify Password (BCrypt)
  |                               |-- Reset Failed Attempts
  |                               |-- Generate JWT Access Token
  |                               |-- Generate Refresh Token
  |                               |-- Store Refresh Token
  |                               |
  |<-- 200 OK --------------------|
  |    (accessToken, refreshToken, user)
```

### Token Refresh Flow
```
Client                          Server
  |                               |
  |-- POST /api/v1/auth/refresh ->|
  |    (refreshToken)             |
  |                               |
  |                               |-- Validate Refresh Token
  |                               |-- Check Expiration
  |                               |-- Check Revocation Status
  |                               |-- Get User
  |                               |-- Generate New JWT Access Token
  |                               |-- Generate New Refresh Token
  |                               |-- Revoke Old Refresh Token
  |                               |-- Store New Refresh Token
  |                               |
  |<-- 200 OK --------------------|
  |    (new accessToken, new refreshToken, user)
```

---

## Complete Usage Example

### Step 1: Register
```bash
curl -X POST https://api.example.com/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "jane.smith@example.com",
    "password": "MySecureP@ssw0rd!",
    "firstName": "Jane",
    "lastName": "Smith"
  }'
```

**Response**:
```json
{
  "accessToken": "eyJ...[ACCESS_TOKEN]",
  "refreshToken": "abc123...[REFRESH_TOKEN]",
  "expiresIn": 900,
  "user": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "jane.smith@example.com",
    "firstName": "Jane",
    "lastName": "Smith",
    "role": "User"
  }
}
```

### Step 2: Make Authenticated Request
```bash
curl -X GET https://api.example.com/api/v1/auth/me \
  -H "Authorization: Bearer eyJ...[ACCESS_TOKEN]"
```

### Step 3: Refresh Token (before access token expires)
```bash
curl -X POST https://api.example.com/api/v1/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "abc123...[REFRESH_TOKEN]"
  }'
```

### Step 4: Logout
```bash
curl -X POST https://api.example.com/api/v1/auth/logout \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "xyz789...[NEW_REFRESH_TOKEN]"
  }'
```

---

## Rate Limiting Recommendations

For production deployments, implement the following rate limits:

| Endpoint | Rate Limit | Window | Purpose |
|----------|------------|--------|---------|
| `/auth/register` | 5 requests | 1 hour | Prevent automated account creation |
| `/auth/login` | 10 requests | 5 minutes | Prevent brute force attacks |
| `/auth/refresh` | 20 requests | 1 hour | Prevent token abuse |
| `/auth/logout` | 10 requests | 5 minutes | Normal rate limiting |
| `/auth/me` | 100 requests | 1 minute | Normal rate limiting |

---

## Versioning

**Current Version**: v1

This API follows semantic versioning. Breaking changes will result in a new major version (v2, v3, etc.) with a new base path.

**Version Path**: `/api/v1/auth/`

---

## Support

For questions or issues:
- Technical Documentation: See [Authentication Architecture](../architecture/authentication-architecture.md)
- User Guide: See [Authentication User Guide](../guides/authentication-guide.md)
- API Issues: Contact API support team

---

**Last Updated**: February 2, 2026  
**API Version**: 1.0  
**Document Version**: 1.0
