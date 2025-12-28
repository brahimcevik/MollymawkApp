# Professional Auditory Memory Module - Design Document

## Overview

The redesigned Auditory Memory module transforms a simple MVP into an enterprise-grade cognitive assessment tool suitable for pilot aptitude tests, ATC simulations, and military screening systems.

## Architecture

### Clean Architecture Layers

```
┌─────────────────────────────────────────┐
│           UI Layer                      │
│  - AuditoryView.xaml (Professional UI) │
│  - Waveform Animation                   │
│  - Stage Transitions                    │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│        ViewModels Layer                  │
│  - AuditoryViewModel (Multi-stage flow) │
│  - State Management                     │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│          Core Layer                     │
│  - Domain Models (TaskType, Difficulty) │
│  - Adaptive Question Generator          │
│  - Scoring Logic                        │
│  - IAudioService Interface              │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│      Infrastructure/UI Layer             │
│  - AzureTtsService (Cloud TTS)          │
│  - WindowsAudioService (Fallback)       │
│  - Audio Completion Events              │
└─────────────────────────────────────────┘
```

## Core Components

### 1. Domain Models

#### AuditoryTaskType (Enum)
- CountOdd / CountEven (Easy)
- SumOfNumbers
- LastNumber / FirstNumber
- LargestNumber / SmallestNumber
- ReverseSequence
- PositionQuery
- Compare
- MixedInstructions

#### DifficultyLevel (Enum + Class)
- Level 1 (Easy): 4-6 numbers, 1-9, simple tasks
- Level 2 (Medium): 6-9 numbers, 0-20, moderate tasks
- Level 3 (Hard): 8-12 numbers, 0-99, complex tasks
- Level 4 (Expert): 10-15 numbers, faster speech, dual tasks, noise

#### AuditoryQuestion (Enhanced)
- Numbers: List<int>
- TaskType: AuditoryTaskType
- DifficultyLevel: DifficultyLevel
- CorrectAnswer: int or string (for reverse sequence)
- AudioText: string
- InstructionText: string (shown after audio)
- HasBackgroundNoise: bool
- SpeechRate: double

### 2. Adaptive Difficulty System

**Logic:**
- Start at Level 1
- 2 consecutive correct → increase difficulty
- 2 consecutive wrong → decrease difficulty
- Track performance per level

**Question Generation:**
- Select task type based on difficulty level
- Generate numbers within level's range
- Apply level-specific parameters (speed, noise)

### 3. Multi-Stage Question Flow

**Stage A: Instruction Preview**
- "Listen carefully. You will be asked a question after."
- Duration: 2 seconds

**Stage B: Listening Phase**
- Audio plays with optional background noise
- UI shows waveform animation
- Input locked

**Stage C: Thinking Gap**
- 1-2 seconds of silence
- Allows mental processing

**Stage D: Task Prompt**
- Shows the actual question
- "What is the sum of all numbers?"
- "Type the numbers in reverse order"

**Stage E: Answer Phase**
- Timer starts (10-15 seconds based on difficulty)
- User inputs answer
- Real-time validation for some tasks

**Stage F: Feedback**
- Correct/Wrong with explanation
- Shows correct answer
- 2 second pause before next question

### 4. Professional Audio Engine

#### IAudioService Interface
```csharp
Task SpeakAsync(string text);
void Stop();
event EventHandler AudioCompleted;
void SetRate(double rate); // -10 to 10
void SetVoice(string voiceName);
void EnableBackgroundNoise(bool enable);
```

#### Implementations
- **AzureTtsService**: Uses Azure Cognitive Services TTS
  - High-quality voices
  - Precise completion events
  - Rate control
  - Background noise mixing
  
- **WindowsAudioService**: Fallback using System.Speech
  - Works offline
  - Basic functionality

### 5. Advanced Scoring System

**Base Scoring:**
- Correct: 100 points
- Wrong: -50 points

**Speed Bonus:**
- Fast (< 3s): +50 points
- Medium (3-6s): +25 points
- Slow (> 6s): +0 points

**Difficulty Multiplier:**
- Level 1: 1.0x
- Level 2: 1.5x
- Level 3: 2.0x
- Level 4: 2.5x

**Final Score:**
```
Score = (Base + SpeedBonus) × DifficultyMultiplier
```

**Partial Credit:**
- Reverse sequence: 50% for correct order but wrong numbers
- Position queries: Full credit only

### 6. Configuration

**AppSettings Extensions:**
- AzureTtsApiKey: string (encrypted)
- AzureTtsRegion: string
- PreferredVoice: string
- EnableBackgroundNoise: bool
- DefaultDifficulty: DifficultyLevel

**Security:**
- API keys stored in settings.json (local)
- Option to use environment variables
- No hardcoded keys

## User Experience

### Visual Design
- **Listening Phase**: Large waveform animation, minimal text
- **Answer Phase**: Clear prompt, large input box, countdown timer
- **Transitions**: Smooth fade animations between stages
- **Progress**: Visual indicator showing question X of Y

### Audio Experience
- Professional TTS voices
- Adjustable speech rate
- Optional radio static background noise
- Clear pronunciation

### Feedback
- Immediate correctness feedback
- Explanation of correct answer
- Performance summary at end

## Integration Points

### TestFlowService
- Module integrates seamlessly into assessment flow
- Results saved with enhanced metadata

### Result Storage
- ModuleResult entity extended with:
  - MaxDifficultyReached
  - TaskTypesAttempted
  - AverageReactionTime
  - Detailed performance metrics

## Technical Requirements

### Dependencies
- Azure.CognitiveServices.Speech (NuGet)
- System.Speech (Fallback)
- CommunityToolkit.Mvvm (Existing)
- Microsoft.Extensions.DependencyInjection (Existing)

### Async/Await
- All audio operations async
- Non-blocking UI
- Proper cancellation support

### Error Handling
- Graceful fallback if Azure TTS unavailable
- Network error handling
- Audio device error handling

## Testing Considerations

- Unit tests for question generation
- Unit tests for adaptive difficulty logic
- Integration tests for audio service
- UI tests for multi-stage flow

## Future Enhancements

- Multiple language support
- Custom voice training
- Advanced interference tasks
- Real-time performance analytics
- Adaptive test length based on performance

