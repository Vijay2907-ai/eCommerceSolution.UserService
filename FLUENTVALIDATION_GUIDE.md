# FluentValidation Implementation Guide

## Overview
This eCommerce User Service application uses **FluentValidation** for comprehensive model validation across all DTOs and entities, providing robust input validation and clear error messages.

## Package Dependencies

### eCommerce.Core
- `FluentValidation` (v11.9.0) - Core validation library
- `FluentValidation.DependencyInjectionExtensions` (v11.9.0) - DI integration

### eCommerce.API
- `FluentValidation.AspNetCore` (v11.3.0) - ASP.NET Core integration
- `FluentValidation.DependencyInjectionExtensions` (v11.5.1) - Auto-installed dependency

## Validators Implemented

### 1. LoginRequestValidator
**Location**: `eCommerce.Core/Validators/LoginRequestValidator.cs`

**Validation Rules**:
- **Email**:
  - Required
  - Must be valid email format
  - Maximum 100 characters
- **Password**:
  - Required
  - Minimum 6 characters
  - Maximum 255 characters

**Example Usage**:
```csharp
var loginRequest = new LoginRequest("user@example.com", "pass123");
var validator = new LoginRequestValidator();
var result = await validator.ValidateAsync(loginRequest);
```

---

### 2. RegisterRequestValidator
**Location**: `eCommerce.Core/Validators/RegisterRequestValidator.cs`

**Validation Rules**:
- **Email**:
  - Required
  - Must be valid email format
  - Maximum 100 characters
- **Password**:
  - Required
  - Minimum 8 characters
  - Maximum 255 characters
  - Must contain at least one uppercase letter
  - Must contain at least one lowercase letter
  - Must contain at least one digit
  - Must contain at least one special character
- **PersonName**:
  - Required
  - Maximum 100 characters
  - Can only contain letters and spaces
- **Gender**:
  - Must be valid enum value (Male, Female, Options)
  - Cannot be "Options" (placeholder value)

**Example Usage**:
```csharp
var registerRequest = new RegisterRequest(
    "user@example.com",
    "SecurePass123!",
    "John Doe",
    GenderOptions.Male
);
```

---

### 3. AuthenticationResponseValidator
**Location**: `eCommerce.Core/Validators/AuthenticationResponseValidator.cs`

**Validation Rules**:
- **UserId**: Required (not empty GUID)
- **Email**: Valid email format when present
- **PersonName**: Maximum 100 characters when present
- **Gender**: Maximum 20 characters when present
- **Token**: Required when Success is true
- **Success**: Required (not null)

**Example Usage**:
```csharp
var response = new AuthenticationResponse(
    Guid.NewGuid(),
    "user@example.com",
    "John Doe",
    "Male",
    "jwt-token-here",
    true
);
```

---

### 4. ApplicationUserValidator
**Location**: `eCommerce.Core/Validators/ApplicationUserValidator.cs`

**Validation Rules**:
- **UserId**: Required (not empty GUID)
- **PersonName**: 
  - Required
  - Maximum 100 characters
  - Can only contain letters and spaces
- **Gender**: 
  - Required
  - Maximum 20 characters
  - Must be "Male", "Female", or "Options"
- **Email**: 
  - Required
  - Valid email format
  - Maximum 100 characters
- **Password**: 
  - Required
  - Minimum 6 characters
  - Maximum 255 characters

---

## Configuration

### 1. Core Project Configuration
**File**: `eCommerce.Core/DependencyInjection.cs`

```csharp
public static IServiceCollection AddCore(this IServiceCollection services)
{
    services.AddAutoMapper(Assembly.GetExecutingAssembly());
    services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    return services;
}
```

This automatically registers all validators in the assembly.

---

### 2. API Project Configuration
**File**: `eCommerce.API/Program.cs`

```csharp
// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
```

**Features Enabled**:
- **AutoValidation**: Automatically validates models on API requests
- **ClientsideAdapters**: Provides client-side validation support

---

### 3. Service Layer Integration
**File**: `eCommerce.Core/ServiceContracts/UserService.cs`

Validators are injected into services:
```csharp
public UserService(
    IUserRepository userRepository, 
    IMapper mapper,
    IValidator<LoginRequest> loginValidator,
    IValidator<RegisterRequest> registerValidator,
    IValidator<ApplicationUser> userValidator)
{
    // Constructor injection
}
```

Validation in action:
```csharp
public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
{
    var validationResult = await _loginValidator.ValidateAsync(loginRequest);
    if (!validationResult.IsValid)
    {
        throw new ValidationException(validationResult.Errors);
    }
    // ... rest of the logic
}
```

---

## Exception Handling

### ValidationException Middleware
**File**: `eCommerce.API/Middlewares/ExceptionHandlingMiddleware.cs`

The middleware catches `ValidationException` and returns a structured error response:

**Response Format**:
```json
{
  "statusCode": 400,
  "message": "Validation failed",
  "errors": {
    "Email": [
      "Email is required",
      "Invalid email format"
    ],
    "Password": [
      "Password must be at least 8 characters long",
      "Password must contain at least one uppercase letter"
    ]
  }
}
```

**HTTP Status Code**: `400 Bad Request`

---

## Validation Flow

```
Client Request
    ?
ASP.NET Core Model Binding
    ?
FluentValidation Auto-Validation (API Level)
    ?
Controller Action
    ?
Service Layer (Manual Validation)
    ?
ValidationException (if validation fails)
    ?
ExceptionHandlingMiddleware
    ?
Structured JSON Error Response
```

---

## Testing Validators

### Unit Test Example
```csharp
[Fact]
public async Task LoginRequestValidator_InvalidEmail_ShouldFail()
{
    // Arrange
    var validator = new LoginRequestValidator();
    var request = new LoginRequest("invalid-email", "password123");

    // Act
    var result = await validator.ValidateAsync(request);

    // Assert
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "Email");
}

[Fact]
public async Task RegisterRequestValidator_WeakPassword_ShouldFail()
{
    // Arrange
    var validator = new RegisterRequestValidator();
    var request = new RegisterRequest(
        "user@example.com",
        "weak",
        "John Doe",
        GenderOptions.Male
    );

    // Act
    var result = await validator.ValidateAsync(request);

    // Assert
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => 
        e.PropertyName == "Password" && 
        e.ErrorMessage.Contains("at least 8 characters"));
}
```

---

## API Testing Examples

### Valid Login Request
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "password123"
  }'
```

**Response**: `200 OK`

---

### Invalid Login Request
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "invalid-email",
    "password": "123"
  }'
```

**Response**: `400 Bad Request`
```json
{
  "statusCode": 400,
  "message": "Validation failed",
  "errors": {
    "email": ["Invalid email format"],
    "password": ["Password must be at least 6 characters long"]
  }
}
```

---

### Valid Registration Request
```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newuser@example.com",
    "password": "SecurePass123!",
    "personName": "John Doe",
    "gender": "Male"
  }'
```

**Response**: `200 OK`

---

### Invalid Registration Request
```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newuser@example.com",
    "password": "weak",
    "personName": "John123",
    "gender": "Invalid"
  }'
```

**Response**: `400 Bad Request`
```json
{
  "statusCode": 400,
  "message": "Validation failed",
  "errors": {
    "password": [
      "Password must be at least 8 characters long",
      "Password must contain at least one uppercase letter",
      "Password must contain at least one special character"
    ],
    "personName": [
      "Person name can only contain letters and spaces"
    ],
    "gender": [
      "Invalid gender option"
    ]
  }
}
```

---

## Validation Architecture

```
eCommerce.API
??? Program.cs (FluentValidation registration)
??? Middlewares/
    ??? ExceptionHandlingMiddleware.cs (Error handling)

eCommerce.Core
??? DependencyInjection.cs (Validator registration)
??? ServiceContracts/
?   ??? UserService.cs (Service-level validation)
??? Validators/
    ??? LoginRequestValidator.cs
    ??? RegisterRequestValidator.cs
    ??? AuthenticationResponseValidator.cs
    ??? ApplicationUserValidator.cs
```

---

## Best Practices

### ? Do's
1. **Always validate at service layer** - Even with auto-validation, validate in services for consistency
2. **Use descriptive error messages** - Make errors clear for developers and end-users
3. **Chain validation rules** - Use `.WithMessage()` to customize messages
4. **Test validators** - Write unit tests for all validation scenarios
5. **Validate before database operations** - Catch errors early

### ? Don'ts
1. **Don't skip validation** - Never assume input is valid
2. **Don't mix validation logic** - Keep validators separate from business logic
3. **Don't hardcode error messages in controllers** - Let validators handle messages
4. **Don't ignore validation results** - Always check `IsValid` property
5. **Don't return generic errors** - Provide specific validation feedback

---

## Custom Validation Rules

### Example: Password Complexity
```csharp
RuleFor(x => x.Password)
    .NotEmpty()
    .MinimumLength(8)
    .Matches(@"[A-Z]").WithMessage("Password must contain uppercase")
    .Matches(@"[a-z]").WithMessage("Password must contain lowercase")
    .Matches(@"[0-9]").WithMessage("Password must contain digit")
    .Matches(@"[\W_]").WithMessage("Password must contain special character");
```

### Example: Custom Business Rule
```csharp
RuleFor(x => x.Email)
    .MustAsync(async (email, cancellation) => 
    {
        return !await _userRepository.EmailExistsAsync(email);
    })
    .WithMessage("Email is already registered");
```

---

## Benefits

? **Centralized Validation**: All validation rules in one place  
? **Reusable Validators**: Use across multiple layers  
? **Clear Error Messages**: User-friendly validation feedback  
? **Type-Safe**: Compile-time checking of property names  
? **Testable**: Easy to unit test validation logic  
? **Separation of Concerns**: Validation separate from business logic  
? **Automatic Model Validation**: Integrated with ASP.NET Core  
? **Extensible**: Easy to add custom validation rules  

---

## Next Steps

1. **Add async validators** for database checks (e.g., email uniqueness)
2. **Implement custom validators** for complex business rules
3. **Add localization** for multi-language error messages
4. **Create validator tests** for all scenarios
5. **Add conditional validation** based on request context
6. **Implement rule sets** for different validation scenarios

---

## Troubleshooting

### Validation Not Triggering
- Ensure `AddFluentValidationAutoValidation()` is called in `Program.cs`
- Verify validators are registered via `AddValidatorsFromAssembly()`
- Check that validators inherit from `AbstractValidator<T>`

### Duplicate Validation
- Remove `[ApiController]` attribute to disable built-in validation
- Or remove auto-validation and only use manual validation

### Custom Error Format
- Modify `HandleValidationExceptionAsync()` in ExceptionHandlingMiddleware
- Customize error response structure as needed
