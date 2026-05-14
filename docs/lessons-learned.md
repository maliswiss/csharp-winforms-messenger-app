# Lessons Learned

## What I'd do the same

### Documenting as I went
Writing XML doc comments on each member as I wrote it (rather than at the end)
forced me to **think about contracts**: what does this method promise? What does
it require? It also kept the IntelliSense useful while I was building, not just
for graders later.

### Sealed by default
Marking `MessageEventArgs` and `ChatItem` as `sealed` cost me nothing and made
intent obvious. I'd do this for any data-only type from now on.

### `?` nullability everywhere
Once I enabled `<Nullable>enable</Nullable>`, the compiler caught several bugs
I'd have hit at runtime — accessing `_partner` without checking for null after
disconnect, for example.

### Event-driven from day 1
Even though a shared list would have been easier, sticking to the Observer
pattern paid off when I wrote the unit-test-like manual tests: I could "fake" a
partner just by attaching a lambda to the event.

---

## What I'd do differently next time

### Use WPF + MVVM
WinForms code-behind is a fine starting point but doesn't scale. For anything
beyond a single-window toy, MVVM with WPF makes testing dramatically easier.

### Bind to ObservableCollection
The `lstChat` ListBox is populated imperatively via `AddToChat`. With WPF
data-binding, I'd bind the ListBox to an `ObservableCollection<ChatItem>` and
let the framework handle updates.

### Use `Reactive Extensions` for the event
`IObservable<MessageEventArgs>` would compose better than `EventHandler` —
filtering, throttling, combining events all become one-liners.

### Add unit tests
The PROG2 brief didn't require automated tests, but `ChatWindow.ConnectPartner`
and `DisconnectPartner` should each have a small xUnit test. I'd add:
- "Subscribing twice doesn't duplicate handlers"
- "Disconnecting releases the reference (no leak)"
- "Sending raises the event with correct payload"

### Async message persistence
A real chat would persist messages. I'd add a `IMessageStore` interface, an
implementation backed by SQLite, and call it `await _store.AppendAsync(msg)`
inside `btnSend_Click`. That'd also be a nice place to practice
`ConfigureAwait(false)` and exception handling.

---

## What surprised me

### How much the C# 8+ nullable feature catches
I expected it to be cosmetic. It's not. The compiler refused to build with
`_partner.MessageSent` until I added the null check. That was a real bug —
without nullable analysis I'd have shipped a `NullReferenceException`.

### Designer code is just C#
`MainForm.Designer.cs` and `ChatWindow.Designer.cs` look intimidating but are
plain partial classes. Once I read them, I could even tweak them by hand when
the designer behaved oddly.

### `SystemSounds.Asterisk` is platform-aware
On Windows it plays the OS's notification sound. On Wine / non-Windows, it's a
no-op. Cross-platform free, no extra DLL needed.

### XML doc comments + IntelliSense is a gift
Hovering over `MessageSent` in my own code shows my own description. It feels
silly until you come back to the code three weeks later — then it's gold.

---

## Skills practiced (concrete checklist)

- [x] WinForms project setup with .NET 8
- [x] Event declaration and invocation (`event EventHandler<T>`)
- [x] Delegate composition (`+=` / `-=`)
- [x] Custom `EventArgs` derived class
- [x] `sealed` class modifier
- [x] Nullable reference types (`?`)
- [x] `readonly` fields
- [x] Partial classes (designer + code-behind split)
- [x] Thread-safe UI updates with `InvokeRequired` + `BeginInvoke`
- [x] XML documentation comments with `<see cref="..." />`
- [x] Doxygen configuration and HTML output
- [x] MSBuild XML (`.csproj`) configuration
- [x] Solution files (`.sln`)
- [x] Application-level configuration (`STAThread`, `ApplicationConfiguration`)
- [x] Form lifecycle events (`Move`, `FormClosed`)
- [x] Modal dialogs (`MessageBox`)
- [x] System sounds (`SystemSounds.Asterisk`)
