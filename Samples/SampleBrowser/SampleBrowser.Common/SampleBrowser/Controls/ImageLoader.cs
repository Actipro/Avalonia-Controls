using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using System.Reflection;

namespace ActiproSoftware.SampleBrowser;

/// <summary>
/// Provides the ability to load images.
/// </summary>
public static class ImageLoader {

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Returns an <see cref="IImage"/>.
	/// </summary>
	/// <param name="relPath">The path of the resource file relative to the <c>Images</c> folder.</param>
	[UnconditionalSuppressMessage("Aot", "IL2026:Requires unreferenced code", Justification = "Only local resources are loaded with AvaloniaXamlLoader and this assembly, by design, should not be trimmed.")]
	private static IImage? LoadImageResource(string relPath) {
		ArgumentNullException.ThrowIfNull(relPath);

		var assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
		var resourceUriText = $"avares://{assemblyName}/Images{relPath}";

		if (resourceUriText.EndsWith(".axaml", StringComparison.OrdinalIgnoreCase))
			return AvaloniaXamlLoader.Load(new Uri(resourceUriText)) as IImage;

		// Assume all other resources are image files
		return new Bitmap(AssetLoader.Open(new Uri(resourceUriText)));
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Returns a shared drawing resource for an icon.
	/// </summary>
	/// <param name="resourceKey">The icon resource key, such as <c>IconSave32</c>.</param>
	/// <returns>
	/// The shared <see cref="DrawingImage"/>, or <c>null</c> when the resource is unavailable or is not a drawing image.
	/// </returns>
	public static IImage? GetIcon(string resourceKey) {
		ArgumentNullException.ThrowIfNull(resourceKey);

		return (Application.Current?.TryGetResource(resourceKey, theme: null, out var resource) == true)
			? resource as DrawingImage
			: null;
	}

	/// <summary>
	/// Returns an <see cref="IImage"/> for a profile photo.
	/// </summary>
	/// <param name="fileName">The name of the file in the <c>/Images/ProfilePhotos</c> folder.</param>
	public static IImage? GetProfilePhoto(string fileName)
		=> LoadImageResource("/ProfilePhotos/" + fileName);

}
