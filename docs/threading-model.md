# Threading Model

WinForms has **one UI thread**. Every control belongs to that thread. Touching a
control from another thread throws. This document explains how the MessengerApp
handles this.

---

## The fundamental rule

> "You may only access a Windows Forms control from the thread that created it."

In practice that means: the UI thread, which runs `Application.Run(...)` in
`Program.cs`.

```csharp
[STAThread]
static void Main()
{
    ApplicationConfiguration.Initialize();
    Application.Run(new MainForm());   // ← this thread becomes "the UI thread"
}
```

`[STAThread]` is the *Single-Threaded Apartment* attribute — required for any
WinForms or COM-interop code.

---

## How events flow in this app

```mermaid
flowchart LR
    A[Button Click<br/>fires on UI thread] --> B[btnSend_Click handler<br/>UI thread]
    B --> C[MessageSent event raised<br/>UI thread]
    C --> D[Partner_MessageSent handler<br/>UI thread]
    D --> E[AddToChat<br/>UI thread - safe]
```

In *this specific application*, all events originate from button clicks on the
UI thread, so the handlers also run on the UI thread. **`InvokeRequired` is
always `false` in practice.**

So why include the check?

---

## Defensive programming

```csharp
private void Partner_MessageSent(object? sender, MessageEventArgs e)
{
    if (InvokeRequired)
    {
        BeginInvoke(new Action(() => Partner_MessageSent(sender, e)));
        return;
    }
    // ... touch UI controls safely ...
}
```

Reasons to keep this check even when "not needed today":

1. **Future-proof**: if someone later adds a `Timer` or background `Task` that
   raises `MessageSent`, the code keeps working
2. **Re-usable**: this pattern is identical for every cross-thread event,
   so practicing it builds muscle memory
3. **Cheap**: `InvokeRequired` is a fast field read; the check costs nothing

If I knew for a fact the event would never come from another thread, I'd remove
the check. But that's a strong assumption that often turns out wrong.

---

## `Invoke` vs `BeginInvoke` — the right choice

```csharp
// Synchronous — blocks until UI thread runs the delegate
control.Invoke(new Action(() => DoSomething()));

// Asynchronous — queues the delegate and returns immediately
control.BeginInvoke(new Action(() => DoSomething()));
```

| | Use `Invoke` | Use `BeginInvoke` |
|---|---|---|
| Need return value | ✅ | ❌ |
| Just fire-and-forget | ❌ (overhead) | ✅ |
| Risk of deadlock | ✅ (callable from any thread, may block) | ❌ |

For event handlers, **`BeginInvoke` is almost always correct** — we don't need
a return value, and deadlock-free is always good.

### Concrete deadlock scenario `Invoke` could cause:

```
Thread X: holding lock L, calls control.Invoke(...) → blocks waiting for UI
UI thread: while running another handler, wants lock L → blocks waiting for X
→ both threads stuck forever
```

`BeginInvoke` posts the message and returns; the UI thread picks it up when free.

---

## Memory model

C# events with `+=` are **delegate addition** under the hood:

```csharp
publisher.MessageSent += handler;
// becomes (conceptually):
publisher.MessageSent = (EventHandler<MessageEventArgs>)Delegate.Combine(
    publisher.MessageSent, handler);
```

The publisher's invocation list holds **strong references** to subscribers. This
is the source of memory leaks if subscribers don't unsubscribe.

In this app, `DisconnectPartner()` ensures the publisher releases its reference
to the subscriber, freeing both for garbage collection.

---

## Async / await — why not used here

`async`/`await` is more idiomatic in modern .NET for I/O-bound work. For this
app:
- All work is synchronous (no network, no disk)
- The chat is local — no awaiting anything

If this app were extended to talk over TCP, sockets, or HTTP, I'd reach for
`async Task` + `await` instead of `BeginInvoke` for the I/O parts. The UI
marshaling pattern would still apply at the boundary between background work
and UI updates.
