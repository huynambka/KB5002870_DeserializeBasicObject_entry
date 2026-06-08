using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class Menu : WebControl, ICallbackEventHandler, IPreRenderOverride
{
	private const bool MenuLinkElementIsParent = true;

	private const bool MenuLinkElementIsNotParent = false;

	public static readonly char AttributeListDelimiter = ',';

	public static readonly string AttributeListDelimiterAsString = AttributeListDelimiter.ToString();

	public static readonly string AttributeListDelimiterEncoded = "%2c";

	public static readonly char AttributeListSecondaryEncodedDelimiter = '%';

	public static readonly string AttributeListSecondaryEncodedDelimiterAsString = AttributeListSecondaryEncodedDelimiter.ToString();

	public static readonly string AttributeListSecondaryEncodedDelimiterEncoded = "%25";

	private static readonly char TokenWrapper = '%';

	private static readonly string TokenWrapperAsString = TokenWrapper.ToString();

	private static readonly string[] SystemTokenNames = new string[2] { "TEMPLATECLIENTID", "MENUCLIENTID" };

	private string m_idPrefix;

	private bool m_useShortId;

	private string clientIdOverride = string.Empty;

	private string getMenuFromIdClientFunction = "MMU_GetMenuFromClientId";

	private string text = string.Empty;

	private string textCssClass = string.Empty;

	private ContentDirection m_textDirection;

	private string hoverCellActiveCssClass = "ms-SPLink ms-HoverCellActive";

	private string hoverCellInActiveCssClass = "ms-SPLink ms-HoverCellInactive";

	private bool m_useDivForMenu;

	private string prefixHtml = string.Empty;

	private string suffixHtml = string.Empty;

	private string m_menuNotVisibleHtml = string.Empty;

	private string m_imageUrl = string.Empty;

	private string m_imageSpanCssClass = "";

	private string m_rightImageUrl = string.Empty;

	private Unit imageTextSpacing;

	private string imageAlternativeText = string.Empty;

	private string arrowImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/menudark.gif";

	private bool m_ArrowImageIsClustered;

	private bool m_HoverArrowImageIsClustered;

	private string hoverArrowImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/menudark.gif";

	private MenuFormat menuFormat = MenuFormat.ArrowOnHover;

	private MenuAlignment menuAlignment;

	private string alignmentElementOverrideClientId;

	private string toolTip = SPResource.GetString("OpenMenu");

	private string navigateUrl = string.Empty;

	private string clientOnClickScript = string.Empty;

	private string clientAlternativeOnClickScript = string.Empty;

	private bool enableTreeViewClickToOpen;

	private bool suppressBubbleIfPostback;

	private bool cancelOnclickEvent = true;

	private bool useMaximumWidth;

	private string clientOnClickPreMenuOpen = string.Empty;

	private string callbackArgument;

	private MenuTemplate template;

	private string temporaryTemplateId;

	private Collection<MenuItemTemplate> disabledMenuItems;

	private string temporaryDisabledMenuItemIds;

	private Collection<MenuItemTemplate> hiddenMenuItems;

	private string temporaryHiddenMenuItemIds;

	private Collection<MenuItemTemplate> checkedMenuItems;

	private string temporaryCheckedMenuItemIds;

	private Dictionary<string, string> tokenNamesAndValues = new Dictionary<string, string>();

	private Dictionary<string, string> systemTokenNamesAndValues;

	private bool hasBeenInitialized;

	private Control namingContainerScope;

	private bool securityTrimButton = true;

	private string callbackEventArgument;

	public bool UseShortId
	{
		get
		{
			return m_useShortId;
		}
		set
		{
			m_useShortId = value;
		}
	}

	public override string ClientID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!string.IsNullOrEmpty(ClientIdOverride))
			{
				return ClientIdOverride;
			}
			if (this.CallbackMenuGeneration == null && UseShortId)
			{
				if (m_idPrefix == null)
				{
					m_idPrefix = SPUtility.GetNewIdPrefix(Context);
				}
				return SPUtility.GetShortId(m_idPrefix, this);
			}
			return base.ClientID;
		}
	}

	public string ClientIdOverride
	{
		get
		{
			return clientIdOverride;
		}
		set
		{
			clientIdOverride = value;
		}
	}

	public string GetMenuFromIdClientFunction
	{
		get
		{
			return getMenuFromIdClientFunction;
		}
		set
		{
			getMenuFromIdClientFunction = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string TextCssClass
	{
		get
		{
			return textCssClass;
		}
		set
		{
			textCssClass = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(ContentDirection.NotSet)]
	internal ContentDirection TextDirection
	{
		get
		{
			return m_textDirection;
		}
		set
		{
			m_textDirection = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string HoverCellActiveCssClass
	{
		get
		{
			if (MenuFormat == MenuFormat.ArrowAlwaysVisibleWithAlternateHover)
			{
				return "ms-menu-althov-active " + hoverCellActiveCssClass;
			}
			return hoverCellActiveCssClass;
		}
		set
		{
			hoverCellActiveCssClass = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string HoverCellInActiveCssClass
	{
		get
		{
			if (MenuFormat == MenuFormat.ArrowAlwaysVisibleWithAlternateHover)
			{
				return "ms-menu-althov " + hoverCellInActiveCssClass;
			}
			return hoverCellInActiveCssClass;
		}
		set
		{
			hoverCellInActiveCssClass = value;
			if (!string.IsNullOrEmpty(value))
			{
				m_useDivForMenu = true;
			}
			else
			{
				m_useDivForMenu = false;
			}
		}
	}

	[Category("Appearance")]
	[DefaultValue(false)]
	public bool UseDivForMenu
	{
		get
		{
			return m_useDivForMenu;
		}
		set
		{
			m_useDivForMenu = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string PrefixHtml
	{
		get
		{
			return prefixHtml;
		}
		set
		{
			prefixHtml = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string SuffixHtml
	{
		get
		{
			return suffixHtml;
		}
		set
		{
			suffixHtml = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string MenuNotVisibleHtml
	{
		get
		{
			return m_menuNotVisibleHtml;
		}
		set
		{
			m_menuNotVisibleHtml = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string ImageUrl
	{
		get
		{
			return m_imageUrl;
		}
		set
		{
			m_imageUrl = value;
		}
	}

	public string ImageSpanCssClass
	{
		get
		{
			return m_imageSpanCssClass;
		}
		set
		{
			m_imageSpanCssClass = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string RightImageUrl
	{
		get
		{
			return m_rightImageUrl;
		}
		set
		{
			m_rightImageUrl = value;
		}
	}

	public Unit ImageTextSpacing
	{
		get
		{
			return imageTextSpacing;
		}
		set
		{
			imageTextSpacing = value;
		}
	}

	public string ImageAlternativeText
	{
		get
		{
			return imageAlternativeText;
		}
		set
		{
			imageAlternativeText = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string ArrowImageUrl
	{
		get
		{
			return arrowImageUrl;
		}
		set
		{
			arrowImageUrl = value;
		}
	}

	public int ArrowImageOffsetX
	{
		get
		{
			object obj = ViewState["ArrowImageOffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_ArrowImageIsClustered = true;
			ViewState["ArrowImageOffsetX"] = value;
		}
	}

	public int ArrowImageOffsetY
	{
		get
		{
			object obj = ViewState["ArrowImageOffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_ArrowImageIsClustered = true;
			ViewState["ArrowImageOffsetY"] = value;
		}
	}

	public int ArrowImageHeight
	{
		get
		{
			object obj = ViewState["ArrowImageHeight"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_ArrowImageIsClustered = true;
			ViewState["ArrowImageHeight"] = value;
		}
	}

	public int ArrowImageWidth
	{
		get
		{
			object obj = ViewState["ArrowImageWidth"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_ArrowImageIsClustered = true;
			ViewState["ArrowImageWidth"] = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string HoverArrowImageUrl
	{
		get
		{
			return hoverArrowImageUrl;
		}
		set
		{
			hoverArrowImageUrl = value;
		}
	}

	public int HoverArrowImageOffsetX
	{
		get
		{
			object obj = ViewState["HoverArrowImageOffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_HoverArrowImageIsClustered = true;
			ViewState["HoverArrowImageOffsetX"] = value;
		}
	}

	public int HoverArrowImageOffsetY
	{
		get
		{
			object obj = ViewState["HoverArrowImageOffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_HoverArrowImageIsClustered = true;
			ViewState["HoverArrowImageOffsetY"] = value;
		}
	}

	public int HoverArrowImageHeight
	{
		get
		{
			object obj = ViewState["HoverArrowImageHeight"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_HoverArrowImageIsClustered = true;
			ViewState["HoverArrowImageHeight"] = value;
		}
	}

	public int HoverArrowImageWidth
	{
		get
		{
			object obj = ViewState["HoverArrowImageWidth"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			m_HoverArrowImageIsClustered = true;
			ViewState["HoverArrowImageWidth"] = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(MenuFormat.ArrowOnHover)]
	public MenuFormat MenuFormat
	{
		get
		{
			return menuFormat;
		}
		set
		{
			menuFormat = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(MenuAlignment.Default)]
	public MenuAlignment MenuAlignment
	{
		get
		{
			return menuAlignment;
		}
		set
		{
			menuAlignment = value;
		}
	}

	public string AlignmentElementOverrideClientId
	{
		get
		{
			return alignmentElementOverrideClientId;
		}
		set
		{
			alignmentElementOverrideClientId = value;
		}
	}

	private string AlignmentElementOverrideClientIdParameter
	{
		get
		{
			if (!string.IsNullOrEmpty(AlignmentElementOverrideClientId))
			{
				return ", '" + SPHttpUtility.EcmaScriptStringLiteralEncode(AlignmentElementOverrideClientId) + "'";
			}
			return ", null";
		}
	}

	private string MenuOpenDelayParameter
	{
		get
		{
			if (this.CallbackMenuGeneration != null)
			{
				return ", 300";
			}
			return ", 0";
		}
	}

	private string IsRightAligned
	{
		get
		{
			bool flag = false;
			switch (MenuAlignment)
			{
			case MenuAlignment.Left:
				flag = false;
				break;
			case MenuAlignment.Right:
				flag = true;
				break;
			case MenuAlignment.Default:
				switch (MenuFormat)
				{
				case MenuFormat.ArrowOnHover:
					flag = true;
					break;
				case MenuFormat.ArrowAlwaysVisible:
					flag = true;
					break;
				case MenuFormat.ArrowAlwaysVisibleDark:
					flag = true;
					break;
				case MenuFormat.ArrowSplitButton:
					flag = false;
					break;
				case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
					flag = true;
					break;
				}
				break;
			}
			if (flag)
			{
				return "true";
			}
			return "false";
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public override string ToolTip
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return toolTip;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			toolTip = value;
		}
	}

	public string NavigateUrl
	{
		get
		{
			return navigateUrl;
		}
		set
		{
			navigateUrl = value;
		}
	}

	public string ClientOnClickScript
	{
		get
		{
			return clientOnClickScript;
		}
		set
		{
			clientOnClickScript = value;
		}
	}

	public string ClientAlternativeOnClickScript
	{
		get
		{
			return clientAlternativeOnClickScript;
		}
		set
		{
			clientAlternativeOnClickScript = value;
		}
	}

	public bool EnableTreeViewClickToOpen
	{
		get
		{
			return enableTreeViewClickToOpen;
		}
		set
		{
			enableTreeViewClickToOpen = value;
		}
	}

	public bool SuppressBubbleIfPostback
	{
		get
		{
			return suppressBubbleIfPostback;
		}
		set
		{
			suppressBubbleIfPostback = value;
		}
	}

	public bool CancelOnclickEvent
	{
		get
		{
			return cancelOnclickEvent;
		}
		set
		{
			cancelOnclickEvent = value;
		}
	}

	public bool UseMaximumWidth
	{
		get
		{
			return useMaximumWidth;
		}
		set
		{
			useMaximumWidth = value;
		}
	}

	public virtual string ClientOnClickPreMenuOpen
	{
		get
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(clientOnClickPreMenuOpen))
			{
				text += clientOnClickPreMenuOpen;
			}
			if (this.CallbackMenuGeneration != null)
			{
				text = text.TrimEnd();
				if (text.Length > 0)
				{
					char c = text[text.Length - 1];
					if (c != '}' && c != ';')
					{
						text += " ;";
					}
				}
				string valueToEncode = CallbackArgument;
				string scriptLiteralToEncode = SPResource.GetString("CallbackTimeout");
				string text2 = text;
				text = text2 + "MMU_CallbackPreMenuOpen('%TEMPLATECLIENTID%', '%MENUCLIENTID%', '" + Page.ClientScript.GetCallbackEventReference(this, "'" + SPHttpUtility.HtmlEncode(valueToEncode) + "'", "MMU_CallbackHandler", "'__CALLBACKCONTEXT__'", "MMU_CallbackErrHandler", useAsync: true).Replace("'", "\\'") + "', 60000, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "', event); ";
			}
			return text;
		}
		set
		{
			clientOnClickPreMenuOpen = value;
		}
	}

	public string CallbackArgument
	{
		get
		{
			return callbackArgument;
		}
		set
		{
			callbackArgument = value;
		}
	}

	[Browsable(false)]
	public MenuTemplate Template
	{
		get
		{
			return template;
		}
		set
		{
			template = value;
		}
	}

	public string TemplateId
	{
		get
		{
			if (!hasBeenInitialized)
			{
				return temporaryTemplateId;
			}
			if (Template == null)
			{
				return null;
			}
			return Template.ClientID;
		}
		set
		{
			if (!hasBeenInitialized)
			{
				temporaryTemplateId = value;
				return;
			}
			Control control = FindControlByWalking(namingContainerScope, value);
			if (control == null)
			{
				throw new ArgumentException(SPResource.GetString("ControlIdNotFound", value));
			}
			if (!(control is MenuTemplate menuTemplate))
			{
				throw new ArgumentException(SPResource.GetString("ControlTypeIncorrect", value, "MenuTemplate"));
			}
			Template = menuTemplate;
		}
	}

	public Collection<MenuItemTemplate> DisabledMenuItems
	{
		get
		{
			if (disabledMenuItems == null)
			{
				disabledMenuItems = new Collection<MenuItemTemplate>();
			}
			return disabledMenuItems;
		}
	}

	public string DisabledMenuItemIds
	{
		get
		{
			if (!hasBeenInitialized)
			{
				return temporaryDisabledMenuItemIds;
			}
			return ConcatenateMenuItemTemplateIds(DisabledMenuItems);
		}
		set
		{
			if (!hasBeenInitialized)
			{
				temporaryDisabledMenuItemIds = value;
			}
			else
			{
				ParseControlIdsAsMenuItemTemplates(namingContainerScope, DisabledMenuItems, value);
			}
		}
	}

	public Collection<MenuItemTemplate> HiddenMenuItems
	{
		get
		{
			if (hiddenMenuItems == null)
			{
				hiddenMenuItems = new Collection<MenuItemTemplate>();
			}
			return hiddenMenuItems;
		}
	}

	public string HiddenMenuItemIds
	{
		get
		{
			if (!hasBeenInitialized)
			{
				return temporaryHiddenMenuItemIds;
			}
			return ConcatenateMenuItemTemplateIds(HiddenMenuItems);
		}
		set
		{
			if (!hasBeenInitialized)
			{
				temporaryHiddenMenuItemIds = value;
			}
			else
			{
				ParseControlIdsAsMenuItemTemplates(namingContainerScope, HiddenMenuItems, value);
			}
		}
	}

	public Collection<MenuItemTemplate> CheckedMenuItems
	{
		get
		{
			if (checkedMenuItems == null)
			{
				checkedMenuItems = new Collection<MenuItemTemplate>();
			}
			return checkedMenuItems;
		}
	}

	public string CheckedMenuItemIds
	{
		get
		{
			if (!hasBeenInitialized)
			{
				return temporaryCheckedMenuItemIds;
			}
			return ConcatenateMenuItemTemplateIds(CheckedMenuItems);
		}
		set
		{
			if (!hasBeenInitialized)
			{
				temporaryCheckedMenuItemIds = value;
			}
			else
			{
				ParseControlIdsAsMenuItemTemplates(namingContainerScope, CheckedMenuItems, value);
			}
		}
	}

	public Dictionary<string, string> TokenNamesAndValues
	{
		get
		{
			ULS.ShipAssertTag(943224628u, ULSCat.msoulscat_WSS_WebControls, tokenNamesAndValues != null, "The private member variable \"tokenNamesAndValues\" cannot be null.");
			return tokenNamesAndValues;
		}
	}

	public Dictionary<string, string> SystemTokenNamesAndValues => systemTokenNamesAndValues;

	public bool SystemTokenNamesAndValuesInitialized
	{
		get
		{
			if (systemTokenNamesAndValues != null)
			{
				return true;
			}
			return false;
		}
	}

	public string TokenValues
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			AppendTokenNamesAndValues(stringBuilder, TokenNamesAndValues, SystemTokenNamesAndValues);
			if (SystemTokenNamesAndValuesInitialized)
			{
				EnsureOnlyValidSystemTokenNames(SystemTokenNamesAndValues);
				AppendTokenNamesAndValues(stringBuilder, SystemTokenNamesAndValues, null);
			}
			return stringBuilder.ToString();
		}
		set
		{
			ParseNameValuePairs(TokenNamesAndValues, value);
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Template != null && PermissionTrimButton && (SPContext.Current == null || !SPContext.Current.IsDesignTime) && !HasVisibleMenuItems(Template.Controls) && this.CallbackMenuGeneration == null && string.IsNullOrEmpty(ClientAlternativeOnClickScript))
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public bool PermissionTrimButton
	{
		get
		{
			return securityTrimButton;
		}
		set
		{
			securityTrimButton = value;
		}
	}

	public string PreLinkHtml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			switch (MenuFormat)
			{
			case MenuFormat.ArrowOnHover:
				stringBuilder.Append("<table height=\"100%\" cellspacing=\"0\" class=\"ms-unselectedtitle\" id=\"");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("_t\" foa=\"");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("')");
				stringBuilder.Append("\" onmouseover=\"MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"ms-selectedtitle\" hoverinactive=\"ms-unselectedtitle\" onclick=\"");
				AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
				stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" menuformat=\"");
				stringBuilder.Append(MenuFormat.ToString());
				stringBuilder.Append("\" ");
				if (!string.IsNullOrEmpty(ToolTip))
				{
					stringBuilder.Append(" downArrowTitle=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(ToolTip));
					stringBuilder.Append('"');
				}
				stringBuilder.Append("><tr><td");
				if (UseMaximumWidth)
				{
					stringBuilder.Append(" width=\"100%\"");
				}
				stringBuilder.Append(" class=\"ms-vb\">");
				break;
			case MenuFormat.ArrowSplitButton:
				stringBuilder.Append("<table height=\"100%\" cellspacing=\"0\" id=\"");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("_t\" foa=\"");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("')");
				stringBuilder.Append("\" class=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
				stringBuilder.Append("\" onmouseover=\"MMU_PopMenuIfShowing(this.rows[0].cells[1]);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellActiveCssClass));
				stringBuilder.Append("\" hoverinactive=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
				stringBuilder.Append("\"");
				if (!string.IsNullOrEmpty(ToolTip))
				{
					stringBuilder.Append(" downArrowTitle=\"");
					stringBuilder.Append(HttpUtility.HtmlEncode(ToolTip));
					stringBuilder.Append('"');
				}
				stringBuilder.Append("><tr><td");
				if (UseMaximumWidth)
				{
					stringBuilder.Append(" width=\"100%\"");
				}
				stringBuilder.Append(" valign=\"middle\" class=\"ms-splitbuttontext\" onclick=\"" + HttpUtility.HtmlEncode(ClientOnClickScript) + "\">");
				break;
			case MenuFormat.ArrowAlwaysVisible:
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					if (m_useDivForMenu)
					{
						stringBuilder.Append("<div ");
					}
					else
					{
						stringBuilder.Append("<span ");
					}
					stringBuilder.Append(" id=\"");
					stringBuilder.Append(ClientID);
					stringBuilder.Append("_t\" class=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
					if (!string.IsNullOrEmpty(ToolTip))
					{
						stringBuilder.Append("\" title=\"");
						stringBuilder.Append(HttpUtility.HtmlAttributeEncode(ToolTip));
					}
					stringBuilder.Append("\" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellActiveCssClass));
					stringBuilder.Append("\" hoverinactive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
					stringBuilder.Append("\" onclick=\"");
					AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
					stringBuilder.Append("\" foa=\"");
					stringBuilder.Append(GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" style=\"white-space:nowrap\">");
				}
				else
				{
					stringBuilder.Append("<span id=\"");
					stringBuilder.Append(ClientID);
					stringBuilder.Append("_t\" class=\"ms-core-menu-button ");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
					stringBuilder.Append("\"");
					if (!string.IsNullOrEmpty(ToolTip))
					{
						stringBuilder.Append(" title=\"");
						stringBuilder.Append(HttpUtility.HtmlAttributeEncode(ToolTip));
						stringBuilder.Append("\"");
					}
					stringBuilder.Append(" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"ms-core-menu-button ");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellActiveCssClass));
					stringBuilder.Append("\" hoverinactive=\"ms-core-menu-button ");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
					stringBuilder.Append("\" onclick=\"");
					AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
					stringBuilder.Append("\" foa=\"");
					stringBuilder.Append(GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\">");
				}
				break;
			case MenuFormat.ArrowAlwaysVisibleDark:
				stringBuilder.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"ms-viewselector\" id=\"");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("_t\" foa=\"");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("')");
				stringBuilder.Append("\" onclick=\"");
				AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
				stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\"><tr><td style=\"white-space:nowrap\" class=\"ms-viewselectortext\">");
				break;
			case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
				if (m_useDivForMenu)
				{
					stringBuilder.Append("<div ");
				}
				else
				{
					stringBuilder.Append("<span ");
				}
				stringBuilder.Append(" id=\"");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("_t\" class=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
				if (!string.IsNullOrEmpty(ToolTip))
				{
					stringBuilder.Append("\" title=\"");
					stringBuilder.Append(HttpUtility.HtmlAttributeEncode(ToolTip));
				}
				stringBuilder.Append("\" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellActiveCssClass));
				stringBuilder.Append("\" hoverinactive=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
				stringBuilder.Append("\" onclick=\"");
				AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
				stringBuilder.Append("\" foa=\"");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("')");
				stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" style=\"white-space:nowrap\" data-accessibility-nocheck=\"true\">");
				break;
			case MenuFormat.NoArrow:
				stringBuilder.Append("<span id=\"");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("_t\" class=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
				stringBuilder.Append("\"");
				if (!string.IsNullOrEmpty(ToolTip))
				{
					stringBuilder.Append(" title=\"");
					stringBuilder.Append(HttpUtility.HtmlAttributeEncode(ToolTip));
					stringBuilder.Append("\"");
				}
				stringBuilder.Append(" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellActiveCssClass));
				stringBuilder.Append("\" hoverinactive=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
				stringBuilder.Append("\" onclick=\"");
				AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
				stringBuilder.Append("\" foa=\"");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("')");
				stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" data-accessibility-nocheck=\"true\">");
				break;
			}
			return stringBuilder.ToString();
		}
	}

	public string LinkExtraAttributes
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			string value = SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID);
			string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(TemplateId);
			switch (MenuFormat)
			{
			case MenuFormat.ArrowOnHover:
				if (EnableTreeViewClickToOpen)
				{
					stringBuilder.Append(" onclick=\"byid('");
					stringBuilder.Append(value);
					stringBuilder.Append("_t').click()\"");
				}
				else if (!string.IsNullOrEmpty(NavigateUrl))
				{
					stringBuilder.Append(" onclick=\"event.cancelBubble=true\"");
				}
				stringBuilder.Append(" onfocus=\"MMU_EcbLinkOnFocusBlur(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'),this,true);\" onkeydown=\"return MMU_HandleArrowOnHoverKeyDown(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'),byid('");
				stringBuilder.Append(value);
				stringBuilder.Append("_t'),event);\" ");
				break;
			case MenuFormat.ArrowSplitButton:
				stringBuilder.Append(" style=\"cursor:");
				stringBuilder.Append(Utility.GetPointerCursor(Context));
				stringBuilder.Append(";white-space:nowrap;\" onfocus=\"MMU_EcbLinkOnFocusBlur(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'),this,true);\" onkeydown=\"return MMU_HandleArrowSplitButtonKeyDown(event,'");
				stringBuilder.Append(value2);
				stringBuilder.Append("',byid('");
				stringBuilder.Append(value);
				stringBuilder.Append("_ti'),this);\" ");
				stringBuilder.Append("href = \"javascript:;\"");
				break;
			case MenuFormat.ArrowAlwaysVisible:
			case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					stringBuilder.Append(" style=\"cursor:");
					stringBuilder.Append(Utility.GetPointerCursor(Context));
					stringBuilder.Append(";white-space:nowrap;\"");
				}
				stringBuilder.Append(" onfocus=\"MMU_EcbLinkOnFocusBlur(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'), this, true);\" onkeydown=\"MMU_EcbLinkOnKeyDown(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'), ");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(value);
				stringBuilder.Append("'), event);\" onclick=\"");
				AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
				stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\"");
				break;
			case MenuFormat.ArrowAlwaysVisibleDark:
				stringBuilder.Append(" onkeydown=\"MMU_EcbLinkOnKeyDown(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'), ");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(value);
				stringBuilder.Append("'));\" onclick=\"");
				AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
				stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\"");
				break;
			case MenuFormat.NoArrow:
				stringBuilder.Append(" onkeydown=\"MMU_EcbLinkOnKeyDown(byid('");
				stringBuilder.Append(value2);
				stringBuilder.Append("'), ");
				stringBuilder.Append(GetMenuFromIdClientFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(value);
				stringBuilder.Append("'));\"");
				break;
			}
			AppendAttributeIfValueExists(stringBuilder, "menuitemsdisabled", DisabledMenuItemIds);
			AppendAttributeIfValueExists(stringBuilder, "menuitemshidden", HiddenMenuItemIds);
			AppendAttributeIfValueExists(stringBuilder, "menuitemschecked", CheckedMenuItemIds);
			AppendAttributeIfValueExists(stringBuilder, "menutokenvalues", TokenValues);
			if (SuppressBubbleIfPostback)
			{
				stringBuilder.Append(" suppressbubbleifpostback=\"1\"");
			}
			stringBuilder.Append(" serverclientid=\"");
			stringBuilder.Append(ClientID);
			stringBuilder.Append("\"");
			return stringBuilder.ToString();
		}
	}

	public Dictionary<string, string> LinkExtraAttributesDictionary
	{
		get
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			StringReader input = new StringReader("<tag " + LinkExtraAttributes + " />");
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			while (xmlTextReader.Read())
			{
				ULS.ShipAssertTag(943224631u, ULSCat.msoulscat_WSS_WebControls, xmlTextReader.HasAttributes, "Invalid attribute list. It must have at least one attribute.");
				while (xmlTextReader.MoveToNextAttribute())
				{
					dictionary.Add(xmlTextReader.Name, xmlTextReader.Value);
				}
			}
			return dictionary;
		}
	}

	public string PostLinkHtml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			switch (MenuFormat)
			{
			case MenuFormat.ArrowOnHover:
				stringBuilder.Append("</td>");
				stringBuilder.Append("<td class=\"ms-menuimagecell\" style=\"visibility:hidden\" id=\"");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("_ti\">");
				stringBuilder.Append(ArrowImageHtml);
				stringBuilder.Append("</td>");
				stringBuilder.Append("</tr></table>");
				break;
			case MenuFormat.ArrowSplitButton:
				stringBuilder.Append("</td>");
				if (HasVisibleMenuItems(Template.Controls) || this.CallbackMenuGeneration != null || !string.IsNullOrEmpty(ClientAlternativeOnClickScript))
				{
					stringBuilder.Append("<td class=\"ms-splitbuttondropdown\" onclick=\"");
					AppendMenuOpenClientScript(stringBuilder, menuLinkElementIsParent: false);
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" id=\"");
					stringBuilder.Append(ClientID);
					stringBuilder.Append("_ti\">");
					stringBuilder.Append(ArrowImageHtml);
					stringBuilder.Append("</td>");
				}
				stringBuilder.Append("</tr></table>");
				break;
			case MenuFormat.ArrowAlwaysVisible:
			case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
				stringBuilder.Append(ArrowImageHtml);
				if (!SPUtility.IsCompatibilityLevel15Up && m_useDivForMenu)
				{
					stringBuilder.Append("</div>");
				}
				else
				{
					stringBuilder.Append("</span>");
				}
				break;
			case MenuFormat.ArrowAlwaysVisibleDark:
				stringBuilder.Append("</td><td style=\"white-space:nowrap\" align=\"right\">");
				stringBuilder.Append(ArrowImageHtml);
				stringBuilder.Append("</td></tr></table>");
				break;
			case MenuFormat.NoArrow:
				stringBuilder.Append("</span>");
				break;
			}
			return stringBuilder.ToString();
		}
	}

	public string ArrowImageHtml
	{
		get
		{
			string result = "";
			if (string.IsNullOrEmpty(ArrowImageUrl))
			{
				return result;
			}
			Image image = null;
			Image image2 = null;
			string text = "";
			bool flag = false;
			string s = SPResource.GetString("OpenMenu");
			if (m_ArrowImageIsClustered)
			{
				ClusteredImage clusteredImage = new ClusteredImage();
				clusteredImage.OffsetX = ArrowImageOffsetX;
				clusteredImage.OffsetY = ArrowImageOffsetY;
				clusteredImage.Height = ArrowImageHeight;
				clusteredImage.Width = ArrowImageWidth;
				image = clusteredImage;
			}
			else
			{
				image = new Image();
			}
			image.AlternateText = HttpUtility.HtmlAttributeEncode(s);
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(ArrowImageUrl);
			switch (MenuFormat)
			{
			case MenuFormat.ArrowOnHover:
				image.Width = 13;
				break;
			case MenuFormat.ArrowSplitButton:
				if (!string.IsNullOrEmpty(NavigateUrl))
				{
					image.TabIndex = 0;
				}
				break;
			case MenuFormat.ArrowAlwaysVisible:
			case MenuFormat.ArrowAlwaysVisibleDark:
				text = (SPUtility.IsCompatibilityLevel15Up ? "ms-core-menu-arrow" : "ms-viewselector-arrow");
				break;
			case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
			{
				text = (SPUtility.IsCompatibilityLevel15Up ? "ms-viewselector-arrow ms-menu-stdarw ms-core-menu-arrow" : "ms-viewselector-arrow ms-menu-stdarw");
				flag = true;
				string text2 = (SPUtility.IsCompatibilityLevel15Up ? "ms-core-menu-arrow ms-viewselector-arrow ms-menu-hovarw" : "ms-viewselector-arrow ms-menu-hovarw");
				if (m_HoverArrowImageIsClustered)
				{
					ClusteredImage clusteredImage2 = new ClusteredImage();
					clusteredImage2.OffsetX = HoverArrowImageOffsetX;
					clusteredImage2.OffsetY = HoverArrowImageOffsetY;
					clusteredImage2.Height = HoverArrowImageHeight;
					clusteredImage2.Width = HoverArrowImageWidth;
					clusteredImage2.ClassName = text2;
					image2 = clusteredImage2;
				}
				else
				{
					image2 = new Image();
					image2.CssClass = text2;
				}
				image2.AlternateText = HttpUtility.HtmlAttributeEncode(s);
				image2.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(HoverArrowImageUrl);
				break;
			}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (m_ArrowImageIsClustered)
				{
					((ClusteredImage)image).ClassName = text;
				}
				else
				{
					image.CssClass = text;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				using HtmlTextWriter writer2 = new HtmlTextWriter(writer);
				image.RenderControl(writer2);
				if (flag)
				{
					image2.RenderControl(writer2);
				}
				result = stringBuilder.ToString();
			}
			stringBuilder = null;
			return result;
		}
	}

	public event EventHandler<CallbackMenuGenerationEventArgs> CallbackMenuGeneration;

	protected virtual void OnCallbackMenuGeneration(CallbackMenuGenerationEventArgs arguments)
	{
		if (this.CallbackMenuGeneration != null)
		{
			this.CallbackMenuGeneration(this, arguments);
		}
	}

	public Menu()
	{
	}

	public Menu(string text)
	{
		Text = text;
	}

	public Menu(string text, string navigateUrl)
	{
		Text = text;
		NavigateUrl = navigateUrl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs eventArgs)
	{
		ULS.SendTraceTag(946824810u, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "Menu::OnLoad() - Was called. ID=\"{0}\"", ID);
		base.OnLoad(eventArgs);
		HtcMenuClientFiles.RegisterScript(Page);
		InitializeControlIds(this);
	}

	public void InitializeControlIds(Control namingContainerScope)
	{
		hasBeenInitialized = true;
		this.namingContainerScope = namingContainerScope;
		if (temporaryTemplateId != null)
		{
			TemplateId = temporaryTemplateId;
			temporaryTemplateId = null;
		}
		if (temporaryDisabledMenuItemIds != null)
		{
			DisabledMenuItemIds = temporaryDisabledMenuItemIds;
			temporaryDisabledMenuItemIds = null;
		}
		if (temporaryHiddenMenuItemIds != null)
		{
			HiddenMenuItemIds = temporaryHiddenMenuItemIds;
			temporaryHiddenMenuItemIds = null;
		}
		if (temporaryCheckedMenuItemIds != null)
		{
			CheckedMenuItemIds = temporaryCheckedMenuItemIds;
			temporaryCheckedMenuItemIds = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		ULS.SendTraceTag(946824811u, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "Menu::Render() - Was called. ID=\"{0}\"", ID);
		if (!Visible)
		{
			output.Write(MenuNotVisibleHtml);
			return;
		}
		systemTokenNamesAndValues = new Dictionary<string, string>();
		systemTokenNamesAndValues.Add("MENUCLIENTID", ClientID);
		if (Template == null && SPContext.Current != null && !SPContext.Current.IsDesignTime)
		{
			ULS.SendTraceTag(943224629u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Rendering menu control with id={0}, Text=\"{1}\"", ID, Text);
			throw new SPException(SPResource.GetString("TemplatePropertyMustBeInitialized"));
		}
		if (Template != null)
		{
			systemTokenNamesAndValues.Add("TEMPLATECLIENTID", Template.ClientID);
		}
		ULS.SendTraceTag(943224630u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Rendering menu control with id={0}, Text=\"{1}\"", ID, Text);
		output.Write(PrefixHtml);
		output.Write(PreLinkHtml);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.Write("<a class=\"ms-menu-a\" id=\"");
		}
		else
		{
			output.Write("<a class=\"ms-core-menu-root");
			if (!string.IsNullOrEmpty(TextCssClass))
			{
				output.Write(" ");
				output.Write(SPHttpUtility.HtmlEncode(TextCssClass));
			}
			output.Write("\" id=\"");
		}
		output.Write(ClientID);
		output.Write('"');
		if (!string.IsNullOrEmpty(AccessKey))
		{
			output.Write(" accesskey=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(AccessKey));
			output.Write('"');
		}
		if (!string.IsNullOrEmpty(NavigateUrl) && MenuFormat == MenuFormat.ArrowOnHover)
		{
			output.Write(" href=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(NavigateUrl));
			output.Write('"');
		}
		else
		{
			if (MenuFormat != MenuFormat.ArrowSplitButton)
			{
				output.Write(" href=\"javascript:;\"");
			}
			if (MenuFormat == MenuFormat.ArrowSplitButton)
			{
				output.Write(" onclick=\"javascript:return false;\"");
			}
		}
		if (!string.IsNullOrEmpty(ToolTip))
		{
			output.Write(" title=\"");
			output.Write(SPHttpUtility.HtmlEncode(ToolTip));
			output.Write('"');
		}
		if (SPUtility.IsCompatibilityLevel15Up && TextDirection != ContentDirection.NotSet)
		{
			if (TextDirection == ContentDirection.LeftToRight)
			{
				output.Write(" dir=\"ltr\"");
			}
			else if (TextDirection == ContentDirection.RightToLeft)
			{
				output.Write(" dir=\"rtl\"");
			}
		}
		output.Write(LinkExtraAttributes);
		output.Write('>');
		if (!string.IsNullOrEmpty(ImageUrl))
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("<img border=\"0\" align=\"absmiddle\" src=\"");
			}
			else
			{
				output.Write("<span");
				if (!string.IsNullOrEmpty(m_imageSpanCssClass))
				{
					output.Write(" class=\"");
					output.Write(m_imageSpanCssClass);
					output.Write("\"");
				}
				output.Write(">");
				output.Write("<img class=\"ms-core-menu-buttonIcon\" src=\"");
			}
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(ImageUrl));
			output.Write("\"");
			_ = ImageTextSpacing;
			if (!ImageTextSpacing.IsEmpty)
			{
				output.Write(" style=\"margin-");
				output.Write(SPResource.GetString("AlignRight"));
				output.Write(": ");
				output.Write(ImageTextSpacing.ToString());
				output.Write("\"");
			}
			string value = string.Empty;
			if (!string.IsNullOrEmpty(ImageAlternativeText))
			{
				value = SPHttpUtility.HtmlEncode(ImageAlternativeText);
			}
			output.Write(" alt=\"");
			output.Write(value);
			output.Write("\" title=\"");
			output.Write(value);
			output.Write("\" />");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("</span>");
			}
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.Write("<span");
			if (TextDirection != ContentDirection.NotSet)
			{
				if (TextDirection == ContentDirection.LeftToRight)
				{
					output.Write(" dir=\"ltr\"");
				}
				else if (TextDirection == ContentDirection.RightToLeft)
				{
					output.Write(" dir=\"rtl\"");
				}
			}
			if (!string.IsNullOrEmpty(TextCssClass))
			{
				output.Write(" class=\"");
				output.Write(SPHttpUtility.HtmlEncode(TextCssClass));
				output.Write("\"");
			}
			output.Write(">");
		}
		if (HasControls())
		{
			foreach (Control control in Controls)
			{
				control.RenderControl(output);
			}
		}
		else
		{
			output.Write(SPHttpUtility.HtmlEncode(Text));
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.Write("</span>");
		}
		if (!string.IsNullOrEmpty(RightImageUrl))
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("<img border=\"0\" align=\"absmiddle\" src=\"");
			}
			else
			{
				output.Write("<img src=\"");
			}
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(RightImageUrl));
			output.Write("\"");
			_ = ImageTextSpacing;
			if (!ImageTextSpacing.IsEmpty)
			{
				output.Write(" style=\"margin-");
				output.Write(SPResource.GetString("AlignLeft"));
				output.Write(": ");
				output.Write(ImageTextSpacing.ToString());
				output.Write("\"");
			}
			output.Write(" alt=\"\"/>");
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" style='border:0px' alt=\"");
		}
		else
		{
			output.Write("<span class='ms-accessible'>");
		}
		string value2 = ((SPContext.Current == null) ? SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,OpenMenuKeyAccessible;", null, (uint)Thread.CurrentThread.CurrentUICulture.LCID)) : SPContext.Current.OpenMenuKeyAccessibleString);
		output.Write(value2);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.Write("\"/></a>");
		}
		else
		{
			output.Write("</span></a>");
		}
		output.Write(PostLinkHtml);
		output.Write(SuffixHtml);
	}

	private bool HasVisibleMenuItems(ControlCollection controls)
	{
		foreach (Control control in controls)
		{
			if (control is LiteralControl || !control.Visible)
			{
				continue;
			}
			if (control is MenuItemTemplate || control is SubMenuTemplate)
			{
				if (control.Visible)
				{
					return true;
				}
			}
			else if (HasVisibleMenuItems(control.Controls))
			{
				return true;
			}
		}
		return false;
	}

	private void AppendMenuOpenClientScript(StringBuilder builder, bool menuLinkElementIsParent)
	{
		string value = ClientOnClickPreMenuOpen;
		if (!string.IsNullOrEmpty(value))
		{
			builder.Append(SPEncode.HtmlEncode(ReplaceNamesWithValues(value, TokenNamesAndValues, SystemTokenNamesAndValues)));
		}
		string str = ClientAlternativeOnClickScript;
		if (!string.IsNullOrEmpty(ClientAlternativeOnClickScript))
		{
			builder.Append(SPEncode.HtmlEncode(str));
			return;
		}
		builder.Append(" CoreInvoke('MMU_Open',byid('");
		builder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(TemplateId));
		builder.Append("'), ");
		builder.Append(GetMenuFromIdClientFunction);
		builder.Append("('");
		builder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID));
		builder.Append("')");
		if (menuLinkElementIsParent)
		{
			builder.Append(".parentNode");
		}
		builder.Append(",event,");
		builder.Append(IsRightAligned);
		builder.Append(AlignmentElementOverrideClientIdParameter);
		builder.Append(MenuOpenDelayParameter);
		builder.Append(");");
		if (CancelOnclickEvent)
		{
			builder.Append(" return false;");
		}
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		callbackEventArgument = eventArgument;
		ULS.SendTraceTag(959473968u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Menu.RaiseCallbackEvent() - was called, eventArgument = \"{0}\"", (eventArgument == null) ? string.Empty : eventArgument);
	}

	public string GetCallbackResult()
	{
		return GenerateCallbackResultInternal();
	}

	protected virtual string GenerateCallbackResultInternal()
	{
		ULS.SendTraceTag(959473969u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Menu.GenerateCallbackResultInternal() - was called, this.callbackEventArgument = \"{0}\"", (callbackEventArgument == null) ? string.Empty : callbackEventArgument);
		SPControl.PreRenderControlTree(Page);
		MenuTemplate menuTemplate = new MenuTemplate();
		CallbackMenuGenerationEventArgs arguments = new CallbackMenuGenerationEventArgs(menuTemplate, callbackEventArgument);
		OnCallbackMenuGeneration(arguments);
		Controls.Add(menuTemplate);
		StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		menuTemplate.RenderChildrenOnly = true;
		menuTemplate.RenderControl(writer);
		string empty = string.Empty;
		empty = empty + DisabledMenuItemIds.Replace(AttributeListDelimiterAsString, AttributeListDelimiterEncoded) + AttributeListDelimiterAsString;
		empty = empty + HiddenMenuItemIds.Replace(AttributeListDelimiterAsString, AttributeListDelimiterEncoded) + AttributeListDelimiterAsString;
		empty = empty + CheckedMenuItemIds.Replace(AttributeListDelimiterAsString, AttributeListDelimiterEncoded) + AttributeListDelimiterAsString;
		empty = empty + TokenValues.Replace(AttributeListDelimiterAsString, AttributeListDelimiterEncoded) + AttributeListDelimiterAsString;
		empty += stringWriter.ToString().Replace(AttributeListDelimiterAsString, AttributeListDelimiterEncoded);
		ULS.SendTraceTag(959473970u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Menu.GenerateCallbackResultInternal() - results.Length = {0}", empty.Length.ToString(CultureInfo.InvariantCulture));
		return empty;
	}

	public void OnPreRenderOverride(EventArgs arguments)
	{
		OnPreRender(arguments);
	}

	public static bool IsValidSystemTokenName(string tokenName)
	{
		if (tokenName == null)
		{
			throw new ArgumentNullException("tokenName");
		}
		string[] systemTokenNames = SystemTokenNames;
		foreach (string text in systemTokenNames)
		{
			if (text.ToLowerInvariant() == tokenName.ToLowerInvariant())
			{
				return true;
			}
		}
		return false;
	}

	public static void EnsureOnlyValidSystemTokenNames(Dictionary<string, string> namesAndValues)
	{
		if (namesAndValues == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> namesAndValue in namesAndValues)
		{
			if (!IsValidSystemTokenName(namesAndValue.Key))
			{
				throw new SPException(SPResource.GetString("InvalidSystemTokenNameEncountered"));
			}
		}
	}

	private static string ConcatenateMenuItemTemplateIds(Collection<MenuItemTemplate> listMenuItemTemplates)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (MenuItemTemplate listMenuItemTemplate in listMenuItemTemplates)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(AttributeListDelimiter);
			}
			stringBuilder.Append(EncodeClientTokenValue(listMenuItemTemplate.ClientID));
		}
		return stringBuilder.ToString();
	}

	private static void ParseControlIdsAsMenuItemTemplates(Control scope, Collection<MenuItemTemplate> listMenuItemTemplates, string controlIds)
	{
		listMenuItemTemplates.Clear();
		string[] array = controlIds.Split(AttributeListDelimiter);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = DecodeClientTokenValue(text.Trim());
			Control control = FindControlByWalking(scope, text2);
			if (control == null)
			{
				throw new ArgumentException("A control with the specified ID could not be found within the scope of the current naming container: " + text2);
			}
			if (!(control is MenuItemTemplate item))
			{
				throw new ArgumentException("A control with the specified ID is not of the type MenuItemTemplate: " + text2);
			}
			listMenuItemTemplates.Add(item);
		}
	}

	internal static void AppendTokenNamesAndValues(StringBuilder builder, Dictionary<string, string> namesAndValues, Dictionary<string, string> systemNamesAndValues)
	{
		if (systemNamesAndValues != null)
		{
			EnsureOnlyValidSystemTokenNames(systemNamesAndValues);
		}
		foreach (KeyValuePair<string, string> namesAndValue in namesAndValues)
		{
			if (systemNamesAndValues == null || !systemNamesAndValues.ContainsKey(namesAndValue.Key))
			{
				if (builder.Length > 0)
				{
					builder.Append(AttributeListDelimiter);
				}
				builder.Append(namesAndValue.Key);
				builder.Append('=');
				if (namesAndValue.Value != null)
				{
					builder.Append(EncodeClientTokenValue(namesAndValue.Value));
				}
			}
		}
	}

	internal static string ReplaceNamesWithValues(string value, Dictionary<string, string> nameValuePairs, Dictionary<string, string> systemNameValuePairs)
	{
		string text = value;
		foreach (KeyValuePair<string, string> nameValuePair in nameValuePairs)
		{
			text = text.Replace(TokenWrapperAsString + nameValuePair.Key + TokenWrapperAsString, nameValuePair.Value);
		}
		EnsureOnlyValidSystemTokenNames(systemNameValuePairs);
		if (systemNameValuePairs != null)
		{
			foreach (KeyValuePair<string, string> systemNameValuePair in systemNameValuePairs)
			{
				text = text.Replace(TokenWrapperAsString + systemNameValuePair.Key + TokenWrapperAsString, systemNameValuePair.Value);
			}
		}
		return text;
	}

	internal static void ParseNameValuePairs(Dictionary<string, string> tokenNamesAndValues, string nameValuePairs)
	{
		tokenNamesAndValues.Clear();
		string[] array = nameValuePairs.Split(AttributeListDelimiter);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = null;
				string secondPart = null;
				text2 = SplitTwoWithOneRequired(text, '=', ref secondPart);
				if (string.IsNullOrEmpty(text2))
				{
					throw new ArgumentException("A name/value pair in the specified list is not formatted correctly: " + text);
				}
				if (!IsValidSystemTokenName(text2))
				{
					tokenNamesAndValues.Add(text2, DecodeClientTokenValue(secondPart));
				}
			}
		}
	}

	public static string DecodeClientTokenValue(string encodedValue)
	{
		if (string.IsNullOrEmpty(encodedValue))
		{
			return string.Empty;
		}
		return encodedValue.Replace(AttributeListSecondaryEncodedDelimiterEncoded, AttributeListSecondaryEncodedDelimiterAsString).Replace(AttributeListDelimiterEncoded, AttributeListDelimiterAsString);
	}

	public static string EncodeClientTokenValue(string decodedValue)
	{
		if (string.IsNullOrEmpty(decodedValue))
		{
			return string.Empty;
		}
		return decodedValue.Replace(AttributeListDelimiterAsString, AttributeListDelimiterEncoded).Replace(AttributeListSecondaryEncodedDelimiterAsString, AttributeListSecondaryEncodedDelimiterEncoded);
	}

	private void AppendAttributeIfValueExists(StringBuilder builder, string attributeName, string attributeValue)
	{
		if (!string.IsNullOrEmpty(attributeValue))
		{
			builder.Append(' ');
			builder.Append(attributeName);
			builder.Append("=\"");
			builder.Append(HttpUtility.HtmlEncode(attributeValue));
			builder.Append('"');
		}
	}

	internal static string SplitTwoWithOneRequired(string value, char delimiter, ref string secondPart)
	{
		ULS.ShipAssertTag(943224674u, ULSCat.msoulscat_WSS_WebControls, value != null, "value cannot be null");
		string[] array = value.Split(new char[1] { delimiter }, 2);
		ULS.ShipAssertTag(943224675u, ULSCat.msoulscat_WSS_WebControls, array != null, "Split() returned null.");
		ULS.ShipAssertTag(943224676u, ULSCat.msoulscat_WSS_WebControls, array.Length == 1 || array.Length == 2, "Invalid input string format. Split() did not return 1 or 2 parts.");
		string result = array[0];
		if (array.Length == 2)
		{
			secondPart = array[1];
		}
		return result;
	}

	internal static Control FindControlByWalking(Control namingContainer, string id)
	{
		Control control = null;
		ULS.ShipAssertTag(943224677u, ULSCat.msoulscat_WSS_WebControls, namingContainer != null, "The namingContainer parameter cannot be null");
		ULS.ShipAssertTag(943224678u, ULSCat.msoulscat_WSS_WebControls, !string.IsNullOrEmpty(id), "The id parameter cannot be null or empty");
		control = namingContainer.FindControl(id);
		if (control != null)
		{
			return control;
		}
		return FindControlByWalkingInner(namingContainer.Page, id);
	}

	internal static Control FindControlByWalkingInner(Control rootControl, string id)
	{
		if (string.Compare(rootControl.ID, id, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return rootControl;
		}
		foreach (Control control2 in rootControl.Controls)
		{
			Control control = FindControlByWalkingInner(control2, id);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}
}
