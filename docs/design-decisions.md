# Design Decisions

Every architectural choice in this codebase, with the reasoning behind it.

---

## 1. Why WinForms instead of WPF?

The PROG2 module brief specified WinForms. Beyond that:

- **WinForms is simpler** — no XAML, no MVVM ceremony, ideal for learning events
- **The event model is identical** in both, so what I learn applies to WPF too
- **Designer support** is mature; auto-generated code is well-documented

WPF would be the better long-term choice for new applications, but the principle
of this lab is *understand events*, and WinForms gets there with the least
distraction.

---

## 2. Why two windows that talk via events, instead of one shared list?

A shared list (`List<Message>` in `MainForm`) would have worked, but defeated the
point of the assignment. The whole exercise is:

- **Decouple producers from consumers**
- Practice the **Observer pattern** explicitly
- Build a foundation for understanding how `INotifyPropertyChanged`,
  reactive frameworks, and message buses work

A shared collection is **state coupling**. Events are **behavioral coupling**
— and weaker than state coupling, so easier to test and evolve.

---

## 3. Why `EventHandler<MessageEventArgs>` instead of a custom delegate?

```csharp
// Option A (chosen)
public event EventHandler<MessageEventArgs>? MessageSent;

// Option B
public delegate void MessageHandler(string from, string text);
public event MessageHandler? MessageSent;
```

I picked Option A because:
- **`EventHandler<T>` is the .NET convention** — recognizable to anyone reading
- It enforces the standard `(sender, args)` signature
- It plays well with reactive frameworks (Rx, async patterns)
- Custom delegates have their place, but not for simple notifications

---

## 4. Why `sealed` on `MessageEventArgs` and `ChatItem`?

```csharp
public sealed class MessageEventArgs : EventArgs { ... }
private sealed class ChatItem { ... }
```

Reasons:
- **Communicates intent** — "I never expect this to be subclassed"
- **JIT can devirtualize** method calls on sealed types → small perf win
- **API stability** — adding a virtual member to a sealed class is non-breaking;
  to an unsealed class, it might break subclasses

Both classes here are **data carriers** (POJOs in Java terms, DTOs in some
.NET parlance). They have no behavior worth subclassing.

---

## 5. Why nullable annotations (`ChatWindow?`)?

```csharp
private ChatWindow? _partner;
```

With `<Nullable>enable</Nullable>` in the csproj:
- The compiler **flow-analyzes** every dereference
- I get a warning if I try `_partner.MessageSent` without a null check
- Refactoring is safer — adding `_partner = null` somewhere forces me to check
  all call sites

Without nullable annotations, this is just discipline. With them, it's enforced.

---

## 6. Why store `_myName` as `readonly`?

```csharp
private readonly string _myName;
```

The window's name is set once in the constructor and never changes. Making it
`readonly` prevents accidental mutation and signals intent.

---

## 7. Why does `MainForm` track child window references?

```csharp
private ChatWindow? _windowA;
private ChatWindow? _windowB;
```

So that:
1. Clicking "Open A" twice doesn't open two A's — instead focuses the existing one
2. Moving the main form drags the children with it
3. When the child closes, we can null out the field

If I didn't track them, the children would still work but coordination would be
impossible.

---

## 8. Why `BeginInvoke` instead of `Invoke`?

```csharp
if (InvokeRequired)
{
    BeginInvoke(new Action(() => Partner_MessageSent(sender, e)));
    return;
}
```

- **`Invoke`** blocks the calling thread until the UI thread runs the delegate
- **`BeginInvoke`** queues it and returns immediately

If the publisher and subscriber are on different threads, `Invoke` can
**deadlock** if the UI thread is waiting on the publisher's thread. `BeginInvoke`
sidesteps that entirely.

For pure UI events (button clicks), the events already fire on the UI thread,
so the `InvokeRequired` check is a no-op — but defensive code costs nothing and
saves you when an event ever comes from a timer or background worker.

---

## 9. Why `using` statements grouped at the top, not inside the namespace?

```csharp
using System;
using System.Windows.Forms;

namespace MessengerApp
{
    ...
}
```

This is the WinForms convention (older Roslyn templates). Newer .NET 6+ uses
**implicit usings** in csproj — see `<ImplicitUsings>enable</ImplicitUsings>`.
I kept explicit usings for clarity in the educational context.

---

## 10. Why XML doc comments on private members?

Conventional wisdom says "document public APIs only." In this codebase I
documented private members too because:

- **The assessment is the code itself** — graders read everything
- **It's a learning exercise** — the docs explain my thinking
- **Doxygen output** is more useful when private internals are also commented

In a production library I'd document only the public surface to avoid noise in
the consumer-facing API docs.
