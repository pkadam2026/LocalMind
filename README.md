# LocalMind

LocalMind is a local AI chat application. The repository contains an ASP.NET Core API, a reusable Ollama chat engine, and a Next.js chat UI. Docker is used only to run Ollama; the API and UI run locally during development.

## Project layout

- `LocalMind.CoreAI` — Ollama-backed chat engine and streaming abstraction.
- `LocalMind.API` — ASP.NET Core API exposing the streaming chat endpoint.
- `local-mind-ui` — Next.js and React chat interface.
- `docker-compose.yml` — Ollama service and one-time model download service.

## Prerequisites

- .NET 10 SDK
- Node.js and npm
- Docker Desktop with Docker Compose

## Start Ollama with Docker

Run these commands from the repository root:

```powershell
docker compose up -d
```

Compose starts Ollama on `http://localhost:11434`, downloads the default `llama3.2:latest` model, and stores model files in the persistent `ollama_data` volume. The initial download may take several minutes.

To use a different model, set `OLLAMA_MODEL` before starting Compose. The API must be configured to use the same model:

```powershell
$env:OLLAMA_MODEL = "qwen3.5:4b"
docker compose up -d
```

Check the Ollama and model-pull services:

```powershell
docker compose ps
docker compose logs ollama-model
```

To stop Ollama while preserving downloaded models:

```powershell
docker compose down
```

To also delete the downloaded models, remove the persistent volume:

```powershell
docker compose down --volumes
```

## Run the API

The API defaults to `http://localhost:11434` and `llama3.2:latest`. To use another model, set `Ollama:Model` in API configuration or provide the environment variable `Ollama__Model`.

Example using PowerShell with Qwen:

```powershell
$env:Ollama__Model = "qwen3.5:4b"
dotnet run --project .\LocalMind.API\LocalMind.API.csproj --launch-profile https
```

The HTTPS profile listens at `https://localhost:7188`; the HTTP profile listens at `http://localhost:5202`. For local browser development, the API CORS policy allows `http://localhost:3000`.

## Run the UI

In a separate terminal:

```powershell
Set-Location .\local-mind-ui
Copy-Item .env.example .env.local
npm install
npm run dev
```

Open `http://localhost:3000`. The default UI API URL is `https://localhost:7188/api/chat/stream`, configured in `local-mind-ui/.env.example`. You can override it with `NEXT_PUBLIC_CHAT_STREAM_URL` in `.env.local`.

If the browser rejects the local HTTPS certificate, trust the ASP.NET Core development certificate or temporarily set the UI URL to the API's HTTP profile (`http://localhost:5202/api/chat/stream`).

## Chat API

The UI sends a `POST` request to `/api/chat/stream` with a JSON body:

```json
{
  "message": "What is AI?"
}
```

Example request with curl:

```powershell
curl.exe -N -X POST https://localhost:7188/api/chat/stream `
  -H "Content-Type: application/json" `
  -d '{"message":"What is AI?"}'
```

The response is Server-Sent Events (SSE). `message` events contain text chunks, `done` signals completion, and `error` signals a generation failure. Because this endpoint is a `POST` with a request body, browser clients should use `fetch()` and read the response stream rather than native `EventSource`.
