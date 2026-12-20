# GenAI .NET

A .NET 10 sample solution that uses Ollama for chat completions. Docker is used **only for Ollama**; the Web API and any UI run locally.

## Projects

- `Core_AI` — reusable Ollama-backed `CoreAI` service.
- `TextCompletion_WebAPI` — ASP.NET Core API with a streaming chat endpoint.
- `TextCompletion_Ollama` — console sample that calls `CoreAI`.
- `TextCompletion` — GitHub Models/OpenAI-compatible console sample.

## Prerequisites

- .NET 10 SDK
- Docker Desktop with Docker Compose

## Start Ollama

From the repository root, start the Ollama container and pull the configured Compose model:

```powershell
docker compose up -d
```

Compose publishes Ollama at `http://localhost:11434` and stores downloaded models in the `ollama_data` Docker volume. The first model download may take a while. Check service status and logs with:

```powershell
docker compose ps
docker compose logs -f ollama-model
```

The default model is `llama3.2:latest`. To use another model, set `OLLAMA_MODEL` before starting Compose. For example, in PowerShell:

```powershell
$env:OLLAMA_MODEL = "qwen3.5:4b"
docker compose up -d
```

The API model must match the model pulled into Ollama. Set `Ollama:Model` in `TextCompletion_WebAPI/appsettings.json`, or override it when launching the API:

```powershell
$env:Ollama__Model = "qwen3.5:4b"
dotnet run --project .\TextCompletion_WebAPI\TextCompletion_WebAPI.csproj --launch-profile http
```

For local API execution, the endpoint is `http://localhost:11434` by default. If you have an existing `OLLAMA_MODEL` value in the shell, ensure it matches the API's configured model.

## Run the API

With Ollama running, start the API from the repository root:

```powershell
dotnet run --project .\TextCompletion_WebAPI\TextCompletion_WebAPI.csproj --launch-profile http
```

The HTTP launch profile listens at `http://localhost:5008`. The HTTPS profile also listens at `https://localhost:7147`.

## Call the streaming chat API

Send a `POST` request to `/api/chat/stream` with a JSON message. Example using `curl`:

```powershell
curl.exe -N -X POST http://localhost:5008/api/chat/stream `
  -H "Content-Type: application/json" `
  -d '{"message":"What is AI?"}'
```

The response is Server-Sent Events (SSE):

- `message` events contain a JSON object with a `text` chunk, for example `data: {"text":"..."}`.
- `done` indicates that the assistant finished generating the response.
- `error` indicates the assistant could not complete the response.

The API allows browser requests from `http://localhost:3000` for local UI development. Since this endpoint uses `POST` with a request body and streams SSE, browser clients should use `fetch()` and read the response body stream; native `EventSource` only supports `GET`.

## Stop Ollama

Stop the containers but keep the downloaded models:

```powershell
docker compose down
```

To also delete the downloaded models, remove the persistent volume explicitly:

```powershell
docker compose down --volumes
```
