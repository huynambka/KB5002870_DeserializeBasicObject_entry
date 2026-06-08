using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ControlsManifest
{
	internal static Dictionary<string, ControlManifest> ControlsDictionary = BuildControlsDictionary();

	private ControlsManifest()
	{
	}

	internal static Dictionary<string, ControlManifest> BuildControlsDictionary()
	{
		Dictionary<string, ControlManifest> dictionary = new Dictionary<string, ControlManifest>(StringComparer.Ordinal);
		dictionary.Add("BaseControl", new ControlManifest("BaseControl", null, null, userAware: false, stripWrappingSpan: false, "BaseControl", null, SnippetEntryType.Invalid, null, null, null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("LeafControl", new ControlManifest("LeafControl", null, null, userAware: false, stripWrappingSpan: false, "LeafControl", null, SnippetEntryType.Invalid, null, null, null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("HiddenCollection", new ControlManifest("HiddenCollection", null, null, userAware: false, stripWrappingSpan: false, "HiddenCollection", "R", SnippetEntryType.Repeating, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("HiddenContainer", new ControlManifest("HiddenContainer", null, null, userAware: false, stripWrappingSpan: false, "HiddenContainer", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("HiddenLeaf", new ControlManifest("HiddenLeaf", null, null, userAware: false, stripWrappingSpan: false, "HiddenLeaf", "N", SnippetEntryType.Single, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("TextBox", new ControlManifest("TextBox", null, null, userAware: true, stripWrappingSpan: false, "TextBox", "T", SnippetEntryType.Single, "true", "true", null, null, "BORDER-COLOR:#0054E3; BORDER-STYLE:SOLID", "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: true, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnKeyPress | ControlManifest.RoutedEvents.OnMouseDown | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut | ControlManifest.RoutedEvents.OnMouseUp, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[2]
		{
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("DatePicker", new ControlManifest("DatePicker", null, null, userAware: true, stripWrappingSpan: false, "IP_DatePicker", null, SnippetEntryType.Invalid, null, null, null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("DatePickerButton", new ControlManifest("DatePickerButton", null, null, userAware: false, stripWrappingSpan: true, "DatePickerButton", "DB", SnippetEntryType.Unbindable, "false", "false", null, null, null, null, showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[4]
		{
			ControlManifest.ScriptEvents.OnKeyDown,
			ControlManifest.ScriptEvents.OnClick,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("Button", new ControlManifest("Button", null, null, userAware: true, stripWrappingSpan: false, "Button", "B", SnippetEntryType.Unbindable, "true", "false", null, null, null, null, showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[2]
		{
			ControlManifest.ScriptEvents.OnClick,
			ControlManifest.ScriptEvents.OnFocus
		}));
		dictionary.Add("InDocSign", new ControlManifest("InDocSign", null, null, userAware: false, stripWrappingSpan: true, "InDocSign", "Y", SnippetEntryType.Unbindable, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("ChoiceGroup", new ControlManifest("ChoiceGroup", null, null, userAware: true, stripWrappingSpan: true, "ChoiceGroup", "CG", SnippetEntryType.VirtualCollection, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("ChoiceGroupContainer", new ControlManifest("ChoiceGroupContainer", null, null, userAware: false, stripWrappingSpan: true, "Container", "CGI", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, null));
		dictionary.Add("ChoiceSection", new ControlManifest("ChoiceSection", null, null, userAware: true, stripWrappingSpan: true, "ChoiceSection", "CS", SnippetEntryType.Repeating, "true", "true", null, "BORDER-COLOR: #716f64; BORDER-STYLE: DASHED", "BORDER-COLOR: #0055ef; BORDER-STYLE: SOLID", null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("ChoiceContainer", new ControlManifest("ChoiceContainer", null, null, userAware: false, stripWrappingSpan: true, "Container", "CI", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, null));
		dictionary.Add("ExpressionBoxControl", new ControlManifest("ExpressionBoxControl", null, null, userAware: true, stripWrappingSpan: false, "ExpressionBox", "E", SnippetEntryType.Unbindable, "false", "false", null, null, null, null, showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: false, null));
		dictionary.Add("CheckBox", new ControlManifest("CheckBox", null, null, userAware: true, stripWrappingSpan: false, "CheckBox", "C", SnippetEntryType.Single, "true", "true", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnKeyPress | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[2]
		{
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("RadioButton", new ControlManifest("RadioButton", null, null, userAware: true, stripWrappingSpan: false, "RadioButton", "O", SnippetEntryType.Single, "true", "true", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnKeyPress | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[2]
		{
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("BaseList", new ControlManifest("BaseList", null, null, userAware: false, stripWrappingSpan: false, "BaseList", null, SnippetEntryType.Invalid, null, null, null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("DropDownList", new ControlManifest("DropDownList", null, null, userAware: true, stripWrappingSpan: false, "DropDownList", "D", SnippetEntryType.Single, "true", "true", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: false, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[3]
		{
			ControlManifest.ScriptEvents.OnChange,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("Hyperlink", new ControlManifest("Hyperlink", null, null, userAware: true, stripWrappingSpan: true, "Hyperlink", "H", SnippetEntryType.Unbindable, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("HyperlinkBox", new ControlManifest("HyperlinkBox", "HyperlinkBox", "InfoPath14", userAware: true, stripWrappingSpan: false, "HyperlinkBox", "HB", SnippetEntryType.Single, "true", "false", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED; BORDER-WIDTH:1px;", showHoverState: true, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnKeyDown | ControlManifest.RoutedEvents.OnMouseDown | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut | ControlManifest.RoutedEvents.OnMouseUp, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[2]
		{
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("ListBox", new ControlManifest("ListBox", null, null, userAware: true, stripWrappingSpan: false, "ListBox", "L", SnippetEntryType.Single, "true", "true", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: false, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnKeyPress | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[3]
		{
			ControlManifest.ScriptEvents.OnChange,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("CollectionControl", new ControlManifest("CollectionControl", null, null, userAware: false, stripWrappingSpan: false, null, null, SnippetEntryType.Invalid, null, null, null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("ContainerControl", new ControlManifest("ContainerControl", null, null, userAware: false, stripWrappingSpan: true, "Container", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("RepeatingContainerControl", new ControlManifest("RepeatingContainerControl", null, null, userAware: false, stripWrappingSpan: true, "Container", "I", SnippetEntryType.CollectionItem, "true", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, null));
		dictionary.Add("RepeatingTableRow", new ControlManifest("RepeatingTableRow", null, null, userAware: false, stripWrappingSpan: true, "RepeatingTableRow", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("OptionalContainer", new ControlManifest("OptionalContainer", null, null, userAware: false, stripWrappingSpan: true, "Container", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, null));
		dictionary.Add("ViewContainer", new ControlManifest("ViewContainer", null, null, userAware: false, stripWrappingSpan: true, "ViewContainer", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("Section", new ControlManifest("Section", null, null, userAware: true, stripWrappingSpan: true, "Section", "S", SnippetEntryType.Repeating, "true", "true", null, "BORDER-COLOR: #716f64; BORDER-STYLE: DASHED", "BORDER-COLOR: #0055ef; BORDER-STYLE: SOLID", null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("RepeatingSection", new ControlManifest("RepeatingSection", null, null, userAware: true, stripWrappingSpan: true, "RepeatingSection", "R", SnippetEntryType.Repeating, "true", "true", null, "BORDER-COLOR: #716f64; BORDER-STYLE: DASHED", "BORDER-COLOR: #0055ef; BORDER-STYLE: SOLID", null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("RepeatingTable", new ControlManifest("RepeatingTable", null, null, userAware: true, stripWrappingSpan: true, "RepeatingTable", "R", SnippetEntryType.Repeating, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("RichTextBox", new ControlManifest("RichTextBox", null, null, userAware: true, stripWrappingSpan: false, "RichTextBox", "RT", SnippetEntryType.Single, "true", "true", null, "BORDER-COLOR:#656565; BORDER-STYLE:SOLID", "BORDER-COLOR:#0054E3; BORDER-STYLE:SOLID", "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: true, ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("FileAttachment", new ControlManifest("FileAttachment", null, null, userAware: true, stripWrappingSpan: false, "FileAttachment", "F", SnippetEntryType.Single, "true", "true", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: false, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnKeyDown | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[3]
		{
			ControlManifest.ScriptEvents.OnDblClick,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("InDocUI", new ControlManifest("InDocUI", null, null, userAware: false, stripWrappingSpan: true, "InDocUI", "U", SnippetEntryType.Unbindable, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, null));
		dictionary.Add("View", new ControlManifest("View", null, null, userAware: false, stripWrappingSpan: true, "View", "V", SnippetEntryType.SingleCollection, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("RichTextCollection", new ControlManifest("RichTextCollection", null, null, userAware: false, stripWrappingSpan: true, "RichTextCollection", "RTC", SnippetEntryType.Repeating, "true", "true", null, "BORDER-COLOR: #716f64; BORDER-STYLE: SOLID", "BORDER-COLOR: #0055ef; BORDER-STYLE: SOLID", null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("RichTextContainerControl", new ControlManifest("RichTextContainerControl", null, null, userAware: false, stripWrappingSpan: true, "Container", "RTI", SnippetEntryType.CollectionItem, "true", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("FileAttachmentCollection", new ControlManifest("FileAttachmentCollection", null, null, userAware: true, stripWrappingSpan: true, "FileAttachmentCollection", "FAC", SnippetEntryType.Repeating, "true", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("FileAttachmentContainerControl", new ControlManifest("FileAttachmentContainerControl", null, null, userAware: false, stripWrappingSpan: true, "Container", "FAI", SnippetEntryType.CollectionItem, "true", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, null));
		dictionary.Add("InlineImage", new ControlManifest("InlineImage", null, null, userAware: true, stripWrappingSpan: true, "InlineImage", "A", SnippetEntryType.Unbindable, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("InlinePicture", new ControlManifest("InlinePicture", "InlineImage", "InfoPath14", userAware: true, stripWrappingSpan: false, "InlinePicture", "IP", SnippetEntryType.Single, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnKeyDown | ControlManifest.RoutedEvents.OnMouseDown | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut | ControlManifest.RoutedEvents.OnMouseUp, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[4]
		{
			ControlManifest.ScriptEvents.OnKeyPress,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur,
			ControlManifest.ScriptEvents.OnClick
		}));
		dictionary.Add("PictureControl", new ControlManifest("PictureControl", null, null, userAware: false, stripWrappingSpan: false, "PictureControl", null, SnippetEntryType.Invalid, null, null, null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("MultiSelectListBoxCollection", new ControlManifest("MultiSelectListBoxCollection", null, null, userAware: false, stripWrappingSpan: false, "MultiSelectListBoxCollection", "MSC", SnippetEntryType.Repeating, "false", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[2]
		{
			ControlManifest.ScriptEvents.OnClick,
			ControlManifest.ScriptEvents.OnFocus
		}));
		dictionary.Add("MultiSelectListBoxItem", new ControlManifest("MultiSelectListBoxItem", null, null, userAware: false, stripWrappingSpan: false, "MultiSelectListBoxItem", "MSI", SnippetEntryType.Single, "true", "true", null, null, "BORDER-COLOR:#0054E3; BORDER-STYLE:SOLID", "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[6]
		{
			ControlManifest.ScriptEvents.OnKeyPress,
			ControlManifest.ScriptEvents.OnKeyDown,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur,
			ControlManifest.ScriptEvents.OnMouseOver,
			ControlManifest.ScriptEvents.OnMouseOut
		}));
		dictionary.Add("ComboBox", new ControlManifest("ComboBox", null, null, userAware: true, stripWrappingSpan: false, "ComboBox", "CB", SnippetEntryType.Single, "true", "true", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: false, showSelectionState: false, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: true, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnKeyPress | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[4]
		{
			ControlManifest.ScriptEvents.OnKeyDown,
			ControlManifest.ScriptEvents.OnChange,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("MultiSelectListBoxContainer", new ControlManifest("MultiSelectListBoxContainer", null, null, userAware: false, stripWrappingSpan: true, "MultiSelectListBoxContainer", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("CustomControl", new ControlManifest("CustomControl", null, null, userAware: true, stripWrappingSpan: false, "CustomControl", "X", SnippetEntryType.Single, "true", "true", null, null, null, null, showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnClick, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[1] { ControlManifest.ScriptEvents.OnFocus }));
		dictionary.Add("LinkedPicture", new ControlManifest("LinkedPicture", "LinkedImage", "InfoPath14", userAware: true, stripWrappingSpan: false, "LinkedPicture", "LP", SnippetEntryType.Single, "true", "false", null, null, null, "BORDER-COLOR:red; BORDER-STYLE:DASHED; BORDER-WIDTH:1px;", showHoverState: true, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: false, ControlManifest.RoutedEvents.OnKeyDown | ControlManifest.RoutedEvents.OnMouseDown | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut | ControlManifest.RoutedEvents.OnMouseUp, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[4]
		{
			ControlManifest.ScriptEvents.OnKeyPress,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur,
			ControlManifest.ScriptEvents.OnClick
		}));
		dictionary.Add("ListCollection", new ControlManifest("ListCollection", null, null, userAware: false, stripWrappingSpan: true, "ListCollection", "R", SnippetEntryType.Repeating, "false", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("ListContainer", new ControlManifest("ListContainer", null, null, userAware: false, stripWrappingSpan: true, "ListContainer", "I", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("ListItem", new ControlManifest("ListItem", null, null, userAware: false, stripWrappingSpan: false, "ListItem", "LI", SnippetEntryType.Single, "true", "true", null, "BORDER-COLOR:#656565; BORDER-STYLE:SOLID;", "BORDER-COLOR:#0054E3; BORDER-STYLE:SOLID", "BORDER-COLOR:red; BORDER-STYLE:DASHED", showHoverState: true, showSelectionState: true, supportsAsterisk: true, supportsErrorTip: true, supportsSignIcon: true, contentEditable: true, ControlManifest.RoutedEvents.OnClick | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[4]
		{
			ControlManifest.ScriptEvents.OnKeyPress,
			ControlManifest.ScriptEvents.OnKeyDown,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnBlur
		}));
		dictionary.Add("SharePointFileAttachmentCollection", new ControlManifest("SharePointFileAttachmentCollection", null, null, userAware: false, stripWrappingSpan: true, "SharePointFileAttachmentCollection", "SPFAC", SnippetEntryType.Repeating, "false", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[3]
		{
			ControlManifest.ScriptEvents.OnClick,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnKeyPress
		}));
		dictionary.Add("SharePointFileAttachmentItem", new ControlManifest("SharePointFileAttachmentItem", null, null, userAware: false, stripWrappingSpan: false, "SharePointFileAttachmentItem", "SPFA", SnippetEntryType.Single, "true", "true", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: false, new ControlManifest.ScriptEvents[3]
		{
			ControlManifest.ScriptEvents.OnClick,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnKeyPress
		}));
		dictionary.Add("SharePointFileAttachmentContainer", new ControlManifest("SharePointFileAttachmentContainer", null, null, userAware: false, stripWrappingSpan: true, "SharePointFileAttachmentContainer", "SPI", SnippetEntryType.CollectionItem, "false", "false", null, null, null, null, showHoverState: true, showSelectionState: true, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.None, convertHeightToMinHeight: true, null));
		dictionary.Add("PictureButton", new ControlManifest("PictureButton", null, null, userAware: true, stripWrappingSpan: false, "PictureButton", "PB", SnippetEntryType.Unbindable, "true", "false", null, null, null, null, showHoverState: false, showSelectionState: false, supportsAsterisk: false, supportsErrorTip: false, supportsSignIcon: false, contentEditable: false, ControlManifest.RoutedEvents.OnKeyDown | ControlManifest.RoutedEvents.OnMouseDown | ControlManifest.RoutedEvents.OnMouseOver | ControlManifest.RoutedEvents.OnMouseOut | ControlManifest.RoutedEvents.OnMouseUp, convertHeightToMinHeight: true, new ControlManifest.ScriptEvents[4]
		{
			ControlManifest.ScriptEvents.OnClick,
			ControlManifest.ScriptEvents.OnFocus,
			ControlManifest.ScriptEvents.OnFocusIn,
			ControlManifest.ScriptEvents.OnKeyUp
		}));
		return dictionary;
	}

	internal static List<BaseControl> BuildConvertableInstanceList(Solution solution)
	{
		List<BaseControl> list = new List<BaseControl>();
		list.Add(new TextBox(solution, null));
		list.Add(new DatePicker(solution, null));
		list.Add(new Button(solution, null));
		list.Add(new InDocSign(solution, null));
		list.Add(new ChoiceGroup(solution, null));
		list.Add(new ChoiceSection(solution, null));
		list.Add(new ExpressionBoxControl(solution, null));
		list.Add(new CheckBox(solution, null));
		list.Add(new RadioButton(solution, null));
		list.Add(new DropDownList(solution, null));
		list.Add(new Hyperlink(solution, null));
		list.Add(new HyperlinkBox(solution, null));
		list.Add(new ListBox(solution, null));
		list.Add(new Section(solution, null));
		list.Add(new RepeatingSection(solution, null));
		list.Add(new RepeatingTable(solution, null));
		list.Add(new RichTextBox(solution, null));
		list.Add(new FileAttachment(solution, null));
		list.Add(new InDocUI(solution, null));
		list.Add(new RichTextCollection(solution, null));
		list.Add(new FileAttachmentCollection(solution, null));
		list.Add(new InlineImage(solution, null));
		list.Add(new InlinePicture(solution, null));
		list.Add(new MultiSelectListBoxCollection(solution, null));
		list.Add(new ComboBox(solution, null));
		list.Add(new CustomControl(solution, null));
		list.Add(new LinkedPicture(solution, null));
		list.Add(new ListCollection(solution, null));
		list.Add(new ListItem(solution, null));
		list.Add(new SharePointFileAttachmentCollection(solution, null));
		list.Add(new SharePointFileAttachmentItem(solution, null));
		list.Add(new PictureButton(solution, null));
		return list;
	}

	internal static BaseControl CreateControlByName(Solution solution, string typeName)
	{
		return typeName switch
		{
			"HiddenCollection" => new HiddenCollection(solution, null), 
			"HiddenContainer" => new HiddenContainer(solution, null), 
			"HiddenLeaf" => new HiddenLeaf(solution, null), 
			"TextBox" => new TextBox(solution, null), 
			"DatePicker" => new DatePicker(solution, null), 
			"DatePickerButton" => new DatePickerButton(solution, null), 
			"Button" => new Button(solution, null), 
			"InDocSign" => new InDocSign(solution, null), 
			"ChoiceGroup" => new ChoiceGroup(solution, null), 
			"ChoiceGroupContainer" => new ChoiceGroupContainer(solution, null), 
			"ChoiceSection" => new ChoiceSection(solution, null), 
			"ChoiceContainer" => new ChoiceContainer(solution, null), 
			"ExpressionBoxControl" => new ExpressionBoxControl(solution, null), 
			"CheckBox" => new CheckBox(solution, null), 
			"RadioButton" => new RadioButton(solution, null), 
			"DropDownList" => new DropDownList(solution, null), 
			"Hyperlink" => new Hyperlink(solution, null), 
			"HyperlinkBox" => new HyperlinkBox(solution, null), 
			"ListBox" => new ListBox(solution, null), 
			"ContainerControl" => new ContainerControl(solution, null), 
			"RepeatingContainerControl" => new RepeatingContainerControl(solution, null), 
			"RepeatingTableRow" => new RepeatingTableRow(solution, null), 
			"OptionalContainer" => new OptionalContainer(solution, null), 
			"ViewContainer" => new ViewContainer(solution, null), 
			"Section" => new Section(solution, null), 
			"RepeatingSection" => new RepeatingSection(solution, null), 
			"RepeatingTable" => new RepeatingTable(solution, null), 
			"RichTextBox" => new RichTextBox(solution, null), 
			"FileAttachment" => new FileAttachment(solution, null), 
			"InDocUI" => new InDocUI(solution, null), 
			"View" => new View(solution, null), 
			"RichTextCollection" => new RichTextCollection(solution, null), 
			"RichTextContainerControl" => new RichTextContainerControl(solution, null), 
			"FileAttachmentCollection" => new FileAttachmentCollection(solution, null), 
			"FileAttachmentContainerControl" => new FileAttachmentContainerControl(solution, null), 
			"InlineImage" => new InlineImage(solution, null), 
			"InlinePicture" => new InlinePicture(solution, null), 
			"MultiSelectListBoxCollection" => new MultiSelectListBoxCollection(solution, null), 
			"MultiSelectListBoxItem" => new MultiSelectListBoxItem(solution, null), 
			"ComboBox" => new ComboBox(solution, null), 
			"MultiSelectListBoxContainer" => new MultiSelectListBoxContainer(solution, null), 
			"CustomControl" => new CustomControl(solution, null), 
			"LinkedPicture" => new LinkedPicture(solution, null), 
			"ListCollection" => new ListCollection(solution, null), 
			"ListContainer" => new ListContainer(solution, null), 
			"ListItem" => new ListItem(solution, null), 
			"SharePointFileAttachmentCollection" => new SharePointFileAttachmentCollection(solution, null), 
			"SharePointFileAttachmentItem" => new SharePointFileAttachmentItem(solution, null), 
			"SharePointFileAttachmentContainer" => new SharePointFileAttachmentContainer(solution, null), 
			"PictureButton" => new PictureButton(solution, null), 
			_ => throw new NotImplementedException("Type not supported yet:" + typeName), 
		};
	}
}
