# Azure Container Apps and Cosmos DB Architecture

## Architecture Diagram

```mermaid
flowchart TD
    U[User / React Frontend] -->|HTTPS Ingress| A[Azure Container App - C# API]
    A --> D[DefaultAzureCredential]
    D -->|Uses attached identity| M[User-Assigned Managed Identity]
    M -->|Request token| E[Microsoft Entra ID]
    E -->|Access token| D
    D -->|Provides token| A
    A -->|Authenticated data request| C[Azure Cosmos DB for NoSQL]
    R[Cosmos DB Data-Plane RBAC] -.->|Authorizes identity| C
    C --> H[Chat History]
    C --> S[Agent Session State]
```

## Architecture Explanation

- Azure Container Apps hosts and scales the containerized C# backend.
- User-Assigned Managed Identity provides an independent, reusable identity.
- DefaultAzureCredential obtains an access token using the configured managed identity.
- Microsoft Entra ID issues the access token.
- Cosmos DB data-plane RBAC controls the identity's data access permissions.
- Cosmos DB stores chat history and agent session state.
- No database access keys or passwords are stored in the application.

## Implementation Status

The Docker application has been built and tested locally. The Azure architecture is a proposed design and has not yet been deployed or tested in Azure.