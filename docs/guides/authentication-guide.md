# Authentication User Guide

## Table of Contents

1. [Getting Started](#getting-started)
2. [Registration](#registration)
3. [Login](#login)
4. [Using Access Tokens](#using-access-tokens)
5. [Token Refresh](#token-refresh)
6. [Logout](#logout)
7. [Error Handling](#error-handling)
8. [Best Practices](#best-practices)
9. [Security Guidelines](#security-guidelines)
10. [Troubleshooting](#troubleshooting)
11. [Code Examples](#code-examples)

---

## Getting Started

The Meeting Room Booking API uses JWT (JSON Web Token) authentication with refresh tokens. This guide will help you integrate authentication into your application.

### Base URL
```
https://api.example.com/api/v1/auth
```

### Authentication Flow Overview

```
1. Register or Login
   └─> Receive Access Token (15 min) + Refresh Token (7 days)

2. Make API Requests
   └─> Include Access Token in Authorization header

3. When Access Token Expires
   └─> Use Refresh Token to get new Access Token

4. Logout
   └─> Revoke Refresh Token
```

### Token Types

| Token Type | Lifetime | Purpose | Storage |
|------------|----------|---------|---------|
| **Access Token** | 15 minutes | API authentication | Memory or secure cookie |
| **Refresh Token** | 7 days | Get new access tokens | Secure HttpOnly cookie or encrypted storage |

---

## Registration

### Create a New Account

**Endpoint**: `POST /api/v1/auth/register`

**Request**:
```http
POST /api/v1/auth/register HTTP/1.1
Host: api.example.com
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "SecureP@ssw0rd!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response** (201 Created):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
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

### Password Requirements

Your password must meet these requirements:
- ✅ Minimum 8 characters
- ✅ At least one uppercase letter (A-Z)
- ✅ At least one lowercase letter (a-z)
- ✅ At least one digit (0-9)
- ✅ At least one special character (!@#$%^&*()_+-=[]{}|;:,.<>?)

**Valid Examples**:
- `SecureP@ssw0rd!`
- `MyP@ssw0rd2024`
- `C0mpl3x!Pass`

**Invalid Examples**:
- ❌ `password` (no uppercase, no digit, no special char)
- ❌ `Password123` (no special character)
- ❌ `Pass!` (too short, no digit)

### Common Registration Errors

| Error Message | Cause | Solution |
|---------------|-------|----------|
| "Email is already in use" | Email already registered | Use a different email or login instead |
| "Password does not meet security requirements" | Weak password | Use a stronger password meeting all requirements |
| "Email format is invalid" | Invalid email format | Use a valid email address |
| "First name is required" | Missing first name | Provide a first name |

---

## Login

### Authenticate with Email and Password

**Endpoint**: `POST /api/v1/auth/login`

**Request**:
```http
POST /api/v1/auth/login HTTP/1.1
Host: api.example.com
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "SecureP@ssw0rd!"
}
```

**Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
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

### What to Do After Login

1. **Store Tokens Securely**:
   ```javascript
   // Store access token in memory
   let accessToken = response.accessToken;
   
   // Store refresh token in secure HttpOnly cookie (recommended)
   // OR encrypted localStorage (less secure but acceptable for SPAs)
   localStorage.setItem('refreshToken', response.refreshToken);
   ```

2. **Save Token Expiration**:
   ```javascript
   // Calculate expiration time
   const expiresAt = Date.now() + (response.expiresIn * 1000);
   sessionStorage.setItem('tokenExpiry', expiresAt.toString());
   ```

3. **Store User Information**:
   ```javascript
   localStorage.setItem('user', JSON.stringify(response.user));
   ```

### Account Lockout

For security, accounts are automatically locked after **5 failed login attempts**.

**Lockout Details**:
- **Duration**: 30 minutes
- **Unlock**: Automatic (no action required)
- **Error Message**: "Account is locked due to too many failed login attempts. Try again after 30 minutes"

**What to Do**:
1. Wait 30 minutes
2. Try logging in again
3. If you forgot your password, contact support

---

## Using Access Tokens

### Making Authenticated Requests

Include the access token in the `Authorization` header with every API request:

**Request Format**:
```http
GET /api/v1/auth/me HTTP/1.1
Host: api.example.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Code Examples

#### JavaScript (Fetch API)
```javascript
const accessToken = getAccessToken(); // Your token storage function

fetch('https://api.example.com/api/v1/auth/me', {
  method: 'GET',
  headers: {
    'Authorization': `Bearer ${accessToken}`,
    'Content-Type': 'application/json'
  }
})
.then(response => {
  if (response.status === 401) {
    // Token expired, refresh it
    return refreshAccessToken();
  }
  return response.json();
})
.then(data => console.log(data));
```

#### C# (HttpClient)
```csharp
using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", accessToken);

var response = await httpClient.GetAsync("https://api.example.com/api/v1/auth/me");

if (response.StatusCode == HttpStatusCode.Unauthorized)
{
    // Token expired, refresh it
    await RefreshAccessToken();
}
```

#### Python (requests)
```python
import requests

headers = {
    'Authorization': f'Bearer {access_token}',
    'Content-Type': 'application/json'
}

response = requests.get('https://api.example.com/api/v1/auth/me', headers=headers)

if response.status_code == 401:
    # Token expired, refresh it
    refresh_access_token()
```

#### cURL
```bash
curl -X GET https://api.example.com/api/v1/auth/me \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

---

## Token Refresh

### Why Refresh Tokens?

Access tokens expire after **15 minutes** for security. Instead of making users login again, use the refresh token to get a new access token.

### When to Refresh

**Proactive Refresh** (Recommended):
```javascript
// Check if token will expire in the next 2 minutes
function shouldRefreshToken() {
  const expiresAt = parseInt(sessionStorage.getItem('tokenExpiry'));
  const now = Date.now();
  const timeUntilExpiry = expiresAt - now;
  
  // Refresh if less than 2 minutes remaining
  return timeUntilExpiry < 120000; // 2 minutes in milliseconds
}
```

**Reactive Refresh** (After 401 Error):
```javascript
// Refresh when API returns 401 Unauthorized
if (response.status === 401) {
  await refreshAccessToken();
  // Retry the original request
}
```

### Refresh Token Request

**Endpoint**: `POST /api/v1/auth/refresh`

**Request**:
```http
POST /api/v1/auth/refresh HTTP/1.1
Host: api.example.com
Content-Type: application/json

{
  "refreshToken": "b6g9f4e0d3c2b5g7f9e8d0c3b2g4f6e9"
}
```

**Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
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

### Important: Token Rotation

🔄 **Each refresh returns a NEW refresh token and invalidates the old one.**

**You must**:
1. Store the new access token
2. Store the new refresh token (discard the old one)
3. Update the expiration time

```javascript
async function refreshAccessToken() {
  const oldRefreshToken = localStorage.getItem('refreshToken');
  
  const response = await fetch('https://api.example.com/api/v1/auth/refresh', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken: oldRefreshToken })
  });
  
  if (!response.ok) {
    // Refresh token expired or invalid, redirect to login
    redirectToLogin();
    return;
  }
  
  const data = await response.json();
  
  // Store new tokens
  accessToken = data.accessToken;
  localStorage.setItem('refreshToken', data.refreshToken);
  
  // Update expiration time
  const expiresAt = Date.now() + (data.expiresIn * 1000);
  sessionStorage.setItem('tokenExpiry', expiresAt.toString());
}
```

### Refresh Token Errors

| Error Message | Cause | Solution |
|---------------|-------|----------|
| "Invalid refresh token" | Token not found or malformed | Login again |
| "Refresh token has expired" | Token older than 7 days | Login again |
| "Refresh token has been revoked" | Token was already used or logged out | Login again |

---

## Logout

### Revoke Your Session

**Endpoint**: `POST /api/v1/auth/logout`

**Request**:
```http
POST /api/v1/auth/logout HTTP/1.1
Host: api.example.com
Content-Type: application/json

{
  "refreshToken": "c7h0g5f1e4d3c6h8g0f9e1d4c3h5g7f0"
}
```

**Response** (204 No Content):
```
(Empty response body)
```

### Complete Logout Process

```javascript
async function logout() {
  const refreshToken = localStorage.getItem('refreshToken');
  
  // 1. Call logout endpoint to revoke refresh token
  try {
    await fetch('https://api.example.com/api/v1/auth/logout', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken })
    });
  } catch (error) {
    console.error('Logout error:', error);
  }
  
  // 2. Clear all stored tokens and user data
  localStorage.removeItem('refreshToken');
  localStorage.removeItem('user');
  sessionStorage.removeItem('tokenExpiry');
  accessToken = null;
  
  // 3. Redirect to login page
  window.location.href = '/login';
}
```

### Important Notes

⚠️ **The access token remains valid for up to 15 minutes after logout.**

**Best Practice**:
- Clear the access token from memory immediately
- Redirect user to login page
- For sensitive applications, consider implementing an access token blacklist

---

## Error Handling

### Common HTTP Status Codes

| Status Code | Meaning | When It Occurs |
|-------------|---------|----------------|
| 200 OK | Success | Login, refresh, get user (successful) |
| 201 Created | Resource created | Registration successful |
| 204 No Content | Success, no data | Logout successful |
| 400 Bad Request | Invalid input | Validation errors, invalid data |
| 401 Unauthorized | Authentication failed | Invalid credentials, expired token, account locked |
| 404 Not Found | Resource not found | User not found (rare) |
| 500 Server Error | Server problem | Unexpected errors (contact support) |

### Error Response Format

All errors return this consistent format:

```json
{
  "message": "Descriptive error message",
  "path": "/api/v1/auth/endpoint"
}
```

### Handling 401 Unauthorized

```javascript
async function makeAuthenticatedRequest(url, options = {}) {
  // Add authorization header
  options.headers = {
    ...options.headers,
    'Authorization': `Bearer ${accessToken}`
  };
  
  let response = await fetch(url, options);
  
  // Handle 401 by refreshing token
  if (response.status === 401) {
    try {
      await refreshAccessToken();
      
      // Retry the request with new token
      options.headers.Authorization = `Bearer ${accessToken}`;
      response = await fetch(url, options);
    } catch (error) {
      // Refresh failed, redirect to login
      redirectToLogin();
      throw error;
    }
  }
  
  return response;
}
```

---

## Best Practices

### 1. Token Storage

#### Recommended: Secure HttpOnly Cookies (Server-Side)
```javascript
// Server sets cookie on login/refresh
res.cookie('refreshToken', refreshToken, {
  httpOnly: true,      // JavaScript cannot access
  secure: true,        // HTTPS only
  sameSite: 'strict',  // CSRF protection
  maxAge: 7 * 24 * 60 * 60 * 1000  // 7 days
});
```

#### Alternative: Encrypted localStorage (Client-Side SPAs)
```javascript
// Encrypt before storing
import CryptoJS from 'crypto-js';

function storeRefreshToken(token) {
  const encrypted = CryptoJS.AES.encrypt(token, 'your-encryption-key').toString();
  localStorage.setItem('rt', encrypted);
}

function getRefreshToken() {
  const encrypted = localStorage.getItem('rt');
  if (!encrypted) return null;
  
  const decrypted = CryptoJS.AES.decrypt(encrypted, 'your-encryption-key');
  return decrypted.toString(CryptoJS.enc.Utf8);
}
```

#### ❌ Never: Plain localStorage/sessionStorage
```javascript
// DON'T DO THIS in production
localStorage.setItem('accessToken', token);  // ❌ Vulnerable to XSS
```

### 2. Automatic Token Refresh

```javascript
// Set up automatic refresh before token expires
let refreshTimer;

function scheduleTokenRefresh(expiresIn) {
  // Clear existing timer
  if (refreshTimer) clearTimeout(refreshTimer);
  
  // Refresh 2 minutes before expiration
  const refreshTime = (expiresIn - 120) * 1000;
  
  refreshTimer = setTimeout(async () => {
    try {
      await refreshAccessToken();
    } catch (error) {
      console.error('Auto-refresh failed:', error);
      redirectToLogin();
    }
  }, refreshTime);
}

// Call after login or refresh
scheduleTokenRefresh(900); // 15 minutes
```

### 3. Retry Failed Requests

```javascript
async function fetchWithRetry(url, options, maxRetries = 1) {
  let lastError;
  
  for (let i = 0; i <= maxRetries; i++) {
    try {
      const response = await fetch(url, options);
      
      if (response.status === 401 && i < maxRetries) {
        // Try to refresh token
        await refreshAccessToken();
        
        // Update authorization header
        options.headers.Authorization = `Bearer ${accessToken}`;
        continue; // Retry
      }
      
      return response;
    } catch (error) {
      lastError = error;
    }
  }
  
  throw lastError;
}
```

### 4. Handle Multiple Concurrent Requests

```javascript
let refreshPromise = null;

async function refreshAccessToken() {
  // If already refreshing, return the existing promise
  if (refreshPromise) {
    return refreshPromise;
  }
  
  refreshPromise = (async () => {
    try {
      const response = await fetch('https://api.example.com/api/v1/auth/refresh', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ 
          refreshToken: localStorage.getItem('refreshToken') 
        })
      });
      
      if (!response.ok) throw new Error('Refresh failed');
      
      const data = await response.json();
      
      // Update tokens
      accessToken = data.accessToken;
      localStorage.setItem('refreshToken', data.refreshToken);
      
      return data;
    } finally {
      // Clear the promise so next refresh creates a new one
      refreshPromise = null;
    }
  })();
  
  return refreshPromise;
}
```

### 5. Graceful Session Expiration

```javascript
function checkSession() {
  const user = localStorage.getItem('user');
  const refreshToken = localStorage.getItem('refreshToken');
  
  // No tokens, redirect to login
  if (!user || !refreshToken) {
    redirectToLogin();
    return false;
  }
  
  // Check if refresh token will expire soon (within 1 day)
  // Note: You'd need to store the refresh token expiration time
  const refreshExpiry = localStorage.getItem('refreshTokenExpiry');
  if (refreshExpiry && Date.now() > parseInt(refreshExpiry) - 86400000) {
    // Show warning: "Your session will expire soon, please login again"
    showSessionExpiryWarning();
  }
  
  return true;
}

// Check session on page load
window.addEventListener('load', checkSession);
```

---

## Security Guidelines

### 🔒 Do's and Don'ts

#### ✅ Do

1. **Use HTTPS in Production**
   ```javascript
   // Ensure all API calls use HTTPS
   const API_BASE = process.env.NODE_ENV === 'production' 
     ? 'https://api.example.com'
     : 'http://localhost:5000';
   ```

2. **Store Tokens Securely**
   - Use HttpOnly cookies for refresh tokens (best)
   - Encrypt tokens before storing in localStorage
   - Never store tokens in plain text

3. **Validate Responses**
   ```javascript
   async function login(email, password) {
     const response = await fetch('/api/v1/auth/login', {
       method: 'POST',
       headers: { 'Content-Type': 'application/json' },
       body: JSON.stringify({ email, password })
     });
     
     // Always check response status
     if (!response.ok) {
       const error = await response.json();
       throw new Error(error.message);
     }
     
     return response.json();
   }
   ```

4. **Clear Tokens on Logout**
   - Remove all stored tokens
   - Clear user data
   - Redirect to login page

5. **Handle Token Expiration Gracefully**
   - Automatically refresh before expiration
   - Show user-friendly error messages
   - Redirect to login when refresh fails

#### ❌ Don't

1. **Don't Store Tokens in URL Parameters**
   ```javascript
   // ❌ NEVER DO THIS
   window.location.href = `/dashboard?token=${accessToken}`;
   ```

2. **Don't Send Tokens in URL Query Strings**
   ```javascript
   // ❌ NEVER DO THIS
   fetch(`/api/data?token=${accessToken}`);
   
   // ✅ DO THIS INSTEAD
   fetch('/api/data', {
     headers: { 'Authorization': `Bearer ${accessToken}` }
   });
   ```

3. **Don't Log Tokens**
   ```javascript
   // ❌ NEVER DO THIS
   console.log('Access token:', accessToken);
   console.log('Refresh token:', refreshToken);
   ```

4. **Don't Share Tokens Between Users**
   - Each user must have their own tokens
   - Never reuse tokens from one user for another

5. **Don't Ignore Security Errors**
   - Always handle 401 Unauthorized properly
   - Don't retry indefinitely on authentication failures

---

## Troubleshooting

### Problem: "Invalid email or password" on Login

**Possible Causes**:
- Wrong email or password
- Email is case-sensitive in some systems
- Account doesn't exist

**Solutions**:
1. Double-check email and password
2. Try the "Forgot Password" feature (if available)
3. Register a new account if you haven't already

---

### Problem: "Account is locked"

**Cause**: Too many failed login attempts (5+)

**Solution**:
1. Wait 30 minutes for automatic unlock
2. Account will unlock automatically
3. Try logging in again after 30 minutes

---

### Problem: Access Token Keeps Expiring

**Cause**: Access tokens expire after 15 minutes by design

**Solution**:
Implement automatic token refresh:
```javascript
// Refresh token before it expires
setInterval(async () => {
  if (shouldRefreshToken()) {
    await refreshAccessToken();
  }
}, 60000); // Check every minute
```

---

### Problem: "Refresh token has expired"

**Cause**: Refresh token is older than 7 days

**Solution**:
1. Refresh tokens expire after 7 days of inactivity
2. Users must login again after 7 days
3. This is a security feature and cannot be extended

---

### Problem: "Refresh token has been revoked"

**Possible Causes**:
- Token was already used (token rotation)
- User logged out
- Token was manually revoked

**Solution**:
1. This usually means you used an old refresh token
2. Always use the latest refresh token from the most recent response
3. If problem persists, login again

---

### Problem: 401 Unauthorized on Every Request

**Possible Causes**:
- Missing Authorization header
- Malformed token
- Token expired
- Invalid token format

**Debug Steps**:
```javascript
// 1. Check if token exists
console.log('Access token exists:', !!accessToken);

// 2. Check Authorization header format
console.log('Header:', `Bearer ${accessToken}`);

// 3. Check token expiration
const tokenPayload = JSON.parse(atob(accessToken.split('.')[1]));
console.log('Token expires at:', new Date(tokenPayload.exp * 1000));
console.log('Current time:', new Date());

// 4. Try refreshing
await refreshAccessToken();
```

---

### Problem: Token Refresh Loop (Infinite Refresh)

**Cause**: Refresh endpoint is returning 401, triggering another refresh

**Solution**:
```javascript
let isRefreshing = false;

async function refreshAccessToken() {
  if (isRefreshing) {
    throw new Error('Already refreshing');
  }
  
  isRefreshing = true;
  
  try {
    const response = await fetch('/api/v1/auth/refresh', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ 
        refreshToken: localStorage.getItem('refreshToken') 
      })
    });
    
    // Don't try to refresh if refresh endpoint returns 401
    if (response.status === 401) {
      redirectToLogin();
      return;
    }
    
    const data = await response.json();
    // Update tokens...
  } finally {
    isRefreshing = false;
  }
}
```

---

## Code Examples

### Complete Authentication Service (JavaScript/TypeScript)

```typescript
class AuthService {
  private accessToken: string | null = null;
  private refreshTimer: NodeJS.Timeout | null = null;
  
  async register(email: string, password: string, firstName: string, lastName: string) {
    const response = await fetch('https://api.example.com/api/v1/auth/register', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password, firstName, lastName })
    });
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }
    
    const data = await response.json();
    this.storeTokens(data);
    return data;
  }
  
  async login(email: string, password: string) {
    const response = await fetch('https://api.example.com/api/v1/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password })
    });
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }
    
    const data = await response.json();
    this.storeTokens(data);
    return data;
  }
  
  private storeTokens(data: any) {
    this.accessToken = data.accessToken;
    localStorage.setItem('refreshToken', data.refreshToken);
    localStorage.setItem('user', JSON.stringify(data.user));
    
    const expiresAt = Date.now() + (data.expiresIn * 1000);
    sessionStorage.setItem('tokenExpiry', expiresAt.toString());
    
    this.scheduleRefresh(data.expiresIn);
  }
  
  private scheduleRefresh(expiresIn: number) {
    if (this.refreshTimer) clearTimeout(this.refreshTimer);
    
    // Refresh 2 minutes before expiration
    const refreshTime = (expiresIn - 120) * 1000;
    
    this.refreshTimer = setTimeout(() => {
      this.refreshToken().catch(() => {
        this.logout();
        window.location.href = '/login';
      });
    }, refreshTime);
  }
  
  async refreshToken() {
    const refreshToken = localStorage.getItem('refreshToken');
    if (!refreshToken) throw new Error('No refresh token');
    
    const response = await fetch('https://api.example.com/api/v1/auth/refresh', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken })
    });
    
    if (!response.ok) {
      throw new Error('Token refresh failed');
    }
    
    const data = await response.json();
    this.storeTokens(data);
    return data;
  }
  
  async logout() {
    const refreshToken = localStorage.getItem('refreshToken');
    
    if (refreshToken) {
      try {
        await fetch('https://api.example.com/api/v1/auth/logout', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ refreshToken })
        });
      } catch (error) {
        console.error('Logout error:', error);
      }
    }
    
    this.clearTokens();
  }
  
  private clearTokens() {
    this.accessToken = null;
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
    sessionStorage.removeItem('tokenExpiry');
    
    if (this.refreshTimer) {
      clearTimeout(this.refreshTimer);
      this.refreshTimer = null;
    }
  }
  
  getAccessToken() {
    return this.accessToken;
  }
  
  async getCurrentUser() {
    const token = this.getAccessToken();
    if (!token) return null;
    
    const response = await fetch('https://api.example.com/api/v1/auth/me', {
      headers: { 'Authorization': `Bearer ${token}` }
    });
    
    if (!response.ok) {
      if (response.status === 401) {
        await this.refreshToken();
        return this.getCurrentUser(); // Retry
      }
      throw new Error('Failed to get user');
    }
    
    return response.json();
  }
  
  async authenticatedFetch(url: string, options: RequestInit = {}) {
    const token = this.getAccessToken();
    
    options.headers = {
      ...options.headers,
      'Authorization': `Bearer ${token}`
    };
    
    let response = await fetch(url, options);
    
    if (response.status === 401) {
      await this.refreshToken();
      options.headers = {
        ...options.headers,
        'Authorization': `Bearer ${this.getAccessToken()}`
      };
      response = await fetch(url, options);
    }
    
    return response;
  }
}

// Usage
const authService = new AuthService();

// Register
await authService.register('john@example.com', 'SecureP@ss!', 'John', 'Doe');

// Login
await authService.login('john@example.com', 'SecureP@ss!');

// Make authenticated request
const response = await authService.authenticatedFetch('/api/v1/bookings');
const bookings = await response.json();

// Logout
await authService.logout();
```

---

### React Hook Example

```typescript
import { useState, useEffect } from 'react';

export function useAuth() {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  
  useEffect(() => {
    // Check if user is logged in on mount
    const storedUser = localStorage.getItem('user');
    if (storedUser) {
      setUser(JSON.parse(storedUser));
    }
    setLoading(false);
  }, []);
  
  const login = async (email: string, password: string) => {
    const response = await fetch('/api/v1/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password })
    });
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }
    
    const data = await response.json();
    setUser(data.user);
    localStorage.setItem('user', JSON.stringify(data.user));
    localStorage.setItem('refreshToken', data.refreshToken);
    
    return data;
  };
  
  const logout = async () => {
    const refreshToken = localStorage.getItem('refreshToken');
    
    if (refreshToken) {
      await fetch('/api/v1/auth/logout', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken })
      });
    }
    
    setUser(null);
    localStorage.removeItem('user');
    localStorage.removeItem('refreshToken');
  };
  
  return { user, loading, login, logout };
}

// Usage in component
function App() {
  const { user, loading, login, logout } = useAuth();
  
  if (loading) return <div>Loading...</div>;
  
  if (!user) return <LoginForm onLogin={login} />;
  
  return (
    <div>
      <h1>Welcome, {user.firstName}!</h1>
      <button onClick={logout}>Logout</button>
    </div>
  );
}
```

---

## Additional Resources

- **API Documentation**: [Authentication API](../api/authentication-api.md)
- **Technical Architecture**: [Authentication Architecture](../architecture/authentication-architecture.md)
- **JWT Specification**: [RFC 7519](https://tools.ietf.org/html/rfc7519)
- **BCrypt**: [BCrypt Password Hashing](https://en.wikipedia.org/wiki/Bcrypt)

---

## Support

If you encounter issues not covered in this guide:

1. Check the [Troubleshooting](#troubleshooting) section
2. Review the [API Documentation](../api/authentication-api.md) for detailed error codes
3. Contact API support with:
   - Error message
   - Request/response details (without tokens!)
   - Steps to reproduce

---

**Last Updated**: February 2, 2026  
**Guide Version**: 1.0  
**Target Audience**: API Consumers, Frontend Developers
