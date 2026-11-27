using NAudio.Wave;
using Speecher.App;
using Speecher.Audio;

namespace Speecher.Dictation;

public static class RecordingExporter
{
    private const string DirectoryNameFormat = "yyyyMMdd-HHmmss";
    private const string AudioFileName = "audio.wav";

    public static RecordingExport? Save(AudioClip recorded, double trimmedSeconds, WakeWordEdges wakeWordEdges)
    {
        try
        {
            var recordedAt = DateTimeOffset.Now;
            var directory = CreateUniqueDirectory(recordedAt);
            var audioPath = Path.Combine(directory, AudioFileName);
            using (var writer = new WaveFileWriter(audioPath, new WaveFormat(AudioClip.SampleRate, 16, 1)))
            {
                writer.WriteSamples(ToPcm16(recorded.Samples), 0, recorded.Samples.Length);
            }

            ConsoleLog.Event($"Saved recording: {audioPath}");
            return new RecordingExport(directory, AudioFileName, recordedAt, recorded.DurationSeconds, trimmedSeconds, wakeWordEdges);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ConsoleLog.Warning($"Recording was not saved: {ConsoleLog.Describe(ex)}");
            return null;
        }
    }

    private static string CreateUniqueDirectory(DateTimeOffset recordedAt)
    {
        var name = recordedAt.ToString(DirectoryNameFormat);
        var path = Path.Combine(PortablePaths.ExportDirectory, name);
        for (var suffix = 2; Directory.Exists(path); suffix++)
        {
            path = Path.Combine(PortablePaths.ExportDirectory, $"{name}-{suffix}");
        }

        Directory.CreateDirectory(path);
        return path;
    }

    private static short[] ToPcm16(float[] samples)
    {
        var pcm = new short[samples.Length];
        for (var i = 0; i < samples.Length; i++)
        {
            pcm[i] = (short)Math.Round(Math.Clamp(samples[i], -1f, 1f) * short.MaxValue);
        }

        return pcm;
    }
}
