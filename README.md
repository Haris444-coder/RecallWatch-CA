\# RecallWatch CA



Canadian Product Recall and Retailer Compliance Management System



!\[ASP.NET Core](https://img.shields.io/badge/ASP.NET\_Core-10.0-512BD4)

!\[CSharp](https://img.shields.io/badge/C%23-.NET-239120)

!\[SQL Server](https://img.shields.io/badge/SQL\_Server-Database-CC2927)

!\[AWS](https://img.shields.io/badge/AWS-Cloud-FF9900)

!\[Apigee](https://img.shields.io/badge/Google-Apigee-4285F4)

!\[Docker](https://img.shields.io/badge/Docker-Containerized-2496ED)

!\[Tests](https://img.shields.io/badge/Postman-51%2F51\_Passed-success)



\## Project Overview



RecallWatch CA is a RESTful API and web application designed to provide retailers and third-party applications with access to Canadian product recall information and retailer compliance records.



The system uses publicly available Government of Canada recall data and provides a structured workflow for retailers to acknowledge product recalls, remove affected products from shelves, and close completed notices.



This project was developed for COMP306 — API Engineering and Cloud Computing at Centennial College.



\## Business Purpose



RecallWatch CA is designed to help organizations:



\- Access centralized Canadian product recall information.

\- Identify recalled products and associated safety hazards.

\- Integrate recall information into existing business applications.

\- Track retailer responses to product recalls.

\- Improve product safety and regulatory compliance.

\- Reduce the need to maintain independent recall data pipelines.



Potential API consumers include grocery retailers, e-commerce platforms, inventory management systems, pharmacies and consumer safety applications.



\## System Architecture



```text

ASP.NET Core MVC Client

&#x20;         |

&#x20;         | HTTPS + API Key

&#x20;         v

Google Apigee API Gateway

&#x20;         |

&#x20;         v

AWS ECS Fargate

ASP.NET Core REST API

&#x20;         |

&#x20;         | Entity Framework Core

&#x20;         v

Amazon RDS for SQL Server

```



The API is containerized using Docker, stored in Amazon Elastic Container Registry (ECR), and deployed using Amazon ECS Fargate.



Google Apigee manages API access and validates API keys. The MVC client consumes the deployed REST API using HttpClient.



The MVC application runs locally, while the API and database are deployed in the cloud.



\## Technology Stack



| Technology | Purpose |

|---|---|

| C# | Application development |

| ASP.NET Core 10 | REST API and MVC client |

| Entity Framework Core | Database access and migrations |

| SQL Server | Relational database |

| AutoMapper | Entity and DTO mapping |

| JSON Patch | Partial resource updates |

| Razor Views | Server-rendered frontend |

| HTML and CSS | User interface |

| Docker | API containerization |

| Amazon ECR | Container image registry |

| Amazon ECS Fargate | API hosting |

| Amazon RDS | Cloud database hosting |

| AWS Systems Manager | Database configuration management |

| Google Apigee | API gateway and API key verification |

| Swagger / OpenAPI | API documentation |

| Postman | Automated API testing |

| Git and GitHub | Version control and collaboration |



\## Application Features



\### Products Management



\- View paginated product records.

\- View individual product details.

\- Register new products.

\- Edit existing product information.

\- Update product categories independently.

\- Delete products without associated recalls.



\### Recalls Management



\- View paginated recall records.

\- View individual recall details.

\- Register new product recalls.

\- Update existing recall information.

\- Partially update hazard descriptions.

\- Delete recalls without associated retailer notices.



\### Retailer Notices Management



\- View paginated retailer compliance records.

\- View individual retailer notices.

\- Create notices associated with existing recalls.

\- Update retailer information.

\- Manage compliance status transitions.

\- Delete retailer notices.



\### Retailer Compliance Workflow



```text

Received

&#x20;   |

&#x20;   v

Acknowledged

&#x20;   |

&#x20;   v

Removed from Shelves

&#x20;   |

&#x20;   v

Closed

```



The API validates status transitions and rejects invalid or backward transitions using HTTP 409 Conflict.



\## Database Design



The database contains three related entities:



| Entity | Records | Primary Key |

|---|---:|---|

| Products | 30 | ProductId |

| Recalls | 30 | RecallId |

| RetailerNotices | 30 | NoticeId |

| Total | 90 | |



\### Entity Relationships



```text

Products (1)

&#x20;   |

&#x20;   | One-to-Many

&#x20;   |

Recalls (Many)

&#x20;   |

&#x20;   | One-to-Many

&#x20;   |

RetailerNotices (Many)

```



Foreign key constraints maintain referential integrity and prevent deletion of parent records with dependent records.



\## Data Source



The Products and Recalls datasets are derived from the Government of Canada Recalls and Safety Alerts open dataset.



Source:



https://recalls-rappels.canada.ca/sites/default/files/opendata-donneesouvertes/HCRSAMOpenData.csv



Licence: Open Government Licence – Canada.



Retailer notice records are simulated for educational and demonstration purposes and are associated with real recall records.



Product brand information is derived from available recall information. Recall date values are based on the source dataset's last-updated field.



The original dataset, processed CSV files and database seeding implementation are included in the repository.



\## REST API Endpoints



The API contains three resource controllers, each supporting six REST operations.



\### Products API



| Method | Endpoint | Description |

|---|---|---|

| GET | /api/v1/products | Retrieve paginated products |

| GET | /api/v1/products/{id} | Retrieve an individual product |

| POST | /api/v1/products | Create a product |

| PUT | /api/v1/products/{id} | Replace product information |

| PATCH | /api/v1/products/{id} | Partially update a product |

| DELETE | /api/v1/products/{id} | Delete a product |



\### Recalls API



| Method | Endpoint | Description |

|---|---|---|

| GET | /api/v1/recalls | Retrieve paginated recalls |

| GET | /api/v1/recalls/{id} | Retrieve an individual recall |

| POST | /api/v1/recalls | Create a recall |

| PUT | /api/v1/recalls/{id} | Replace recall information |

| PATCH | /api/v1/recalls/{id} | Partially update a recall |

| DELETE | /api/v1/recalls/{id} | Delete a recall |



\### Retailer Notices API



| Method | Endpoint | Description |

|---|---|---|

| GET | /api/v1/retailernotices | Retrieve paginated notices |

| GET | /api/v1/retailernotices/{id} | Retrieve an individual notice |

| POST | /api/v1/retailernotices | Create a retailer notice |

| PUT | /api/v1/retailernotices/{id} | Replace notice information |

| PATCH | /api/v1/retailernotices/{id} | Partially update a notice |

| DELETE | /api/v1/retailernotices/{id} | Delete a notice |



\### Health Endpoint



| Method | Endpoint | Description |

|---|---|---|

| GET | /health | Check API availability |



\### Pagination



Collection endpoints support page and pageSize query parameters.



Example:



```text

GET /api/v1/products?page=1\&pageSize=10

```



The API provides total record counts using the X-Total-Count response header.



\## HTTP Status Codes



| Status Code | Description |

|---|---|

| 200 OK | Successful retrieval |

| 201 Created | Successful resource creation |

| 204 No Content | Successful update or deletion |

| 400 Bad Request | Invalid input |

| 401 Unauthorized | Missing or invalid gateway API key |

| 404 Not Found | Resource does not exist |

| 409 Conflict | Business rule or relationship violation |



\## Project Structure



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



\## Getting Started



\### Prerequisites



\- .NET 10 SDK

\- Visual Studio or Visual Studio Code

\- SQL Server or SQL Server LocalDB

\- Git

\- Postman



\### Clone the Repository



```bash

git clone https://github.com/Haris444-coder/RecallWatch-CA.git

cd RecallWatch-CA

```



\### Restore Dependencies



```bash

dotnet restore RecallWatch/RecallWatch.slnx

```



\### Build the Solution



```bash

dotnet build RecallWatch/RecallWatch.slnx

```



\### Initialize the Local Database



Ensure the API connection string points to an available local SQL Server instance.



```bash

dotnet run --project RecallWatch/RecallWatch.Api -- --SeedData=true

```



The database seeding process applies migrations and imports the prepared dataset into an empty database.



\### Run the Local REST API



```bash

dotnet run --project RecallWatch/RecallWatch.Api --launch-profile https

```



Local API:



https://localhost:7033



Swagger documentation:



https://localhost:7033/swagger/index.html



\### Run the MVC Client



```bash

dotnet run --project RecallWatch/RecallWatch.Client --launch-profile https

```



Local website:



https://localhost:7207



\## Cloud API Configuration



The MVC client can consume the deployed API through Google Apigee.



API credentials must be obtained from an authorized project administrator.



Configure the gateway URL using .NET User Secrets:



```bash

dotnet user-secrets set "RecallApi:BaseUrl" "<APIGEE\_BASE\_URL>/" --project RecallWatch/RecallWatch.Client

```



Configure the API key locally using Visual Studio's Manage User Secrets feature or an equivalent secure configuration method.



The configuration key is:



```text

RecallApi:ApiKey

```



Authenticated requests use the following HTTP header:



```text

x-api-key

```



API keys must never be committed to source control.



\## Developer Portal



The Apigee developer portal provides API information and documentation for potential API consumers.



https://recallwatch-516107-recallwatchdeveloperportal.apigee.io/



Cloud resources are maintained for educational demonstration purposes and may become unavailable after project completion and resource cleanup.



\## Testing and Verification



The application was tested locally and against the deployed cloud API.



| Test Category | Result |

|---|---|

| Local REST API operations | 18/18 passed |

| Local MVC operations | 18/18 passed |

| Local Postman assertions | 51/51 passed |

| Cloud Postman assertions | 51/51 passed |

| Cloud MVC operations | 18/18 passed |

| API key authentication scenarios | 4/4 passed |

| Frontend pagination | 9/9 pages verified |

| Final database records | 90 |

| Postman test failures | 0 |



Testing included:



\- Resource creation, retrieval, updating and deletion.

\- Full and partial resource updates.

\- Pagination.

\- Input validation.

\- Foreign key relationship protection.

\- Retailer compliance status validation.

\- Valid, invalid, empty and missing API key requests.

\- Temporary test record cleanup.



The complete automated Postman collection is available at:



```text

Postman/RecallWatch-Complete.postman\_collection.json

```



\## Security



The project implements the following security practices:



\- API key verification through Google Apigee.

\- Local development credentials stored using .NET User Secrets.

\- Database connection configuration through AWS Systems Manager.

\- DTO-based request and response models.

\- Input validation and business rule enforcement.

\- Foreign key constraints and protected resource deletion.

\- API key exclusion from source control.



\### Known Limitations



\- The MVC client is hosted locally for demonstration purposes.

\- Retailer notices contain simulated educational data.

\- The direct ECS API endpoint remains accessible independently of Apigee in the demonstration environment.

\- Product records are ordered by ascending Product ID.

\- The cloud deployment is intended for educational demonstration rather than production use.



\## Team Contributions



| Team Member | Primary Contributions |

|---|---|

| Haris Maleji | REST API development, database integration, MVC development, automated testing, GitHub integration and cloud integration testing |

| Ean | AWS RDS, Docker, Amazon ECR, ECS Fargate, Google Apigee deployment and cloud infrastructure |

| Parineet | MVC frontend development, dashboard, styling, pagination improvements and project documentation |



\## Academic Information



Institution: Centennial College



Course: COMP306 — API Engineering and Cloud Computing



Project: Group RESTful API and Cloud Deployment Project



Semester: Fall 2026



\## Disclaimer



RecallWatch CA was developed for educational purposes. It is not an official Government of Canada service and should not be used as a substitute for official product safety and recall information.

