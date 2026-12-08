namespace ActiproSoftware.ProductSamples.DockingSamples.QuickStarts.PersistentTabContent;

/// <summary>
/// Publishes events for a simulated batch upload retry on the UI thread.
/// </summary>
internal sealed class SimulatedUploadEventSource {

	private int _nextEventIndex;
	private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };

	private static readonly string[] UploadEvents = [
		"Retry delay elapsed for batch 12.",
		"Uploading batch 12.",
		"Waiting for upload confirmation.",
		"Batch 12 timed out. Retrying the upload.",
	];

	// --------------------------------------------------------------------------------------------------
	// EVENTS
	// --------------------------------------------------------------------------------------------------

	public event Action<string>? EventReceived;

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	public SimulatedUploadEventSource() {
		_timer.Tick += OnTick;
	}

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	private void OnTick(object? sender, EventArgs e) {
		var message = UploadEvents[_nextEventIndex];
		_nextEventIndex = (_nextEventIndex + 1) % UploadEvents.Length;
		EventReceived?.Invoke(message);
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	public void Start()
		=> _timer.Start();

	public void Stop()
		=> _timer.Stop();

}
