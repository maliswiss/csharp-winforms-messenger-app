# Event Flow — Sequence Diagrams

## Scenario 1: Both windows open, A sends a message

```mermaid
sequenceDiagram
    actor U as User
    participant WA as ChatWindow A
    participant WB as ChatWindow B
    participant UI as B's UI Thread

    U->>WA: types "hi", clicks Send
    activate WA
    WA->>WA: validate input (non-empty)
    WA->>WA: AddToChat (self, "hi", now, isMine=true)
    Note over WA: own message bubble shown
    WA->>WB: MessageSent.Invoke(self, new MessageEventArgs("A", "hi"))
    deactivate WA

    activate WB
    Note over WB: Partner_MessageSent handler triggered
    WB->>UI: InvokeRequired?
    alt called from non-UI thread
        UI->>WB: BeginInvoke(() => Partner_MessageSent)
    else already on UI thread
        WB->>WB: proceed directly
    end
    WB->>WB: AddToChat (A, "hi", time, isMine=false)
    Note over WB: incoming message bubble shown
    WB->>WB: SystemSounds.Asterisk.Play()
    deactivate WB
```

## Scenario 2: Connecting a new partner

```mermaid
sequenceDiagram
    participant MF as MainForm
    participant WA as Window A (existing)
    participant WB as Window B (new)

    MF->>WB: new ChatWindow("B")
    MF->>MF: TryConnectWindows()

    Note over MF: both _windowA and _windowB exist
    MF->>WA: a.ConnectPartner(b)
    activate WA
    WA->>WA: DisconnectPartner() (no-op if no prior)
    WA->>WB: subscribe to b.MessageSent
    deactivate WA

    MF->>WB: b.ConnectPartner(a)
    activate WB
    WB->>WB: DisconnectPartner()
    WB->>WA: subscribe to a.MessageSent
    deactivate WB

    Note over WA,WB: Bidirectional event subscription complete
```

## Scenario 3: Closing one window

```mermaid
sequenceDiagram
    participant U as User
    participant WB as Window B
    participant WA as Window A
    participant MF as MainForm

    U->>WB: clicks X (close)
    activate WB
    WB->>WB: FormClosed event fires
    WB->>MF: lambda: _windowB = null
    deactivate WB

    Note over WA: A is still subscribed to B's event
    Note over WA: But B is now disposed — listeners released by GC

    U->>WA: type "still there?", Send
    activate WA
    WA->>WA: AddToChat (self)
    WA->>WA: MessageSent?.Invoke — but no listeners now
    Note over WA: No exception, just silent (correct behavior)
    deactivate WA
```

---

## Why this matters

**Without the `?.Invoke` operator**, raising an event with no subscribers throws
`NullReferenceException`. The null-conditional operator is idiomatic and
required.

**Without `DisconnectPartner()`** during reconnect, the same handler would be
added twice — messages would appear duplicated.

**Without `BeginInvoke`** for cross-thread calls, the application would crash
with `InvalidOperationException: Cross-thread operation not valid`.
