# AI Engineering with .NET

A hands-on, production-oriented AI Engineering project built using .NET.

This repository documents the journey from making the first LLM API call to building production-oriented AI applications using **LLMs, embeddings, RAG, vector databases, AI agents, and cloud-native architecture**.

> **Goal:** Learn AI Engineering by building real applications instead of isolated examples.

---

## 🚀 Tech Stack

* .NET 9
* C#
* Google Gemini API
* Azure OpenAI (planned)
* ASP.NET Core
* Dependency Injection
* Configuration & Options Pattern
* Docker
* Git & GitHub
* PostgreSQL + pgvector (planned)

---

# 📚 Learning Roadmap

## Phase 1 - LLM Fundamentals

* [x] Project Setup
* [x] Gemini Integration
* [x] Interactive Chat
* [x] Conversation Memory
* [x] System Prompts
* [ ] Streaming Responses
* [x] Embeddings
* [x] Basic Semantic Search
* [x] Cosine Similarity
* [x] Top-K Retrieval
* [x] Basic RAG
* [ ] Vector Database
* [ ] Function Calling
* [ ] AI Agents

---

## Phase 2 - AI Engineering

* [x] Embeddings
* [x] Semantic Search
* [x] Vector Search from Scratch
* [x] Retrieval-Augmented Generation (RAG)
* [x] Prompt Builder
* [ ] PostgreSQL + pgvector
* [ ] Metadata Filtering
* [ ] Similarity Thresholds
* [ ] Hybrid Search
* [ ] Reranking
* [ ] Retrieval Evaluation
* [ ] Source Citations
* [ ] Function Calling
* [ ] Structured Outputs

---

## Phase 3 - AI Agents

* [ ] Tool Calling
* [ ] Multi-step Agents
* [ ] Planning & Reasoning
* [ ] Agent Memory
* [ ] MCP (Model Context Protocol)
* [ ] Agent Evaluation

---

## Phase 4 - Production AI Applications

* [ ] ASP.NET Core Web API
* [ ] Authentication & Authorization
* [ ] Document-level Security
* [ ] Logging
* [ ] Observability
* [ ] Error Handling & Retry
* [ ] Caching
* [ ] Docker
* [ ] Azure Deployment
* [ ] Azure OpenAI
* [ ] Production Vector Search
* [ ] Cost & Latency Optimization

---

# 📂 Repository Structure

```text
AIEngineering
│
├── AIEngineering.Console
│   │
│   ├── Configuration
│   │   └── GeminiOptions.cs
│   │
│   ├── Models
│   │   ├── ChatMessage.cs
│   │   ├── ChatRequest.cs
│   │   ├── Conversation.cs
│   │   ├── DocumentChunk.cs
│   │   ├── Role.cs
│   │   └── SearchResult.cs
│   │
│   ├── Services
│   │   ├── Chat Services
│   │   ├── Conversation Services
│   │   ├── Document Services
│   │   ├── Chunking Services
│   │   ├── Embedding Services
│   │   ├── Vector Search Services
│   │   └── Prompt Builder
│   │
│   ├── Data
│   │   └── hr-policy.txt
│   │
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Program.cs
│
├── README.md
└── AIEngineering.sln
```

---

# 🏗️ Current Architecture

The project has evolved from a simple Gemini API integration into a basic RAG pipeline.

```text
                    DOCUMENT INGESTION
                           │
                           ▼
                    DocumentService
                           │
                           ▼
                    ChunkingService
                           │
                           ▼
                    DocumentChunk[]
                           │
                           ▼
                DocumentEmbeddingService
                           │
                           ▼
                 Gemini Embedding API
                           │
                           ▼
                  Chunk Embeddings
                           │
                           │
                           ▼
                   In-Memory Storage


                         QUERY
                           │
                           ▼
                     User Question
                           │
                           ▼
                    Query Embedding
                           │
                           ▼
                 VectorSearchService
                           │
                           ▼
                 Cosine Similarity
                           │
                           ▼
                    Top-K Chunks
                           │
                           ▼
                    PromptBuilder
                           │
                           ▼
             System Prompt + Context
             + Conversation + Question
                           │
                           ▼
                  GeminiChatService
                           │
                           ▼
                    Gemini API
                           │
                           ▼
                       Response
```

---

# 🧠 Current RAG Implementation

The current implementation builds RAG without a vector database.

## 1. Document Loading

The application loads a document through `IDocumentService`.

```text
Document
   ↓
DocumentService
   ↓
Raw Text
```

## 2. Chunking

The document is split into smaller chunks while attempting to preserve section headings with their related content.

```text
Document
   ↓
ChunkingService
   ↓
DocumentChunk[]
```

Each chunk contains information such as:

```text
Id
Content
Source
Embedding
```

## 3. Embeddings

Each document chunk is converted into a numerical vector using the Gemini Embedding API.

```text
Text
 ↓
Gemini Embedding API
 ↓
3072-dimensional vector
```

The user's question is also converted into an embedding during retrieval.

## 4. Vector Search

The current implementation performs vector search in memory.

For every document chunk:

```text
Query Vector
     ↓
Cosine Similarity
     ↓
Similarity Score
```

The results are sorted by similarity and the highest-ranked chunks are selected.

## 5. Prompt Construction

`PromptBuilder` creates the request sent to Gemini.

The request contains:

```text
System Instructions
        +
Conversation History
        +
Retrieved Context
        +
Current Question
```

The retrieved context is added only to the current request and does not become permanent conversation history.

## 6. Grounded Generation

The system instructs Gemini to answer using the retrieved context and avoid using general knowledge when the required information is not available.

For example:

```text
Question:
How many casual leaves can employees take?
```

Retrieved context:

```text
Employees are entitled to 18 casual leave days per calendar year.
```

Response:

```text
Employees are entitled to 18 casual leave days per calendar year.
```

If the information cannot be found:

```text
I don't have enough information in the provided documents.
```

---

# 🔎 Retrieval Learning

An important part of the project is understanding that **similarity score is a ranking signal, not a probability of relevance**.

For example:

```text
Query:
How many leaves?

0.5988 → Leave Policy
0.5844 → Casual Leave entitlement
```

While:

```text
Query:
Annual bonus policy?

0.6753 → Leave Policy
0.6708 → Work From Home Policy
```

The higher score does not necessarily mean the result is relevant.

This demonstrates why production RAG requires more than simply:

```text
Embedding → Top-K
```

Future improvements include:

```text
Vector Search
      ↓
Metadata Filtering
      ↓
Top-K
      ↓
Reranking
      ↓
Relevant Context
      ↓
LLM
```

---

# 💬 Conversation Memory

Conversation history is maintained by the application.

```text
Conversation
│
├── User Message
├── Assistant Message
├── User Message
└── Assistant Message
```

The application explicitly sends conversation history to the LLM.

This allows questions such as:

```text
User:
How many casual leaves can employees take?

AI:
Employees are entitled to 18 casual leave days per calendar year.

User:
How many leaves?
```

to use both conversation context and document retrieval.

---

# ⚙️ Configuration

The application uses the .NET Configuration and Options pattern.

Example development configuration:

```json
{
  "Gemini": {
    "ApiKey": "YOUR_API_KEY",
    "Model": "YOUR_MODEL",
    "EmbeddingModel": "YOUR_EMBEDDING_MODEL"
  }
}
```

`appsettings.Development.json` should not contain committed secrets.

Keep development credentials local and ensure the file is excluded from Git.

---

# ▶️ Getting Started

## Clone the repository

```bash
git clone https://github.com/ravipatilproff/AIEngineering.git
cd AIEngineering
```

## Restore packages

```bash
dotnet restore
```

## Configure Gemini

Create:

```text
AIEngineering.Console/appsettings.Development.json
```

Configure your Gemini settings:

```json
{
  "Gemini": {
    "ApiKey": "YOUR_API_KEY",
    "Model": "YOUR_MODEL",
    "EmbeddingModel": "YOUR_EMBEDDING_MODEL"
  }
}
```

## Run

```bash
dotnet run --project AIEngineering.Console
```

---

# 🎯 Project Goals

The project focuses on learning AI Engineering from an application engineering perspective.

Key goals:

* Understand LLM application architecture
* Work with LLM APIs
* Understand embeddings
* Implement semantic search
* Implement RAG from scratch
* Understand vector similarity
* Learn vector databases
* Build AI agents
* Implement tool calling
* Integrate AI into .NET applications
* Build production-oriented AI architectures
* Understand security, scalability, observability, cost, and latency

---

# 📅 Current Progress

| Milestone             | Status |
| --------------------- | ------ |
| Initial Project Setup | ✅      |
| Gemini Integration    | ✅      |
| Interactive Chat      | ✅      |
| Conversation Memory   | ✅      |
| System Prompts        | ✅      |
| Embeddings            | ✅      |
| Semantic Search       | ✅      |
| Cosine Similarity     | ✅      |
| Top-K Retrieval       | ✅      |
| Basic RAG             | ✅      |
| Vector Database       | ⏳      |
| Hybrid Search         | ⏳      |
| Reranking             | ⏳      |
| AI Agents             | ⏳      |
| Azure OpenAI          | ⏳      |

---

# 🗺️ Next Step

The next major milestone is moving from:

```text
In-Memory Vector Search
```

to:

```text
PostgreSQL + pgvector
```

The target architecture is:

```text
Documents
    ↓
Chunking
    ↓
Embeddings
    ↓
PostgreSQL + pgvector
    │
    │
    ▼
Query → Vector Search
          ↓
       Top-K Chunks
          ↓
       RAG Prompt
          ↓
          LLM
```

This will introduce persistent vector storage, database-level similarity search, metadata filtering, and a more production-oriented RAG architecture.

---

# 📄 License

This project is licensed under the MIT License.
