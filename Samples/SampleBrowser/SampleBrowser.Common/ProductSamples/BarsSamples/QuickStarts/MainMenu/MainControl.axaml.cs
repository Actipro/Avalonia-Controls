using ActiproSoftware.SampleBrowser;
using ActiproSoftware.UI.Avalonia.Controls.Bars.Mvvm;

namespace ActiproSoftware.ProductSamples.BarsSamples.QuickStarts.MainMenu;

public partial class MainControl : UserControl {

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	public MainControl() {
		InitializeComponent();

		BasicUsageBarMainMenuViewModel = CreateBasicUsageBarMainMenuViewModel();
		basicUsageMainMenuMvvm.DataContext = BasicUsageBarMainMenuViewModel;
	}

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	private BarMainMenuViewModel CreateBasicUsageBarMainMenuViewModel() {
		return new BarMainMenuViewModel() {
			Items = {
				new BarPopupButtonViewModel("File") {
					MenuItems = {
						new BarButtonViewModel("New") { SmallIcon = ImageLoader.GetIcon("IconNew16"), Command = NotImplementedCommand },
						new BarButtonViewModel("Open") { SmallIcon = ImageLoader.GetIcon("IconOpen16"), Command = NotImplementedCommand },
						new BarButtonViewModel("Save") { SmallIcon = ImageLoader.GetIcon("IconSave16"), Command = NotImplementedCommand },
						new BarSeparatorViewModel(),
						new BarButtonViewModel("Exit") { KeyTipText = "X", Command = NotImplementedCommand },
					}
				},
				new BarPopupButtonViewModel("Edit") {
					MenuItems = {
						new BarButtonViewModel("Cut") { KeyTipText = "X", SmallIcon = ImageLoader.GetIcon("IconCut16"), Command = NotImplementedCommand },
						new BarButtonViewModel("Copy") { KeyTipText = "C", SmallIcon = ImageLoader.GetIcon("IconCopy16"), Command = NotImplementedCommand },
						new BarButtonViewModel("Paste") { KeyTipText = "V", SmallIcon = ImageLoader.GetIcon("IconPaste16"), Command = NotImplementedCommand },
						new BarSeparatorViewModel(),
						new BarButtonViewModel("SelectAll") { SmallIcon = ImageLoader.GetIcon("IconSelectAll16"), Command = NotImplementedCommand },
					}
				},
				new BarPopupButtonViewModel("Format") {
					KeyTipText = "M",
					MenuItems = {
						new BarToggleButtonViewModel("Bold") { KeyTipText = "B", SmallIcon = ImageLoader.GetIcon("IconBold16"), Command = NotImplementedCommand },
						new BarToggleButtonViewModel("Italic") { KeyTipText = "I", SmallIcon = ImageLoader.GetIcon("IconItalic16"), Command = NotImplementedCommand },
						new BarToggleButtonViewModel("Underline") { KeyTipText = "U", SmallIcon = ImageLoader.GetIcon("IconUnderline16"), Command = NotImplementedCommand },
						new BarSeparatorViewModel(),
						new BarButtonViewModel("IncreaseFontSize") { KeyTipText = "SI", SmallIcon = ImageLoader.GetIcon("IconGrowFont16"), Command = NotImplementedCommand },
						new BarButtonViewModel("DecreaseFontSize") { KeyTipText = "SD", SmallIcon = ImageLoader.GetIcon("IconShrinkFont16"), Command = NotImplementedCommand },
						new BarButtonViewModel("Subscript") { KeyTipText = "SB", SmallIcon = ImageLoader.GetIcon("IconSubscript16"), Command = NotImplementedCommand },
						new BarButtonViewModel("Superscript") { KeyTipText = "SP", SmallIcon = ImageLoader.GetIcon("IconSuperscript16"), Command = NotImplementedCommand },
					}
				},
			}
		};
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// The view model for the "Basic usage" sample.
	/// </summary>
	public BarMainMenuViewModel BasicUsageBarMainMenuViewModel { get; private set; }

	/// <summary>
	/// A special command associated with controls that are for demonstration purposes only and provide no implemented functionality.
	/// </summary>
	public ICommand NotImplementedCommand { get; } = ApplicationViewModel.Instance.NotImplementedCommand;

}
