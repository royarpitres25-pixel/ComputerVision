using OpenCvSharp;
using System.Net.Http;

namespace FaceDetectionApp
{
    /// <summary>
    /// FaceDetector uses OpenCV's CascadeClassifier (Haar cascades) to detect faces in images.
    /// The detector will automatically download the Haar cascade XML file from OpenCV's GitHub if not found locally.
    /// </summary>
    public class FaceDetector
    {
        private readonly CascadeClassifier cascade;

        // Default remote URL for the frontal face Haar cascade; used if local file not found.
        private const string DefaultCascadeUrl = "https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml";

        /// <summary>
        /// Create a FaceDetector. If cascadePath is null or the file is missing it will be downloaded to the working folder.
        /// </summary>
        /// <param name="cascadePath">Optional path to a Haar cascade XML file</param>
        public FaceDetector(string? cascadePath = null)
        {
            cascadePath ??= System.IO.Path.Combine(System.AppContext.BaseDirectory, "haarcascade_frontalface_default.xml");

            if (!System.IO.File.Exists(cascadePath))
            {
                // Attempt to download cascade file. This keeps the repo light and allows first-run auto-setup.
                System.Console.WriteLine("Cascade file not found locally. Downloading...");
                Utils.DownloadFileAsync(DefaultCascadeUrl, cascadePath).GetAwaiter().GetResult();
            }

            if (!System.IO.File.Exists(cascadePath))
            {
                throw new System.IO.FileNotFoundException("Cascade classifier XML not found", cascadePath);
            }

            cascade = new CascadeClassifier(cascadePath);
            if (cascade.Empty())
            {
                throw new System.InvalidOperationException("Failed to load cascade classifier from: " + cascadePath);
            }
        }

        /// <summary>
        /// Detect faces in the supplied BGR image. Returns array of rectangles in image coordinates.
        /// </summary>
        /// <param name="bgrImage">Input color image (BGR)</param>
        /// <returns>Array of Rect containing detected faces (may be empty)</returns>
        public Rect[] DetectFaces(Mat bgrImage)
        {
            // Convert to gray scale for detection
            using var gray = new Mat();
            Cv2.CvtColor(bgrImage, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            // Parameters: scaleFactor, minNeighbors, flags, minSize
            var faces = cascade.DetectMultiScale(gray, 1.1, 5, HaarDetectionType.ScaleImage, new OpenCvSharp.Size(30, 30));
            return faces;
        }

        /// <summary>
        /// Draw rectangles around faces on a copy of the provided image and return it.
        /// Caller is responsible for disposing result.
        /// </summary>
        /// <param name="image">Input BGR image</param>
        /// <param name="faces">Array of face rectangles</param>
        /// <returns>Image copy with rectangles drawn</returns>
        public Mat DrawDetections(Mat image, Rect[] faces)
        {
            var outImg = image.Clone();
            foreach (var r in faces)
            {
                Cv2.Rectangle(outImg, r, Scalar.Red, 2);
            }
            return outImg;
        }
    }
}
