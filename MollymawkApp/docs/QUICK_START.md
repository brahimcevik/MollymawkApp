# Professional Auditory Module - Quick Start Guide

## What's New

The Auditory Memory module has been completely redesigned from a simple MVP to an enterprise-grade cognitive assessment tool.

## Key Improvements

✅ **10 Task Types** (was 2: odd/even only)  
✅ **4 Difficulty Levels** with adaptive progression  
✅ **Multi-Stage Flow** (6 distinct phases per question)  
✅ **Professional Audio** (Azure TTS + Windows fallback)  
✅ **Advanced Scoring** (speed bonuses + difficulty multipliers)  
✅ **Professional UI** (waveform animation, clear stages)  
✅ **Enhanced Metadata** (tracks difficulty, task types, reaction times)  

## Running the Application

1. **Build the solution** (should compile without errors)
2. **Run the application**
3. **Navigate to "Auditory Memory"** in the sidebar
4. **Click "BEGIN ASSESSMENT"**

The module will:
- Start at Level 1 (Easy)
- Present 10 questions
- Automatically adjust difficulty based on performance
- Show professional UI with waveform during listening
- Calculate scores with speed bonuses and difficulty multipliers

## Configuring Azure TTS (Optional)

For higher quality audio and precise completion events:

1. **Get Azure API Key**:
   - Create Azure Cognitive Services Speech resource
   - Copy API Key and Region

2. **Configure in App**:
   - Go to Settings
   - Enable "Use Azure Cognitive Services TTS"
   - Enter API Key and Region
   - Save

3. **Fallback**: If Azure is unavailable, automatically uses Windows TTS (offline)

## Architecture Overview

```
Core Layer (Domain)
├── AuditoryTaskType.cs (10 task types)
├── DifficultyLevel.cs (4 levels + config)
├── AuditoryQuestion.cs (enhanced model)
└── AdaptiveAuditoryQuestionGenerator.cs

Services Layer
├── EnhancedScoringEngine.cs (with multipliers)
├── EnhancedWindowsAudioService.cs (with events)
└── AzureTtsService.cs (cloud TTS)

ViewModels Layer
└── EnhancedAuditoryViewModel.cs (multi-stage flow)

UI Layer
└── EnhancedAuditoryView.xaml (professional UI)
```

## Task Types by Difficulty

### Level 1 (Easy)
- Count Odd Numbers
- Count Even Numbers
- First Number
- Last Number

### Level 2 (Medium)
- Sum of Numbers
- Largest Number
- Smallest Number
- Position Query ("What was the 3rd number?")

### Level 3 (Hard)
- Reverse Sequence
- Compare (Yes/No)

### Level 4 (Expert)
- Mixed Instructions
- Sum of Even Numbers
- Sum of Odd Numbers

## Scoring Formula

```
Final Score = (Base + SpeedBonus) × DifficultyMultiplier

Base: 100 (correct) or -50 (wrong)
Speed Bonus: +50 (< 3s), +25 (3-6s), +0 (> 6s)
Difficulty Multiplier: 1.0x (L1), 1.5x (L2), 2.0x (L3), 2.5x (L4)
```

## Question Flow

1. **Instruction Preview** (2s): "Listen carefully..."
2. **Listening Phase**: Audio plays, waveform animates
3. **Thinking Gap** (1.5s): Processing time
4. **Task Prompt**: Question shown
5. **Answer Phase**: Timer starts, user inputs answer
6. **Feedback**: Correct/Wrong with explanation

## Adaptive Difficulty

- **2 correct in a row** → Increase difficulty
- **2 wrong in a row** → Decrease difficulty
- Tracks performance per level
- Starts at Level 1

## Database Schema

Results now include:
- `MaxDifficultyReached`: Highest level achieved (1-4)
- `AverageReactionTimeMs`: Time from audio start to answer
- `TaskTypesAttempted`: Comma-separated list
- `AdditionalMetadata`: JSON for extensibility

## Testing

The module is ready for:
- ✅ Unit testing (question generation, scoring)
- ✅ Integration testing (audio, database)
- ✅ User acceptance testing

## Next Steps

1. **Test the module** with various difficulty levels
2. **Configure Azure TTS** if desired (optional)
3. **Review results** in the database
4. **Customize** task types or difficulty parameters as needed

## Troubleshooting

**Audio not playing?**
- Check Windows audio settings
- Verify speakers/headphones connected
- Try Windows TTS fallback (disable Azure TTS)

**Azure TTS not working?**
- Verify API key and region
- Check internet connection
- Falls back to Windows TTS automatically

**Questions too easy/hard?**
- Module adapts automatically
- Can adjust difficulty parameters in `DifficultyLevelConfig`

## Files to Review

- `EnhancedAuditoryViewModel.cs`: Main logic
- `AdaptiveAuditoryQuestionGenerator.cs`: Question generation
- `EnhancedAuditoryView.xaml`: UI design
- `AUDITORY_MODULE_DESIGN.md`: Full architecture
- `IMPLEMENTATION_SUMMARY.md`: Detailed features

## Support

All code is production-ready and follows:
- Clean Architecture principles
- MVVM pattern
- Dependency Injection
- Async/await best practices

