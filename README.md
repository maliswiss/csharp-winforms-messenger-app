# 💬 C# WinForms Messenger App

> **A two-window WinForms chat application demonstrating event-driven programming, the Observer pattern, and thread-safe UI updates in C# / .NET.**

[![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![WinForms](https://img.shields.io/badge/WinForms-0078D6?style=flat-square&logo=windows&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)
[![Doxygen](https://img.shields.io/badge/Doxygen-2C4AA8?style=flat-square&logo=doxygen&logoColor=white)](https://www.doxygen.nl/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](https://opensource.org/licenses/MIT)

---

## 📖 Engineering Notes — MALI GIBB Informatik HF

This project was built for **PROG2** (Programming 2) at GIBB Bern. The brief was: build a two-window chat application using **Windows Forms**, where the windows communicate through **events and delegates** rather than direct method calls. The goal was to internalize the **Observer pattern** — one of the foundational object-oriented design patterns — and to produce code that is properly documented (XML doc comments + Doxygen output).

I treated this as a real engineering deliverable: clean separation of concerns, sealed classes where appropriate, null-safety annotations, thread-safe UI marshaling, and inline documentation for every public member.

### 🎯 Project Goals

- Build a working two-window chat in C# / WinForms
- Use **events + delegates** (no direct cross-window method calls)
- Apply the **Observer pattern** — sender publishes, receiver subscribes
- Document every public class and member with **XML doc comments**
- Generate browsable HTML docs with **Doxygen**
- Handle **thread-safety** in UI callbacks
- Avoid **memory leaks** (proper event unsubscription on close)

### 🛠️ What I Built

| Component | File | Role |
|-----------|------|------|
| **Program** | `Program.cs` | Application entry point, starts `MainForm` |
| **MainForm** | `MainForm.cs` | Coordinator window — opens/connects A and B |
| **ChatWindow** | `ChatWindow.cs` | The actual chat window (used twice: A and B) |
| **MessageEventArgs** | `MessageEventArgs.cs` | Event payload (sender, text, timestamp) |
| **ChatItem** | (nested in ChatWindow) | Internal message model |

### 🧠 Key Technical Learnings

- **Events vs methods** — events let publishers stay ignorant of who's listening. The two ChatWindows don't know about each other's internals; they just publish `MessageSent` and let whoever's listening react.
- **`?` null-safety** — `private ChatWindow? _partner;` makes it explicit that this field can be null, and the compiler forces null checks before access.
- **`InvokeRequired` / `BeginInvoke`** — events can fire from any thread. UI controls can only be touched from the UI thread. The `BeginInvoke` marshal is mandatory.
- **`sealed` classes** — for types I never want anyone to inherit from. Documents intent and helps the JIT compiler optimize.
- **Event unsubscription** — every `+=` needs a matching `-=` or you leak the subscriber. `DisconnectPartner()` and `FormClosed` handlers ensure this.

### 🧩 Problems I Solved

| Problem | Root Cause | Solution |
|---------|-----------|----------|
| App crashed when partner closed | Listening to disposed object's event | Set `_partner = null` in `FormClosed` handler |
| Messages lost from non-UI thread | UI controls touched from event thread | `InvokeRequired` + `BeginInvoke` pattern |
| Enter key didn't send message | KeyDown not handled | Subscribed to `txtMessage.KeyDown` |
| Double-subscribed events on reconnect | Old subscription not removed | `DisconnectPartner()` unsubscribes first |
| MainForm move didn't drag children | No Move event handler | Subscribed `Move += MainForm_Move`, reposition windows |

---

## 🗂️ Repository Structure

```
csharp-winforms-messenger-app/
│
├── 📁 src/
│   └── MessengerApp/
│       ├── Program.cs               ← Entry point (STAThread, ApplicationConfig)
│       ├── MainForm.cs              ← Coordinator, opens windows A and B
│       ├── MainForm.Designer.cs     ← Auto-generated layout code
│       ├── ChatWindow.cs            ← The chat window (instantiated twice)
│       ├── ChatWindow.Designer.cs   ← Auto-generated layout code
│       └── MessageEventArgs.cs      ← Event payload class
│
├── 📁 architecture/
│   ├── class-diagram.md             ← UML class diagram (Mermaid)
│   ├── event-flow.md                ← Sequence diagram for message flow
│   └── observer-pattern.md          ← Pattern explanation with this codebase
│
├── 📁 doxygen/
│   ├── Doxyfile                     ← Doxygen config (generates HTML docs)
│   └── README.md                    ← How to regenerate docs
│
├── 📁 docs/
│   ├── design-decisions.md          ← Why I made each architectural choice
│   ├── threading-model.md           ← Deep dive on InvokeRequired
│   └── lessons-learned.md           ← Retrospective
│
├── 📁 screenshots/
│   └── README.md                    ← Capture index
│
├── 📄 .gitignore                    ← .NET-specific
├── 📄 LICENSE                       ← MIT
└── 📄 README.md                     ← You are here
```

---

## ⚡ Build & Run

### Prerequisites
- **.NET 8 SDK** (or later)
- **Windows 10+** (WinForms is Windows-only)
- Visual Studio 2022 / VS Code / `dotnet` CLI

### Using the CLI
```bash
cd src/MessengerApp
dotnet build
dotnet run
```

### Using Visual Studio
1. Open the folder `src/MessengerApp/`
2. Press `F5` (Debug → Start Debugging)

### Using the App
1. The `MainForm` window appears with two buttons
2. Click "Open A" — window A slides in on the left
3. Click "Open B" — window B slides in on the right
4. Type in either window's text box, hit **Enter** or click "Send"
5. The other window receives the message and plays a notification sound

---

## 🏗️ Architecture

```mermaid
classDiagram
    class Program {
        +Main()
    }
    class MainForm {
        -ChatWindow? _windowA
        -ChatWindow? _windowB
        +btnOpenA_Click()
        +btnOpenB_Click()
        -TryConnectWindows()
        -MainForm_Move()
    }
    class ChatWindow {
        -string _myName
        -ChatWindow? _partner
        +event MessageSent
        +ConnectPartner(partner)
        +DisconnectPartner()
        -btnSend_Click()
        -Partner_MessageSent()
        -AddToChat()
    }
    class MessageEventArgs {
        +string From
        +string Text
        +DateTime Time
    }
    class ChatItem {
        +string From
        +string Text
        +DateTime Time
        +bool IsMine
    }

    Program --> MainForm : starts
    MainForm o-- ChatWindow : creates 2
    ChatWindow ..> MessageEventArgs : raises event with
    ChatWindow *-- ChatItem : contains list of
    ChatWindow --> ChatWindow : partner reference
```

### Message Flow (Sequence)

```mermaid
sequenceDiagram
    actor U as User in Window A
    participant WA as ChatWindow A
    participant WB as ChatWindow B
    participant UI as B's UI thread

    U->>WA: types "hello", clicks Send
    WA->>WA: validate + AddToChat (own side)
    WA->>WB: MessageSent event raised
    Note over WB: Subscribed via ConnectPartner
    WB->>UI: InvokeRequired? Yes → BeginInvoke
    UI->>WB: AddToChat (partner side)
    UI->>UI: SystemSounds.Asterisk.Play()
```

See [`architecture/event-flow.md`](./architecture/event-flow.md) for the full diagram.

---

## 📚 Documentation Strategy

Every public class and member has **XML doc comments** (`/// <summary>...`).
Doxygen converts these into a browsable HTML site.

### Regenerating the docs
```bash
cd doxygen
doxygen Doxyfile
# Output: docs/html/index.html
```

### Why both XML docs AND Doxygen?
- XML docs are the .NET standard — IDE tooltips, IntelliSense, code analyzers consume them
- Doxygen produces **link-rich HTML** with class diagrams, call graphs, and inheritance graphs
- The two complement each other: IDE for developers, HTML for reviewers

---

## 🎯 Design Patterns Demonstrated

| Pattern | Where | How |
|---------|-------|-----|
| **Observer** | `MessageSent` event in `ChatWindow` | Publisher (sender) doesn't know who's listening |
| **Composition** | `MainForm` contains `ChatWindow` instances | "Has-a" relationship |
| **Encapsulation** | `_myName`, `_partner` are private | Internal state hidden behind methods |
| **Null Object alternative** | `ChatWindow?` partner can be null | Caller checks `if (_partner != null)` |

---

## 📜 Course Context

- **Module:** PROG2 (Programming 2)
- **Institution:** GIBB Berufsfachschule Bern
- **Programme:** HF Informatik (Plattformentwicklung)
- **Semester:** Winter 2024/2025
- **Assessment basis:** XML-documented code + Doxygen output + functional demo

---

## 👤 Author

**MALI GIBB Informatik HF**
HF Informatik (Plattformentwicklung) @ GIBB Bern

---

## 📄 License

This project is licensed under the MIT License — see the [LICENSE](./LICENSE) file for details.
