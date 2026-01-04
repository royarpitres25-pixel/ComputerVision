using System.Net.Http;

namespace FaceDetectionApp
{
    /// <summary>
    /// Utility helpers (small collection). Currently contains a simple file downloader used for fetching cascade files.
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// Download a remote file to a local path using HttpClient.
        /// Overwrites if exists.
        /// </summary>
        /// <param name="url">Remote URL</param>
        /// <param name="destinationPath">Local destination path</param>
        public static async System.Threading.Tasks.Task DownloadFileAsync(string url, string destinationPath)
        {
            using var http = new HttpClient();
            using var resp = await http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var bytes = await resp.Content.ReadAsByteArrayAsync();
            var dir = System.IO.Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);
            await System.IO.File.WriteAllBytesAsync(destinationPath, bytes);
        }
    }
}
