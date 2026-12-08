using ActiproSoftware.SampleBrowser;
using ActiproSoftware.UI.Avalonia.Controls.Bars.Mvvm;

namespace ActiproSoftware.ProductSamples.BarsSamples.Common;

partial class BarManager {

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <inheritdoc cref="CreateIconImage(BarImageOptions, string, string, string)"/>
	private static IImage? CreateIconImage(BarImageOptions options, string smallResourceKey)
		=> CreateIconImage(options, smallResourceKey, mediumResourceKey: null, largeResourceKey: null);

	/// <summary>
	/// Creates an image based on the given options, or <c>null</c> if a corresponding image is not available.
	/// </summary>
	/// <param name="options">The options which define the image to be created.</param>
	/// <param name="smallResourceKey">The resource key for the small image (e.g., 16x16).</param>
	/// <param name="mediumResourceKey">The resource key for the medium image (e.g., 24x24).</param>
	/// <param name="largeResourceKey">The resource key for the large image (e.g., 32x32).</param>
	/// <seealso cref="RegisterImages"/>
	private static IImage? CreateIconImage(BarImageOptions options, string? smallResourceKey, string? mediumResourceKey, string? largeResourceKey) {
		// Select the resource key for the requested image size
		var resourceKeyResolved = options.Size switch {
			BarImageSize.Small => smallResourceKey,
			BarImageSize.Medium => mediumResourceKey,
			BarImageSize.Large => largeResourceKey,
			_ => null
		};
		if (!string.IsNullOrEmpty(resourceKeyResolved))
			return ImageLoader.GetIcon(resourceKeyResolved);

		return null;
	}

	/// <inheritdoc cref="CreateIconImageWithColorBar(BarImageOptions, Color, string, string, string)"/>
	private static IImage? CreateIconImageWithColorBar(BarImageOptions options, Color defaultColor, string smallResourceKey)
		=> CreateIconImageWithColorBar(options, defaultColor, smallResourceKey, mediumResourceKey: null, largeResourceKey: null);

	/// <summary>
	/// Creates an image based on the given options with a color bar overlay.
	/// </summary>
	/// <inheritdoc cref="CreateIconImage(BarImageOptions, string, string, string)"/>
	/// <param name="defaultColor">The default color to be used for the color bar when <see cref="BarImageOptions.ContextualColor"/> is not defined.</param>
	private static IImage? CreateIconImageWithColorBar(BarImageOptions options, Color defaultColor, string? smallResourceKey, string? mediumResourceKey, string? largeResourceKey) {
		// Load the base image
		var image = CreateIconImage(options, smallResourceKey, mediumResourceKey, largeResourceKey);
		if (image is not null) {
			// Determine the bounds of the color bar
			var imageHeight = image.Size.Height;
			var imageWidth = image.Size.Width;
			if ((imageHeight > 0) && (imageWidth > 0)) {
				var colorBarHeight = Math.Max(1, imageHeight / 4);
				var colorBarBounds = new Rect(0, imageHeight - colorBarHeight, imageWidth, colorBarHeight);
				if ((colorBarBounds.Height > 0) && (colorBarBounds.Width > 0)) {
					// Add the color bar to the image
					image = UI.Avalonia.Media.ImageProvider.GetImageSourceWithColorSwatch(image, colorBarBounds, options.ContextualColor.GetValueOrDefault(defaultColor));
				}
			}

			return image;
		}

		return null;
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// The provider that will be used to provide images.
	/// </summary>
	public BarImageProvider ImageProvider { get; } = new BarImageProvider();

}
