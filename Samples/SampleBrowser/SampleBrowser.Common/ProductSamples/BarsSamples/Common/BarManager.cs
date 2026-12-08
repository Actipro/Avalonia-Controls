using ActiproSoftware.UI.Avalonia.Controls;
using ActiproSoftware.UI.Avalonia.Controls.Bars;
using ActiproSoftware.UI.Avalonia.Controls.Bars.Mvvm;
using ActiproSoftware.UI.Avalonia.Themes;

namespace ActiproSoftware.ProductSamples.BarsSamples.Common;

/// <summary>
/// Manages commands and controls to be populated on a bar control (e.g., ribbon or toolbar).
/// </summary>
public partial class BarManager {

	// --------------------------------------------------------------------------------------------------
	// OBJECT
	// --------------------------------------------------------------------------------------------------

	public BarManager() {
		ControlViewModels = new BarControlViewModelCollection(ImageProvider);

		RegisterImages();
		RegisterControlViewModels();
		UpdateGalleryItemSizes();
	}

	// --------------------------------------------------------------------------------------------------
	// NON-PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// Occurs when the user interface density has changed.
	/// </summary>
	private void OnUserInterfaceDensityChanged(object? sender, EventArgs e)
		=> UpdateGalleryItemSizes();

	/// <summary>
	/// Registers control view models with <see cref="ControlViewModels"/>.
	/// </summary>
	private void RegisterControlViewModels() {

		// Access the keymap for platform key gestures
		var keymap = Application.Current?.PlatformSettings?.HotkeyConfiguration;

		var viewModels = ControlViewModels;

		// TIP: The Label and KeyTipText of view models, when not explicitly defined, are automatically generated from the given Key and/or Label,
		//   so explicit values are only necessary if the generated values are not sufficient (i.e. labels must be localized)

		viewModels.Register(BarControlKeys.AlignCenter, key
			=> new BarToggleButtonViewModel(key, SetTextAlignmentCommand) { KeyTipText = "AC", Description = "Center content with the page.", CommandParameter = TextAlignment.Center });

		viewModels.Register(BarControlKeys.AlignJustify, key
			=> new BarToggleButtonViewModel(key, SetTextAlignmentCommand) { KeyTipText = "AJ", Description = "Distribute text equally between the margins.", CommandParameter = TextAlignment.Justify });

		viewModels.Register(BarControlKeys.AlignLeft, key
			=> new BarToggleButtonViewModel(key, SetTextAlignmentCommand) { KeyTipText = "AL", Description = "Align content with the left margin.", CommandParameter = TextAlignment.Left });

		viewModels.Register(BarControlKeys.AlignRight, key
			=> new BarToggleButtonViewModel(key, SetTextAlignmentCommand) { KeyTipText = "AR", Description = "Align content with the right margin.", CommandParameter = TextAlignment.Right });

		viewModels.Register(BarControlKeys.ApplyStyles, key
			=> new BarToggleButtonViewModel(key, "Apply Styles...", NotImplementedCommand) { Description = "Open the Apply Styles dialog." });

		viewModels.Register(BarControlKeys.BlankPageInsert, key
			=> new BarButtonViewModel(key, "Blank Page", "NP", NotImplementedCommand) { Description = "Add a blank page anywhere in your document." });

		viewModels.Register(BarControlKeys.Bold, key
			=> new BarToggleButtonViewModel(key, ToggleBoldCommand) { KeyTipText = "1", Description = "Make your text bold." });

		viewModels.Register(BarControlKeys.BookmarkInsert, key
			=> new BarButtonViewModel(key, "Bookmark", "K", NotImplementedCommand) { Description = "Bookmarks work with links to let you jump to a specific place in your document.", Title = "Insert a Bookmark" });

		viewModels.Register(BarControlKeys.Borders, key
			=> new BarSplitToggleButtonViewModel(key, NotImplementedCommand) {
				Description = "Add or remove borders from the selection.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
				MenuItems = {
					viewModels[BarControlKeys.BordersGallery],
					viewModels[BarControlKeys.BordersShadingDialog],
				}
			});

		viewModels.Register(BarControlKeys.BordersGallery, key
			=> new BarGalleryViewModel(key, "Borders", NotImplementedCommand, BorderGalleryItems) {
				HasCategoryHeaders = false,
				IsSelectionSupported = false,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				UseMenuItemAppearance = true,
			});

		viewModels.Register(BarControlKeys.BordersShadingDialog, key
			=> new BarButtonViewModel(key, "Borders and Shading...", "S", NotImplementedCommand));

		viewModels.Register(BarControlKeys.Bullets, key
			=> new BarSplitButtonViewModel(key, NotImplementedCommand) {
				Description = "Create a bulleted list.",
				KeyTipText = "U",
				MenuItems = {
					viewModels[BarControlKeys.BulletsGallery],
					viewModels[BarControlKeys.DefineNewBullet],
				}
			});

		viewModels.Register(BarControlKeys.BulletsGallery, key
			=> {
				var bulletsGallery = new BarGalleryViewModel(key, "Bullets", NotImplementedCommand, BulletGalleryItems) {
					ItemTemplateSelector = GalleryItemTemplateSelector,
					MinMenuColumnCount = 3,
					MenuResizeMode = ControlResizeMode.Both,
					BelowMenuItems = {
						viewModels[BarControlKeys.DefineNewBullet]
					}
				};
				bulletsGallery.SelectItemByValueMatch<BulletBarGalleryItemViewModel>(i => i.Value == BulletKind.None);
				return bulletsGallery;
			});

		viewModels.Register(BarControlKeys.ChartInsert, key
			=> new BarButtonViewModel(key, "Chart", NotImplementedCommand) { Description = "Insert a chart into the document.", Title = "Add a Chart" });

		viewModels.Register(BarControlKeys.ClearFormatting, key
			=> new BarButtonViewModel(key, "Clear All Formatting", "E", ClearFormattingCommand) {
				Description = "Remove all formatting from the selection, leaving unformatted text.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.Copy, key
			=> new BarButtonViewModel(key, CopyCommand) { InputGesture = keymap?.Copy.FirstOrDefault(), Description = "Puts a copy of the selection on the Clipboard so you can paste it elsewhere." });

		viewModels.Register(BarControlKeys.CoverPageInsert, key
			=> new BarButtonViewModel(key, "Cover Page", "V", NotImplementedCommand) { Description = "Use a cover page." });

		viewModels.Register(BarControlKeys.CreateStyle, key
			=> new BarToggleButtonViewModel(key, "Create a Style...", "S", NotImplementedCommand) { Description = "Create a style based on the formatting of the selected text." });

		viewModels.Register(BarControlKeys.CrossReferenceInsert, key
			=> new BarButtonViewModel(key, "Cross-reference", "RF", NotImplementedCommand) { Description = "Refer to specific places in your document, such as headings and tables.", Title = "Insert Cross-reference" });

		viewModels.Register(BarControlKeys.Cut, key
			=> new BarButtonViewModel(key, CutCommand) {
				KeyTipText = "T",
				InputGesture = keymap?.Cut.FirstOrDefault(),
				Description = "Removes the selection and puts it on the Clipboard so you can paste it elsewhere."
			});

		viewModels.Register(BarControlKeys.DecreaseFontSize, key
			=> new BarButtonViewModel(key, DecreaseFontSizeCommand) {
				KeyTipText = "FK",
				Description = "Make your text a bit smaller.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.DecreaseIndent, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { KeyTipText = "AO", Description = "Move your paragraph closer to the margin." });

		viewModels.Register(BarControlKeys.DateTimeInsert, key
			=> new BarButtonViewModel(key, "Date & Time", NotImplementedCommand) { Description = "Quickly add the current date and time.", Title = "Insert Date and Time" });

		viewModels.Register(BarControlKeys.DefineNewBullet, key
			=> new BarButtonViewModel(key, "Define New Bullet...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.DefineNewNumberFormat, key
			=> new BarButtonViewModel(key, "Define New Number Format...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.Delete, key
			=> new BarButtonViewModel(key, DeleteCommand) { Description = "Deletes the selection." });

		viewModels.Register(BarControlKeys.DropCapInsert, key
			=> new BarButtonViewModel(key, "Drop Cap", "RC", NotImplementedCommand) { Description = "Create a large capital letter at the beginning of a paragraph.", Title = "Add a Drop Cap" });

		viewModels.Register(BarControlKeys.EquationInsert, key
			=> new BarButtonViewModel(key, "Equation", NotImplementedCommand) { Description = "Add common mathematical equations to your document.", Title = "Insert an Equation" });

		viewModels.Register(BarControlKeys.Find, key
			=> new BarButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "FD",
				Description = "Find text or other content.",
				ToolBarItemVariantBehavior = ItemVariantBehavior.All,
			});

		viewModels.Register(BarControlKeys.FlowDirection, key
			=> new BarButtonViewModel(key, FlowDirectionCommand) {
				KeyTipText = "D",
				Description = "Toggles flow direction of the control so that you can see how right-to-left mode operates.",
			});

		viewModels.Register(BarControlKeys.Font, key
			=> new BarComboBoxViewModel(key, SetFontFamilyCommand, FontFamilyGalleryItems) {
				Description = "Pick a new font for your text.",
				IsEditable = true,
				IsPreviewEnabledWhenPopupClosed = true,
				IsStarSizingAllowed = true,
				IsUnmatchedTextAllowed = false,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				KeyTipText = "FF",
				BelowMenuItems = {
					viewModels[BarControlKeys.FontMoreFontsDialog],
				},
				MenuResizeMode = ControlResizeMode.Vertical,
				RequestedWidth = 140,
			});

		viewModels.Register(BarControlKeys.FontColor, key
			=> new BarSplitButtonViewModel(key, SetFontColorCommand) {
				KeyTipText = "FC",
				Description = "Change the color of your text.",
				MenuItems = {
					viewModels[BarControlKeys.FontColorPicker],
					viewModels[BarControlKeys.FontColorMoreColorsDialog],
				}
			});

		viewModels.Register(BarControlKeys.FontColorMoreColorsDialog, key
			=> new BarButtonViewModel(key, "More Colors...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.FontColorPicker, key
			=> new BarGalleryViewModel(key, "Font Colors", SetFontColorCommand, FontColorPickerGalleryItems) {
				ItemSpacing = 4,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				MaxMenuColumnCount = 10,
				MinMenuColumnCount = 10,
				UseAccentedItemBorder = true,
			});

		viewModels.Register(BarControlKeys.FontMoreFontsDialog, key
			=> new BarButtonViewModel(key, "Search for More Fonts...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.FontSize, key
			=> new BarComboBoxViewModel(key, "Size", "FS", SetFontSizeCommand, FontSizeBarGalleryItemViewModel.CreateDefaultCollection()) {
				Description = "Change the size of your text.",
				IsEditable = true,
				IsTextCompletionEnabled = false,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				MenuResizeMode = ControlResizeMode.Vertical,
				RequestedWidth = 60,
				Title = "Font Size",
				UnmatchedTextCommand = UnknownFontSizeCommand,
			});

		viewModels.Register(BarControlKeys.FooterInsert, key
			=> new BarButtonViewModel(key, "Footer", NotImplementedCommand) { Description = "Footers repeat content at the bottom of each page.", Title = "Add a Footer" });

		viewModels.Register(BarControlKeys.FormatPainter, key
			=> new BarToggleButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "FP",
				Description = "Apply the selection's look to other content in the document.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.HeaderInsert, key
			=> new BarButtonViewModel(key, "Header", NotImplementedCommand) { Description = "Headers repeat content at the top of each page.", Title = "Add a Header" });

		viewModels.Register(BarControlKeys.Help, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { Description = "Display helpful documentation." });

		viewModels.Register(BarControlKeys.IncreaseFontSize, key
			=> new BarButtonViewModel(key, IncreaseFontSizeCommand) {
				KeyTipText = "FG",
				Description = "Make your text a bit bigger.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.IncreaseIndent, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { KeyTipText = "AI", Description = "Move your paragraph farther away from the margin." });

		viewModels.Register(BarControlKeys.Italic, key
			=> new BarToggleButtonViewModel(key, ToggleItalicCommand) { KeyTipText = "2", Description = "Italicize your text." });

		viewModels.Register(BarControlKeys.LineSpacing, key
			=> new BarPopupButtonViewModel(key) {
				KeyTipText = "K",
				Description = "Choose how much space appears between lines of text and between paragraphs.",
				Title = "Line and Paragraph Spacing",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
				MenuItems = {
					viewModels[BarControlKeys.LineSpacingGallery],
					viewModels[BarControlKeys.LineSpacingOptions],
				}
			});

		viewModels.Register(BarControlKeys.LineSpacingGallery, key
			=> new BarGalleryViewModel(key, "Line Spacing", NotImplementedCommand, LineSpacingBarGalleryItemViewModel.CreateDefaultCollection()) {
				ItemTemplateSelector = GalleryItemTemplateSelector,
				UseMenuItemAppearance = true,
			});

		viewModels.Register(BarControlKeys.LineSpacingOptions, key
			=> new BarButtonViewModel(key, "Line Spacing Options...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.LinkInsert, key
			=> new BarButtonViewModel(key, "Insert Link...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.LinkInsertMenu, key
			=> new BarSplitButtonViewModel(key, "Link", NotImplementedCommand) {
				Description = "Create a link in your document for quick access to webpages and files.",
				MenuItems = {
					viewModels[BarControlKeys.LinkInsert],
				}
			});

		viewModels.Register(BarControlKeys.New, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { Description = "Create a new blank document." });

		viewModels.Register(BarControlKeys.Numbering, key
			=> new BarSplitToggleButtonViewModel(key, NotImplementedCommand) {
				Description = "Create a numbered list.",
				MenuItems = {
					viewModels[BarControlKeys.NumberingGallery],
					viewModels[BarControlKeys.DefineNewNumberFormat],
				}
			});

		viewModels.Register(BarControlKeys.NumberingGallery, key
			=> {
				var numberingGallery = new BarGalleryViewModel(key, "Numbering", NotImplementedCommand, NumberingGalleryItems) {
					ItemTemplateSelector = GalleryItemTemplateSelector,
					MinMenuColumnCount = 3,
					MenuResizeMode = ControlResizeMode.Both,
					BelowMenuItems = {
						viewModels[BarControlKeys.DefineNewNumberFormat]
					}
				};
				numberingGallery.SelectItemByValueMatch<NumberingBarGalleryItemViewModel>(i => i.Value == NumberingKind.None);
				return numberingGallery;
			});

		viewModels.Register(BarControlKeys.ObjectInsert, key
			=> new BarButtonViewModel(key, "Object...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.ObjectInsertMenu, key
			=> new BarSplitButtonViewModel(key, "Object", NotImplementedCommand) {
				Description = "Insert an embedded object.",
				MenuItems = {
					viewModels[BarControlKeys.ObjectInsert],
					viewModels[BarControlKeys.TextFileInsert],
				}
			});

		viewModels.Register(BarControlKeys.Open, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { Description = "Open an existing document." });

		viewModels.Register(BarControlKeys.PageBreakInsert, key
			=> new BarButtonViewModel(key, "Page Break", "B", NotImplementedCommand) { Description = "End the current page and move to the next page." });

		viewModels.Register(BarControlKeys.PageNumberInsert, key
			=> new BarButtonViewModel(key, "Page Number", NotImplementedCommand) { KeyTipText = "NU", Description = "Number the pages in your document.", Title = "Add Page Numbers" });

		viewModels.Register(BarControlKeys.Paste, key
			=> new BarButtonViewModel(key, PasteCommand) { InputGesture = keymap?.Paste.FirstOrDefault(), Description = "Adds content from the Clipboard into your document." });

		viewModels.Register(BarControlKeys.PasteMenu, key
			=> new BarSplitButtonViewModel(key, "Paste", "V", PasteCommand) {
				Description = "Adds content from the Clipboard into your document.",
				InputGesture = keymap?.Paste.FirstOrDefault(),
				MenuItems = {
					viewModels[BarControlKeys.Paste],
					viewModels[BarControlKeys.PasteSpecial],
				}
			});

		viewModels.Register(BarControlKeys.PasteSpecial, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { KeyTipText = "S" });

		viewModels.Register(BarControlKeys.PictureInsert, key
			=> new BarButtonViewModel(key, "Picture", NotImplementedCommand) { Description = "Insert a picture from your computer.", Title = "Insert Picture" });

		viewModels.Register(BarControlKeys.QuickPartsInsert, key
			=> new BarButtonViewModel(key, "Quick Parts", NotImplementedCommand) { Description = "A text box brings focus to its content.", Title = "Explore Quick Parts" });

		viewModels.Register(BarControlKeys.QuickStylesGallery, key
			=> new BarGalleryViewModel(key, "Styles", SetTextStyleCommand, CreateTextStyleBarGalleryItemViewModelsCollection()) {
				CanRibbonAutoScrollToSelectedItem = false,
				CollapsedButtonDescription = "Styles give your document a consistent, polished look.",
				ItemTemplateSelector = GalleryItemTemplateSelector,
				KeyTipText = "L",
				MinMenuColumnCount = 4,
				MenuResizeMode = ControlResizeMode.Both,
				BelowMenuItems = {
					viewModels[BarControlKeys.CreateStyle],
					viewModels[BarControlKeys.ClearFormatting],
					viewModels[BarControlKeys.ApplyStyles],
				}
			});

		viewModels.Register(BarControlKeys.Redo, key
			=> new BarButtonViewModel(key, RedoCommand) { KeyTipText = "AQ", InputGesture = keymap?.Redo.FirstOrDefault() });

		viewModels.Register(BarControlKeys.Replace, key
			=> new BarButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "R",
				Description = "Search for text you'd like to change and replace it with something else.",
				ToolBarItemVariantBehavior = ItemVariantBehavior.All,
			});

		viewModels.Register(BarControlKeys.Save, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { Description = "Save this document." });

		viewModels.Register(BarControlKeys.SearchForText, key
			=> new BarTextBoxViewModel(key, "Search", "H", SearchForTextCommand) {
				Description = "Search for text in the document.",
				RequestedWidth = 120,
				PlaceholderText = "(search text)",
			});

		viewModels.Register(BarControlKeys.SelectObjects, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { Description = "Select objects that are behind the text." });

		viewModels.Register(BarControlKeys.SelectAll, key
			=> new BarButtonViewModel(key, SelectAllCommand) { KeyTipText = "A", InputGesture = keymap?.SelectAll.FirstOrDefault(), Description = "Select all text and objects." });

		viewModels.Register(BarControlKeys.SelectMenu, key
			=> new BarPopupButtonViewModel(key, "Select", "SL") {
				Description = "Select text or objects.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
				MenuItems = {
					viewModels[BarControlKeys.SelectAll],
					viewModels[BarControlKeys.SelectObjects],
				}
			});

		viewModels.Register(BarControlKeys.Shading, key
			=> new BarSplitToggleButtonViewModel(key, NotImplementedCommand) {
				Description = "Change the color behind the selected text, paragraph, or table cell.",
				KeyTipText = "H",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
				MenuItems = {
					viewModels[BarControlKeys.ShadingColorPicker],
					viewModels[BarControlKeys.ShadingColorMoreColorsDialog],
				}
			});

		viewModels.Register(BarControlKeys.ShadingColorMoreColorsDialog, key
			=> new BarButtonViewModel(key, "More Colors...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.ShadingColorPicker, key
			=> new BarGalleryViewModel(key, "Shading Colors", NotImplementedCommand, ShadingGalleryItems) {
				ItemSpacing = 4,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				MaxMenuColumnCount = 10,
				MinMenuColumnCount = 10,
				UseAccentedItemBorder = true,
			});

		viewModels.Register(BarControlKeys.ShapesGallery, key
			=> new BarGalleryViewModel(key, "Shapes", NotImplementedCommand, ShapeGalleryItems) {
				IsSelectionSupported = false,
				ItemTemplateSelector = GalleryItemTemplateSelector,
			});

		viewModels.Register(BarControlKeys.ShapesMenu, key
			=> new BarPopupButtonViewModel(key, "Shapes", "SH") {
				Description = "Insert ready-made shapes, such as circles and squares.",
				Title = "Draw a Shape",
				MenuItems = {
					viewModels[BarControlKeys.ShapesGallery],
				}
			});

		viewModels.Register(BarControlKeys.Share, key
			=> new BarButtonViewModel(key, NotImplementedCommand) { KeyTipText = "E", Description = "Share this document." });

		viewModels.Register(BarControlKeys.ShowApplicationButton, key
			=> new BarCheckBoxViewModel(key, "Application Button", "SA", ToggleApplicationButtonCommand) { Description = "Toggles the visibility of the application button." });

		viewModels.Register(BarControlKeys.ShowApplicationButtonImage, key
			=> new BarCheckBoxViewModel(key, "Application Button Image", "SI", ToggleApplicationButtonImageCommand) { Description = "Toggles if the application button uses an image for content." });

		viewModels.Register(BarControlKeys.ShowFooter, key
			=> new BarCheckBoxViewModel(key, "Footer", "SF", ToggleFooterCommand) { Description = "Toggles the visibility of the ribbon's footer, where notifications can be displayed." });

		viewModels.Register(BarControlKeys.ShowQuickAccessToolBar, key
			=> new BarCheckBoxViewModel(key, "Quick Access Toolbar", "SQ", ToggleQuickAccessToolBarCommand) { Description = "Toggles the visibility of the Quick Access Toolbar." });

		viewModels.Register(BarControlKeys.ShowSymbols, key
			=> new BarToggleButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "8",
				Description = "Show paragraph marks and other hidden symbols.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.SignatureLineInsert, key
			=> new BarButtonViewModel(key, "Signature Line", NotImplementedCommand) { Description = "Insert a signature line that specifies the individual who must sign.", Title = "Add a Signature Line" });

		viewModels.Register(BarControlKeys.SmartArtInsert, key
			=> new BarButtonViewModel(key, "SmartArt", NotImplementedCommand) { KeyTipText = "M", Description = "Insert a SmartArt graphic to visually communicate information.", Title = "Insert a SmartArt Graphic" });

		viewModels.Register(BarControlKeys.Sort, key
			=> new BarButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "SO",
				Description = "Arrange the selection in alphabetical or numerical order.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.StopHighlighting, key
			=> new BarButtonViewModel(key, StopHighlightingCommand));

		viewModels.Register(BarControlKeys.Strikethrough, key
			=> new BarToggleButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "4",
				Description = "Cross something out by drawing a line through it.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.SymbolInsertGallery, key
			=> new BarGalleryViewModel(key, "Symbols", InsertSymbolCommand, CreateSymbolBarGalleryItemViewModelsCollection()) {
				IsSelectionSupported = false,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				MinMenuColumnCount = 5,
			});

		viewModels.Register(BarControlKeys.SymbolInsertMenu, key
			=> new BarPopupButtonViewModel(key, "Symbol", "U") {
				Description = "Add symbols that are not on your keyboard.",
				Title = "Insert a Symbol",
				MenuItems = {
					viewModels[BarControlKeys.SymbolInsertGallery],
					viewModels[BarControlKeys.SymbolInsertMoreSymbolsDialog],
				}
			});

		viewModels.Register(BarControlKeys.SymbolInsertMoreSymbolsDialog, key
			=> new BarButtonViewModel(key, "More Symbols...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.Subscript, key
			=> new BarToggleButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "5",
				Description = "Type very small letters just below the line of text.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.Superscript, key
			=> new BarToggleButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "6",
				Description = "Type very small letters just above the line of text.",
				ToolBarItemCollapseBehavior = ItemCollapseBehavior.Always,
			});

		viewModels.Register(BarControlKeys.TableDraw, key
			=> new BarButtonViewModel(key, "Draw Table", NotImplementedCommand));

		viewModels.Register(BarControlKeys.TableInsertDialog, key
			=> new BarButtonViewModel(key, "Insert Table...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.TableInsertGallery, key
			=> new BarSizeSelectionMenuGalleryViewModel(key, "Insert Table", NotImplementedCommand) {
				Command = InsertTableCommand,
				DefaultHeadingText = "Insert Table",
				ItemTemplateSelector = GalleryItemTemplateSelector,
				SizeHeadingTextFormat = "{0}x{1} Table",
			});

		viewModels.Register(BarControlKeys.TableInsertMenu, key
			=> new BarPopupButtonViewModel(key, "Table") {
				Description = "A table is a great way to organize information within your document.",
				Title = "Add a Table",
				MenuItems = {
					viewModels[BarControlKeys.TableInsertGallery],
					viewModels[BarControlKeys.TableInsertDialog],
					viewModels[BarControlKeys.TableDraw],
				}
			});

		viewModels.Register(BarControlKeys.TextBoxInsert, key
			=> new BarButtonViewModel(key, "Text Box", "X", NotImplementedCommand) { Description = "A text box brings focus to its content.", Title = "Insert a Text Box" });

		viewModels.Register(BarControlKeys.TextFileInsert, key
			=> new BarButtonViewModel(key, "Text from File...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.TextHighlightColor, key
			=> new BarSplitButtonViewModel(key, SetTextHighlightColorCommand) {
				KeyTipText = "I",
				Description = "Make your text pop by highlighting it in a bright color.",
				MenuItems = {
					viewModels[BarControlKeys.TextHighlightColorPicker],
					viewModels[BarControlKeys.StopHighlighting],
				}
			});

		viewModels.Register(BarControlKeys.TextHighlightColorPicker, key
			=> new BarGalleryViewModel(key, "Text Highlight Colors", SetTextHighlightColorCommand, ColorBarGalleryItemViewModel.CreateDefaultTextHighlightCollection()) {
				ItemSpacing = 4,
				ItemTemplateSelector = GalleryItemTemplateSelector,
				MaxMenuColumnCount = 5,
				MinMenuColumnCount = 5,
				UseAccentedItemBorder = true,
			});

		viewModels.Register(BarControlKeys.Underline, key
			=> new BarSplitToggleButtonViewModel(key, NotImplementedCommand) {
				KeyTipText = "3",
				Description = "Underline your text.",
				MenuItems = {
					viewModels[BarControlKeys.UnderlineGallery],
					viewModels[BarControlKeys.UnderlineMoreUnderlinesDialog],
				}
			});

		viewModels.Register(BarControlKeys.UnderlineGallery, key
			=> {
				var underlineGallery = new BarGalleryViewModel(key, "Underlines", NotImplementedCommand, UnderlineBarGalleryItemViewModel.CreateDefaultCollection()) {
					ItemTemplateSelector = GalleryItemTemplateSelector,
					MaxMenuColumnCount = 1,
					MenuResizeMode = ControlResizeMode.Vertical,
					BelowMenuItems = {
						viewModels[BarControlKeys.UnderlineMoreUnderlinesDialog]
					}
				};
				underlineGallery.SelectItemByValueMatch<UnderlineBarGalleryItemViewModel>(i => i.Value == UnderlineKind.None);
				return underlineGallery;
			});

		viewModels.Register(BarControlKeys.UnderlineMoreUnderlinesDialog, key
			=> new BarButtonViewModel(key, "More Underlines...", NotImplementedCommand));

		viewModels.Register(BarControlKeys.Undo, key
			=> new BarButtonViewModel(key, UndoCommand) { KeyTipText = "AZ", InputGesture = keymap?.Undo.FirstOrDefault() });

		viewModels.Register(BarControlKeys.WordArtInsert, key
			=> new BarButtonViewModel(key, "WordArt", NotImplementedCommand) { Description = "Add some artistic flair to your document using WordArt.", Title = "Insert WordArt" });

	}

	/// <summary>
	/// Registers images with <see cref="ImageProvider"/>.
	/// </summary>
	private void RegisterImages() {
		var imageProvider = ImageProvider;

		// IMPORTANT NOTE: By convention, images are registered using the same key as the controls that will use them. This allows view models
		//   created by BarControlViewModelCollection to automatically locate and use the appropriate image for the control

		//
		// Standard images
		//

		imageProvider.Register(BarControlKeys.AlignCenter, options => CreateIconImage(options, "IconAlignTextCenter16"));
		imageProvider.Register(BarControlKeys.AlignJustify, options => CreateIconImage(options, "IconAlignTextJustify16"));
		imageProvider.Register(BarControlKeys.AlignLeft, options => CreateIconImage(options, "IconAlignTextLeft16"));
		imageProvider.Register(BarControlKeys.AlignRight, options => CreateIconImage(options, "IconAlignTextRight16"));
		imageProvider.Register(BarControlKeys.ApplyStyles, options => CreateIconImage(options, "IconApplyStyles16"));
		imageProvider.Register(BarControlKeys.BackstageTabInfo, options => CreateIconImage(options, "IconHomeMono16", mediumResourceKey: null, "IconHomeMono32"));
		imageProvider.Register(BarControlKeys.BackstageTabNew, options => CreateIconImage(options, "IconNew16", mediumResourceKey: null, "IconNew32"));
		imageProvider.Register(BarControlKeys.BackstageTabOpen, options => CreateIconImage(options, "IconOpenMono16", mediumResourceKey: null, "IconOpenMono32"));
		imageProvider.Register(BarControlKeys.BlankPageInsert, options => CreateIconImage(options, "IconBlankPage16", mediumResourceKey: null, "IconBlankPage32"));
		imageProvider.Register(BarControlKeys.Bold, options => CreateIconImage(options, "IconBold16"));
		imageProvider.Register(BarControlKeys.BookmarkInsert, options => CreateIconImage(options, "IconBookmark16", mediumResourceKey: null, "IconBookmark32"));
		imageProvider.Register(BarControlKeys.BorderAllGalleryItem, options => CreateIconImage(options, "IconBorderAll16"));
		imageProvider.Register(BarControlKeys.BorderBottomGalleryItem, options => CreateIconImage(options, "IconBorderBottom16"));
		imageProvider.Register(BarControlKeys.BorderInsideGalleryItem, options => CreateIconImage(options, "IconBorderInside16"));
		imageProvider.Register(BarControlKeys.BorderLeftGalleryItem, options => CreateIconImage(options, "IconBorderLeft16"));
		imageProvider.Register(BarControlKeys.BorderNoneGalleryItem, options => CreateIconImage(options, "IconBorderNone16"));
		imageProvider.Register(BarControlKeys.BorderOutsideGalleryItem, options => CreateIconImage(options, "IconBorderOutside16"));
		imageProvider.Register(BarControlKeys.BorderRightGalleryItem, options => CreateIconImage(options, "IconBorderRight16"));
		imageProvider.Register(BarControlKeys.Borders, options => CreateIconImage(options, "IconBorderBottom16"));
		imageProvider.Register(BarControlKeys.BorderTopGalleryItem, options => CreateIconImage(options, "IconBorderTop16"));
		imageProvider.Register(BarControlKeys.Bullets, options => CreateIconImage(options, "IconBullets16"));
		imageProvider.Register(BarControlKeys.ChartInsert, options => CreateIconImage(options, "IconChart16", mediumResourceKey: null, "IconChart32"));
		imageProvider.Register(BarControlKeys.ClearFormatting, options => CreateIconImage(options, "IconClearFormatting16"));
		imageProvider.Register(BarControlKeys.Copy, options => CreateIconImage(options, "IconCopy16"));
		imageProvider.Register(BarControlKeys.CoverPageInsert, options => CreateIconImage(options, "IconCoverPage16", mediumResourceKey: null, "IconCoverPage32"));
		imageProvider.Register(BarControlKeys.CreateStyle, options => CreateIconImage(options, "IconCreateStyle16"));
		imageProvider.Register(BarControlKeys.CrossReferenceInsert, options => CreateIconImage(options, "IconCrossReference16", mediumResourceKey: null, "IconCrossReference32"));
		imageProvider.Register(BarControlKeys.Cut, options => CreateIconImage(options, "IconCut16"));
		imageProvider.Register(BarControlKeys.DateTimeInsert, options => CreateIconImage(options, "IconDateTime16"));
		imageProvider.Register(BarControlKeys.DecreaseFontSize, options => CreateIconImage(options, "IconShrinkFont16"));
		imageProvider.Register(BarControlKeys.DecreaseIndent, options => CreateIconImage(options, "IconDecreaseIndent16"));
		imageProvider.Register(BarControlKeys.Delete, options => CreateIconImage(options, "IconDelete16"));
		imageProvider.Register(BarControlKeys.DropCapInsert, options => CreateIconImage(options, "IconDropCap16", mediumResourceKey: null, "IconDropCap32"));
		imageProvider.Register(BarControlKeys.EquationInsert, options => CreateIconImage(options, "IconEquation16", mediumResourceKey: null, "IconEquation32"));
		imageProvider.Register(BarControlKeys.Find, options => CreateIconImage(options, "IconFind16", mediumResourceKey: null, "IconFind32"));
		imageProvider.Register(BarControlKeys.FlowDirection, options => CreateIconImage(options, smallResourceKey: "IconFlowDirection16", mediumResourceKey: null, "IconFlowDirection32"));
		imageProvider.Register(BarControlKeys.FontColorMoreColorsDialog, options => CreateIconImage(options, "IconColorPicker16"));
		imageProvider.Register(BarControlKeys.FooterInsert, options => CreateIconImage(options, "IconFooter16", mediumResourceKey: null, "IconFooter32"));
		imageProvider.Register(BarControlKeys.FormatPainter, options => CreateIconImage(options, "IconFormatPainter16"));
		imageProvider.Register(BarControlKeys.GroupClipboard, options => CreateIconImage(options, "IconPaste16", mediumResourceKey: null, "IconPaste32"));
		imageProvider.Register(BarControlKeys.GroupEditing, options => CreateIconImage(options, "IconFind16", mediumResourceKey: null, "IconFind32"));
		imageProvider.Register(BarControlKeys.GroupFont, options => CreateIconImage(options, "IconFontColor16", mediumResourceKey: null, "IconFontColor32"));
		imageProvider.Register(BarControlKeys.GroupHeaderFooter, options => CreateIconImage(options, "IconHeader16", mediumResourceKey: null, "IconHeader32"));
		imageProvider.Register(BarControlKeys.GroupIllustrations, options => CreateIconImage(options, "IconShapes16", mediumResourceKey: null, "IconShapes32"));
		imageProvider.Register(BarControlKeys.GroupLinks, options => CreateIconImage(options, "IconHyperlink16", mediumResourceKey: null, "IconHyperlink32"));
		imageProvider.Register(BarControlKeys.GroupOther, options => CreateIconImage(options, "IconBold16"));
		imageProvider.Register(BarControlKeys.GroupPages, options => CreateIconImage(options, "IconCoverPage16", mediumResourceKey: null, "IconCoverPage32"));
		imageProvider.Register(BarControlKeys.GroupParagraph, options => CreateIconImage(options, "IconAlignTextCenter16", mediumResourceKey: null, "IconAlignTextCenter32"));
		imageProvider.Register(BarControlKeys.GroupShow, options => CreateIconImage(options, "IconApplicationButtonDefault16"));
		imageProvider.Register(BarControlKeys.GroupStyles, options => CreateIconImage(options, "IconQuickStyles16"));
		imageProvider.Register(BarControlKeys.GroupSymbols, options => CreateIconImage(options, "IconSymbol16", mediumResourceKey: null, "IconSymbol32"));
		imageProvider.Register(BarControlKeys.GroupTables, options => CreateIconImage(options, "IconTable16", mediumResourceKey: null, "IconTable32"));
		imageProvider.Register(BarControlKeys.GroupText, options => CreateIconImage(options, "IconWordArt16", mediumResourceKey: null, "IconWordArt32"));
		imageProvider.Register(BarControlKeys.GroupUndo, options => CreateIconImage(options, "IconUndo16"));
		imageProvider.Register(BarControlKeys.HeaderInsert, options => CreateIconImage(options, "IconHeader16", mediumResourceKey: null, "IconHeader32"));
		imageProvider.Register(BarControlKeys.Help, options => CreateIconImage(options, "IconHelp16", mediumResourceKey: null, "IconHelp32"));
		imageProvider.Register(BarControlKeys.IncreaseFontSize, options => CreateIconImage(options, "IconGrowFont16"));
		imageProvider.Register(BarControlKeys.IncreaseIndent, options => CreateIconImage(options, "IconIncreaseIndent16"));
		imageProvider.Register(BarControlKeys.Italic, options => CreateIconImage(options, "IconItalic16"));
		imageProvider.Register(BarControlKeys.LineSpacing, options => CreateIconImage(options, "IconLineSpacing16"));
		imageProvider.Register(BarControlKeys.LinkInsert, options => CreateIconImage(options, "IconHyperlink16", mediumResourceKey: null, "IconHyperlink32"));
		imageProvider.Register(BarControlKeys.LinkInsertMenu, options => CreateIconImage(options, "IconHyperlink16", mediumResourceKey: null, "IconHyperlink32"));
		imageProvider.Register(BarControlKeys.New, options => CreateIconImage(options, "IconNew16", mediumResourceKey: null, "IconNew32"));
		imageProvider.Register(BarControlKeys.Numbering, options => CreateIconImage(options, "IconNumbering16"));
		imageProvider.Register(BarControlKeys.ObjectInsert, options => CreateIconImage(options, "IconObject16"));
		imageProvider.Register(BarControlKeys.ObjectInsertMenu, options => CreateIconImage(options, "IconObject16"));
		imageProvider.Register(BarControlKeys.Open, options => CreateIconImage(options, "IconOpen16", mediumResourceKey: null, "IconOpen32"));
		imageProvider.Register(BarControlKeys.PageBreakInsert, options => CreateIconImage(options, "IconPageBreak16", mediumResourceKey: null, "IconPageBreak32"));
		imageProvider.Register(BarControlKeys.PageNumberInsert, options => CreateIconImage(options, "IconPageNumber16", mediumResourceKey: null, "IconPageNumber32"));
		imageProvider.Register(BarControlKeys.Paste, options => CreateIconImage(options, "IconPaste16", "IconPaste24", "IconPaste32"));
		imageProvider.Register(BarControlKeys.PasteMenu, options => CreateIconImage(options, "IconPaste16", "IconPaste24", "IconPaste32"));
		imageProvider.Register(BarControlKeys.PasteSpecial, options => CreateIconImage(options, "IconPasteSpecial16"));
		imageProvider.Register(BarControlKeys.PictureInsert, options => CreateIconImage(options, "IconPicture16", mediumResourceKey: null, "IconPicture32"));
		imageProvider.Register(BarControlKeys.QuickPartsInsert, options => CreateIconImage(options, "IconQuickParts16", mediumResourceKey: null, "IconQuickParts32"));
		imageProvider.Register(BarControlKeys.QuickStylesGallery, options => CreateIconImage(options, "IconQuickStyles16", mediumResourceKey: null, "IconQuickStyles32"));
		imageProvider.Register(BarControlKeys.Redo, options => CreateIconImage(options, "IconRedo16"));
		imageProvider.Register(BarControlKeys.Replace, options => CreateIconImage(options, "IconReplace16"));
		imageProvider.Register(BarControlKeys.Save, options => CreateIconImage(options, "IconSave16", mediumResourceKey: null, "IconSave32"));
		imageProvider.Register(BarControlKeys.SelectObjects, options => CreateIconImage(options, "IconSelect16"));
		imageProvider.Register(BarControlKeys.SelectAll, options => CreateIconImage(options, "IconSelectAll16"));
		imageProvider.Register(BarControlKeys.SelectMenu, options => CreateIconImage(options, "IconSelect16"));
		imageProvider.Register(BarControlKeys.Shading, options => CreateIconImage(options, "IconShading16"));
		imageProvider.Register(BarControlKeys.ShadingColorMoreColorsDialog, options => CreateIconImage(options, "IconColorPicker16"));
		imageProvider.Register(BarControlKeys.ShapesMenu, options => CreateIconImage(options, "IconShapes16", mediumResourceKey: null, "IconShapes32"));
		imageProvider.Register(BarControlKeys.Share, options => CreateIconImage(options, "IconShare16"));
		imageProvider.Register(BarControlKeys.ShowSymbols, options => CreateIconImage(options, "IconToggleSymbols16"));
		imageProvider.Register(BarControlKeys.SignatureLineInsert, options => CreateIconImage(options, "IconSignatureLine16"));
		imageProvider.Register(BarControlKeys.SmartArtInsert, options => CreateIconImage(options, "IconSmartArt16", mediumResourceKey: null, "IconSmartArt32"));
		imageProvider.Register(BarControlKeys.Sort, options => CreateIconImage(options, "IconSort16"));
		imageProvider.Register(BarControlKeys.Strikethrough, options => CreateIconImage(options, "IconStrikethrough16"));
		imageProvider.Register(BarControlKeys.Subscript, options => CreateIconImage(options, "IconSubscript16"));
		imageProvider.Register(BarControlKeys.Superscript, options => CreateIconImage(options, "IconSuperscript16"));
		imageProvider.Register(BarControlKeys.SymbolInsertMenu, options => CreateIconImage(options, "IconSymbol16", mediumResourceKey: null, "IconSymbol32"));
		imageProvider.Register(BarControlKeys.SymbolInsertMoreSymbolsDialog, options => CreateIconImage(options, "IconSymbol16", mediumResourceKey: null, "IconSymbol32"));
		imageProvider.Register(BarControlKeys.TableDraw, options => CreateIconImage(options, "IconDrawTable16"));
		imageProvider.Register(BarControlKeys.TableInsertDialog, options => CreateIconImage(options, "IconTable16", mediumResourceKey: null, "IconTable32"));
		imageProvider.Register(BarControlKeys.TableInsertGallery, options => CreateIconImage(options, "IconTable16", mediumResourceKey: null, "IconTable32"));
		imageProvider.Register(BarControlKeys.TableInsertMenu, options => CreateIconImage(options, "IconTable16", mediumResourceKey: null, "IconTable32"));
		imageProvider.Register(BarControlKeys.TextBoxInsert, options => CreateIconImage(options, "IconTextBox16", mediumResourceKey: null, "IconTextBox32"));
		imageProvider.Register(BarControlKeys.TextFileInsert, options => CreateIconImage(options, "IconTextDocument16"));
		imageProvider.Register(BarControlKeys.Underline, options => CreateIconImage(options, "IconUnderline16"));
		imageProvider.Register(BarControlKeys.Undo, options => CreateIconImage(options, "IconUndo16"));
		imageProvider.Register(BarControlKeys.WordArtInsert, options => CreateIconImage(options, "IconWordArt16", mediumResourceKey: null, "IconWordArt32"));

		//
		// Images with contextual color bar
		//

		imageProvider.Register(BarControlKeys.FontColor, options => CreateIconImageWithColorBar(options, defaultColor: Colors.Red, "IconFontColor16"));
		imageProvider.Register(BarControlKeys.TextHighlightColor, options => CreateIconImageWithColorBar(options, defaultColor: Colors.Yellow, "IconTextHighlightColor16"));
	}

	// --------------------------------------------------------------------------------------------------
	// PUBLIC PROCEDURES
	// --------------------------------------------------------------------------------------------------

	/// <summary>
	/// The collection of control view models.
	/// </summary>
	public BarControlViewModelCollection ControlViewModels { get; }

	/// <summary>
	/// Sets a value based on the current checked state of control view model that implements <see cref="ICheckable"/>.
	/// </summary>
	/// <param name="controlKey">The key which uniquely identifies the control.</param>
	/// <param name="setValueAction">The action to perform when setting the value, which passes <c>true</c> if the control is currently checked or <c>false</c> if it is not checked.</param>
	/// <remarks>No action is performed if a control of the given key is not found or the control does not implement <see cref="ICheckable"/>.</remarks>
	public void SetValueFromControlViewModelCheckedState(string controlKey, Action<bool> setValueAction) {
		if (ControlViewModels[controlKey] is ICheckable checkableViewModel)
			setValueAction(checkableViewModel.IsChecked);
	}

	/// <summary>
	/// Configures to stop watching for user interface density changed events.
	/// </summary>
	public void UnwatchUserInterfaceDensityChangedEvent()
		=> LayoutSettings.Instance.UserInterfaceDensityChanged -= OnUserInterfaceDensityChanged;

	/// <summary>
	/// Updates the gallery item sizes based on user interface density changes.
	/// </summary>
	/// <remarks>
	/// This method should be called after any user interface density changes so that gallery items can adjust accordingly.
	/// </remarks>
	public void UpdateGalleryItemSizes() {
		foreach (var galleryViewModel in ControlViewModels.OfType<BarGalleryViewModel>()) {
			switch (galleryViewModel.Key) {
				case BarControlKeys.TextHighlightColorPicker:
					// Text highlight color gallery items have a larger minimum size
					galleryViewModel.MinItemWidth = LayoutSettings.Instance.ScaleDouble(factor: 2, adjustment: 20);
					galleryViewModel.MinItemHeight = galleryViewModel.MinItemWidth;
					break;
				default:
					// Other gallery items have a small minimum size
					galleryViewModel.MinItemWidth = LayoutSettings.Instance.ScaleDouble(factor: 2, adjustment: 8);
					galleryViewModel.MinItemHeight = galleryViewModel.MinItemWidth;
					break;
			}
		}
	}

	/// <summary>
	/// Updates the checked state of a control view model that implements <see cref="ICheckable"/>.
	/// </summary>
	/// <param name="controlKey">The key which uniquely identifies the control.</param>
	/// <param name="currentValueFunc">A function that returns <c>true</c> if the view model should be checked; otherwise, <c>false</c> if it should not be checked.</param>
	public void UpdateControlViewModelCheckedState(string controlKey, Func<bool> currentValueFunc) {
		if (ControlViewModels[controlKey] is ICheckable checkableViewModel)
			checkableViewModel.IsChecked = currentValueFunc();
	}

	/// <summary>
	/// Configures to start watching for user interface density changed events, allowing galleries to update item sizes appropriately.
	/// </summary>
	public void WatchUserInterfaceDensityChangedEvent()
		=> LayoutSettings.Instance.UserInterfaceDensityChanged += OnUserInterfaceDensityChanged;

}
