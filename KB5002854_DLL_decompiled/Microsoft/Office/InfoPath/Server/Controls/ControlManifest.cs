using System;
using System.Collections;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ControlManifest
{
	internal enum ScriptEvents
	{
		OnChange,
		OnClick,
		OnFocus,
		OnBlur,
		OnMouseOver,
		OnMouseOut,
		OnMouseDown,
		OnMouseUp,
		OnKeyDown,
		OnKeyPress,
		OnKeyUp,
		OnResize,
		OnPropertyChange,
		OnInput,
		OnDblClick,
		OnFocusIn,
		OnScroll
	}

	[Flags]
	internal enum RoutedEvents
	{
		None = 0,
		OnClick = 1,
		OnKeyPress = 2,
		OnKeyDown = 4,
		OnMouseDown = 8,
		OnMouseOver = 0x10,
		OnMouseOut = 0x20,
		OnMouseUp = 0x40
	}

	private string _controlName;

	private string _xctName;

	private ClientVersion _minInfoPathVersion;

	private bool _stripWrappingSpan;

	private string _scriptClass;

	private string _controlIdPrefix;

	private SnippetEntryType _snippetEntryType;

	private string _hasInDocUI;

	private string _automaticBorderWidthFixup;

	private string _cssClassDefault;

	private string _cssClassHover;

	private string _cssClassSelected;

	private string _cssClassError;

	private bool _showHoverState;

	private bool _showSelectionState;

	private bool _supportsAsterisk;

	private bool _supportsErrorTip;

	private bool _supportsSignIcon;

	private bool _userAware;

	private bool _contentEditable;

	private bool _convertHeightToMinHeight;

	private ScriptEvents[] _scriptEvents;

	private RoutedEvents _routedScriptEvents;

	internal string ControlName => _controlName;

	internal string XctName => _xctName;

	internal ClientVersion MinInfoPathVersion => _minInfoPathVersion;

	internal bool UserAware => _userAware;

	internal bool ContentEditable => _contentEditable;

	internal bool ConvertHeightToMinHeight => _convertHeightToMinHeight;

	internal bool StripWrappingSpan => _stripWrappingSpan;

	internal string ScriptClass => _scriptClass;

	internal string ControlIdPrefix => _controlIdPrefix;

	internal SnippetEntryType SnippetEntryType => _snippetEntryType;

	internal string HasInDocUI => _hasInDocUI;

	internal bool ShowHoverState => _showHoverState;

	internal bool ShowSelectionState => _showSelectionState;

	internal bool SupportsAsterisk => _supportsAsterisk;

	internal bool SupportsErrorTip => _supportsErrorTip;

	internal bool SupportsSignIcon => _supportsSignIcon;

	internal string AutomaticBorderWidthFixup => _automaticBorderWidthFixup;

	internal string CssClassDefault => _cssClassDefault;

	internal string CssClassHover => _cssClassHover;

	internal string CssClassSelected => _cssClassSelected;

	internal string CssClassError => _cssClassError;

	internal IEnumerable GetScriptEvents()
	{
		return _scriptEvents;
	}

	internal RoutedEvents GetRoutedScriptEvents()
	{
		return _routedScriptEvents;
	}

	internal ControlManifest(string controlName, string xctName, string minInfoPathVersion, bool userAware, bool stripWrappingSpan, string scriptClass, string controlIdPrefix, SnippetEntryType snippetEntryType, string hasInDocUI, string automaticBorderWidthFixup, string cssClassDefault, string cssClassHover, string cssClassSelected, string cssClassError, bool showHoverState, bool showSelectionState, bool supportsAsterisk, bool supportsErrorTip, bool supportsSignIcon, bool contentEditable, RoutedEvents routedScriptEvents, bool convertHeightToMinHeight, ScriptEvents[] scriptEvents)
	{
		_controlName = controlName;
		_xctName = ((xctName == null) ? controlName : xctName);
		_minInfoPathVersion = GetClientVersionFromString(minInfoPathVersion);
		_userAware = userAware;
		_stripWrappingSpan = stripWrappingSpan;
		_scriptClass = scriptClass;
		_controlIdPrefix = controlIdPrefix;
		_snippetEntryType = snippetEntryType;
		_hasInDocUI = hasInDocUI;
		_automaticBorderWidthFixup = automaticBorderWidthFixup;
		_cssClassDefault = cssClassDefault;
		_cssClassHover = cssClassHover;
		_cssClassSelected = cssClassSelected;
		_cssClassError = cssClassError;
		_scriptEvents = scriptEvents;
		_routedScriptEvents = routedScriptEvents;
		_showHoverState = showHoverState;
		_showSelectionState = showSelectionState;
		_supportsAsterisk = supportsAsterisk;
		_supportsErrorTip = supportsErrorTip;
		_supportsSignIcon = supportsSignIcon;
		_contentEditable = contentEditable;
		_convertHeightToMinHeight = convertHeightToMinHeight;
	}

	internal ClientVersion GetClientVersionFromString(string strCV)
	{
		return strCV switch
		{
			null => ClientVersion.None, 
			"None" => ClientVersion.None, 
			"InfoPath11" => ClientVersion.InfoPath11, 
			"InfoPath11Sp1" => ClientVersion.InfoPath11Sp1, 
			"InfoPath11Sp2" => ClientVersion.InfoPath11Sp2, 
			"InfoPath12" => ClientVersion.InfoPath12, 
			"InfoPath14" => ClientVersion.InfoPath14, 
			"InfoPath15" => ClientVersion.InfoPath15, 
			_ => ClientVersion.None, 
		};
	}

	internal static ControlManifest GetControlManifest(string controlName)
	{
		if (ControlsManifest.ControlsDictionary.TryGetValue(controlName, out var value))
		{
			return value;
		}
		return null;
	}
}
