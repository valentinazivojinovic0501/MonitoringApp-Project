# MonitoringApp Project

## Project Overview
MonitoringApp is a C# terminal-based application designed to simulate and monitor request performance for applications or services. It tracks request latency, errors, and trends in real-time, providing live terminal visualization, alerting, and CSV exports for offline analysis. 
This project demonstrates key concepts of observability, including metrics, logging, and trend analysis, without integrating real external services or dashboards.  
This project was developed and tested in Visual Studio Code version 10.


## Technology Stack
- Backend: C#, .NET 6  
- Request Simulation: Randomized GET, POST, DBQuery, and ExternalAPI requests  
- Metrics & Logging: Latency tracking, P50/P95/P99 calculations, error detection  
- Terminal Visualization: Color-coded bars, live moving average trends  
- Export: CSV files for full logs and metrics by request type  
- Parallel Simulation: Multi-worker task queue for simulated concurrent request handling  


## Features

### Request Simulation
- Simulates multiple request types: `GET`, `POST`, `DBQuery`, `ExternalAPI`  
- Random latency between 50–250ms per request  
- Random errors (configurable failure rate, default 10%)  
- Multi-worker simulation to mimic parallel processing  
- Requests processed sequentially by each worker to avoid heavy real multi-threading complexity  


### Logging & Alerts
- Terminal-based logging with color-coded indicators:
  * ✅ Success → Green  
  * ⚠️ Slow requests (> threshold) → Yellow  
  * ❌ Errors → Red + beep alert  
- Shows request number, type, latency, and status in real-time  
- Moving average of last 10 requests to detect high-latency trends  


### Terminal Visualization
- Live bar graph of last 20 requests  
- Graph bars colored by request type:
  * GET → Cyan  
  * POST → Magenta  
  * DBQuery → Yellow  
  * ExternalAPI → Blue  
- Highlights slow requests and errors in the terminal  


### Metrics & Analysis
- Latency percentiles: P50, P95, P99  
- Top 5 slowest requests  
- Errors per request type  
- Average latency per request type  
- Moving average trends for last N requests  


### CSV Export
- `metrics_yyyy-MM-dd_HH-mm-ss.csv` → full request log  
- `metrics_by_type_yyyy-MM-dd_HH-mm-ss.csv` → aggregated metrics per request type   


## Setup & Run Instructions
1. Have Visual Studio Code (VS Code) installed.
2. Open VS Code.
3. Open the project folder `MonitoringProject`.   
4. Open a terminal (Command Prompt, PowerShell, or Terminal on macOS/Linux):
```bash
cd MonitoringApp
dotnet run
```
