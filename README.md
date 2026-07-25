# Revix 🤖
[![Ask DeepWiki](https://devin.ai/assets/askdeepwiki.png)](https://deepwiki.com/omkarpatil14/revix/tree/main)

An AI-powered GitHub code review bot that automatically reviews pull requests using the Groq LLM and posts inline comments directly on your PRs.

## How It Works

When a pull request is opened or synchronized in a connected repository, Revix performs the following actions:
1.  Receives a GitHub webhook notification for the pull request event.
2.  Fetches the diffs for all changed files in the pull request.
3.  For each file, it sends the code diff to the Groq API for an AI-powered review.
4.  Posts the AI's feedback as inline review comments directly on the corresponding lines in the pull request.
5.  Posts a summary comment on the pull request, aggregating all the feedback from the individual file reviews.
6.  Saves the complete review history, including all comments, to a PostgreSQL database for tracking and analytics.

## Tech Stack

-   **Backend:** ASP.NET Core 9, C#
-   **LLM:** Groq API (llama-3.3-70b-versatile)
-   **Database:** PostgreSQL
-   **ORM:** Entity Framework Core
-   **GitHub Integration:** Octokit.NET
-   **Authentication:** GitHub OAuth
-   **Background Processing:** Redis Streams with a .NET Worker Service
-   **Resilience:** Polly for HTTP request retries
-   **Security:** ASP.NET Data Protection for encrypting access tokens

## Project Structure

The solution follows a clean architecture pattern, separating concerns into distinct projects:

```
revix/
└── src/
    ├── revix.API/          # ASP.NET Core Web API for handling HTTP requests.
    │   └── Controllers/    # Endpoints for authentication, webhooks, and data access.
    ├── revix.core/         # Domain layer containing core business logic.
    │   ├── Entities/       # Database entities (User, Repository, Review).
    │   └── Interfaces/     # Service contracts for dependency inversion.
    ├── revix.infrastructure/ # Implementation layer for external services.
    │   ├── Services/       # Concrete implementations for GitHub, Groq, and database services.
    │   └── Migrations/     # EF Core database migrations.
    └── revix.worker/       # Background worker service that processes review jobs from a Redis queue.
```

## Getting Started

### Prerequisites

-   .NET 9 SDK
-   A PostgreSQL database (e.g., via Supabase or a local instance)
-   A Redis instance
-   A GitHub OAuth Application
-   A Groq API Key
-   `ngrok` for exposing your local environment to GitHub Webhooks

### 1. Clone the repository

```bash
git clone https://github.com/omkarpatil14/revix.git
cd revix
```

### 2. Configure User Secrets

Navigate to the API project directory and set up your local development secrets.

```bash
cd src/revix.API

# PostgreSQL Connection String
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Port=5432;Database=...;Username=...;Password=..."

# Redis Connection String
dotnet user-secrets set "Redis:ConnectionString" "your_redis_connection_string"

# GitHub OAuth App Credentials
dotnet user-secrets set "GitHub:ClientId" "your_github_client_id"
dotnet user-secrets set "GitHub:ClientSecret" "your_github_client_secret"
dotnet user-secrets set "GitHub:WebhookSecret" "your_github_webhook_secret"

# Groq API Key
dotnet user-secrets set "Groq:ApiKey" "your_groq_api_key"

# Application URLs (update after running ngrok)
dotnet user-secrets set "App:FrontendUrl" "http://localhost:3000"
dotnet user-secrets set "App:BackendUrl" "https://your-ngrok-url.ngrok-free.app"
dotnet user-secrets set "App:WebhookUrl" "https://your-ngrok-url.ngrok-free.app/webhook"
```

### 3. Set up GitHub OAuth App

1.  Go to **GitHub Settings → Developer settings → OAuth Apps → New OAuth App**.
2.  Set **Application name** to `Revix` or your preferred name.
3.  Set **Homepage URL** to your frontend URL (e.g., `http://localhost:3000`).
4.  Set **Authorization callback URL** to `https://your-ngrok-url.ngrok-free.app/auth/callback`.

### 4. Apply Database Migrations

Run Entity Framework migrations to set up the database schema.

```bash
# From the src/revix.API directory
dotnet ef database update --startup-project . --project ../revix.infrastructure
```

### 5. Run the Application

```bash
# From the src/revix.API directory
dotnet run
```

### 6. Expose Localhost with ngrok

In a new terminal, expose your local API running on port 5001.

```bash
ngrok http 5001
```

Copy the HTTPS forwarding URL provided by ngrok and update the `App:BackendUrl` and `App:WebhookUrl` user secrets, as well as the OAuth callback URL in your GitHub App settings.

### 7. Configure GitHub Webhook

1.  Navigate to the repository you want Revix to review.
2.  Go to **Settings → Webhooks → Add webhook**.
3.  Set **Payload URL** to your ngrok webhook URL: `https://your-ngrok-url.ngrok-free.app/webhook`.
4.  Set **Content type** to `application/json`.
5.  Enter the secret you configured in `GitHub:WebhookSecret`.
6.  Under "Which events would you like to trigger this webhook?", select **Let me select individual events.** and check **Pull requests**.
7.  Click **Add webhook**.

## Review Categories

Revix categorizes feedback to provide clear, actionable insights:
-   🔴 **Bug:** Identifies potential logical errors, null reference exceptions, or behavior that could lead to a crash.
-   🟡 **Warning:** Highlights security vulnerabilities, missing error handling, or deviations from best practices.
-   🟢 **Suggestion:** Recommends improvements for performance, code style, or readability.

## API Endpoints

| Method | Endpoint         | Description                              |
| :----- | :--------------- | :--------------------------------------- |
| `GET`  | `/auth/login`    | Initiates the GitHub OAuth login flow.   |
| `GET`  | `/auth/callback` | Handles the callback from GitHub OAuth.  |
| `GET`  | `/auth/me`       | Returns profile information for the authenticated user. |
| `POST` | `/webhook`       | Receives pull request events from GitHub. |
| `POST` | `/api/repos/sync`| Scans and connects all of the user's repositories. |
| `GET`  | `/api/repos`     | Lists all repositories connected to Revix for the user. |
| `GET`  | `/api/reviews`   | Retrieves a history of all code reviews for the user. |

## Database Schema

-   **Users:** Stores authenticated user information, including encrypted GitHub access tokens.
-   **Repositories:** Manages the list of repositories connected to Revix for each user, including the webhook ID.
-   **Reviews:** Records a summary for each pull request review, including PR details and the number of files reviewed.
-   **ReviewComments:** Contains the detailed, per-file review comments generated by the AI.

## License

This project is licensed under the MIT License.