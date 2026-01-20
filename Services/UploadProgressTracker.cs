using System;

namespace NSFileHandler.Services;
/// <summary>
/// Handles upload tracking.
/// </summary>
public class UploadProgressTracker
{
    /// <summary>
    /// Tracks upload progress.
    /// </summary>
    /// <param name="stream">takes a file stream</param>
    /// <returns>an interger</returns>
    public static int TrackUploadProgress(FileStream stream)
    {
        int previousPosition = -1;
        while (previousPosition <= 100)
        {
            int position = (int)Math.Round(100 * (stream.Position/(double)stream.Length));
            if(position != previousPosition)
            {
                return position;
            }
            previousPosition = position;

            Thread.Sleep(100);
        }
        return previousPosition;
    }
}
