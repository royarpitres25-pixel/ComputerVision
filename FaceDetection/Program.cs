using OpenCvSharp;
using System;
using FaceDetectionApp;

// Simple console app that opens the default camera, detects faces and shows a live window.
// Controls: press 'q' in the window or Ctrl+C in console to quit.

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Face Detection App (OpenCvSharp)");
        Console.WriteLine("Press 'q' in the window or Ctrl+C here to quit.");

        // Create detector and camera capture
        using var detector = new FaceDetector();
        using var cam = new CameraCapture(0);

        // Create a window to display results
        const string winName = "Face Detection - Press q to quit";
        Cv2.NamedWindow(winName, WindowMode.AutoSize);

        try
        {
            while (true)
            {
                if (!cam.TryReadFrame(out var frame) || frame == null || frame.Empty())
                {
                    // Small wait to avoid busy loop if camera fails
                    System.Threading.Thread.Sleep(10);
                    continue;
                }

                // Detect faces
                var faces = detector.DetectFaces(frame);

                // Visualize
                using var vis = detector.DrawDetections(frame, faces);
                Cv2.ImShow(winName, vis);

                // WaitKey returns -1 if nothing, or the pressed key code. 1ms wait keeps UI responsive.
                var key = Cv2.WaitKey(1);
                if (key == 'q' || key == 'Q')
                {
                    break;
                }

                // Dispose frame to free memory
                frame.Dispose();
            }
        }
        finally
        {
            Cv2.DestroyAllWindows();
        }

        Console.WriteLine("Exiting.");
    }
}
