# Aspire.Microsoft365.Playground

A sample project created to test and demonstrate the integration of **Microsoft 365** with **.NET Aspire**, using a custom extension for the M365 Playground.

## 📋 Description

This repository was created as an experimentation environment to explore the potential of integrating .NET Aspire with Microsoft 365. The main objective is to test a dedicated extension for the M365 Playground, providing a practical example of how to orchestrate cloud-native applications that interact with Microsoft 365 services.

## 🏗️ Project Structure

The project is organized following the standard .NET Aspire architecture:

```
src/
├── M365AgentAspire.AppHost/          # Aspire Orchestrator
├── M365AgentAspire.EmulatorAPI/      # API for M365 services emulation
├── M365AgentAspire.TeamsAPI/         # API for Microsoft Teams integration
└── M365AgentAspire.ServiceDefaults/  # Shared configurations and defaults
```

### Main Components

- **AppHost**: The heart of Aspire orchestration, manages the application lifecycle and dependencies
- **EmulatorAPI**: Provides a local development environment simulating Microsoft 365 services
- **TeamsAPI**: Implements Microsoft Teams integration features
- **ServiceDefaults**: Contains common configurations and service defaults shared across projects

## 🚀 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or higher
- [.NET Aspire](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview)
- Visual Studio 2022 (17.9+) or Visual Studio Code with C# extensions
- Microsoft 365 account (for testing real integration)

## 🔧 Installation and Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/andreatosato/Aspire.Microsoft365.Playground.git
   cd Aspire.Microsoft365.Playground
   ```

2. **Run the AppHost**
   ```bash
   cd src/M365AgentAspire.AppHost
   dotnet run
   ```

3. **Access the Aspire Dashboard**
   
   Once started, open your browser at the address indicated in the terminal (typically `http://localhost:15000` or `https://localhost:17000`)

## 🧪 Usage

This project allows you to:

- Test integration with Microsoft Teams through exposed APIs
- Use the emulator for local development without continuous connection to M365 services
- Explore orchestration patterns with .NET Aspire in Microsoft 365 scenarios

## 🎯 Playground Goals

This playground was developed to:

1. **Validate** the M365 extension for .NET Aspire
2. **Demonstrate** integration patterns with Microsoft 365
3. **Provide** an isolated and reproducible testing environment
4. **Explore** cloud-native orchestration capabilities with Aspire

## 📚 Useful Resources

- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Microsoft 365 Developer Platform](https://developer.microsoft.com/microsoft-365)
- [Microsoft Teams API](https://learn.microsoft.com/microsoftteams/platform/)

## 🤝 Contributing

This is an experimentation project. Feel free to explore, test, and suggest improvements!

## 📝 License

This project is provided "as-is" for testing and demonstration purposes.

## 👤 Author

**Andrea Tosato** - [@andreatosato](https://github.com/andreatosato)

---

*Project created to test the Microsoft 365 Playground extension with .NET Aspire*