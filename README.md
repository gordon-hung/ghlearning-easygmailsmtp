# ghlearning-gmail-smtp-sample

[![.NET](https://github.com/gordon-hung/ghlearning-gmail-smtp-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-gmail-smtp-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-gmail-smtp-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-gmail-smtp-sample/graph/badge.svg?token=DdVkrafzsW)](https://codecov.io/gh/gordon-hung/ghlearning-gmail-smtp-sample)

**English** | [繁體中文](README.zh-TW.md)

A lightweight email-sending service built with **.NET 11 / ASP.NET Core Minimal API** and organised with **Clean Architecture**.
It sends plain-text email through Google Gmail SMTP, and its only public endpoint is `POST /api/emails`.

---

## ✨ Features

- **Four Clean Architecture layers**: Domain / Application / Infrastructure / WebApi, with dependencies pointing inwards.
- **Minimal API**: no controllers; endpoints are registered through a route group.
- **Domain validation lives in value objects**: address, subject and body each encapsulate their own rules.
- **Clear error semantics**: validation failures return `400`, infrastructure (SMTP) failures return `502`, and exceptions never leak out.
- **Tests for every layer**: each of the four layers has its own test project, including `WebApplicationFactory` integration tests.
- **Strict compilation**: `TreatWarningsAsErrors`, `Nullable enable` and `LangVersion latest`.

---

## 🏗️ Architecture

```
GHLearning.GmailSmtpSample/
├── src/
│   ├── GHLearning.GmailSmtpSample.Domain/          # Value objects and domain exceptions (no external dependencies)
│   ├── GHLearning.GmailSmtpSample.Application/     # Use case: command / handler / abstractions
│   ├── GHLearning.GmailSmtpSample.Infrastructure/  # SMTP implementation (MailKit / MimeKit)
│   └── GHLearning.GmailSmtpSample.WebApi/          # Minimal API entry point, endpoints, contracts
└── tests/
    ├── GHLearning.GmailSmtpSample.Domain.Tests/
    ├── GHLearning.GmailSmtpSample.Application.Tests/
    ├── GHLearning.GmailSmtpSample.Infrastructure.Tests/
    └── GHLearning.GmailSmtpSample.WebApi.Tests/    # Integration tests (WebApplicationFactory<Program>)
```

| Layer | Responsibility | Key types |
|-------|----------------|-----------|
| **Domain** | Pure domain model and validation | `EmailAddress`, `EmailSubject`, `EmailBody`, `EmailMessage` |
| **Application** | Coordinates the use case | `IEmailSender`, `SendEmailCommand`, `SendEmailCommandHandler` |
| **Infrastructure** | External integration | `SmtpOptions`, `ISmtpClientFactory`, `GoogleSmtpEmailSender` |
| **WebApi** | HTTP endpoints and contracts | `EmailEndpoints`, `SendEmailRequest`, `SendEmailResponse` |

> The Application layer does not depend on Infrastructure directly; `IEmailSender` is injected through DI.
> `SmtpClient` is a stateful connection resource, so `ISmtpClientFactory` creates one per email and `using` releases it deterministically.

---

## 🚀 Quick start

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- A Gmail account with an **App Password** (16 characters)

### Configure credentials

Edit the `Smtp` section of `src/GHLearning.GmailSmtpSample.WebApi/appsettings.json`:

```json
{
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 465,
    "UseSsl": true,
    "RequireAuthentication": true,
    "Username": "your-account@gmail.com",
    "Password": "your-16-char-app-password",
    "FromAddress": "your-account@gmail.com",
    "FromName": "Easy Email"
  }
}
```

> [!IMPORTANT]
> - `Password` must be a Google **App Password** (16 characters), not your Gmail sign-in password.
>   Google stopped accepting regular passwords for SMTP in 2024.
> - Once `appsettings.json` contains real credentials, **do not commit it to version control**.

#### Gmail SMTP port and SSL must be paired

| Port | UseSsl | Connection |
|------|--------|------------|
| `465` | `true`  | `SslOnConnect` (recommended) |
| `587` | `false` | `StartTls` |

> Mixing them (for example port `587` with UseSsl `true`) causes an `SslHandshakeException`; always set the two together.

### Build and run

```bash
# Restore and build the whole solution
dotnet build

# Start the API (with Swagger UI)
dotnet run --project src/GHLearning.GmailSmtpSample.WebApi
```

Then open Swagger UI in the Development environment: `http://localhost:<port>/swagger`

---

## 📮 API

### `POST /api/emails`

Sends one plain-text email.

**Request body**

```json
{
  "to": "recipient@example.com",
  "subject": "Hello from GHLearning.GmailSmtpSample",
  "body": "This is a plain text email."
}
```

**Responses**

| Status | Meaning | Body |
|--------|---------|------|
| `200 OK` | Sent | `{ "success": true, "error": null }` |
| `400 Bad Request` | Validation failed (address / subject / body) | `{ "success": false, "error": "<reason>" }` |
| `502 Bad Gateway` | Infrastructure error such as SMTP | `{ "success": false, "error": "Failed to send the email. Please check the server logs." }` |

> A `502` never exposes internal exception details; the full error is written to the logger.

**Example (cURL)**

```bash
curl -X POST http://localhost:<port>/api/emails \
  -H "Content-Type: application/json" \
  -d '{
    "to": "recipient@example.com",
    "subject": "Hello",
    "body": "Hello, World!"
  }'
```

---

## ✅ Validation rules

| Value object | Rule | Exception on failure |
|--------------|------|----------------------|
| `EmailAddress` | Parsed with `MailAddress`; the host must contain `.` | `InvalidEmailAddressException` |
| `EmailSubject` | Must not be blank; at most 200 characters | `InvalidEmailSubjectException` |
| `EmailBody` | Must not be blank | `InvalidEmailBodyException` |

All validation exceptions derive from `EmailValidationException`, which the endpoint maps to `400`.

---

## 🧪 Tests

```bash
# Run all tests
dotnet test

# Run a single layer
dotnet test tests/GHLearning.GmailSmtpSample.Domain.Tests
dotnet test tests/GHLearning.GmailSmtpSample.Application.Tests
dotnet test tests/GHLearning.GmailSmtpSample.Infrastructure.Tests
dotnet test tests/GHLearning.GmailSmtpSample.WebApi.Tests
```

| Package | Purpose |
|---------|---------|
| `xunit.v3` | Test framework |
| `NSubstitute` | Mocking framework |
| `Microsoft.AspNetCore.Mvc.Testing` | WebApi integration tests |

Integration tests use `WebApplicationFactory<Program>` with `UseEnvironment("Testing")` and replace services in DI.

---

## 🛠️ Tech stack

- **.NET 11** / ASP.NET Core Minimal API
- **MailKit / MimeKit** — SMTP connection and message composition
- **Microsoft.AspNetCore.OpenApi** + **Swashbuckle.AspNetCore.SwaggerUI** — OpenAPI document and Swagger UI

---

## 📐 Conventions

- `TreatWarningsAsErrors = true`: every warning is an error.
- `Nullable = enable`: nullable reference type analysis is on.
- `LangVersion = latest`: uses the latest C# language version.
- Public classes are `sealed` by default unless inheritance is clearly needed.
- No mediator framework such as MediatR; the command handler is injected into the endpoint directly by DI.
