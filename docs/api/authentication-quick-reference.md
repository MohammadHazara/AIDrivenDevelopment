# Authentication Quick Reference

A condensed reference guide for the Meeting Room Booking API authentication system.

---

## Endpoints Summary

| Method | Endpoint | Auth Required | Purpose |
|--------|----------|---------------|---------|
| POST | `/api/v1/auth/register` | No | Create new account |
| POST | `/api/v1/auth/login` | No | Authenticate user |
| POST | `/api/v1/auth/refresh` | No | Renew access token |
| POST | `/api/v1/auth/logout` | No | Revoke refresh token |
| GET | `/api/v1/auth/me` | Yes | Get user profile |

---

## Token Lifetimes

| Token Type | Lifetime | Storage |
|------------|----------|---------|
| Access Token | 15 minutes | Memory or secure cookie |
| Refresh Token | 7 days | HttpOnly cookie (recommended) |

---

## Request Examples

### Register
```bash
POST /api/v1/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecureP@ss123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

### Login
```bash
POST /api/v1/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecureP@ss123!"
}
```

### Refresh Token
```bash
POST /api/v1/auth/refresh
Content-Type: application/json

{
  "refreshToken": "your-refresh-token-here"
}
```

### Get Current User
```bash
GET /api/v1/auth/me
Authorization: Bearer <access-token>
```

### Logout
```bash
POST /api/v1/auth/logout
Content-Type: application/json

{
  "refreshToken": "your-refresh-token-here"
}
```

---

## Response Format

### Success Response (Register/Login/Refresh)
```json
{
  "accessToken": "eyJhbGci...",
  "refreshToken": "a5f8e3d9...",
  "expiresIn": 900,
  "user": {
    "id": "guid",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

### Error Response
```json
{
  "message": "Error message",
  "path": "/api/v1/auth/endpoint"
}
```

---

## Status Codes

| Code | Meaning | Common Scenarios |
|------|---------|------------------|
| 200 | OK | Login, refresh, get user successful |
| 201 | Created | Registration successful |
| 204 | No Content | Logout successful |
| 400 | Bad Request | Invalid input, validation errors |
| 401 | Unauthorized | Invalid credentials, expired token, locked account |
| 500 | Server Error | Internal server error |

---

## Password Requirements

✅ **Required**:
- Minimum 8 characters
- At least one uppercase letter (A-Z)
- At least one lowercase letter (a-z)
- At least one digit (0-9)
- At least one special character (!@#$%^&*...)

Example: `SecureP@ssw0rd!`, `MyP@ss2024`, `C0mpl3x!Pass`

---

## Account Lockout

- **Threshold**: 5 failed login attempts
- **Duration**: 30 minutes
- **Unlock**: Automatic (time-based)
- **Reset**: Successful login resets counter

---

## Common Errors

| Error Message | Status | Solution |
|---------------|--------|----------|
| "Email is already in use" | 400 | Use different email or login |
| "Password does not meet security requirements" | 400 | Use stronger password |
| "Invalid email or password" | 401 | Check credentials |
| "Account is locked..." | 401 | Wait 30 minutes |
| "Invalid refresh token" | 401 | Login again |
| "Refresh token has expired" | 401 | Login again (7 days passed) |
| "Refresh token has been revoked" | 401 | Token already used or logged out |

---

## Authentication Flow

```
1. Register/Login
   ↓
2. Store tokens
   - Access Token → Memory
   - Refresh Token → Secure storage
   ↓
3. Make API calls
   - Header: Authorization: Bearer <access-token>
   ↓
4. On 401 error
   - Call /refresh with refresh token
   - Get new tokens
   - Retry request
   ↓
5. Logout
   - Call /logout with refresh token
   - Clear all stored tokens
```

---

## Security Best Practices

### ✅ Do
- Use HTTPS in production
- Store refresh token in HttpOnly cookie
- Clear tokens on logout
- Refresh token before expiration (proactive)
- Validate all responses

### ❌ Don't
- Store tokens in URL parameters
- Log tokens to console
- Send tokens in query strings
- Store tokens in plain localStorage (production)
- Ignore 401 errors

---

## JavaScript Quick Start

```javascript
// Register
const response = await fetch('/api/v1/auth/register', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    email: 'user@example.com',
    password: 'SecureP@ss!',
    firstName: 'John',
    lastName: 'Doe'
  })
});
const data = await response.json();

// Store tokens
localStorage.setItem('refreshToken', data.refreshToken);
let accessToken = data.accessToken;

// Make authenticated request
const user = await fetch('/api/v1/auth/me', {
  headers: { 'Authorization': `Bearer ${accessToken}` }
}).then(r => r.json());

// Refresh token
const refreshData = await fetch('/api/v1/auth/refresh', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ 
    refreshToken: localStorage.getItem('refreshToken') 
  })
}).then(r => r.json());

accessToken = refreshData.accessToken;
localStorage.setItem('refreshToken', refreshData.refreshToken);

// Logout
await fetch('/api/v1/auth/logout', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ 
    refreshToken: localStorage.getItem('refreshToken') 
  })
});
localStorage.removeItem('refreshToken');
```

---

## C# Quick Start

```csharp
using System.Net.Http.Json;

var client = new HttpClient { BaseAddress = new Uri("https://api.example.com") };

// Register
var registerRequest = new {
    Email = "user@example.com",
    Password = "SecureP@ss!",
    FirstName = "John",
    LastName = "Doe"
};
var response = await client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);
var data = await response.Content.ReadFromJsonAsync<AuthResponse>();

// Make authenticated request
client.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", data.AccessToken);
var user = await client.GetFromJsonAsync<UserResponse>("/api/v1/auth/me");

// Refresh token
var refreshRequest = new { RefreshToken = data.RefreshToken };
var refreshResponse = await client.PostAsJsonAsync("/api/v1/auth/refresh", refreshRequest);
var refreshData = await refreshResponse.Content.ReadFromJsonAsync<AuthResponse>();

// Logout
var logoutRequest = new { RefreshToken = data.RefreshToken };
await client.PostAsJsonAsync("/api/v1/auth/logout", logoutRequest);
```

---

## Troubleshooting

### Access token expired
→ Use refresh token to get new access token

### Refresh token expired (7 days)
→ User must login again

### Account locked
→ Wait 30 minutes for automatic unlock

### 401 on every request
→ Check Authorization header format: `Bearer <token>`

### Token refresh loop
→ Don't retry refresh endpoint on 401, redirect to login

---

## Additional Resources

- **Full API Documentation**: [authentication-api.md](authentication-api.md)
- **Architecture Details**: [authentication-architecture.md](../architecture/authentication-architecture.md)
- **User Guide**: [authentication-guide.md](authentication-guide.md)
- **Main README**: [README.md](../../README.md)

---

**Version**: 1.0  
**Last Updated**: February 2, 2026
