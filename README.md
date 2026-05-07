# ApiStack

ApiStack is a modular .NET framework for integrating multiple external APIs (LLMs and commerce providers) with a **centralized resilience pipeline**. It provides a unified abstraction (`IApiProvider`) and sample WebAPI controllers for quick integration.

---

## Features

- **Core Resilience Pipeline**
  - Built with `Microsoft.Extensions.Http.Resilience` (modern .NET 9/10 APIs)
  - Strategies: Retry, Timeout, Circuit Breaker, Rate Limiter
  - Configurable via `ResilienceOptions` bound from `appsettings.json`

- **Providers**
  - **OpenAI** → Chat completions
  - **Gemini** → Content generation
  - **Groq** → Fast LLM queries
  - **AmazonSP** → Seller Partner API (orders, inventory)

- **Sample WebAPI Controllers**
  - `OpenAiController` → `POST /api/openai/chat`
  - `GeminiController` → `POST /api/gemini/generate`
  - `GroqController` → `POST /api/groq/query`
  - `AmazonSpController` → `GET /api/amazonsp/orders`, `GET /api/amazonsp/inventory`

---

## 📂 Project Structure

```
src/
  ApiStack.Core/              # Core resilience + options + models
  ApiStack.Abstractions/      # IApiProvider interface
  ApiStack.Providers.OpenAI/  # OpenAI provider
  ApiStack.Providers.Gemini/  # Gemini provider
  ApiStack.Providers.Groq/    # Groq provider
  ApiStack.Providers.AmazonSP/# Amazon Seller Partner provider

sample/
  ApiStack.Sample.WebApi/     # Demo WebAPI with controllers
```

---

## ⚙️ Configuration

Add provider settings in `appsettings.json`:

```json
{
  "ResilienceOptions": {
    "MaxRetryAttempts": 3,
    "DelaySeconds": 2,
    "TimeoutSeconds": 10,
    "CircuitBreakerFailureRatio": 50,
    "CircuitBreakerBreakDurationSeconds": 15,
    "RateLimitPermitLimit": 5,
    "RateLimitQueueLimit": 100
  },
  "OpenAI": {
    "ApiKey": "your-openai-key",
    "BaseUrl": "https://api.openai.com/v1/"
  },
  "Gemini": {
    "ApiKey": "your-gemini-key",
    "BaseUrl": "https://generativelanguage.googleapis.com/v1beta/"
  },
  "Groq": {
    "ApiKey": "your-groq-key",
    "BaseUrl": "https://api.groq.com/openai/v1/"
  },
  "AmazonSP": {
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "RefreshToken": "your-refresh-token",
    "BaseUrl": "https://sellingpartnerapi-na.amazon.com/"
  }
}
```

---
## 🔹 Architecture Flow

```mermaid
flowchart TD
    A[Controller] --> B[IApiProvider]
    B --> C[HttpClient]
    C --> D[Resilience Pipeline]
    D --> E[External API]

    subgraph Resilience Pipeline
        R1[Retry Strategy]
        R2[Timeout Strategy]
        R3[Circuit Breaker]
        R4[Rate Limiter]
    end

    D --> R1
    D --> R2
    D --> R3
    D --> R4

```
---

## 🔹 Controllers and Endpoints

```mermaid
graph LR
    subgraph WebAPI Controllers
        OA[OpenAiController] -->|POST /api/openai/chat| OAEP[OpenAI Provider]
        GM[GeminiController] -->|POST /api/gemini/generate| GMEP[Gemini Provider]
        GR[GroqController] -->|POST /api/groq/query| GREP[Groq Provider]
        AM[AmazonSpController] -->|GET /api/amazonsp/orders| AMEP[AmazonSP Provider]
        AM -->|GET /api/amazonsp/inventory| AMEP
    end

    OAEP --> RP[Resilience Pipeline]
    GMEP --> RP
    GREP --> RP
    AMEP --> RP

    RP --> EXT[External APIs]

```
---

## Getting Started

1. Clone the repo:
   ```bash
   git clone https://github.com/abilgaiyan/ApiStack.git
   cd ApiStack
   ```

2. Build the solution:
   ```bash
   dotnet build
   ```

3. Run the sample WebAPI:
   ```bash
   cd sample/ApiStack.Sample.WebApi
   dotnet run
   ```

4. Test endpoints:
   - `POST /api/openai/chat`
   - `POST /api/gemini/generate`
   - `POST /api/groq/query`
   - `GET /api/amazonsp/orders`
   - `GET /api/amazonsp/inventory`

---

## 🛠️ Next Steps

- Add **unit tests** for resilience behavior
- Integrate **observability** (OpenTelemetry, Serilog)
- Expand controllers with more endpoints (reports, analytics)
- Provide **sample clients** (console, worker, Blazor)

---