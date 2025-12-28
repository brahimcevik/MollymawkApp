# Mollymawk Cognitive Assessment Application

Professional cognitive assessment application built with .NET 8 and WPF, featuring multiple assessment modules including a sophisticated Auditory Memory module.

## Features

### Core Modules
- **Arithmetic Module**: Mathematical problem-solving assessment
- **Number Sequence Module**: Pattern recognition and sequence analysis
- **Auditory Memory Module**: Professional auditory memory assessment with adaptive difficulty

### Professional Auditory Memory Module
- **10 Task Types**: Count Odd/Even, Sum, First/Last, Largest/Smallest, Position Query, Reverse Sequence, Compare, Mixed Instructions, and more
- **4 Difficulty Levels**: Adaptive progression from Level 1 (Easy) to Level 4 (Expert)
- **Multi-Stage Flow**: 6 distinct phases per question (Preview → Listening → Thinking → Prompt → Answer → Feedback)
- **Professional Audio**: Azure TTS support with Windows TTS fallback
- **Advanced Scoring**: Speed bonuses and difficulty multipliers
- **Professional UI**: Modern dark theme with waveform animations

## Architecture

- **Clean/Onion Architecture**: Separation of concerns with Core, Data, ViewModels, and UI layers
- **MVVM Pattern**: Using CommunityToolkit.Mvvm
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection
- **Database**: SQLite with Entity Framework Core

## Requirements

- .NET 8 SDK
- Windows (WPF application)
- Visual Studio 2022 or later (recommended)

## Getting Started

1. Clone the repository:
```bash
git clone <repository-url>
cd MollymawkApp
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the solution:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run --project src/MollymawkApp.UI
```

## Configuration

### Azure Text-to-Speech (Optional)

For enhanced audio quality:

1. Get Azure Cognitive Services API Key
2. Open Settings in the application
3. Enable "Use Azure Cognitive Services TTS"
4. Enter API Key and Region
5. Save Settings

The application will automatically fall back to Windows TTS if Azure is unavailable.

## Project Structure

```
MollymawkApp/
├── src/
│   ├── MollymawkApp.Core/          # Domain models, interfaces, services
│   ├── MollymawkApp.Data/          # Database context and repositories
│   ├── MollymawkApp.ViewModels/    # MVVM view models
│   └── MollymawkApp.UI/            # WPF user interface
├── docs/                           # Documentation
└── README.md
```

## Documentation

- [Auditory Module Design](docs/AUDITORY_MODULE_DESIGN.md)
- [Implementation Summary](docs/IMPLEMENTATION_SUMMARY.md)
- [Quick Start Guide](docs/QUICK_START.md)

## Logging

The application logs to:
- Debug output (Visual Studio Output window)
- `app.log` file in the application directory

## License

[Specify your license here]

## Contributing

[Contributing guidelines]

## Authors

[Your name/team]

