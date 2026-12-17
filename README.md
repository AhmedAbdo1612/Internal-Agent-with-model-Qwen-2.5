<h1 align="center">🤖 Internal Agent: Qwen2.5 + .NET Tool Calling</h1>

<p align="center">
  <b>A local, privacy-friendly AI assistant ("نور") that runs an open-source LLM on your own machine and answers questions by calling tools against an internal database.</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8%2B-512BD4?logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/Model-Qwen2.5--7B--Instruct-111827" alt="Qwen2.5">
  <img src="https://img.shields.io/badge/Format-GGUF%20(Q4__K__M)-f59e0b" alt="GGUF">
  <img src="https://img.shields.io/badge/Inference-llama.cpp-10b981" alt="llama.cpp">
  <img src="https://img.shields.io/badge/Runs-Local%20%2F%20CPU-1a56db" alt="Local">
</p>

---

## 🖼️ Demo

<p align="center">
  <img src="readme-assets/chat-ui.png" alt="Chat UI" width="85%">
</p>

<p align="center"><i>The Arabic-speaking assistant "نور" answering questions about the services offered by the platform.</i></p>

---

## ✨ Highlights

| | Feature | Why it matters |
|---|---|---|
| 🧠 | **Open-source LLM, fully local** | Qwen2.5-7B-Instruct runs on your own hardware. No data leaves your network. |
| 🗜️ | **Quantized to GGUF (Q4_K_M)** | Converts the model to a smaller format that runs on consumer hardware. |
| ⚡ | **Served with llama.cpp** | An OpenAI-compatible HTTP endpoint through `llama-server`. |
| 🛠️ | **Tool calling** | The model calls backend tools to query the database, so answers come from real data. |
| 🧩 | **Custom identity and system prompt** | The assistant has a name, a persona, and rules for how it responds. |
| 💬 | **Per-session chat history** | Recent messages for each session are loaded from the database and sent back as context. |

---

## 🏗️ Architecture

```mermaid
flowchart LR
    U([👤 User]) -->|question| UI[Chat UI<br/>نور]
    UI -->|HTTP| API[.NET API<br/>ASP.NET Core]
    API <-->|EF Core| DB[(Database<br/>ChatMessages)]
    API -->|prompt + tools + history| LLM[llama-server<br/>Qwen2.5-7B GGUF<br/>127.0.0.1:8081]
    LLM -->|tool call| API
    API -->|tool result| LLM
    LLM -->|final answer| API
    API -->|response| UI
```

---

## 🔄 Request Flow

```mermaid
sequenceDiagram
    autonumber
    participant User
    participant API as .NET API
    participant DB as Database
    participant LLM as Qwen2.5 (llama-server)

    User->>API: Send message (session id)
    API->>DB: Load last N messages for session
    DB-->>API: Chat history
    API->>LLM: System prompt + identity + history + tool definitions
    LLM-->>API: Tool call (e.g. query data)
    API->>DB: Execute tool query
    DB-->>API: Rows
    API->>LLM: Tool result
    LLM-->>API: Final answer
    API->>DB: Save user and assistant messages
    API-->>User: Answer
```

---

## 📊 Performance

These numbers come from a real `llama-server` run on **CPU only** (`-ngl 0`), with a Q4_K_M quantized Qwen2.5-7B model. One request had **1,734 prompt tokens** and generated **103 tokens**.

| Metric | Value |
|---|---|
| Prompt processing | 1,734 tokens in 64.4 s (**~26.9 tok/s**) |
| Generation | 103 tokens in 27.9 s (**~3.7 tok/s**) |
| Total request time | **92.3 s** |

<p align="center">
  <img src="readme-assets/latency_breakdown.png" alt="Latency breakdown" width="85%">
</p>

<p align="center">
  <img src="readme-assets/prompt_progress.png" alt="Prompt progress" width="70%">
</p>

> 💡 **Tip:** Offloading layers to a GPU (`-ngl` greater than 0) should improve both numbers a lot. Benchmark on your hardware and add your results here.

<p align="center">
  <img src="readme-assets/llama-server.png" alt="llama-server startup and timing log" width="85%">
</p>

---

## 🧰 Tech Stack

| Layer | Technology |
|---|---|
| Model | Qwen2.5-7B-Instruct |
| Quantization | GGUF, Q4_K_M |
| Inference | llama.cpp (`llama-server`) |
| Backend | ASP.NET Core (.NET) |
| Data access | Entity Framework Core |
| Experiments | Jupyter Notebook |

---

## 📁 Repository Structure

```text
Internal-Agent-with-model-Qwen-2.5/
├── Api-Internal-Agent/      # .NET API: endpoints, tools, EF Core, system prompt
├── Test-Qwen-Model.ipynb    # Notebook for testing the model and its responses
├── download-model.py        # Script to download the model
└── readme-assets/           # Images and charts used in this README
```

---

## 🚀 Quick Start

### 1. Get the model

```bash
python download-model.py
```

### 2. Quantize to GGUF (llama.cpp)

```bash
# Convert the Hugging Face model to GGUF, then quantize it
python convert_hf_to_gguf.py path/to/Qwen2.5-7B-Instruct --outfile qwen2.5-7b-f16.gguf
llama-quantize qwen2.5-7b-f16.gguf qwen2.5-7b-instruct-Q4_K_M.gguf Q4_K_M
```

### 3. Start the model server

```bash
llama-server -m qwen2.5-7b-instruct-Q4_K_M.gguf --host 127.0.0.1 --port 8081 -ngl 0 -c 8192
```

### 4. Run the .NET API

```bash
cd Api-Internal-Agent
dotnet run
```

The API listens on `http://localhost:5095` by default. Open the chat UI and start asking questions.

---

## ⚙️ Configuration

| Setting | Default | Description |
|---|---|---|
| LLM endpoint | `http://127.0.0.1:8081` | Address of `llama-server` |
| Context size | `8192` | Maximum tokens per slot |
| GPU layers (`-ngl`) | `0` | CPU only. Increase to use a GPU |
| History window | Last N messages | Chat history sent per request |

---

## 🗺️ Roadmap

- [ ] Stream responses token by token to the UI
- [ ] Add more tools (search, reports, ticket creation)
- [ ] Add evaluation: answer accuracy on a test set of questions
- [ ] Benchmark quantization levels (Q4_K_M vs Q5_K_M vs Q8_0)
- [ ] Add GPU benchmark results

---

## 🤝 Contributing

Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

---

## 👤 Author

**Ahmed Abdo** · AI Engineer
[![LinkedIn](https://img.shields.io/badge/LinkedIn-ahmed--abdo--348288257-0A66C2?logo=linkedin&logoColor=white)](https://www.linkedin.com/in/ahmed-abdo-348288257)
[![GitHub](https://img.shields.io/badge/GitHub-AhmedAbdo1612-181717?logo=github&logoColor=white)](https://github.com/AhmedAbdo1612)

---

<p align="center"><i>If this project helped you, consider giving it a ⭐</i></p>
