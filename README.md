# Aerospace Training Simulator

An interactive 3D aerospace training application built with Unity and C# that explores aircraft instrumentation, ground marshalling, and weight and balance through hands-on simulation.

## Overview

This project consists of three interactive training modules designed to make fundamental aviation concepts easier to understand through visual feedback, realistic scenarios, and practical exercises.

Rather than relying solely on written explanations, the simulator allows users to interact with aircraft systems, make decisions, and receive immediate feedback.

## Training Modules

### 1. Aircraft Instrument Reading Trainer

Learn to interpret fundamental aircraft instruments through an interactive virtual cockpit.

- Airspeed indicator
- Altimeter
- Attitude indicator
- Heading indicator
- Vertical speed indicator
- Scenario-based instrument reading exercises
- Immediate answer feedback

### 2. Aircraft Ground Marshalling Simulator

Practice communicating with aircraft using standard visual marshalling signals in a 3D airport environment.

- Interactive ground environment
- Aircraft movement visualization
- Common marshalling gestures
- Scenario-based decision making
- Visual and textual feedback

### 3. Aircraft Weight & Balance Trainer

Explore how aircraft loading affects total weight, center of gravity, and operational limits.

- Interactive aircraft loading
- Passenger, cargo, and fuel configuration
- Automatic weight and balance calculations
- Center of gravity visualization
- Loading safety feedback
- Configurable training scenarios

## Tech Stack

| Technology | Purpose |
|---|---|
| Unity | 3D simulation and development |
| C# | Simulation and application logic |
| Universal Render Pipeline (URP) | Rendering and lighting |
| Unity UI | Interactive training interfaces |
| Git & GitHub | Version control |

## Key Features

- Interactive 3D training environments
- Modular simulation architecture
- Visual learning and immediate feedback
- Scenario-based exercises
- Data-driven calculations
- Expandable training modules

## Project Structure

```text
AerospaceTrainingSimulator/
├── Assets/
│   ├── Art/
│   ├── Materials/
│   ├── Models/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   │   ├── Core/
│   │   ├── Instruments/
│   │   ├── Marshalling/
│   │   └── WeightBalance/
│   ├── ScriptableObjects/
│   └── UI/
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

## Getting Started

### Prerequisites

- Unity Hub
- Unity Editor (version used by the project)
- A C# development environment, such as Visual Studio or Rider
- Git

### Installation

1. Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/AerospaceTrainingSimulator.git
```

2. Open Unity Hub.

3. Select **Add project from disk**.

4. Navigate to the cloned repository.

5. Open the project using its corresponding Unity Editor version.

6. Open the main menu scene and press Play.

## Development Roadmap

- [ ] Establish shared UI and navigation
- [ ] Develop instrument reading module
- [ ] Develop ground marshalling module
- [ ] Develop weight and balance module
- [ ] Integrate training feedback and scoring
- [ ] Test and refine simulation interactions

## Future Improvements

- Difficulty progression
- Additional aircraft configurations
- Expanded training scenarios
- Performance tracking
- Improved 3D environments and animations

## Disclaimer

This application is an educational simulation intended to demonstrate fundamental aerospace concepts. It is not certified for operational aviation training and should not be used as a substitute for official procedures, aircraft documentation, or professional instruction.

## Status

🚧 In active development

---

Built with Unity and C#.
