using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;

namespace DynamicIsland.Services;

/// <summary>Single-process bridge contract for Buadive. Buadive sends newline-delimited JSON over this pipe.</summary>
public sealed class BuadiveBridge : IAsyncDisposable
{
    public const string PipeName = "UnifiedDynamicIsland.Buadive";
    private readonly CancellationTokenSource _stop = new();
    private Task? _loop;
    public event Action<BuadiveEvent>? EventReceived;
    public void Start() => _loop ??= Task.Run(ListenAsync);
    private async Task ListenAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                await using var pipe = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                await pipe.WaitForConnectionAsync(_stop.Token);
                using var reader = new StreamReader(pipe, Encoding.UTF8, leaveOpen: false);
                while (!_stop.IsCancellationRequested && await reader.ReadLineAsync(_stop.Token) is { } line)
                {
                    try { if (JsonSerializer.Deserialize<BuadiveEvent>(line) is { } evt) EventReceived?.Invoke(evt); }
                    catch (JsonException ex) { Log.Write("Buadive bridge invalid event: " + ex.Message); }
                }
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex) { Log.Write("Buadive bridge: " + ex.Message); await Task.Delay(500, _stop.Token); }
        }
    }
    public async ValueTask DisposeAsync() { _stop.Cancel(); if (_loop is not null) try { await _loop; } catch { } _stop.Dispose(); }
}
public sealed record BuadiveEvent(string Type, string? Title = null, string? Message = null, string? RequestId = null, string? Payload = null);

