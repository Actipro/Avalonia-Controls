using Avalonia.Data.Converters;

namespace ActiproSoftware.ProductSamples.DockingSamples.Controls.AdvancedTabControlIntro;

/// <summary>
/// Shows a tab's persistence settings and when its content first loaded and last attached to the visual tree.
/// </summary>
public partial class TabPersistenceView : UserControl {

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Initializes an instance of the class.
	/// </summary>
	public TabPersistenceView() {
		InitializeComponent();
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <inheritdoc/>
	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
		base.OnAttachedToVisualTree(e);

		lastAttachedAt.Text = $"View last attached at {DateTime.Now:HH:mm:ss.fff}";
	}

	/// <inheritdoc/>
	protected override void OnLoaded(RoutedEventArgs e) {
		base.OnLoaded(e);

		// Keep the first load time when the same view moves between presenters
		loadedAt.Text ??= $"View loaded at {DateTime.Now:HH:mm:ss.fff}";
	}

	/// <summary>
	/// Resolves a nullable tab override against the control's default.
	/// </summary>
	public static IMultiValueConverter ResolvePersistenceConverter { get; } = new FuncMultiValueConverter<bool?, bool>(
		(IReadOnlyList<bool?> values) => values[0] ?? values[1] ?? false);

}
