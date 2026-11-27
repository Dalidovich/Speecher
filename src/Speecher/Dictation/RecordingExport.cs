using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Speecher.App;

namespace Speecher.Dictation;

public sealed class RecordingExport(
    string directory,
    string audioFileName,
    DateTimeOffset recordedAt,
    double audioSeconds,
    double trimmedSeconds,
    WakeWordEdges wakeWordEdges)
{
    private const string TranscriptFileName = "transcript.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    private static readonly UTF8Encoding Utf8WithoutBom = new(encoderShouldEmitUTF8Identifier: false);

    public void WriteSkipped(string skipReason) => Write(null, string.Empty, string.Empty, skipReason);

    public void WriteTranscript(string language, string rawText, string text) => Write(language, rawText, text, null);

    private void Write(string? language, string rawText, string text, string? skipReason)
    {
        var transcript = new Transcript(
            recordedAt.ToString("yyyy-MM-dd'T'HH:mm:sszzz"),
            audioFileName,
            Math.Round(audioSeconds, 2),
            Math.Round(trimmedSeconds, 2),
            wakeWordEdges.AtStart,
            wakeWordEdges.AtEnd,
            language,
            rawText,
            text,
            skipReason);

        var path = Path.Combine(directory, TranscriptFileName);
        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(transcript, SerializerOptions), Utf8WithoutBom);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ConsoleLog.Warning($"Transcript was not saved: {ConsoleLog.Describe(ex)}");
        }
    }

    private sealed record Transcript(
        [property: JsonPropertyName("recordedAt")] string RecordedAt,
        [property: JsonPropertyName("audioFile")] string AudioFile,
        [property: JsonPropertyName("audioSeconds")] double AudioSeconds,
        [property: JsonPropertyName("trimmedTailSeconds")] double TrimmedTailSeconds,
        [property: JsonPropertyName("startedByWakeWord")] bool StartedByWakeWord,
        [property: JsonPropertyName("stoppedByWakeWord")] bool StoppedByWakeWord,
        [property: JsonPropertyName("language")] string? Language,
        [property: JsonPropertyName("rawText")] string RawText,
        [property: JsonPropertyName("text")] string Text,
        [property: JsonPropertyName("skipReason")] string? SkipReason);
}
