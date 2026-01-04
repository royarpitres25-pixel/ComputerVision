using OpenCvSharp;

namespace FaceDetectionApp
{
    /// <summary>
    /// CameraCapture wraps OpenCV's VideoCapture and provides a simple frame producer.
    /// It exposes a blocking method TryReadFrame which attempts to read the next camera frame.
    /// </summary>
    public class CameraCapture
n    {
        private readonly VideoCapture capture;

        /// <summary>
        /// Create a new camera capture. cameraIndex typically is 0 for the default camera.
        /// </summary>
        /// <param name="cameraIndex">Index of the camera device</param>
        public CameraCapture(int cameraIndex = 0)
        {
            capture = new VideoCapture(cameraIndex);
            if (!capture.IsOpened())
            {
                throw new System.InvalidOperationException($"Cannot open camera index {cameraIndex}");
            }
            // Optionally set common properties here (frame size, FPS) if required:
            // capture.FrameWidth = 640;
            // capture.FrameHeight = 480;
        }

        /// <summary>
        /// Try to read the next frame from the camera.
        /// The returned Mat must be disposed by the caller when no longer needed.
        /// </summary>
        /// <param name="frame">Out parameter with the captured frame (BGR color)</param>
        /// <returns>True if a frame was read, false otherwise</returns>
        public bool TryReadFrame(out Mat? frame)
        {
            frame = new Mat();
            return capture.Read(frame) && !frame.Empty();
        }

        /// <summary>
        /// Release camera resources.
        /// </summary>
        public void Dispose()
        {
            capture.Release();
            capture.Dispose();
        }
    }
}
