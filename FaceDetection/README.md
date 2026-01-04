# Cross-platform C# Face Detection App

This project demonstrates a small cross-platform C# app that detects faces from the default camera using OpenCV (via OpenCvSharp).

Contents:
- `FaceDetection.csproj` - .NET project file
- `Program.cs` - app entry point and orchestration
- `src/CameraCapture.cs` - camera wrapper
- `src/FaceDetector.cs` - face detection logic (Haar cascade)
- `src/Utils.cs` - small helpers (file download)
- `class_diagram.puml` - PlantUML class diagram

Design notes
- Simple separation of concerns:
  - CameraCapture: camera access and frame acquisition
  - FaceDetector: detection and visualization (drawing)
  - Program: orchestration and user interaction loop

Prerequisites
- .NET 7.0 SDK (or newer) installed: https://dotnet.microsoft.com/download
- For native OpenCV runtime binaries, install the appropriate runtime NuGet package if needed.
  - Windows: `OpenCvSharp4.runtime.win`
  - macOS (Intel/Apple Silicon): `OpenCvSharp4.runtime.osx` (or the appropriate runtime or native OpenCV installation)

Build & run (example)
1. Open a terminal and change to the project directory:

```bash
cd /Users/arpitroy/ComputerVision/FaceDetection
```

2. Restore and build:

```bash
dotnet restore
dotnet build -c Release
```

3. Run the app:

```bash
dotnet run --project FaceDetection.csproj
```

At first run the app will attempt to download the Haar cascade file `haarcascade_frontalface_default.xml` into the application directory if it is not present.

Notes and troubleshooting
- If the OpenCvSharp native runtime is missing on your system you may see runtime errors. In that case install the matching runtime package for your OS or install OpenCV natively and ensure the native libraries are discoverable.
- On macOS you may need to install the `OpenCvSharp4.runtime.osx` NuGet package or use Homebrew to install OpenCV and adjust the library path.

Class diagram
- See `class_diagram.puml` for a PlantUML description. You can render it with any PlantUML tool.

License
- This project is a small demo and is provided as-is for learning purposes.
