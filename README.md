# MSMQ Communication Demo

## Overview
MSMQ Communication Demo is a Windows Forms sample that showcases two classic messaging patterns—point-to-point delivery and request/response exchanges—implemented on top of Microsoft Message Queuing (MSMQ). The solution spins up a client and a server application that share a set of strongly typed messages and a light abstraction over the MSMQ API, making it easier to understand how to build reliable, asynchronous workflows with queues.

The code targets **.NET 8** and uses private queues that are created automatically when the applications start. It is intended for developers who want to explore MSMQ concepts without dealing with infrastructure boilerplate.

## Solution structure
| Project | Type | Description |
| ------- | ---- | ----------- |
| `DemoClient` | Windows Forms app | Client UI that sends messages to the server and shows incoming responses. |
| `DemoServer` | Windows Forms app | Server UI that listens for client messages and can reply or broadcast data. |
| `MSMQ` | Class library | Queue communicator wrappers for point-to-point and request/response patterns. |
| `SharedClassLibrary` | Class library | Serializable DTOs, queue name constants, and helper utilities shared by the apps. |

```
MSMQ-communication-demo
├── DemoClient
├── DemoServer
├── MSMQ
└── SharedClassLibrary
```

## Messaging patterns demonstrated
### Point-to-point
* Uses `MessageQueuePointToPointCommunicator` to exchange messages between dedicated client and server queues.
* Demonstrates sending text snippets and timestamps from both directions.
* Relies on the `DataReceived` event to surface incoming queue messages to the WinForms UI.

### Request/response
* Uses `MessageQueueRequestResponseCommunicator` to correlate requests with server replies through MSMQ correlation IDs.
* The client sends a `ClientRequestTextStatusMessage`, waits asynchronously for a reply, and surfaces timeouts to the UI.
* The server produces a delayed `ServerResponseTextStatusMessage`, simulating long-running processing before acknowledging the request.

## Prerequisites
* Windows 10/11 with **Microsoft Message Queuing (MSMQ)** enabled.
  * Control Panel → *Turn Windows features on or off* → check **Microsoft Message Queue (MSMQ) Server**.
  * Or run as Administrator: `Enable-WindowsOptionalFeature -Online -FeatureName MSMQ-Server`.
* [.NET SDK 8.0](https://dotnet.microsoft.com/download) (required for building/running the projects).
* Visual Studio 2022 (optional, but convenient for running the WinForms apps side by side).

## Getting started
1. **Clone the repository**
   ```powershell
   git clone https://github.com/<your-account>/MSMQ-communication-demo.git
   cd MSMQ-communication-demo
   ```
2. **Restore dependencies and build**
   ```powershell
   dotnet restore
   dotnet build MSMQ-communication-demo.sln
   ```
3. **Run the applications**
   *From Visual Studio*: open the solution, set `DemoServer` and `DemoClient` as startup projects, and press **F5**.
   
   *From the command line* (requires two terminals):
   ```powershell
   dotnet run --project DemoServer
   dotnet run --project DemoClient
   ```
   > Both commands must be executed on Windows because MSMQ is not available on Linux/macOS.

4. **Interact with the demo**
   * Launch the server and client windows. The communicators are created automatically on load, provisioning private queues if needed.
   * Use **Send Text** or **Send DateTime** in either app to push point-to-point messages across the queue.
   * In the client, click **Request Text Status** to send a request and observe the delayed response emitted by the server.
   * Use **Clear** to wipe the log window, or **Destroy** to tear down the queue connections.

## Configuration
Queue names and locations are centralized in [`SharedClassLibrary/Constants.cs`](SharedClassLibrary/Constants.cs). By default, the demo uses private queues under the local machine (`.\private$\...`). Update these constants if you want to point to remote queues or different environments.

## Internals
* `MessageQueuePointToPointCommunicator` wraps the MSMQ `MessageQueue` API, handles queue creation, wiring of `ReceiveCompleted`, and raises `DataReceived` events with the deserialized payload.
* `MessageQueueRequestResponseCommunicator` keeps track of pending requests via `TaskCompletionSource`, matches responses by `CorrelationId`, and exposes a `RequestReceived` event for the server-side handler.
* DTOs in `SharedClassLibrary` are marked `[Serializable]` so they can be serialized by the MSMQ `BinaryMessageFormatter`. Each message type updates a thread-safe `InstanceCounter`, showing how to track message counts across the system.

## Troubleshooting
* **`MessageQueueException: The queue does not exist`** → Ensure MSMQ is installed and that your account has permissions to create private queues. The communicators attempt to auto-create missing queues.
* **Timeout when waiting for a response** → The client defaults to a 60-second timeout. Confirm that the server is running and its request handler is active.
* **Permission denied errors** → Run the applications with administrative privileges or adjust queue ACLs. The communicator sets `SYSTEM` and `Everyone` to full control by default.

## License
This project is licensed under the [MIT License](LICENSE).
