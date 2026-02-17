# 💬 Real-Time Chat Application

A modern, feature-rich **real-time chat application** built with **.NET 8**, **SignalR**, and **Windows Forms**. This project demonstrates professional software development practices with clean architecture, modern UI/UX, and extensive features.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![SignalR](https://img.shields.io/badge/SignalR-Latest-0078D4?logo=microsoft)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-WinUI-0078D4)
![License](https://img.shields.io/badge/License-MIT-green.svg)

## ✨ Features

### 🚀 Core Features
- ✅ **Real-time messaging** with SignalR
- ✅ **User authentication** with SQLite database
- ✅ **Message history** with persistent storage
- ✅ **File sharing** (images, documents, all file types)
- ✅ **Emoji support** with quick picker
- ✅ **End-to-end encryption** for secure messaging

### 🎨 Modern UI/UX
- ✅ **Dark/Light mode** with instant switching
- ✅ **Custom theme manager** with beautiful color palettes
- ✅ **Smooth animations** and modern design
- ✅ **Responsive layout** optimized for Windows

### 🔔 Smart Features
- ✅ **Windows notifications** with system tray integration
- ✅ **Sound effects** for events (customizable)
- ✅ **Typing indicators** showing who's typing
- ✅ **Message reactions** with emoji (👍 ❤️ 😂 etc.)
- ✅ **Keyboard shortcuts** for power users
- ✅ **Message editing & deletion** with confirmation

### 👥 Collaboration
- ✅ **Multi-user support** with online user list
- ✅ **User presence** (online/offline status)
- ✅ **Connection management** with auto-reconnect
- ✅ **Typing indicators** for all users

## 🏗️ Architecture

```
Simple-Chat-App/
├── 📁 Services/              # Business logic layer
│   ├── SignalRService.cs     # Real-time communication
│   ├── DatabaseService.cs    # Data persistence
│   ├── NotificationService.cs # System notifications
│   ├── ThemeManager.cs       # UI theme management
│   ├── SoundService.cs       # Audio feedback
│   └── ...
├── 📁 Forms/                 # UI Layer
│   ├── LauncherForm.cs       # App entry point
│   ├── LoginForm.cs          # User authentication
│   └── Form1.cs              # Main chat window
├── 📁 Models/                # Data models
│   ├── Message.cs
│   ├── FileMessage.cs
│   └── User.cs
└── 📁 ServerExample/         # SignalR server
    └── ChatHub.cs
```

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11
- Visual Studio 2022 (recommended)

### Installation

```bash
# Clone repository
git clone https://github.com/yourusername/simple-chat-app.git
cd simple-chat-app

# Method 1: Quick start (Recommended)
QuickStart.bat

# Method 2: Interactive menu
START.bat
# Select option 4 (Start Both)

# Method 3: Manual
# Terminal 1 - Server
cd ServerExample
dotnet run

# Terminal 2 - Client
dotnet run
```

## 📖 Usage

### Keyboard Shortcuts
- `Ctrl + D` - Toggle dark mode
- `Ctrl + ,` - Settings
- `Ctrl + L` - Clear chat
- `Shift + ?` - Help
- `Enter` - Send message

### Features
- **Send Messages**: Type and press Enter
- **Share Files**: Click 📎 button
- **Reactions**: Right-click on messages
- **Dark Mode**: Click 🌙 button

## 🛠️ Development

```bash
# Build
dotnet build

# Run
dotnet run

# Database migration
dotnet ef migrations add MigrationName
dotnet ef database update
```

## 🔧 Configuration

### Server (`ServerExample/Program_Server.cs`)
- Port: 5000 (default)
- CORS: Enabled for development

### Client (`Services/SignalRService.cs`)
- Server URL: http://localhost:5000/chathub

## 📊 Tech Stack

- **.NET 8** - Framework
- **SignalR** - Real-time communication
- **Entity Framework Core** - ORM
- **SQLite** - Database
- **Windows Forms** - UI

## 🐛 Troubleshooting

### Port Already in Use
```bash
FixPortInUse.bat
```

### Connection Failed
1. Check server is running
2. Verify firewall settings
3. Ensure port 5000 is available

## 📄 License

MIT License - see [LICENSE](LICENSE) file

## 🙏 Contributing

Pull requests are welcome!

1. Fork the project
2. Create feature branch
3. Commit changes
4. Push to branch
5. Open pull request

## ⭐ Support

Give a ⭐️ if you like this project!

---

**Built with 💻 and ☕**
