# RecallWatch CA

Canadian Product Recall and Retailer Compliance Management System

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-512BD4) ![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927) ![AWS](https://img.shields.io/badge/AWS-Cloud-FF9900) ![Apigee](https://img.shields.io/badge/Google-Apigee-4285F4) ![Docker](https://img.shields.io/badge/Docker-Containerized-2496ED) ![Tests](https://img.shields.io/badge/Postman-51%2F51_Passed-success)

## Project Overview

RecallWatch CA is a RESTful API and ASP.NET Core MVC application providing retailers and third-party applications with Canadian product recall information and retailer compliance records. Developed for COMP306 — API Engineering and Cloud Computing at Centennial College, Fall 2026.

The service centralizes recall information, supports integration with inventory and e-commerce systems, and demonstrates a retailer workflow for acknowledging recalls and removing affected products from shelves.

## System Architecture

```mermaid
flowchart TD
    A[Local ASP.NET Core MVC Client] -->|HTTPS and API key| B[Google Apigee API Gateway]
    B --> C[AWS ECS Fargate REST API]
    C -->|Entity Framework Core| D[Amazon RDS SQL Server]
    E[Amazon ECR Docker Image] -.-> C
    F[AWS Systems Manager Parameter Store] -.-> C
```

The MVC client runs locally and consumes the cloud API using HttpClient. The REST API is containerized with Docker, stored in Amazon ECR and deployed on ECS Fargate. Apigee validates API keys at the gateway.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# / ASP.NET Core 10 | REST API and MVC client |
| Entity Framework Core / SQL Server | Persistence and migrations |
| AutoMapper / DTOs | Request and response mapping |
| JSON Patch | Partial resource updates |
| Razor, HTML and CSS | User interface |
| Docker / Amazon ECR / ECS Fargate | API containerization and deployment |
| Amazon RDS | Cloud database |
| AWS Systems Manager | Database configuration |
| Google Apigee | API gateway and developer portal |
| Swagger / OpenAPI | API documentation |
| Postman | Automated API testing |
| Git / GitHub | Version control |

## Application Features

- **Products:** Browse, view, create, edit, update categories and delete products without associated recalls.
- **Recalls:** Browse, view, create, edit, update hazards and delete recalls without associated notices.
- **Retailer Notices:** Browse, view, create, edit, update compliance status and delete notices.
- Paginated lists with total record counts.
- Repository and service layers, DTO mapping, input validation and referential integrity.

### Retailer Compliance Workflow

```mermaid
flowchart LR
    A[Received] --> B[Acknowledged] --> C[Removed from Shelves] --> D[Closed]
```

Invalid backward or skipped status transitions return HTTP 409 Conflict.

## Database Design

| Entity | Primary Key | Seeded Records |
|---|---|---:|
| Products | ProductId | 30 |
| Recalls | RecallId | 30 |
| RetailerNotices | NoticeId | 30 |
| **Total** | | **90** |

```mermaid
erDiagram
    PRODUCTS ||--o{ RECALLS : has
    RECALLS ||--o{ RETAILER_NOTICES : has
```

Foreign key constraints prevent deletion of parent records with dependent records.

## Data Source

Products and recalls are derived from the [Government of Canada Recalls and Safety Alerts dataset](https://recalls-rappels.canada.ca/sites/default/files/opendata-donneesouvertes/HCRSAMOpenData.csv), published under the [Open Government Licence – Canada](https://open.canada.ca/en/open-government-licence-canada).

Retailer notices are simulated educational records associated with real recalls. They are not actual retailer responses. Product brand information is derived from available recall information, and recall date values represent the source dataset's last-updated field.

The original dataset, processed CSV files and database seeder are included in the API's SeedData directory.

## REST API Endpoints

| Method | Products | Recalls | Retailer Notices |
|---|---|---|---|
| GET | `/api/v1/products` | `/api/v1/recalls` | `/api/v1/retailernotices` |
| GET | `/api/v1/products/{id}` | `/api/v1/recalls/{id}` | `/api/v1/retailernotices/{id}` |
| POST | `/api/v1/products` | `/api/v1/recalls` | `/api/v1/retailernotices` |
| PUT | `/api/v1/products/{id}` | `/api/v1/recalls/{id}` | `/api/v1/retailernotices/{id}` |
| PATCH | `/api/v1/products/{id}` | `/api/v1/recalls/{id}` | `/api/v1/retailernotices/{id}` |
| DELETE | `/api/v1/products/{id}` | `/api/v1/recalls/{id}` | `/api/v1/retailernotices/{id}` |

**Health check:** `GET /health`

Collection endpoints support pagination, for example `GET /api/v1/products?page=1&pageSize=10`, and return total counts through `X-Total-Count`. PUT replaces editable resource information; PATCH uses `application/json-patch+json`.

### HTTP Status Codes

| Status | Meaning |
|---|---|
| 200 OK | Successful retrieval |
| 201 Created | Resource created |
| 204 No Content | Successful update or deletion |
| 400 Bad Request | Invalid input |
| 401 Unauthorized | Missing or invalid gateway API key |
| 404 Not Found | Resource not found |
| 409 Conflict | Business rule or relationship violation |

## Project Structure

```text
RecallWatch-CA/
├── RecallWatch/
│   ├── RecallWatch.slnx
│   ├── RecallWatch.Api/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Mapping/
│   │   ├── Migrations/
│   │   ├── Models/
│   │   ├── Repositories/
│   │   ├── Services/
│   │   ├── SeedData/
│   │   ├── Dockerfile
│   │   └── Program.cs
│   └── RecallWatch.Client/
│       ├── Controllers/
│       ├── Models/
│       ├── Views/
│       ├── wwwroot/
│       └── Program.cs
├── Postman/
├── ecs-task-definition.json
└── README.md
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio or Visual Studio Code
- SQL Server or SQL Server LocalDB for local testing
- Git and Postman

### Clone and Build

```bash
git clone https://github.com/Haris444-coder/RecallWatch-CA.git
cd RecallWatch-CA
dotnet restore RecallWatch/RecallWatch.slnx
dotnet build RecallWatch/RecallWatch.slnx
```

Repository access may be required.

### Initialize the Local Database

Ensure the API connection string points to an available local SQL Server instance. Run the seeder against an empty database:

```bash
dotnet run --project RecallWatch/RecallWatch.Api -- --SeedData=true
```

The seeder applies migrations and imports the prepared dataset.

### Run the Local API

```bash
dotnet run --project RecallWatch/RecallWatch.Api --launch-profile https
```

- API: https://localhost:7033
- Swagger: https://localhost:7033/swagger/index.html

### Run the MVC Client

In another terminal:

```bash
dotnet run --project RecallWatch/RecallWatch.Client --launch-profile https
```

Website: https://localhost:7207

For local testing, use `https://localhost:7033/` as the client API base URL and remove any cloud API key override. Existing User Secrets override appsettings values in Development.

## Cloud API Configuration

To connect the MVC client to the deployed API, obtain the gateway URL and authorized API key from a project administrator. Configure the URL using .NET User Secrets, including the trailing slash:

```bash
dotnet user-secrets set "RecallApi:BaseUrl" "<APIGEE_BASE_URL>/" --project RecallWatch/RecallWatch.Client
```

Use Visual Studio's Manage User Secrets feature to configure `RecallApi:ApiKey` locally. Never commit actual credentials. The client sends the key using the `x-api-key` HTTP header.

Start only the MVC client when consuming the cloud API. User Secrets are intended for development and are not encrypted storage.

### Developer Portal

[RecallWatch CA Developer Portal](https://recallwatch-516107-recallwatchdeveloperportal.apigee.io/)

Cloud resources are maintained for educational demonstration and may become unavailable after project cleanup.

## Testing and Verification

| Test Category | Result |
|---|---|
| Local REST API operations | 18/18 passed |
| Local MVC operations | 18/18 passed |
| Local Postman assertions | 51/51 passed |
| Cloud Postman assertions | 51/51 passed |
| Cloud MVC operations | 18/18 passed |
| Gateway authentication scenarios | 4/4 passed |
| Final frontend pagination | 9/9 pages verified |
| Final cloud database records | 90 |
| Postman test failures | 0 |

Testing included CRUD operations, pagination, input validation, relationship protection, retailer status transitions, valid/invalid/empty/missing API keys, and cleanup of temporary records. Full cloud CRUD testing preceded the final MVC layout and pagination changes; the affected list pages were subsequently verified.

Automated tests: [Complete Postman collection](Postman/RecallWatch-Complete.postman_collection.json).

## Security and Known Limitations

- Apigee verifies API keys at the gateway.
- Local client credentials are excluded from source control using .NET User Secrets.
- Cloud database configuration is managed through AWS Systems Manager Parameter Store.
- DTOs, validation, service-layer rules and foreign keys protect data integrity.
- The direct ECS endpoint remains accessible independently of Apigee in the demonstration environment; production deployment should restrict backend access to authorized gateway traffic.
- Retailer notices are simulated, and Products are ordered by ascending ID.
- Server-side future-date validation has not been independently verified.
- The MVC client is run locally; the cloud deployment is educational, not production-grade.

## Team Contributions

| Member | Primary Contributions |
|---|---|
| Haris Maleji | REST API development, database integration, MVC development, automated testing, GitHub integration and cloud testing |
| Ean | AWS RDS, Docker, ECR, ECS Fargate, Apigee and cloud infrastructure |
| Parineet | MVC frontend, dashboard, styling, pagination improvements and project documentation |

## Academic Information

**Institution:** Centennial College  
**Course:** COMP306 — API Engineering and Cloud Computing  
**Semester:** Fall 2026  
**Project:** Group RESTful API and Cloud Deployment Project

## Disclaimer

RecallWatch CA is an educational project, not an official Government of Canada service. It should not replace official product safety or recall information.
