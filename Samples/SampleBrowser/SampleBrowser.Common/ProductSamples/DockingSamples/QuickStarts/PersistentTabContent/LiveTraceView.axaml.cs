namespace ActiproSoftware.ProductSamples.DockingSamples.QuickStarts.PersistentTabContent;

/// <summary>
/// Captures simulated upload events while attached to the visual tree.
/// </summary>
public partial class LiveTraceView : UserControl {

	private readonly SimulatedUploadEventSource _eventSource = new();
	private readonly ObservableCollection<string> _events = [];

	private const int MaxEventCount = 24;

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Initializes a new instance of the <see cref="LiveTraceView"/> class.
	/// </summary>
	public LiveTraceView() {
		InitializeComponent();
		traceEvents.ItemsSource = _events;
	}

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	private void OnEventReceived(string message) {
		if (_events.Count == MaxEventCount)
			_events.RemoveAt(_events.Count - 1);

		_events.Insert(0, $"{DateTime.Now:HH:mm:ss}   {message}");
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <inheritdoc/>
	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
		base.OnAttachedToVisualTree(e);

		_events.Clear();
		captureStartedAt.Text = $"Capture started at {DateTime.Now:HH:mm:ss.fff}";
		_eventSource.EventReceived += OnEventReceived;
		_eventSource.Start();
	}

	/// <inheritdoc/>
	protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
		_eventSource.Stop();
		_eventSource.EventReceived -= OnEventReceived;

		base.OnDetachedFromVisualTree(e);
	}

}
