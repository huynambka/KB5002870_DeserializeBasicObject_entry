using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Microsoft.Web.CommandUI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ControlBuilder(typeof(RibbonControlBuilder))]
[ParseChildren(ChildrenAsProperties = false)]
public class Ribbon : WebControl, IPostBackDataHandler
{
	private string _activeTabId;

	private bool _headerScalingEnabled;

	private bool _embedJavascriptInHTML = true;

	private bool _includeHeaderScalingScript;

	private Dictionary<string, RibbonPeripheralContent> _peripheralContents;

	private CUIDataSource _dataSource;

	private bool _commandUIVisible = true;

	private string _dataUrl;

	private string _dataVersion = "0";

	private string _placeholderElementId = "RibbonContainer";

	private bool _isRenderedInWiki;

	private ArrayList _initialTabs;

	private ArrayList _availableTabs;

	private string _shortcutKeyBindings;

	private ArrayList _trimmedIds;

	private Hashtable _enabledVisibilityContexts;

	private Hashtable _disabledVisibilityContexts;

	private ArrayList _normalizedContextualGroups;

	private ArrayList m_initiallyVisibleContextualGroups;

	private Hashtable m_dataExtensions;

	private string _showQATId;

	private string _showJewelId;

	private bool _minimized = true;

	private bool _serverRendered = true;

	private bool _validateServerRendering;

	private uint _serverRenderedScalingIndex;

	private bool _serverRenderedScalingIndexSet;

	private bool _checkForInitializationReadiness;

	protected virtual bool HeaderScalingEnabled
	{
		get
		{
			return _headerScalingEnabled;
		}
		set
		{
			_headerScalingEnabled = value;
		}
	}

	protected virtual bool EmbedJavascriptInHTML
	{
		get
		{
			return _embedJavascriptInHTML;
		}
		set
		{
			_embedJavascriptInHTML = value;
		}
	}

	public bool AlwaysShowTabTitleTooltips => HeaderScalingEnabled;

	protected virtual string HeaderScalingScript => "alert(\"Override this function or use tabheaderscalingscript.inc.\");";

	public bool IncludeHeaderScalingScript
	{
		get
		{
			return _includeHeaderScalingScript;
		}
		set
		{
			_includeHeaderScalingScript = value;
		}
	}

	internal virtual Dictionary<string, RibbonPeripheralContent> PeripheralContents
	{
		get
		{
			if (_peripheralContents == null)
			{
				_peripheralContents = new Dictionary<string, RibbonPeripheralContent>();
			}
			return _peripheralContents;
		}
		set
		{
			_peripheralContents = value;
		}
	}

	protected virtual CUIDataSource DataSource
	{
		get
		{
			return _dataSource;
		}
		set
		{
			_dataSource = value;
		}
	}

	protected virtual string RootBuildClientScript => "CUI.Page.PageManager.get_instance()";

	protected virtual string InitializationScript => "_ribbonInitFunc1();";

	protected virtual string InitializationStartScript => "_ribbonStartInit();";

	protected virtual XmlDocument CommandUIDefinitions => null;

	public virtual bool CommandUIVisible
	{
		get
		{
			return _commandUIVisible;
		}
		set
		{
			_commandUIVisible = value;
		}
	}

	public string DataUrl
	{
		get
		{
			return _dataUrl;
		}
		set
		{
			_dataUrl = value;
		}
	}

	public string DataVersion
	{
		get
		{
			return _dataVersion;
		}
		set
		{
			_dataVersion = value;
		}
	}

	public string PlaceholderElementId
	{
		get
		{
			return _placeholderElementId;
		}
		set
		{
			_placeholderElementId = value;
		}
	}

	public bool IsRenderedInWiki
	{
		get
		{
			return _isRenderedInWiki;
		}
		set
		{
			_isRenderedInWiki = value;
		}
	}

	public virtual string InitialTabId
	{
		get
		{
			return GetPrevailingInitialTabVisibilityRecord()?.Id;
		}
		set
		{
			SetInitialTabId(value, null);
		}
	}

	protected bool IsCompatibilityMode { get; set; }

	public string ActiveTabId
	{
		get
		{
			if (_activeTabId == null)
			{
				return string.Empty;
			}
			return _activeTabId;
		}
	}

	public bool HasAvailableTabs
	{
		get
		{
			Hashtable hashtable = CreateHashtableFromVisibilityRecords(AvailableTabs);
			int num = hashtable.Keys.Count;
			Hashtable hashtable2 = CreateHashtableFromVisibilityRecords(TrimmedIds);
			foreach (string key in hashtable.Keys)
			{
				if (hashtable2.ContainsKey(key))
				{
					num--;
				}
			}
			return num > 0;
		}
	}

	private ArrayList AvailableTabs
	{
		get
		{
			if (_availableTabs == null)
			{
				_availableTabs = new ArrayList();
			}
			return _availableTabs;
		}
	}

	protected string ShortcutKeyBindings
	{
		get
		{
			return _shortcutKeyBindings;
		}
		set
		{
			_shortcutKeyBindings = value;
		}
	}

	private ArrayList TrimmedIds
	{
		get
		{
			if (_trimmedIds == null)
			{
				_trimmedIds = new ArrayList();
			}
			return _trimmedIds;
		}
	}

	protected Hashtable EnabledVisibilityContexts
	{
		get
		{
			if (_enabledVisibilityContexts == null)
			{
				_enabledVisibilityContexts = new Hashtable();
			}
			return _enabledVisibilityContexts;
		}
	}

	protected Hashtable DisabledVisibilityContexts
	{
		get
		{
			if (_disabledVisibilityContexts == null)
			{
				_disabledVisibilityContexts = new Hashtable();
			}
			return _disabledVisibilityContexts;
		}
	}

	private ArrayList NormalizedContextualGroups
	{
		get
		{
			if (_normalizedContextualGroups == null)
			{
				_normalizedContextualGroups = new ArrayList();
			}
			return _normalizedContextualGroups;
		}
	}

	private ArrayList InitiallyVisibleContextualGroups
	{
		get
		{
			if (m_initiallyVisibleContextualGroups == null)
			{
				m_initiallyVisibleContextualGroups = new ArrayList();
			}
			return m_initiallyVisibleContextualGroups;
		}
	}

	private Hashtable DataExtensions
	{
		get
		{
			if (m_dataExtensions == null)
			{
				m_dataExtensions = new Hashtable();
			}
			return m_dataExtensions;
		}
	}

	public string ShowQATId
	{
		get
		{
			return _showQATId;
		}
		set
		{
			_showQATId = value;
		}
	}

	public string ShowJewelId
	{
		get
		{
			return _showJewelId;
		}
		set
		{
			_showJewelId = value;
		}
	}

	public bool Minimized
	{
		get
		{
			return _minimized;
		}
		set
		{
			_minimized = value;
		}
	}

	public bool ServerRendered
	{
		get
		{
			return _serverRendered;
		}
		set
		{
			_serverRendered = value;
		}
	}

	protected bool ValidateServerRendering
	{
		get
		{
			return _validateServerRendering;
		}
		set
		{
			_validateServerRendering = value;
		}
	}

	public uint ServerRenderedScalingIndex
	{
		get
		{
			return _serverRenderedScalingIndex;
		}
		set
		{
			_serverRenderedScalingIndex = value;
			_serverRenderedScalingIndexSet = true;
		}
	}

	public bool FixedPositioningEnabled { get; set; }

	public virtual bool CheckForInitializationReadiness
	{
		get
		{
			return _checkForInitializationReadiness;
		}
		set
		{
			_checkForInitializationReadiness = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (DataSource == null)
		{
			throw new ArgumentException("Ribbon.DataSource must be set before the rendering of the ribbon");
		}
		foreach (Control control in Controls)
		{
			if (control is RibbonPeripheralContent)
			{
				RibbonPeripheralContent ribbonPeripheralContent = control as RibbonPeripheralContent;
				PeripheralContents[ribbonPeripheralContent.Location] = ribbonPeripheralContent;
			}
		}
		if (!CommandUIVisible)
		{
			writer.Write("<div class='ms-cui-ribbonTopBars'>");
			writer.Write("<div class='ms-cui-topBar1'>");
			if (!PeripheralSectionIsEmpty("QATRowLeft"))
			{
				WritePeripheralDiv(writer, "QATRowLeft");
			}
			if (!PeripheralSectionIsEmpty("QATRowCenter"))
			{
				WritePeripheralDiv(writer, "QATRowCenter");
			}
			if (!PeripheralSectionIsEmpty("QATRowRight"))
			{
				WritePeripheralDiv(writer, "QATRowRight");
			}
			writer.Write("</div>");
			writer.Write("<div class='ms-cui-topBar2'>");
			if (!PeripheralSectionIsEmpty("TabRowLeft"))
			{
				WritePeripheralDiv(writer, "TabRowLeft");
			}
			if (!PeripheralSectionIsEmpty("TabRowInline"))
			{
				WritePeripheralDiv(writer, "TabRowInline");
			}
			if (!PeripheralSectionIsEmpty("TabRowRight"))
			{
				WritePeripheralDiv(writer, "TabRowRight");
			}
			writer.Write("</div>");
			writer.Write("</div>");
			return;
		}
		if (InitialTabId != null && !IsTabAvailable(InitialTabId) && !IsRenderedInWiki)
		{
			throw new ArgumentException("The Ribbon Tab with id: \"" + InitialTabId + "\" has not been made available for this page or does not exist.\nUse Ribbon.MakeTabAvailable().");
		}
		writer.WriteBeginTag("input");
		writer.WriteAttribute("id", GetRibbonId() + "_activeTabId");
		writer.WriteAttribute("name", UniqueID);
		writer.WriteAttribute("type", "hidden");
		writer.WriteAttribute("value", ActiveTabId, fEncode: true);
		writer.Write("/>");
		writer.Write("<div id='{0}'", Utility.HtmlEncode(GetRibbonId()));
		writer.Write(">");
		UIQuery uIQuery = null;
		if (ServerRendered)
		{
			uIQuery = new UIQuery(Minimized ? UIQueryType.RibbonShallow : UIQueryType.RibbonVisibleTabDeep, Minimized ? null : InitialTabId, (uint)Thread.CurrentThread.CurrentUICulture.LCID, UIQueryResultFormat.XML);
			DataSource.RunQuery(uIQuery);
			MergeDataExtensionsIntoDataSourceResult();
			if (!_serverRenderedScalingIndexSet)
			{
				int scalingIndexFromCookie = GetScalingIndexFromCookie(Page, InitialTabId);
				if (scalingIndexFromCookie >= -1)
				{
					ServerRenderedScalingIndex = (uint)(scalingIndexFromCookie + 1);
				}
			}
			RibbonRenderContext rrc = CreateRenderContext(DataSource);
			if (Minimized)
			{
				AppendRibbon(writer, headerOnly: true, 0u, rrc);
			}
			else
			{
				AppendRibbon(writer, headerOnly: false, ServerRenderedScalingIndex, rrc);
			}
		}
		writer.Write("</div>");
		WriteInitializationScript(writer);
		if (!ServerRendered)
		{
			if (!PeripheralSectionIsEmpty("QATRowLeft"))
			{
				WritePeripheralDiv(writer, "QATRowLeft");
			}
			if (!PeripheralSectionIsEmpty("QATRowCenter"))
			{
				WritePeripheralDiv(writer, "QATRowCenter");
			}
			if (!PeripheralSectionIsEmpty("QATRowRight"))
			{
				WritePeripheralDiv(writer, "QATRowRight");
			}
			if (!PeripheralSectionIsEmpty("TabRowLeft"))
			{
				WritePeripheralDiv(writer, "TabRowLeft");
			}
			if (!PeripheralSectionIsEmpty("TabRowInline"))
			{
				WritePeripheralDiv(writer, "TabRowInline");
			}
			if (!PeripheralSectionIsEmpty("TabRowRight"))
			{
				WritePeripheralDiv(writer, "TabRowRight");
			}
		}
	}

	private string EmbeddedInitScript()
	{
		return "\r\n                        var _ribbon = new Object();\r\n                _ribbon.initialTabId = {6};\r\n                _ribbon.buildMinimized = {7};\r\n                _ribbon.initStarted = false;\r\n                _ribbon.initialTabSelectedByUser = false;\r\n                _ribbon.launchedByKeyboard = false;\r\n\r\n                function _ribbonInitFunc1()\r\n                        {{\r\n                    try\r\n                            {{\r\n                        var temp = new CUI.RibbonBuildOptions();\r\n                    }}\r\n                    catch(e)\r\n                            {{\r\n                        return;\r\n                    }}\r\n\r\n                    var options = new CUI.RibbonBuildOptions();\r\n                    options.lazyTabInit = true;\r\n                    options.shallowTabs = true;\r\n                    options.lazyMenuInit = true;\r\n                    options.attachToDOM = {12};\r\n                    options.initialScalingIndex = {13};\r\n                    options.validateServerRendering = {14};\r\n                    options.showQATId = '{0}';\r\n                    options.showJewelId = '{1}';\r\n                    options.minimized = _ribbon.buildMinimized;\r\n                    options.shownTabs = {8};\r\n                    options.shownContextualGroups = {9};\r\n                    options.initiallyVisibleContextualGroups = {20};\r\n                    options.normalizedContextualGroups = {24};\r\n                    options.trimmedIds = {10};\r\n                    options.enabledVisibilityContexts = {11};\r\n                    options.fixedPositioningEnabled = {18};\r\n                    options.clientID = '{5}';\r\n                    options.trimEmptyGroups = true;\r\n                    options.dataExtensions = {21};\r\n                    options.scalingHint = '{27}';\r\n                    options.initialTabSelectedByUser = _ribbon.initialTabSelectedByUser;\r\n                    options.launchedByKeyboard = _ribbon.launchedByKeyboard;\r\n\r\n                    try\r\n                            {{\r\n                        var temp = {15};\r\n                    }}\r\n                    catch(e)\r\n                            {{\r\n                        return;\r\n                    }}\r\n\r\n                    g_builder = new CUI.RibbonBuilder(options, document.getElementById('{5}'), {15});\r\n                    var dataSource = new CUI.DataSource('{2}', '{3}', '{4}');\r\n                    g_builder.set_dataSource(dataSource);\r\n\r\n                    g_builder.buildRibbonAndInitialTab(_ribbon.initialTabId);\r\n                }}\r\n                function _ribbonStartInit(initialTabId, buildMinimized, e)\r\n                        {{\r\n                    if ({26} && typeof(_ribbonReadyForInit) == 'function' && !_ribbonReadyForInit())\r\n                        return;\r\n\r\n                    if (e)\r\n                        {{\r\n                            _ribbon.initialTabSelectedByUser = true;\r\n                        }}\r\n\r\n                    var firstTabId = null;\r\n                    var evt = e || window.event;\r\n                    if (evt)\r\n                        {{\r\n                            if (!evt.preventDefault)\r\n                                evt.returnValue = false;\r\n                            else\r\n                                evt.preventDefault();\r\n                        }}\r\n\r\n                    if (_ribbon.initStarted)\r\n                        return;\r\n                    _ribbon.initStarted = true;\r\n                            if(typeof(CUI) != 'undefined' && typeof(CUI.PMetrics) != 'undefined')\r\n                        CUI.PMetrics.perfMark(CUI.PMarker.perfCUIRibbonInitStart);\r\n                                if (initialTabId)\r\n                            {{\r\n                                firstTabId = _ribbon.initialTabId;\r\n                                _ribbon.initialTabId = initialTabId;\r\n                            }}\r\n                    if (typeof(buildMinimized) != 'undefined')\r\n                        _ribbon.buildMinimized = buildMinimized;\r\n\r\n                    if(initialTabId && initialTabId != \"undefined\" && _ribbonOnStartInit)\r\n                        {{\r\n                            _ribbonOnStartInit(_ribbon);\r\n\r\n                            var oldTab = document.getElementById(firstTabId + \"-title\");\r\n                            if (oldTab)\r\n                                oldTab.className = \"ms-cui-tt\";\r\n\r\n                            var newTab = document.getElementById(initialTabId + \"-title\");\r\n                            if (newTab)\r\n                                newTab.className = \"ms-cui-tt ms-cui-tt-s\";\r\n                        }}\r\n                    {16}\r\n\r\n                }}\r\n            function _ribbonKeyboardTitleShortcut(e)\r\n                    {{\r\n                var evt = e || window.event;\r\n                if (evt)\r\n                    {{\r\n                        var key = (evt.ctrlKey) ? 't' : 'f';\r\n                        key += (evt.altKey) ? 't' : 'f';\r\n                        key += (evt.shiftKey) ? 't' : 'f';\r\n                        try\r\n                                {{\r\n                            key += String.fromCharCode(_processKeyCodes(evt.keyCode));\r\n                        }}\r\n                        catch (error)\r\n                                {{\r\n                            return;\r\n                        }}\r\n\r\n                            if(key == '{22}' || (evt.ctrlKey && evt.keyCode == 117)) // Use Ctrl+F6 as well\r\n                            {{\r\n                                if(document.selection && document.selection.type == 'Control')\r\n                                    {{\r\n                                        var r = document.selection.createRange();\r\n                                        var len = r.length;\r\n                                        for (; len > 0; len--)\r\n                                            {{\r\n                                                r.remove(len - 1);\r\n                                            }}\r\n                                        r.select();\r\n                                    }}\r\n\r\n                                var tabHead = document.getElementById({23});\r\n                                if(tabHead)\r\n                                    {{\r\n                                        tabHead = tabHead.firstChild.focus();\r\n                                        if(evt.preventDefault)\r\n                                            evt.preventDefault();\r\n                                        else\r\n                                            evt.returnValue = false;\r\n\r\n                                        if(evt.stopPropagation)\r\n                                            evt.stopPropagation();\r\n                                        else\r\n                                            evt.cancelBubble = true;\r\n                                    }}\r\n                            }}\r\n                    }}\r\n            }}\r\n\r\n            if ({19})\r\n                {17}\r\n            {25}\r\n            if(document.addEventListener)\r\n                document.addEventListener('keydown', _ribbonKeyboardTitleShortcut, false);\r\n            else\r\n                document.attachEvent('onkeydown', _ribbonKeyboardTitleShortcut);";
	}

	private string EmbeddedHeaderScaling()
	{
		return "\r\n                    function _ribbonOnWindowResizeForHeaderScaling(evt)\r\n                    {{\r\n                if (_ribbon.initStarted)\r\n                    return;\r\n                var e = document.getElementById('{0}');\r\n                if (e)\r\n                    _ribbonScaleHeader(e.firstChild.childNodes[1], {2});\r\n            }}\r\n            if (typeof(_ribbonScaleHeader) == 'function' && {1})\r\n                {{\r\n                    _ribbonScaleHeader(document.getElementById('{0}').firstChild.childNodes[1], {2});\r\n                    if (window.addEventListener)\r\n                        window.addEventListener('resize', _ribbonOnWindowResizeForHeaderScaling, false);\r\n                    else if(window.attachEvent)\r\n                        window.attachEvent('onresize', _ribbonOnWindowResizeForHeaderScaling);\r\n                }}\r\n            ";
	}

	protected virtual void WriteInitializationScript(HtmlTextWriter writer)
	{
		string availableTabsJSON = GetAvailableTabsJSON();
		string text = "null";
		string initiallyVisibleContextualGroupsJSON = GetInitiallyVisibleContextualGroupsJSON();
		string normalizedContextualGroupsJSON = GetNormalizedContextualGroupsJSON();
		string trimmedIdsJSON = GetTrimmedIdsJSON();
		string text2 = MakeJSONBooleanHashtable(CreateEffectiveVisibilityHashtableFromVisibilityHashtable(EnabledVisibilityContexts));
		string text3 = "null";
		if (DataExtensions.Keys.Count > 0)
		{
			text3 = GetDataExtensionJSON();
		}
		string format = (EmbedJavascriptInHTML ? EmbeddedInitScript() : "\r\n                function _ribbonInitFunc1()\r\n\r\n                {{\r\n                    EnsureScriptParams('core.js', '_ribbonInitFunc1Wrapped', '{0}', '{1}', '{2}', '{3}', '{4}', '{5}', {8}, {9}, {10},\r\n                                            {11}, {12}, {13}, {14}, '{15}', {18}, {20}, {21}, {24}, '{27}', {28}, '{29}');\r\n                }}\r\n                function _ribbonStartInit(initialTabId, buildMinimized, e)\r\n                {{\r\n                    EnsureScriptParams('core.js', '_ribbonStartInitWrapped', initialTabId, buildMinimized, e, {26}, '{16}');\r\n                }}\r\n                function _ribbonKeyboardTitleShortcut(e)\r\n                {{\r\n                    EnsureScriptParams('core.js', '_ribbonKeyboardTitleShortcutWrapped', e, '{22}', {23});\r\n                }}\r\n                function _ribbonDataInit(p6, p7)\r\n                {{\r\n                    _ribbon = new Object();\r\n                    _ribbon.initialTabId = p6;\r\n                    _ribbon.buildMinimized = p7;\r\n                    _ribbon.initStarted = false;\r\n                    _ribbon.initialTabSelectedByUser = false;\r\n                    _ribbon.launchedByKeyboard = false;\r\n                }}\r\n                function _ribbonWaitForBodyEvent()\r\n                {{\r\n                    if ({19})\r\n                        {17}\r\n                    {25}\r\n                    EnsureScriptParams('core.js', '_ribbonAddEventListener', _ribbonKeyboardTitleShortcut);\r\n                }}\r\n                _ribbonDataInit({6}, {7});                \r\n                if (SP.SOD.get_prefetch() == 0 && _ribbon.buildMinimized == true)\r\n                {{\r\n                    ExecuteOrDelayUntilScriptLoaded(_ribbonWaitForBodyEvent, 'sp.ribbon.js');\r\n                }}\r\n                else\r\n                {{\r\n                    EnsureScriptFunc('ribbon', 'SP.Ribbon.PageStateActionButton', _ribbonWaitForBodyEvent);\r\n                }}\r\n                ");
		string text4 = string.Empty;
		if (HeaderScalingEnabled)
		{
			text4 = (EmbedJavascriptInHTML ? EmbeddedHeaderScaling() : "\r\n                function _ribbonOnWindowResizeForHeaderScaling(evt)\r\n                {{\r\n                    _ribbonOnWindowResizeForHeaderScalingWrapped(evt, '{0}', {2});\r\n                }}\r\n                EnsureScriptParams('core.js', '_ribbonInitResizeHandlers', _ribbonOnWindowResizeForHeaderScaling, '{0}', {1}, {2});\r\n                ");
			text4 = string.Format(CultureInfo.InvariantCulture, text4, new object[3]
			{
				Utility.EcmaScriptStringLiteralEncode(GetRibbonId()),
				ServerRendered ? "true" : "false",
				Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft ? "true" : "false"
			});
			if (IncludeHeaderScalingScript)
			{
				text4 = HeaderScalingScript + text4;
			}
		}
		format = string.Format(CultureInfo.InvariantCulture, format, Utility.EcmaScriptStringLiteralEncode(ShowQATId), Utility.EcmaScriptStringLiteralEncode(ShowJewelId), Utility.EcmaScriptStringLiteralEncode(DataUrl), Utility.EcmaScriptStringLiteralEncode(DataVersion), Thread.CurrentThread.CurrentUICulture.LCID, Utility.EcmaScriptStringLiteralEncode(GetRibbonId()), (InitialTabId != null) ? ("'" + Utility.EcmaScriptStringLiteralEncode(InitialTabId) + "'") : "null", Minimized ? "true" : "false", availableTabsJSON, text, trimmedIdsJSON, text2, (ServerRendered && !Minimized) ? "true" : "false", ServerRenderedScalingIndex.ToString(CultureInfo.InvariantCulture), ValidateServerRendering ? "true" : "false", RootBuildClientScript, InitializationScript, InitializationStartScript, FixedPositioningEnabled ? "true" : "false", (ServerRendered && Minimized) ? "false" : "true", initiallyVisibleContextualGroupsJSON, text3, Utility.EcmaScriptStringLiteralEncode(ShortcutKeyBindings), (InitialTabId != null) ? ("'" + Utility.EcmaScriptStringLiteralEncode(InitialTabId) + "-title'") : "null", normalizedContextualGroupsJSON, text4, CheckForInitializationReadiness ? "true" : "false", GetScalingHash(text3, trimmedIdsJSON), CultureInfo.CurrentCulture.NumberFormat.PercentPositivePattern, CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
		ScriptManager.RegisterStartupScript(this, typeof(Ribbon), "RibbonStart", format, addScriptTags: true);
	}

	private int GetScalingHash(string dataExtensions, string trimmedIds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(DataUrl);
		stringBuilder.Append(DataVersion);
		stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.LCID);
		stringBuilder.Append(dataExtensions);
		stringBuilder.Append(trimmedIds);
		return stringBuilder.ToString().GetHashCode();
	}

	protected string GetPeripheralDataForSection(string location, string property, bool encoded)
	{
		if (!PeripheralContents.ContainsKey(location))
		{
			return string.Empty;
		}
		RibbonPeripheralContent ribbonPeripheralContent = PeripheralContents[location];
		string text;
		if ((text = property) != null && text == "CssClass")
		{
			string cssClass = ribbonPeripheralContent.CssClass;
			if (encoded)
			{
				return Utility.HtmlEncode(cssClass);
			}
			return cssClass;
		}
		throw new ArgumentException("Invalid property", "property");
	}

	internal bool PeripheralSectionIsEmpty(string location)
	{
		if (!PeripheralContents.ContainsKey(location))
		{
			return true;
		}
		RibbonPeripheralContent ribbonPeripheralContent = PeripheralContents[location];
		if (ribbonPeripheralContent.Visible && ribbonPeripheralContent.Enabled)
		{
			return ribbonPeripheralContent.Controls.Count <= 0;
		}
		return true;
	}

	protected void WritePeripheralDiv(HtmlTextWriter writer, string location)
	{
		string text = Utility.HtmlEncode(location);
		writer.Write("<div id='" + Utility.HtmlEncode(GetRibbonId()) + "-" + text + "' class='ms-cui-" + text + " " + GetPeripheralDataForSection(location, "CssClass", encoded: true) + "'>");
		if (PeripheralSectionIsEmpty(location))
		{
			throw new ArgumentException("Location is null or not available", "location");
		}
		PeripheralContents[location].RenderControl(writer);
		writer.Write("</div>");
	}

	protected void MergeDataExtensionsIntoDataSourceResult()
	{
		if (DataSource != null && DataExtensions.Keys.Count > 0 && DataSource.GetResultDocument() != null && DataSource.GetResultDocument().DocumentElement != null)
		{
			CUIDataSource.ApplyDataNodeExtensions(DataSource.GetResultDocument().DocumentElement, DataSource.GetResultDocument(), DataExtensions, new SequenceComparer());
		}
	}

	private void AppendRibbon(HtmlTextWriter writer, bool headerOnly, uint initialTabScaleIndex, RibbonRenderContext rrc)
	{
		DataNode dataNode = DataSource.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon");
		if (dataNode == null)
		{
			throw new ArgumentException("Unable to find <Ribbon> node in ribbon xml.");
		}
		RibbonRenderer.isCompatibilityMode = IsCompatibilityMode;
		RibbonRenderer.RenderRibbon(dataNode, rrc, writer);
		SetRibbonShortcutBindings(dataNode);
	}

	private RibbonRenderContext CreateRenderContext(CUIDataSource uiproc)
	{
		RibbonRenderContext ribbonRenderContext = new RibbonRenderContext();
		ribbonRenderContext.Minimized = Minimized;
		ribbonRenderContext.InitialTabId = InitialTabId;
		ribbonRenderContext.AvailableTabIds = CreateHashtableFromVisibilityRecords(AvailableTabs);
		ribbonRenderContext.NormalizedContextualGroups = CreateHashtableFromVisibilityRecords(NormalizedContextualGroups);
		VisibilityRecord prevailingInitialTabVisibilityRecord = GetPrevailingInitialTabVisibilityRecord();
		if (prevailingInitialTabVisibilityRecord != null)
		{
			DataNode dataNode = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:ContextualTabs/spui:ContextualGroup/spui:Tab[@Id='" + prevailingInitialTabVisibilityRecord.Id + "']");
			if (dataNode != null)
			{
				XmlAttribute xmlAttribute = dataNode.ParentNode.Attributes["Id"];
				string text = null;
				if (xmlAttribute != null)
				{
					text = xmlAttribute.Value;
					MakeContextualGroupInitiallyVisible(text, prevailingInitialTabVisibilityRecord.Context);
				}
			}
		}
		ribbonRenderContext.InitiallyVisibleContextualGroups = CreateHashtableFromVisibilityRecords(InitiallyVisibleContextualGroups);
		ribbonRenderContext.GroupLayouts = new Hashtable();
		ribbonRenderContext.Templates = new Hashtable();
		ribbonRenderContext.TrimmedIds = CreateHashtableFromVisibilityRecords(TrimmedIds);
		if (ribbonRenderContext.TrimmedIds == null)
		{
			ribbonRenderContext.TrimmedIds = new Hashtable();
		}
		ribbonRenderContext.RibbonXmlNode = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon");
		ribbonRenderContext.NamespaceManager = uiproc.NamespaceManager;
		XmlAttribute xmlAttribute2 = ribbonRenderContext.RibbonXmlNode.Attributes["Culture"];
		if (xmlAttribute2 != null)
		{
			string value = xmlAttribute2.Value;
			try
			{
				ribbonRenderContext.Culture = new CultureInfo(value);
			}
			catch (ArgumentException)
			{
				ribbonRenderContext.Culture = new CultureInfo("en-us");
			}
		}
		if (!Minimized)
		{
			DataNode dataNode2 = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:Tabs/spui:Tab[@Id='" + InitialTabId + "']/spui:Scaling");
			if (dataNode2 == null)
			{
				dataNode2 = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:ContextualTabs/spui:ContextualGroup/spui:Tab[@Id='" + InitialTabId + "']/spui:Scaling");
			}
			if (dataNode2 == null)
			{
				throw new ArgumentException("Ribbon <Tab> node must have a <Scaling> subnode.");
			}
			foreach (DataNode childNode in dataNode2.ChildNodes)
			{
				if (childNode.Name == "MaxSize")
				{
					ribbonRenderContext.GroupLayouts[childNode.Attributes["GroupId"].Value] = childNode.Attributes["Size"].Value;
				}
			}
			DataNode dataNode3 = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:Tabs/spui:Tab[@Id='" + InitialTabId + "']/spui:Groups");
			if (dataNode3 == null)
			{
				dataNode3 = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:ContextualTabs/spui:ContextualGroup/spui:Tab[@Id='" + InitialTabId + "']/spui:Groups");
			}
			Hashtable hashtable = new Hashtable();
			if (dataNode3 != null)
			{
				foreach (DataNode childNode2 in dataNode3.ChildNodes)
				{
					XmlAttribute xmlAttribute3 = childNode2.Attributes["Id"];
					if (xmlAttribute3 != null)
					{
						hashtable[xmlAttribute3.Value] = childNode2;
					}
				}
			}
			int num = 0;
			foreach (DataNode childNode3 in dataNode2.ChildNodes)
			{
				if (ServerRenderedScalingIndex > num)
				{
					string text2 = null;
					XmlAttribute xmlAttribute4 = childNode3.Attributes["GroupId"];
					if (xmlAttribute4 != null)
					{
						text2 = xmlAttribute4.Value;
					}
					if (childNode3.Name == "Scale" && text2 != null && !ribbonRenderContext.TrimmedIds.ContainsKey(text2) && (hashtable[text2] == null || !RibbonRenderer.AllGroupsControlsTrimmed((DataNode)hashtable[text2], ribbonRenderContext)))
					{
						ribbonRenderContext.GroupLayouts[text2] = childNode3.Attributes["Size"].Value;
						num++;
					}
					continue;
				}
				break;
			}
			DataNode dataNode4 = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Templates/spui:RibbonTemplates");
			foreach (DataNode childNode4 in dataNode4.ChildNodes)
			{
				ribbonRenderContext.Templates[childNode4.Attributes["Id"].Value] = childNode4;
			}
		}
		ribbonRenderContext.IsIE = HttpContext.Current.Request.Browser.IsBrowser("IE");
		ribbonRenderContext.IsFirefox = HttpContext.Current.Request.Browser.IsBrowser("Mozilla");
		RetrieveShownQATAndJewelIds(ribbonRenderContext, uiproc);
		ribbonRenderContext.RibbonControl = this;
		return ribbonRenderContext;
	}

	private void RetrieveShownQATAndJewelIds(RibbonRenderContext rrc, CUIDataSource uiproc)
	{
		if (ShowQATId != null)
		{
			DataNode qATXmlNode = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:QAT[@Id='" + ShowQATId + "']");
			if (rrc != null)
			{
				rrc.QATXmlNode = qATXmlNode;
			}
		}
		if (ShowJewelId != null)
		{
			DataNode jewelXmlNode = uiproc.GetResultDocument().SelectSingleNode("/spui:CommandUI/spui:Jewel[@Id='" + ShowJewelId + "']");
			if (rrc != null)
			{
				rrc.JewelXmlNode = jewelXmlNode;
			}
		}
	}

	internal string GetRibbonId()
	{
		if (string.IsNullOrEmpty(PlaceholderElementId))
		{
			return ClientID;
		}
		return PlaceholderElementId;
	}

	public virtual void SetInitialTabId(string initialTabId, string visibilityContext)
	{
		if (_initialTabs == null)
		{
			_initialTabs = new ArrayList();
		}
		VisibilityRecord value = new VisibilityRecord(initialTabId, visibilityContext);
		_initialTabs.Add(value);
	}

	private VisibilityRecord GetPrevailingInitialTabVisibilityRecord()
	{
		if (_initialTabs == null)
		{
			return null;
		}
		for (int num = _initialTabs.Count - 1; num >= 0; num--)
		{
			VisibilityRecord visibilityRecord = (VisibilityRecord)_initialTabs[num];
			if (visibilityRecord.Context == null)
			{
				return visibilityRecord;
			}
			if (!DisabledVisibilityContexts.ContainsKey(visibilityRecord.Context))
			{
				return visibilityRecord;
			}
		}
		return null;
	}

	public bool IsTabAvailable(string tabId)
	{
		foreach (VisibilityRecord availableTab in AvailableTabs)
		{
			if (availableTab.Id == tabId && !DisabledVisibilityContexts.ContainsKey(tabId))
			{
				return true;
			}
		}
		return false;
	}

	private void SetRibbonShortcutBindings(DataNode xnRibbon)
	{
		string shortcutKeyBindings = string.Empty;
		if (xnRibbon.Attributes["ShortcutKeyJumpToRibbon_Ctrl"] != null && xnRibbon.Attributes["ShortcutKeyJumpToRibbon_Alt"] != null && xnRibbon.Attributes["ShortcutKeyJumpToRibbon_Shift"] != null && xnRibbon.Attributes["ShortcutKeyJumpToRibbon_AccessKey"] != null)
		{
			shortcutKeyBindings = xnRibbon.Attributes["ShortcutKeyJumpToRibbon_Ctrl"].Value + xnRibbon.Attributes["ShortcutKeyJumpToRibbon_Alt"].Value + xnRibbon.Attributes["ShortcutKeyJumpToRibbon_Shift"].Value + xnRibbon.Attributes["ShortcutKeyJumpToRibbon_AccessKey"].Value;
		}
		ShortcutKeyBindings = shortcutKeyBindings;
	}

	public void MakeTabAvailable(string tabId)
	{
		MakeTabAvailable(tabId, null);
	}

	public void MakeTabAvailable(string tabId, string visibilityContext)
	{
		VisibilityRecord value = new VisibilityRecord(tabId, visibilityContext);
		AvailableTabs.Add(value);
	}

	public void TrimById(string trimmedId, string visibilityContext)
	{
		VisibilityRecord value = new VisibilityRecord(trimmedId, visibilityContext);
		TrimmedIds.Add(value);
	}

	public void TrimById(string trimmedId)
	{
		TrimById(trimmedId, null);
	}

	public void EnableVisibilityContext(string visibilityContext)
	{
		EnabledVisibilityContexts[visibilityContext] = true;
	}

	public void DisableVisibilityContext(string visibilityContext)
	{
		DisabledVisibilityContexts[visibilityContext] = true;
	}

	private string GetAvailableTabsJSON()
	{
		return MakeJSONBooleanHashtable(CreateHashtableFromVisibilityRecords(AvailableTabs), CreateHashtableFromVisibilityRecords(TrimmedIds));
	}

	private string GetInitiallyVisibleContextualGroupsJSON()
	{
		return MakeJSONBooleanHashtable(CreateHashtableFromVisibilityRecords(InitiallyVisibleContextualGroups));
	}

	private string GetNormalizedContextualGroupsJSON()
	{
		return MakeJSONBooleanHashtable(CreateHashtableFromVisibilityRecords(NormalizedContextualGroups));
	}

	private Hashtable CreateHashtableFromVisibilityRecords(ArrayList recs)
	{
		Hashtable hashtable = new Hashtable();
		foreach (VisibilityRecord rec in recs)
		{
			if (rec.Id != null && (rec.Context == null || !DisabledVisibilityContexts.ContainsKey(rec.Context)))
			{
				hashtable[rec.Id] = true;
			}
		}
		return hashtable;
	}

	private Hashtable CreateEffectiveVisibilityHashtableFromVisibilityHashtable(Hashtable enabledContexts)
	{
		Hashtable hashtable = new Hashtable();
		foreach (string key in enabledContexts.Keys)
		{
			if (!DisabledVisibilityContexts.ContainsKey(key))
			{
				hashtable[key] = true;
			}
		}
		return hashtable;
	}

	private string GetTrimmedIdsJSON()
	{
		return MakeJSONBooleanHashtable(CreateHashtableFromVisibilityRecords(TrimmedIds));
	}

	private string MakeJSONBooleanHashtable(Hashtable ht)
	{
		return MakeJSONBooleanHashtable(ht, null);
	}

	private string MakeJSONBooleanHashtable(Hashtable ht, Hashtable trimmed)
	{
		if (ht == null || ht.Keys.Count == 0)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		bool flag = true;
		foreach (string key in ht.Keys)
		{
			if (trimmed == null || !trimmed.ContainsKey(key))
			{
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("'");
				stringBuilder.Append(key.Replace("'", "\\\\'").Replace("\"", "\\\\\\\""));
				stringBuilder.Append("'");
				stringBuilder.Append(":true");
				flag = false;
			}
		}
		stringBuilder.Append("}");
		if (EmbedJavascriptInHTML)
		{
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	public void NormalizeContextualGroup(string contextualGroupId, string visibilityContext)
	{
		VisibilityRecord value = new VisibilityRecord(contextualGroupId, visibilityContext);
		NormalizedContextualGroups.Add(value);
	}

	public void MakeContextualGroupInitiallyVisible(string contextualGroupId, string visibilityContext)
	{
		VisibilityRecord value = new VisibilityRecord(contextualGroupId, visibilityContext);
		InitiallyVisibleContextualGroups.Add(value);
	}

	public virtual void RegisterDataExtension(XmlNode xnExtension, string location)
	{
		ArrayList arrayList = (ArrayList)DataExtensions[location];
		if (arrayList == null)
		{
			arrayList = new ArrayList();
			DataExtensions[location] = arrayList;
		}
		arrayList.Add(xnExtension);
	}

	private string GetDataExtensionJSON()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter writer = new StringWriter(stringBuilder);
		stringBuilder.Append("{");
		bool flag = true;
		foreach (string key in DataExtensions.Keys)
		{
			if (!flag)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			Utility.JSONAttributeEncode(key, writer);
			stringBuilder.Append("\"");
			stringBuilder.Append(":[");
			bool flag2 = true;
			foreach (XmlNode item in (ArrayList)DataExtensions[key])
			{
				if (!flag2)
				{
					stringBuilder.Append(",");
				}
				if (item == null)
				{
					stringBuilder.Append("null");
				}
				else
				{
					XMLToJSONConverter.WriteNode(item, writer);
				}
				flag2 = false;
			}
			stringBuilder.Append("]");
			flag = false;
		}
		stringBuilder.Append("}");
		if (EmbedJavascriptInHTML)
		{
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	internal DataNode ApplyDataExtensions(DataNode xn)
	{
		return CUIDataSource.ApplyDataNodeExtensions(xn, DataSource.GetResultDocument(), DataExtensions, new SequenceComparer());
	}

	private static int GetScalingIndexFromCookie(Page page, string tabId)
	{
		try
		{
			HttpCookie httpCookie = page.Request.Cookies[tabId];
			if (httpCookie != null)
			{
				char[] separator = new char[1] { '|' };
				string[] array = httpCookie.Value.Split(separator);
				if (array != null && array.Length == 4)
				{
					int result = -1;
					if (int.TryParse(array[1], out result))
					{
						return result;
					}
				}
			}
		}
		catch (HttpException)
		{
		}
		return -1;
	}

	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		_activeTabId = postCollection[postDataKey];
		if (_activeTabId == null)
		{
			_activeTabId = string.Empty;
		}
		return false;
	}

	public virtual void RaisePostDataChangedEvent()
	{
	}
}
