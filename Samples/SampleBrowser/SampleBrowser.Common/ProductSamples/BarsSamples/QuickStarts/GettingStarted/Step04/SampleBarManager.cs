/*

RIBBON GETTING STARTED SERIES - STEP 4

STEP SUMMARY:

	The method used to construct a BarButtonViewModel was refactored to utilize automatic
	generation of Label and KeyTipText properties.

CHANGES SINCE LAST STEP:

	The constructor for BarButtonViewModel was simplified.

	Prior sample comments were removed/condensed. Some lines were reformatted after comments
	were removed.

*/

using ActiproSoftware.SampleBrowser;
using ActiproSoftware.UI.Avalonia.Controls;
using ActiproSoftware.UI.Avalonia.Controls.Bars.Mvvm;
using ActiproSoftware.UI.Avalonia.Input;

namespace ActiproSoftware.ProductSamples.BarsSamples.QuickStarts.GettingStarted.Step04;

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
		// SAMPLE NOTE 4.1:
		//   Almost all of the view models in the MVVM library can be initialized with just a key.
		//   Some constructors optionally accept a command (shown below) or a combination of label
		//   and key tip text values.
		//
		//   When not explicitly passed, the view model's Label property will be automatically
		//   derived from the given Key, so a Key of "Help" will result in a Label of "Help". Keys
		//   that use mixed character casing like "ExitApplication" will be separated into words
		//   for a label like "Exit Application".
		//
		//   The KeyTipText property is automatically derived from the Label property (after it is
		//   derived from the Key) and is typically defined as the first letter of the first word.
		//
		//   This sample previously defined a Key of "Help", an explicit Label of "Help", and an explicit
		//   KeyTipText of "H". Since the label of "Help" matches the Key and KeyTipText of "H" matches
		//   the first letter of the derived label, both the Label and KeyTipText properties can be automatically
		//   derived and do not need to be explicitly passed.
		//
		//   In many cases, only the Key has to be passed to the view model constructor. When necessary,
		//   the Label and KeyTipText can be explicitly defined if the automatically derived values are
		//   not sufficient.
		//
		//   The Label and KeyTipText property are only automatically populated from the constructor.
		//   Setting the Label property after construction will not alter the KeyTipText property.

		ControlViewModels.Register(SampleBarControlKeys.Help,
			key => new BarButtonViewModel(key, HelpCommand) { Description = "Open application help." });
	}

	/// <summary>
	/// Registers images with <see cref="ImageProvider"/>.
	/// </summary>
	private void RegisterImages() {
		ImageProvider.Register(SampleBarControlKeys.Help, options => CreateIconImage(options, "IconHelp16", "IconHelp32"));
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// The collection of control view models.
	/// </summary>
	public BarControlViewModelCollection ControlViewModels { get; }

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

}
