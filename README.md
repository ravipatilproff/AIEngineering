# AI Engineering with .NET

A hands-on, production-oriented AI Engineering project built using .NET. This repository documents the journey from making the first LLM API call to building production-ready AI applications with Retrieval-Augmented Generation (RAG), AI Agents, vector databases, and cloud-native architecture.

> **Goal:** Learn AI Engineering by building real applications instead of isolated examples.

---

## 🚀 Tech Stack

- .NET 9
- C#
- Google Gemini API
- Azure OpenAI (planned)
- ASP.NET Core
- Dependency Injection
- Configuration & Options Pattern
- Docker
- Git & GitHub

---

## 📚 Learning Roadmap

### Phase 1 - LLM Fundamentals
- [x] Project Setup
- [x] Gemini Integration
- [x] Interactive Chat
- [x] Conversation Memory
- [ ] System Prompts
- [ ] Streaming Responses
- [ ] Embeddings
- [ ] Vector Database
- [ ] RAG
- [ ] Function Calling
- [ ] AI Agents


### Phase 2 - AI Engineering
- [ ] Embeddings
- [ ] Semantic Search
- [ ] Vector Databases
- [ ] Retrieval-Augmented Generation (RAG)
- [ ] Function Calling
- [ ] Structured Outputs

### Phase 3 - AI Agents
- [ ] Tool Calling
- [ ] Multi-step Agents
- [ ] Planning & Reasoning
- [ ] Memory
- [ ] MCP (Model Context Protocol)

### Phase 4 - Production Applications
- [ ] ASP.NET Core Web API
- [ ] Authentication
- [ ] Logging
- [ ] Docker
- [ ] Azure Deployment
- [ ] Azure OpenAI

---

## 📂 Repository Structure

```
AIEngineering
│
├── AIEngineering.Console
│   ├── Configuration
│   ├── Services
│   ├── appsettings.json
│   └── Program.cs
│
├── README.md
└── AIEngineering.sln
```

---

## 🏗️ Architecture

```
Console Application
        │
        ▼
IChatService
        │
        ▼
GeminiChatService
        │
        ▼
Google Gemini SDK
        │
        ▼
Gemini API
        │
        ▼
Large Language Model (LLM)
```

The application is designed using dependency inversion so that AI providers (Gemini, Azure OpenAI, OpenAI, Ollama) can be swapped without changing the application logic.

---

## ▶️ Getting Started

### Clone the repository

```bash
git clone https://github.com/ravipatilproff/AIEngineering.git
```

### Restore packages

```bash
dotnet restore
```

### Configure API Key

Create an `appsettings.Development.json` file:

```json
{
  "Gemini": {
    "ApiKey": "YOUR_API_KEY"
  }
}
```

> This file is ignored by Git and should never be committed.

### Run

```bash
dotnet run --project AIEngineering.Console
```

---

## 🎯 Project Goals

- Understand how LLMs work
- Build production-ready AI applications
- Learn Prompt Engineering
- Implement RAG from scratch
- Work with Vector Databases
- Build AI Agents
- Integrate Azure OpenAI
- Follow modern .NET architecture and best practices

---

## 📅 Progress

| Milestone | Status |
|-----------|--------|
| Initial Project Setup | ✅ |
| Gemini Integration | ✅ |
| Interactive Chat | ⏳ |
| RAG | ⏳ |
| AI Agent | ⏳ |
| Azure OpenAI | ⏳ |

---

## 📄 License

This project is licensed under the MIT License.
