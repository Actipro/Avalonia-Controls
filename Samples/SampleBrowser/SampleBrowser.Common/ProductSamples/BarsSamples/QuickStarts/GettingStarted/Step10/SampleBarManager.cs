/*

RIBBON GETTING STARTED SERIES - STEP 10

STEP SUMMARY:

	Add new image registrations for Backstage tabs.

CHANGES SINCE LAST STEP:

	Registered images for BackstageTabHome and BackstageTabNew.

*/

using ActiproSoftware.SampleBrowser;
using ActiproSoftware.UI.Avalonia.Controls;
using ActiproSoftware.UI.Avalonia.Controls.Bars.Mvvm;
using ActiproSoftware.UI.Avalonia.Input;

namespace ActiproSoftware.ProductSamples.BarsSamples.QuickStarts.GettingStarted.Step10;

/// <summary>
/// Defines a manager for working with the controls used by Ribbon and related menus.
/// </summary>
public class SampleBarManager {

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	public SampleBarManager() {
		// Initialize view model collection
		ControlViewModels = new BarControlViewModelCollection(ImageProvider);

		// Register common images used by view models
		RegisterImages();

		// Register view models for controls
		RegisterControlViewModels();
	}

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Creates an <see cref="IImage"/> based on the given options.
	/// </summary>
	/// <param name="options">The options which define the image to be created.</param>
	/// <param name="smallResourceKey">The resource key for the small image (e.g., 16x16).</param>
	/// <param name="largeResourceKey">The resource key for the large image (e.g., 32x32).</param>
	/// <seealso cref="RegisterImages"/>
	private static IImage? CreateIconImage(BarImageOptions options, string? smallResourceKey, string? largeResourceKey) {
		// Select the resource key for the requested image size
		var resourceKeyResolved = options.Size switch {
			BarImageSize.Small => smallResourceKey,
			BarImageSize.Medium => null,   // Medium images not supported by this sample
			BarImageSize.Large => largeResourceKey,
			_ => null
		};
		if (!string.IsNullOrEmpty(resourceKeyResolved))
			return ImageLoader.GetIcon(resourceKeyResolved);

		return null;
	}

	/// <summary>
	/// Registers control view models with <see cref="ControlViewModels"/>.
	/// </summary>
	private void RegisterControlViewModels() {

		// Access the keymap for platform key gestures
		var keymap = Application.Current?.PlatformSettings?.HotkeyConfiguration;

		ControlViewModels.Register(SampleBarControlKeys.Copy,
			key => new BarButtonViewModel(key, CopyCommand) {
				Description = "Puts a copy of the selection on the Clipboard so you can paste it elsewhere.",
				InputGesture = keymap?.Copy.FirstOrDefault()
			});

		ControlViewModels.Register(SampleBarControlKeys.Cut,
			key => new BarButtonViewModel(key, CutCommand) {
				Description = "Removes the selection and puts it on the Clipboard so you can paste it elsewhere.",
				InputGesture = keymap?.Cut.FirstOrDefault()
			});

		ControlViewModels.Register(SampleBarControlKeys.Help,
			key => new BarButtonViewModel(key, HelpCommand) { Description = "Open application help." });

		ControlViewModels.Register(SampleBarControlKeys.Paste,
			key => new BarButtonViewModel(key, PasteCommand) {
				Description = "Adds content from the Clipboard into your document.",
				InputGesture = keymap?.Paste.FirstOrDefault()
			});

		ControlViewModels.Register(SampleBarControlKeys.PasteMenu,
			key => new BarSplitButtonViewModel(key, "Paste", PasteCommand) {
				Description = "Adds content from the Clipboard into your document.",
				InputGesture = keymap?.Paste.FirstOrDefault(),
				MenuItems = {
					ControlViewModels[SampleBarControlKeys.Paste],
					ControlViewModels[SampleBarControlKeys.PasteSpecial],
				}
			});

		ControlViewModels.Register(SampleBarControlKeys.PasteSpecial,
			key => new BarButtonViewModel(key, NotImplementedCommand) { KeyTipText = "S" });

		ControlViewModels.Register(SampleBarControlKeys.Redo,
			key => new BarButtonViewModel(key, RedoCommand) {
				Description = "Redo the last operation.",
				InputGesture = keymap?.Redo.FirstOrDefault(),
				KeyTipText = "AQ"
			});

		ControlViewModels.Register(SampleBarControlKeys.SelectAll,
			key => new BarButtonViewModel(key, SelectAllCommand) {
				Description = "Select all text and objects.",
				InputGesture = keymap?.SelectAll.FirstOrDefault(),
				KeyTipText = "SA",
			});

		ControlViewModels.Register(SampleBarControlKeys.Undo,
			key => new BarButtonViewModel(key, UndoCommand) {
				Description = "Undo the last operation.",
				InputGesture = keymap?.Undo.FirstOrDefault(),
				KeyTipText = "AZ"
			});

	}

	/// <summary>
	/// Registers images with <see cref="ImageProvider"/>.
	/// </summary>
	private void RegisterImages() {
		/*(New)*/ ImageProvider.Register(SampleBarControlKeys.BackstageTabHome, options => CreateIconImage(options, "IconHomeMono16", largeResourceKey: null));
		/*(New)*/ ImageProvider.Register(SampleBarControlKeys.BackstageTabNew, options => CreateIconImage(options, "IconNew16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.Copy, options => CreateIconImage(options, "IconCopy16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.Cut, options => CreateIconImage(options, "IconCut16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.GroupClipboard, options => CreateIconImage(options, "IconPaste16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.GroupUndo, options => CreateIconImage(options, "IconUndo16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.Help, options => CreateIconImage(options, "IconHelp16", "IconHelp32"));
		ImageProvider.Register(SampleBarControlKeys.Paste, options => CreateIconImage(options, "IconPaste16", "IconPaste32"));
		ImageProvider.Register(SampleBarControlKeys.PasteMenu, options => CreateIconImage(options, "IconPaste16", "IconPaste32"));
		ImageProvider.Register(SampleBarControlKeys.PasteSpecial, options => CreateIconImage(options, "IconPasteSpecial16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.Redo, options => CreateIconImage(options, "IconRedo16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.SelectAll, options => CreateIconImage(options, "IconSelectAll16", largeResourceKey: null));
		ImageProvider.Register(SampleBarControlKeys.Undo, options => CreateIconImage(options, "IconUndo16", largeResourceKey: null));
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// The collection of control view models.
	/// </summary>
	public BarControlViewModelCollection ControlViewModels { get; }

	/// <summary>
	/// The composite command for clipboard copy operations.
	/// </summary>
	public CompositeCommand CopyCommand { get; } = new();

	/// <summary>
	/// The composite command for clipboard cut operations.
	/// </summary>
	public CompositeCommand CutCommand { get; } = new();

	/// <summary>
	/// The command for displaying Help.
	/// </summary>
	public ICommand HelpCommand { get; } = new DelegateCommand<object>(param => {
			// Execute
			MessageBox.Show("This is where contextual Help would be displayed.", "Help", image: MessageBoxImage.Information);
		});

	/// <summary>
	/// The provider that will be used to provide images.
	/// </summary>
	public BarImageProvider ImageProvider { get; } = new();

	/// <summary>
	/// A command that will display a message that the logic for the command has yet to be implemented.
	/// </summary>
	public static ICommand NotImplementedCommand { get; } = new DelegateCommand<object>(param => {
			MessageBox.Show(
				"This control is for user interface demonstration purposes only and no application functionality has been implemented for it.",
				"Not Implemented",
				image: MessageBoxImage.Information);
		});

	/// <summary>
	/// The composite command for clipboard paste operations.
	/// </summary>
	public CompositeCommand PasteCommand { get; } = new();

	/// <summary>
	/// The composite command for redo operations.
	/// </summary>
	public CompositeCommand RedoCommand { get; } = new();

	/// <summary>
	/// The composite command for select all operations.
	/// </summary>
	public CompositeCommand SelectAllCommand { get; } = new();

	/// <summary>
	/// The composite command for undo operations.
	/// </summary>
	public CompositeCommand UndoCommand { get; } = new();

}
