# End-to-End AI Application — Architecture Walkthrough

**Prepared by:** Snega R  
**Program:** PRONATIVE AI Engineering Intern Orientation

## 1. Architecture

```mermaid
flowchart TD
    U[User] --> R[React Frontend]
    R --> B[C# Minimal API]
    B --> A[Microsoft Agent Framework]
    A --> F[Microsoft Foundry - GPT-4.1-mini]
    A --> T[Local Tools]
    A --> S[Azure AI Search]
    A --> C[Cosmos DB]
    B -.-> O[OpenTelemetry]
    A -.-> O
    O --> L[Langfuse]
    O --> M[Azure Monitor]
```

## 2. Application Workflow

The React frontend receives user input and communicates with the C# backend through REST APIs. In the target architecture, the backend invokes Microsoft Agent Framework, which uses the deployed GPT-4.1-mini model to understand requests and select appropriate tools. Azure AI Search supports knowledge retrieval, while Cosmos DB provides persistent conversation history and agent state.

## 3. Infrastructure and Security

Docker packages applications with their dependencies for consistent execution. Azure Container Apps is the proposed cloud hosting platform. Microsoft Entra ID and User-Assigned Managed Identity provide secure access to Azure resources without storing permanent credentials.

GitHub Actions automates security checks using Gitleaks, Semgrep and CodeQL.

## 4. Observability

OpenTelemetry captures agent execution, LLM calls and tool execution. The OTLP exporter sends traces to Langfuse for monitoring latency, token consumption and estimated costs. Azure Monitor is proposed for broader application and infrastructure monitoring.

**Verified Langfuse execution:**

- Parent span: CustomerSupportAgent
- Model: GPT-4.1-mini
- Tool: GetOrderStatus
- Total latency: 1.80 seconds
- Input tokens: 236
- Output tokens: 35
- Total tokens: 271
- Estimated LLM cost: $0.00015

## 5. Implementation Status and Limitations

The React frontend, C# API, Docker containers, local AI agent and Langfuse tracing have been implemented and tested. The AI agent currently uses simulated order data and runs separately from the backend.

Azure Container Apps, Cosmos DB, Azure AI Search and Azure Monitor represent the proposed production architecture and have not been deployed.

Direct Foundry Projects SDK integration is pending due to Microsoft account authentication restrictions. The working agent uses the Azure OpenAI SDK with environment-based API credentials.

## 6. Key Learnings

I gained practical experience in secure development workflows, containerization, cloud architecture, AI tool calling and observability. I also learned how to troubleshoot authentication failures, security scan findings and missing telemetry spans.