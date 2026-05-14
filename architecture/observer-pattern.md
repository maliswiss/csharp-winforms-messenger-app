# Observer Pattern in This Codebase

The **Observer pattern** (also known as Publish-Subscribe) lets one object
notify other objects about changes without those objects being tightly coupled.

In this MessengerApp, the pattern shows up as **events + delegates**.

---

## The Players

| Role in pattern | Class in this app | What it does |
|-----------------|-------------------|--------------|
| **Subject (Publisher)** | `ChatWindow` (sender) | Declares `event MessageSent` |
| **Observer (Subscriber)** | `ChatWindow` (partner) | Subscribes via `+=` to receive notifications |
| **Notification payload** | `MessageEventArgs` | Carries the data (from, text, time) |

---

## How it looks in code

### Publisher side (any ChatWindow)
```csharp
// 1. Declare the event
public event EventHandler<MessageEventArgs>? MessageSent;

// 2. Raise the event when something happens
private void btnSend_Click(object sender, EventArgs e)
{
    // ... build the message ...
    MessageSent?.Invoke(this, new MessageEventArgs(_myName, clean));
}
```

### Subscriber side (the partner window)
```csharp
// 3. Subscribe to the publisher's event
public void ConnectPartner(ChatWindow partner)
{
    DisconnectPartner();                          // clean up old subscription
    _partner = partner;
    _partner.MessageSent += Partner_MessageSent;  // hook the handler
}

// 4. The handler runs when the event fires
private void Partner_MessageSent(object? sender, MessageEventArgs e)
{
    // React to the message
    AddToChat(new ChatItem(e.From, e.Text, e.Time, isMine: false));
}

// 5. Always unsubscribe — events hold strong references!
public void DisconnectPartner()
{
    if (_partner != null)
    {
        _partner.MessageSent -= Partner_MessageSent;
        _partner = null;
    }
}
```

---

## Why this is better than calling methods directly

### The "wrong" way — direct coupling

```csharp
// ChatWindow A would call B directly:
class ChatWindow {
    private ChatWindow _partner;

    private void btnSend_Click(...) {
        _partner.ReceiveMessage(text);  // tight coupling
    }
}
```

Problems with this:
- ❌ A *knows about* B's `ReceiveMessage` method
- ❌ Adding a third subscriber (e.g. a logger) requires changing A
- ❌ Can't have zero subscribers — null check needed everywhere
- ❌ Testing A requires a real B

### The Observer way — loose coupling

```csharp
// ChatWindow doesn't care who's listening:
class ChatWindow {
    public event EventHandler<MessageEventArgs>? MessageSent;

    private void btnSend_Click(...) {
        MessageSent?.Invoke(this, new MessageEventArgs(...));
    }
}
```

Benefits:
- ✅ Publisher knows nothing about subscribers
- ✅ Add a logger? Just `chat.MessageSent += LogIt;` — A unchanged
- ✅ Zero subscribers? `?.Invoke` is a no-op
- ✅ Testing: provide a mock subscriber, observe the event

---

## Common pitfalls (and how this code avoids them)

### Pitfall 1: Forgotten unsubscription = memory leak
```csharp
_publisher.SomeEvent += MyHandler;
// later... never unsubscribed
// → publisher keeps a strong reference to subscriber forever
// → subscriber can't be garbage collected
```

**Fix in this codebase:** `DisconnectPartner()` is called on close, and inside
`ConnectPartner()` itself, so a re-connection never accumulates handlers.

### Pitfall 2: Cross-thread UI access
Events can fire from any thread. If a handler touches UI controls, the runtime
throws `InvalidOperationException`.

**Fix:** `Partner_MessageSent` checks `InvokeRequired` and re-dispatches via
`BeginInvoke`.

### Pitfall 3: Subscribing twice by accident
```csharp
_publisher.SomeEvent += MyHandler;
_publisher.SomeEvent += MyHandler;   // oops, now fires twice
```

**Fix:** `ConnectPartner()` always calls `DisconnectPartner()` first.

---

## Where else you'll see this pattern

The Observer pattern is **everywhere** in .NET:
- All UI events (`Click`, `KeyDown`, `Move`)
- `INotifyPropertyChanged` (WPF / MVVM data binding)
- `EventAggregator` (Prism / Caliburn.Micro)
- `ReactiveExtensions` (`IObservable<T>`)
- Domain events in DDD architectures
- WebHooks (HTTP-level Pub/Sub)

Understanding it on a small example (this app) makes all of those instantly
familiar.
