# Code Review: LDRS Backend (Ldrs.Api, Ldrs.Core, Ldrs.Infrastructure)

**Date:** 2026-01-21
**Reviewer:** AI Architect

## 1. Executive Summary
The `Ldrs` backend follows a reasonable structure with Vertical Slice Architecture (Feature folders) and CQRS using MediatR. However, there are **critical security vulnerabilities** that must be addressed immediately before any production deployment. Specifically, password management and role assignment are insecure. The domain model is currently anemic, and there are some architectural inconsistencies regarding logic encapsulation.

## 2. Critical Security Vulnerabilities

### 2.1 Plain Text Password Storage (CRITICAL)
- **File:** `src/Ldrs.Api/Features/Auth/Register/RegisterHandler.cs`
- **File:** `src/Ldrs.Api/Features/Auth/Login/LoginHandler.cs`
- **Issue:** The application stores and compares passwords in plain text (`user.PasswordHash = request.Password`).
- **Risk:** If the database is compromised, all user passwords are exposed.
- **Recommendation:** Use a strong hashing algorithm like BCrypt, Argon2, or PBKDF2. Never store plain passwords.

### 2.2 Role Injection (HIGH)
- **File:** `src/Ldrs.Api/Features/Auth/Register/RegisterHandler.cs`
- **Issue:** The `RegisterHandler` accepts the `Role` directly from the user input (`request.Role`) without validation.
- **Risk:** A malicious user can register themselves as "admin" or "influencer" simply by sending that string in the API request.
- **Recommendation:** Force default role to "consumer" for public registration, or implement a whitelist of allowed roles. Admin creation should be a separate, protected process.

### 2.3 IDOR / Unauthorized Chat Access (HIGH)
- **File:** `src/Ldrs.Api/Hubs/ChatHub.cs`
- **Issue:** `JoinChat(string chatId)` allows any authenticated user to join any chat group if they know the UUID. There is no verification that the user is actually a participant (Consumer or Influencer) of that chat.
- **Risk:** Users can spy on others' private conversations.
- **Recommendation:** In `JoinChat` and `SendMessage`, verify that `Context.UserIdentifier` matches either the `ConsumerId` or `InfluencerId` associated with the `ChatId`.

### 2.4 Hardcoded Secrets (MEDIUM)
- **File:** `src/Ldrs.Api/Program.cs`, `LoginHandler.cs`, `RegisterHandler.cs`
- **Issue:** JWT keys and settings are hardcoded or have fallback hardcoded values ("super_secret_key...").
- **Risk:** If source code is leaked, secrets are compromised.
- **Recommendation:** Use strictly `IConfiguration` and User Secrets (dev) / Key Vault (prod). Remove default fallback strings in code.

## 3. Architecture & Design

### 3.1 Duplicated Logic (DRY Violation)
- **Issue:** The JWT generation logic is identical in both `LoginHandler` and `RegisterHandler`.
- **Recommendation:** Extract this logic into an `ITokenService` or `AuthService`.

### 3.2 Direct Entity Exposure
- **File:** `src/Ldrs.Api/Features/Coupons/CreateCoupon/CreateCouponHandler.cs`
- **Issue:** The handler returns the `Coupon` domain entity directly.
- **Recommendation:** Return a `CouponDto` or `CreateCouponResponse`. This decouples your internal database schema from your public API contract and prevents accidental exposure of sensitive fields.

### 3.3 Anemic Domain Model
- **Issue:** Entities in `Ldrs.Core` are purely data containers (getters/setters) with no business logic.
- **Recommendation:** Consider moving business rules (like "ApplyDiscount", "IsExpired") into the entities themselves to create a richer domain model.

### 3.4 Direct DbContext in SignalR Hub
- **File:** `src/Ldrs.Api/Hubs/ChatHub.cs`
- **Issue:** The Hub interacts directly with `LdrsDbContext`. While not strictly forbidden, it makes testing harder and scatters business logic.
- **Recommendation:** Encapsulate chat logic in a Service or use MediatR commands (e.g., `SendMessageCommand`) invoked from the Hub.

## 4. Code Quality & Best Practices

### 4.1 Missing Input Validation
- **File:** `CreateCouponHandler.cs`
- **Issue:** `InfluencerId` is taken from the request. There is no check if that ID exists or if the currently logged-in user *is* that influencer.
- **Recommendation:** Validate foreign keys and ensure the authenticated user owns the resource they are creating.

### 4.2 Stringly Typed Fields
- **Issue:** `Role` (User), `Discount` (Coupon), `Status` (Promotion) are strings.
- **Recommendation:** Use `Enum`s for fixed sets of values (Role: Consumer, Influencer, Admin; Status: Active, Paused, Ended). This prevents typos and invalid states.

### 4.3 ChatHub Message Handling
- **Issue:** `SendMessage` accepts `chatId` as a string and parses it.
- **Recommendation:** SignalR handles types well; you can likely accept `Guid` directly. Also, better error handling than just `return` is needed (send error back to client).

## 5. Next Steps Plan

1.  **Security Fixes (Immediate Priority):**
    *   Implement Password Hashing.
    *   Fix Role Assignment in Register.
    *   Secure ChatHub group joining.
2.  **Refactoring:**
    *   Create `ITokenService`.
    *   Extract DTOs for Coupon features.
    *   Introduce Enums for Role and Status.
3.  **Validation:**
    *   Add FluentValidation for all Commands (Register, CreateCoupon, etc.).
