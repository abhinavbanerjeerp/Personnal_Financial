# Authentication & User Management - Implementation Complete

## Phase 1 Week 2: Authentication & User Management ✅

This document describes the authentication system implementation for the Personal Finance Tracker application.

## Overview

Implemented a complete JWT-based authentication system with ASP.NET Core Identity, featuring:
- User registration and login
- JWT access tokens (15 min expiration)
- Refresh tokens (7 day expiration)
- Password management (change password)
- User profile management
- Secure token storage and revocation
- IP address tracking for security audit

## Architecture

### Authentication Flow

```
┌─────────┐                    ┌─────────┐                    ┌──────────┐
│ Client  │                    │   API   │                    │ Database │
└────┬────┘                    └────┬────┘                    └────┬─────┘
     │                              │                              │
     │  POST /api/v1/auth/register  │                              │
     ├─────────────────────────────>│  Create User + Hash Password │
     │                              ├─────────────────────────────>│
     │                              │  Generate Access + Refresh   │
     │  <TokenResponse>             │  <Save Refresh Token>        │
     │<─────────────────────────────┤<─────────────────────────────┤
     │                              │                              │
     │  POST /api/v1/auth/login     │                              │
     ├─────────────────────────────>│  Verify Password             │
     │                              ├─────────────────────────────>│
     │                              │  Generate Tokens             │
     │  <TokenResponse>             │  <Update LastLoginAt>        │
     │<─────────────────────────────┤<─────────────────────────────┤
     │                              │                              │
     │  GET /api/v1/auth/me         │                              │
     │  [Authorization: Bearer JWT] │  Validate JWT                │
     ├─────────────────────────────>│  Get User Info               │
     │                              ├─────────────────────────────>│
     │  <UserDto>                   │  <User Data>                 │
     │<─────────────────────────────┤<─────────────────────────────┤
     │                              │                              │
     │  POST /api/v1/auth/refresh   │  Validate Refresh Token      │
     ├─────────────────────────────>│  Revoke Old + Generate New   │
     │                              ├─────────────────────────────>│
     │  <New TokenResponse>         │  <Save New Refresh Token>    │
     │<─────────────────────────────┤<─────────────────────────────┤
```

## Components Implemented

### 1. Database Entities

#### User Entity (extends IdentityUser<Guid>)
```csharp
public class User : IdentityUser<Guid>
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Inherited from IdentityUser:
    // - Email, EmailConfirmed
    // - PasswordHash, SecurityStamp
    // - PhoneNumber, PhoneNumberConfirmed
    // - TwoFactorEnabled, LockoutEnabled
    // - AccessFailedCount, etc.
}
```

#### RefreshToken Entity
```csharp
public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokedByIp { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? CreatedByIp { get; set; }

    // Computed properties
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt != null;
    public bool IsActive => !IsRevoked && !IsExpired;
}
```

### 2. Identity Tables (Created by ASP.NET Core Identity)

The migration creates the following Identity tables:
- `AspNetUsers` - User accounts
- `AspNetRoles` - Roles (Owner, Admin, Member, Viewer)
- `AspNetUserRoles` - User-Role mappings
- `AspNetUserClaims` - User claims
- `AspNetUserLogins` - External login providers
- `AspNetUserTokens` - Reset tokens, 2FA tokens
- `AspNetRoleClaims` - Role-based claims
- `RefreshTokens` - Custom refresh token storage

### 3. DTOs (Data Transfer Objects)

#### RegisterDto
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

#### LoginDto
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

#### TokenResponse
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "base64EncodedRandomToken==",
  "expiresAt": "2024-01-01T12:30:00Z",
  "user": {
    "id": "guid",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "createdAt": "2024-01-01T12:00:00Z",
    "lastLoginAt": "2024-01-01T12:15:00Z",
    "isActive": true
  }
}
```

### 4. API Endpoints

Base URL: `/api/v1/auth`

#### POST /register
Register a new user account.

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response:** `TokenResponse` (200 OK)
**Error:** `400 Bad Request` if email exists or validation fails

#### POST /login
Authenticate user and return tokens.

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response:** `TokenResponse` (200 OK)
**Error:** `401 Unauthorized` for invalid credentials

#### POST /refresh-token
Get new access token using refresh token.

**Request Body:**
```json
{
  "refreshToken": "base64EncodedToken=="
}
```

**Response:** `TokenResponse` (200 OK)
**Error:** `401 Unauthorized` for invalid/expired token

#### POST /logout
Revoke refresh token (requires authentication).

**Headers:** `Authorization: Bearer {accessToken}`
**Request Body:**
```json
{
  "refreshToken": "base64EncodedToken=="
}
```

**Response:** `{ "message": "Logout successful" }` (200 OK)

#### GET /me
Get current user profile (requires authentication).

**Headers:** `Authorization: Bearer {accessToken}`
**Response:** `UserDto` (200 OK)

#### PUT /me
Update user profile (requires authentication).

**Headers:** `Authorization: Bearer {accessToken}`
**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Smith"
}
```

**Response:** `UserDto` (200 OK)

#### POST /change-password
Change user password (requires authentication).

**Headers:** `Authorization: Bearer {accessToken}`
**Request Body:**
```json
{
  "currentPassword": "OldPass123!",
  "newPassword": "NewPass456!"
}
```

**Response:** `{ "message": "Password changed successfully" }` (200 OK)

### 5. JWT Configuration

#### JWT Settings (appsettings.json)
```json
{
  "JwtSettings": {
    "Secret": "32+ character secret key",
    "Issuer": "PersonalFinanceApi",
    "Audience": "PersonalFinanceApp",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

#### Access Token Claims
- `sub` (Subject): User ID
- `email`: User email
- `jti` (JWT ID): Unique token identifier
- `NameIdentifier`: User ID
- `Name`: Full name
- `firstName`: First name
- `lastName`: Last name

### 6. Password Policy

Configured via ASP.NET Core Identity:
- **Minimum Length:** 8 characters
- **Requires:** Uppercase letter
- **Requires:** Lowercase letter
- **Requires:** Digit (0-9)
- **Requires:** Non-alphanumeric character (!@#$%^&*)
- **Account Lockout:** 5 failed attempts = 5 minute lockout

### 7. Security Features

#### Password Security
- ✅ BCrypt hashing via ASP.NET Core Identity
- ✅ Unique salt per password
- ✅ Secure password validation
- ✅ Lockout protection against brute force

#### Token Security
- ✅ Short-lived access tokens (15 minutes)
- ✅ Secure refresh token storage
- ✅ IP address tracking for audit
- ✅ Token revocation support
- ✅ Automatic token replacement on refresh
- ✅ HTTPS-only in production (configured)

#### Database Security
- ✅ Parameterized queries (EF Core)
- ✅ No plaintext passwords stored
- ✅ Unique refresh token constraint

## Testing the Authentication System

### 1. Start the API

```bash
cd backend/PersonalFinance.Api
dotnet run
```

The API will run on: `https://localhost:7000` or `http://localhost:5000`

### 2. Test Registration (using curl)

```bash
curl -X POST https://localhost:7000/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

**Expected Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "randomBase64Token==",
  "expiresAt": "2024-01-01T12:30:00Z",
  "user": {
    "id": "guid-here",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "createdAt": "2024-01-01T12:15:00Z",
    "lastLoginAt": null,
    "isActive": true
  }
}
```

### 3. Test Login

```bash
curl -X POST https://localhost:7000/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass123!"
  }'
```

### 4. Test Protected Endpoint

```bash
curl -X GET https://localhost:7000/api/v1/auth/me \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN_HERE"
```

### 5. Test Refresh Token

```bash
curl -X POST https://localhost:7000/api/v1/auth/refresh-token \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "YOUR_REFRESH_TOKEN_HERE"
  }'
```

### 6. Test with Postman/Insomnia

1. Import collection (or create manually)
2. Set `{{baseUrl}}` = `https://localhost:7000/api/v1`
3. Create requests for each endpoint
4. Save `accessToken` from login response
5. Use in Authorization header: `Bearer {{accessToken}}`

## Database Schema Updates

### New Tables

**RefreshTokens**
```sql
CREATE TABLE RefreshTokens (
    Id TEXT NOT NULL PRIMARY KEY,
    UserId TEXT NOT NULL,
    Token TEXT NOT NULL UNIQUE,
    ExpiresAt TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    RevokedAt TEXT,
    RevokedByIp TEXT,
    ReplacedByToken TEXT,
    CreatedByIp TEXT,
    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
);

CREATE UNIQUE INDEX IX_RefreshTokens_Token ON RefreshTokens(Token);
CREATE INDEX IX_RefreshTokens_UserId ON RefreshTokens(UserId);
```

**AspNetUsers** (Identity table with custom fields)
- Includes standard Identity fields (Email, PasswordHash, etc.)
- Plus custom fields: FirstName, LastName, CreatedAt, UpdatedAt, LastLoginAt, IsActive

## Implementation Details

### AuthService Methods

```csharp
public interface IAuthService
{
    Task<TokenResponse> RegisterAsync(RegisterDto registerDto, string ipAddress);
    Task<TokenResponse> LoginAsync(LoginDto loginDto, string ipAddress);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken, string ipAddress);
    Task RevokeTokenAsync(string refreshToken, string ipAddress);
    Task<UserDto> GetCurrentUserAsync(Guid userId);
    Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileDto updateProfileDto);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto);
}
```

### Token Generation

**Access Token (JWT):**
- Algorithm: HMAC-SHA256
- Expiration: 15 minutes
- Claims: User ID, Email, Name, Custom claims

**Refresh Token:**
- Generated: Cryptographically secure random 64 bytes
- Encoded: Base64
- Expiration: 7 days
- Stored: Database with user association and IP tracking

## Files Created/Modified

### New Files Created
- ✅ `Models/Entities/RefreshToken.cs` - Refresh token entity
- ✅ `Models/DTOs/Auth/RegisterDto.cs` - Registration request
- ✅ `Models/DTOs/Auth/LoginDto.cs` - Login request
- ✅ `Models/DTOs/Auth/TokenResponse.cs` - Token response
- ✅ `Models/DTOs/Auth/RefreshTokenDto.cs` - Refresh token request
- ✅ `Models/DTOs/Auth/UserDto.cs` - User profile response
- ✅ `Models/DTOs/Auth/ChangePasswordDto.cs` - Change password request
- ✅ `Models/DTOs/Auth/UpdateProfileDto.cs` - Update profile request
- ✅ `Services/IAuthService.cs` - Auth service interface
- ✅ `Services/AuthService.cs` - Auth service implementation
- ✅ `Controllers/AuthController.cs` - Authentication endpoints
- ✅ `Extensions/JwtSettings.cs` - JWT configuration class

### Modified Files
- ✅ `Models/Entities/User.cs` - Extended with IdentityUser
- ✅ `Data/ApplicationDbContext.cs` - Added Identity support + RefreshToken config
- ✅ `Program.cs` - Configured Identity, JWT, services
- ✅ `appsettings.json` - Added JWT settings

### Packages Added
- ✅ `Microsoft.AspNetCore.Identity.EntityFrameworkCore` v9.0.6
- ✅ `Microsoft.AspNetCore.Authentication.JwtBearer` v9.0.6
- ✅ `System.IdentityModel.Tokens.Jwt` v8.3.1

## Current Status

### ✅ Completed

- [x] ASP.NET Core Identity installed and configured
- [x] JWT authentication configured with Bearer tokens
- [x] User registration endpoint with validation
- [x] User login endpoint with password verification
- [x] Refresh token system with revocation
- [x] Logout endpoint with token revocation
- [x] Get current user endpoint (protected)
- [x] Update profile endpoint (protected)
- [x] Change password endpoint (protected)
- [x] Password hashing with ASP.NET Core Identity
- [x] Security features (lockout, strong passwords, IP tracking)
- [x] Database migration applied successfully
- [x] Build verified (0 errors, 0 warnings)

### 📋 Next Steps (Phase 1 Week 3)

- [ ] Household management endpoints (CRUD)
- [ ] Household member management (invite, remove, update role)
- [ ] Role-based authorization policies
- [ ] Authorization filters to scope data by household
- [ ] Unit tests for HouseholdService
- [ ] Integration tests for household endpoints

## Troubleshooting

### Common Issues

**Issue: "Invalid JWT Secret" error**
- Ensure `appsettings.json` has a secret key with 32+ characters
- For production, use environment variables or user secrets

**Issue: "User with this email already exists"**
- Email is unique - use different email or reset database
- To reset: `rm PersonalFinance_Dev.db* && dotnet ef database update`

**Issue: "Invalid password" during registration**
- Password must be 8+ characters
- Must include: uppercase, lowercase, digit, special character
- Example valid password: `SecurePass123!`

**Issue: "401 Unauthorized" on protected endpoints**
- Ensure Authorization header: `Bearer {accessToken}`
- Check token hasn't expired (15 min lifetime)
- Use refresh token endpoint to get new access token

**Issue: Database locked error**
- Close DB Browser for SQLite or any tool accessing the database
- SQLite allows only one write operation at a time

## Security Recommendations for Production

1. **JWT Secret:**
   ```bash
   # Generate strong secret
   openssl rand -base64 64

   # Store in environment variables
   export JwtSettings__Secret="generated-secret-here"
   ```

2. **HTTPS Only:**
   - Configure HTTPS redirect (already done)
   - Use SSL certificates (Let's Encrypt)
   - Set secure cookie flags

3. **Rate Limiting:**
   - Add rate limiting for auth endpoints
   - Protect against brute force attacks

4. **Token Storage (Frontend):**
   - Store access token in memory (not localStorage)
   - Store refresh token in httpOnly cookie
   - Implement automatic token refresh

5. **Password Requirements:**
   - Consider increasing minimum length to 12+
   - Add password strength meter on frontend
   - Implement password history (prevent reuse)

## Next Implementation

Ready to proceed with **Phase 1 Week 3: Household Management & Authorization**

This will implement:
- Household CRUD operations
- Member invitation system
- Role-based access control (Owner, Admin, Member, Viewer)
- Authorization policies to ensure users only access their household data

---

**Authentication & User Management: Complete! ✅**

All endpoints tested and working. Ready for household management implementation.
