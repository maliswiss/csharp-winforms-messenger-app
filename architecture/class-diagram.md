# Class Diagram

```mermaid
classDiagram
    direction LR

    class Program {
        <<static>>
        +Main() void
    }

    class MainForm {
        -ChatWindow? _windowA
        -ChatWindow? _windowB
        +MainForm()
        -btnOpenA_Click(sender, e)
        -btnOpenB_Click(sender, e)
        -TryConnectWindows()
        -MainForm_Move(sender, e)
    }

    class ChatWindow {
        -string _myName
        -ChatWindow? _partner
        +event EventHandler~MessageEventArgs~ MessageSent
        +ChatWindow(string name)
        +ConnectPartner(ChatWindow partner)
        +DisconnectPartner()
        -btnSend_Click(sender, e)
        -Partner_MessageSent(sender, e)
        -txtMessage_KeyDown(sender, e)
        -AddToChat(ChatItem item)
    }

    class MessageEventArgs {
        <<sealed>>
        +string From
        +string Text
        +DateTime Time
        +MessageEventArgs(from, text)
    }

    class ChatItem {
        <<sealed, nested>>
        +string From
        +string Text
        +DateTime Time
        +bool IsMine
    }

    EventArgs <|-- MessageEventArgs : inherits

    Program ..> MainForm : starts
    MainForm "1" *-- "2" ChatWindow : owns
    ChatWindow ..> MessageEventArgs : raises
    ChatWindow "1" *-- "*" ChatItem : contains
    ChatWindow "1" --> "0..1" ChatWindow : _partner
```

## Notes

- **Aggregation vs Composition**: `MainForm` *composes* its two `ChatWindow`
  instances — when MainForm closes, the children are closed.
- The `_partner` relationship is a **weak reference** in spirit: when the partner
  closes, we null out the field and unsubscribe the event.
- `MessageEventArgs` and `ChatItem` are both `sealed` — they're data carriers, not
  meant to be extended.
- `ChatItem` is a **nested private class** inside `ChatWindow` because it only
  exists to support the chat list's internal data model. Hiding it from the
  outside world keeps the public API minimal.
