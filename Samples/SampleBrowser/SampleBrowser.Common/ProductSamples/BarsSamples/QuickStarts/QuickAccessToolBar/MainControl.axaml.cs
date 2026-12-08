using ActiproSoftware.SampleBrowser;
using ActiproSoftware.UI.Avalonia.Controls.Bars;
using ActiproSoftware.UI.Avalonia.Controls.Bars.Mvvm;

namespace ActiproSoftware.ProductSamples.BarsSamples.QuickStarts.QuickAccessToolBar;

public partial class MainControl : UserControl {

	private BasicUsageOptionsViewModel? _basicUsageOptionsViewModel;

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	public MainControl() {
		BasicUsageRibbonViewModel = CreateBasicUsageRibbonViewModel();
		BasicUsageRibbonViewModel.PropertyChanged += OnBasicUsageRibbonViewModelPropertyChanged;

		CommonItemsRibbonViewModel = CreateCommonItemsRibbonViewModel();

		OverflowScenarioRibbonViewModel = CreateOverflowScenarioRibbonViewModel();

		InitializeComponent();
	}

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Creates the ribbon view model for the "Basic Usage" sample.
	/// </summary>
	private RibbonViewModel CreateBasicUsageRibbonViewModel() {

		var openControlViewModel = new BarButtonViewModel("Open", "Open Document") {
			LargeIcon = ImageLoader.GetIcon("IconOpen32"),
			SmallIcon = ImageLoader.GetIcon("IconOpen16"),
			ToolBarItemVariantBehavior = ItemVariantBehavior.All,
		};
		var saveControlViewModel = new BarButtonViewModel("Save", "Save Document") {
			LargeIcon = ImageLoader.GetIcon("IconSave32"),
			SmallIcon = ImageLoader.GetIcon("IconSave16"),
			ToolBarItemVariantBehavior = ItemVariantBehavior.All,
		};

		return new RibbonViewModel() {
			AllowLabelsOnQuickAccessToolBar = BasicUsageOptions.AllowLabels,
			IsApplicationButtonVisible = false,
			LayoutMode = RibbonLayoutMode.Simplified,
			QuickAccessToolBarLocation = BasicUsageOptions.Location,
			QuickAccessToolBarMode = BasicUsageOptions.Mode,

			QuickAccessToolBar = new RibbonQuickAccessToolBarViewModel() {
				IsCustomizeButtonVisible = BasicUsageOptions.IsCustomizeButtonVisible,
				Items = {
					saveControlViewModel,
				},
			},

			Tabs = {
				new RibbonTabViewModel("Home") {
					Groups = {

						new RibbonGroupViewModel("Documents") {
							Items = {
								openControlViewModel,
								saveControlViewModel,
							},
						},

					}
				},
			}
		};
	}

	/// <summary>
	/// Creates the ribbon view model for the "Common items" sample.
	/// </summary>
	private static RibbonViewModel CreateCommonItemsRibbonViewModel() {

		var cutControlViewModel = new BarButtonViewModel("Cut") {
			SmallIcon = ImageLoader.GetIcon("IconCut16"),
			ToolBarItemVariantBehavior = ItemVariantBehavior.All,
		};
		var copyControlViewModel = new BarButtonViewModel("Copy") {
			SmallIcon = ImageLoader.GetIcon("IconCopy16"),
			ToolBarItemVariantBehavior = ItemVariantBehavior.All,
		};
		var pasteControlViewModel = new BarButtonViewModel("Paste") {
			SmallIcon = ImageLoader.GetIcon("IconPaste16"),
			ToolBarItemVariantBehavior = ItemVariantBehavior.All,
		};

		return new RibbonViewModel() {
			IsApplicationButtonVisible = false,
			LayoutMode = RibbonLayoutMode.Simplified,
			QuickAccessToolBarLocation = RibbonQuickAccessToolBarLocation.Below,

			QuickAccessToolBar = new RibbonQuickAccessToolBarViewModel() {
				CommonItems = {
					cutControlViewModel,
					copyControlViewModel,
					pasteControlViewModel,
				},
				Items = {
					copyControlViewModel,
				},
			},

			Tabs = {
				new RibbonTabViewModel("Home") {
					Groups = {

						new RibbonGroupViewModel("Documents") {
							Items = {
								new BarButtonViewModel("Open", "Open Document") {
									LargeIcon = ImageLoader.GetIcon("IconOpen32"),
									SmallIcon = ImageLoader.GetIcon("IconOpen16"),
									ToolBarItemVariantBehavior = ItemVariantBehavior.All,
								},
								new BarButtonViewModel("Save", "Save Document") {
									LargeIcon = ImageLoader.GetIcon("IconSave32"),
									SmallIcon = ImageLoader.GetIcon("IconSave16"),
									ToolBarItemVariantBehavior = ItemVariantBehavior.All,
								},
							},
						},

					}
				},
			}
		};
	}

	/// <summary>
	/// Creates the ribbon view model for the "Overflow Scenario" sample.
	/// </summary>
	private static RibbonViewModel CreateOverflowScenarioRibbonViewModel() {

		return new RibbonViewModel() {
			IsApplicationButtonVisible = false,
			LayoutMode = RibbonLayoutMode.Simplified,
			QuickAccessToolBarLocation = RibbonQuickAccessToolBarLocation.Below,

			QuickAccessToolBar = new RibbonQuickAccessToolBarViewModel() {
				Items = {
					new BarButtonViewModel("Save") { SmallIcon = ImageLoader.GetIcon("IconSave16") },
					new BarButtonViewModel("Open") { SmallIcon = ImageLoader.GetIcon("IconOpen16") },
					new BarButtonViewModel("Cut") { SmallIcon = ImageLoader.GetIcon("IconCut16") },
					new BarButtonViewModel("Copy") { SmallIcon = ImageLoader.GetIcon("IconCopy16") },
					new BarButtonViewModel("Paste") { SmallIcon = ImageLoader.GetIcon("IconPaste16") },
					new BarButtonViewModel("Delete") { SmallIcon = ImageLoader.GetIcon("IconDelete16") },
					new BarButtonViewModel("Bold") { SmallIcon = ImageLoader.GetIcon("IconBold16") },
					new BarButtonViewModel("Italic") { SmallIcon = ImageLoader.GetIcon("IconItalic16") },
					new BarButtonViewModel("Underline") { SmallIcon = ImageLoader.GetIcon("IconUnderline16") },
					new BarButtonViewModel("AlignTextLeft") { SmallIcon = ImageLoader.GetIcon("IconAlignTextLeft16") },
					new BarButtonViewModel("AlignTextCenter") { SmallIcon = ImageLoader.GetIcon("IconAlignTextCenter16") },
					new BarButtonViewModel("AlignTextRight") { SmallIcon = ImageLoader.GetIcon("IconAlignTextRight16") },
					new BarButtonViewModel("AlignTextJustify") { SmallIcon = ImageLoader.GetIcon("IconAlignTextJustify16") },
					new BarButtonViewModel("Chart") { SmallIcon = ImageLoader.GetIcon("IconChart16") },
					new BarButtonViewModel("Bookmark") { SmallIcon = ImageLoader.GetIcon("IconBookmark16") },
					new BarButtonViewModel("CoverPage") { SmallIcon = ImageLoader.GetIcon("IconCoverPage16") },
					new BarButtonViewModel("CrossReference") { SmallIcon = ImageLoader.GetIcon("IconCrossReference16") },
					new BarButtonViewModel("DecreaseIndent") { SmallIcon = ImageLoader.GetIcon("IconDecreaseIndent16") },
					new BarButtonViewModel("IncreaseIndent") { SmallIcon = ImageLoader.GetIcon("IconIncreaseIndent16") },
					new BarButtonViewModel("Footer") { SmallIcon = ImageLoader.GetIcon("IconFooter16") },
					new BarButtonViewModel("Header") { SmallIcon = ImageLoader.GetIcon("IconHeader16") },
				},
			},

			Tabs = {
				new RibbonTabViewModel("Home") {
					Groups = {

						new RibbonGroupViewModel("Documents") {
							Items = {
								new BarButtonViewModel("Open", "Open Document") {
									LargeIcon = ImageLoader.GetIcon("IconOpen32"),
									SmallIcon = ImageLoader.GetIcon("IconOpen16"),
									ToolBarItemVariantBehavior = ItemVariantBehavior.All,
								},
								new BarButtonViewModel("Save", "Save Document") {
									LargeIcon = ImageLoader.GetIcon("IconSave32"),
									SmallIcon = ImageLoader.GetIcon("IconSave16"),
									ToolBarItemVariantBehavior = ItemVariantBehavior.All,
								},
							},
						},

					}
				},
			}
		};
	}

	private void OnBasicUsageRibbonViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e) {
		// Update the options to match changes in the ribbon properties
		BasicUsageOptions.AllowLabels = BasicUsageRibbonViewModel.AllowLabelsOnQuickAccessToolBar;
		BasicUsageOptions.IsCustomizeButtonVisible = (BasicUsageRibbonViewModel.QuickAccessToolBar?.IsCustomizeButtonVisible == true);
		BasicUsageOptions.Location = BasicUsageRibbonViewModel.QuickAccessToolBarLocation;
		BasicUsageOptions.Mode = BasicUsageRibbonViewModel.QuickAccessToolBarMode;
	}

	private void OnOptionsViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e) {
		// Update the view models when the Options property is changed
		BasicUsageRibbonViewModel.AllowLabelsOnQuickAccessToolBar = BasicUsageOptions.AllowLabels;
		BasicUsageRibbonViewModel.QuickAccessToolBarLocation = BasicUsageOptions.Location;
		BasicUsageRibbonViewModel.QuickAccessToolBarMode = BasicUsageOptions.Mode;
		if (BasicUsageRibbonViewModel.QuickAccessToolBar is { } qat)
			qat.IsCustomizeButtonVisible = BasicUsageOptions.IsCustomizeButtonVisible;
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// The ribbon view model for the "Basic Usage" sample.
	/// </summary>
	public RibbonViewModel BasicUsageRibbonViewModel { get; }

	/// <summary>
	/// The view model of configuration options for the "Basic Usage" sample.
	/// </summary>
	public BasicUsageOptionsViewModel BasicUsageOptions {
		get {
			if (_basicUsageOptionsViewModel is null) {
				_basicUsageOptionsViewModel = new BasicUsageOptionsViewModel();
				_basicUsageOptionsViewModel.PropertyChanged += OnOptionsViewModelPropertyChanged;
			}
			return _basicUsageOptionsViewModel;
		}
	}

	/// <summary>
	/// The ribbon view model for the "Common items" sample.
	/// </summary>
	public RibbonViewModel CommonItemsRibbonViewModel { get; }

	/// <summary>
	/// The ribbon view model for the "Overflow Scenario" sample.
	/// </summary>
	public RibbonViewModel OverflowScenarioRibbonViewModel { get; }

}
