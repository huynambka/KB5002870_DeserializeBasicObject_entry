using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class CallbackMenu : WebControl, ICallbackEventHandler
{
	private const string FieldSeparator = "^F^";

	private const string RecordSeparator = "^R^";

	private const string CallbackScriptFunctionName = "PopulateCallbackMenuItems";

	private const string CallbackScriptFileName = "portal.js";

	private const string CallBackRequestFormat = "var originalFormAction = document.forms[0].action;\nfunction FetchCallbackMenuItems(menutemplate)\n{{\n   var template=document.getElementById(menutemplate);\n   if(template == null || (template != null && template.hasChildNodes()))\n   {{\n      return;\n   }}\n   __theFormPostData = '';\n   WebForm_InitCallback();\n   var lastFormAction = document.forms[0].action;\n   document.forms[0].action = originalFormAction;\n   {0:S};\n   document.forms[0].action = lastFormAction;\n}}\n";

	private const string CallBackRequestScriptFunctionName = "FetchCallbackMenuItems";

	private string m_MenuTitle = "";

	private bool m_LargeIconMode;

	private string m_SuffixHtml = string.Empty;

	private string m_ArrowImageUrl = string.Empty;

	private string m_HoverCellActiveCssClass = string.Empty;

	private string m_HoverCellInActiveCssClass = string.Empty;

	private Uri m_HoverArrowImageUrl;

	private bool m_UseDivForMenu;

	private MenuFormat menufmt = (MenuFormat)2;

	private Menu dropdownMenu;

	protected internal MenuTemplate menuTemplate;

	private string _eventArgument;

	public string MenuTitle
	{
		get
		{
			return m_MenuTitle;
		}
		set
		{
			m_MenuTitle = value;
		}
	}

	public bool LargeIconMode
	{
		get
		{
			return m_LargeIconMode;
		}
		set
		{
			m_LargeIconMode = value;
		}
	}

	public string SuffixHtml
	{
		get
		{
			return m_SuffixHtml;
		}
		set
		{
			m_SuffixHtml = value;
		}
	}

	public string ArrowImageUrl
	{
		get
		{
			return m_ArrowImageUrl;
		}
		set
		{
			m_ArrowImageUrl = value;
		}
	}

	public string HoverCellActiveCssClass
	{
		get
		{
			return m_HoverCellActiveCssClass;
		}
		set
		{
			m_HoverCellActiveCssClass = value;
		}
	}

	public string HoverCellInActiveCssClass
	{
		get
		{
			return m_HoverCellInActiveCssClass;
		}
		set
		{
			m_HoverCellInActiveCssClass = value;
		}
	}

	public Uri HoverArrowImageUrl
	{
		get
		{
			return m_HoverArrowImageUrl;
		}
		set
		{
			m_HoverArrowImageUrl = value;
		}
	}

	public bool UseDivForMenu
	{
		get
		{
			return m_UseDivForMenu;
		}
		set
		{
			m_UseDivForMenu = value;
		}
	}

	public MenuFormat MenuFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return menufmt;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			menufmt = value;
		}
	}

	private string GetCallbackScript(string argument)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("'");
		stringBuilder.Append("^R^");
		stringBuilder.Append(",");
		stringBuilder.Append("^F^");
		stringBuilder.Append(",");
		stringBuilder.Append(((Control)(object)dropdownMenu).ClientID);
		stringBuilder.Append(",");
		stringBuilder.Append(((Control)(object)menuTemplate).ClientID);
		stringBuilder.Append("'");
		string argument2 = string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { argument });
		string text = string.Format(CultureInfo.InvariantCulture, "var originalFormAction = document.forms[0].action;\nfunction FetchCallbackMenuItems(menutemplate)\n{{\n   var template=document.getElementById(menutemplate);\n   if(template == null || (template != null && template.hasChildNodes()))\n   {{\n      return;\n   }}\n   __theFormPostData = '';\n   WebForm_InitCallback();\n   var lastFormAction = document.forms[0].action;\n   document.forms[0].action = originalFormAction;\n   {0:S};\n   document.forms[0].action = lastFormAction;\n}}\n", new object[1] { Page.ClientScript.GetCallbackEventReference(this, argument2, "PopulateCallbackMenuItems", stringBuilder.ToString()) });
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "CallbackMenuCallbackRequest"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CallbackMenuCallbackRequest", text);
		}
		return string.Format(CultureInfo.InvariantCulture, "javascript:{0}('{1}');", new object[2]
		{
			"FetchCallbackMenuItems",
			((Control)(object)menuTemplate).ClientID
		});
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		_eventArgument = eventArgument;
	}

	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(_eventArgument);
	}

	protected string InvokeCallbackEvent(string eventArgument)
	{
		ArrayList arrayList = LoadMenuItems();
		checked
		{
			StringBuilder stringBuilder = new StringBuilder(arrayList.Count * 256);
			SerializeMenuItemsRecursive(stringBuilder, arrayList, 0);
			string text = stringBuilder.ToString();
			if (text.EndsWith("^R^", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - "^R^".Length);
			}
			return text;
		}
	}

	private int SerializeMenuItemsRecursive(StringBuilder sb, ICollection items, int parentGroupNumber)
	{
		int num = parentGroupNumber;
		foreach (Control item in items)
		{
			MenuItemTemplate val = (MenuItemTemplate)(object)((item is MenuItemTemplate) ? item : null);
			SubMenuTemplate val2 = (SubMenuTemplate)(object)((item is SubMenuTemplate) ? item : null);
			if (val != null)
			{
				sb.Append(val.ImageUrl);
				sb.Append("^F^");
				sb.Append(val.Text);
				sb.Append("^F^");
				if (!string.IsNullOrEmpty(val.ClientOnClickScript))
				{
					sb.Append(val.ClientOnClickScript);
				}
				else
				{
					sb.Append("window.navigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(val.ClientOnClickNavigateUrl) + "')");
				}
				sb.Append("^F^");
				sb.Append(parentGroupNumber);
				sb.Append("^F^");
				sb.Append(string.Empty);
				sb.Append("^F^");
				sb.Append(val.Description);
				sb.Append("^R^");
			}
			else if (val2 != null)
			{
				sb.Append(val2.ImageUrl);
				sb.Append("^F^");
				sb.Append(val2.Text);
				sb.Append("^F^");
				sb.Append(string.Empty);
				sb.Append("^F^");
				sb.Append(parentGroupNumber);
				sb.Append("^F^");
				sb.Append(num = checked(num + 1));
				sb.Append("^F^");
				sb.Append(val2.Description);
				sb.Append("^R^");
				num = SerializeMenuItemsRecursive(sb, ((Control)(object)val2).Controls, num);
			}
			else if (item is MenuSeparatorTemplate)
			{
				sb.Append(parentGroupNumber);
				sb.Append("^R^");
			}
		}
		return num;
	}

	protected abstract ArrayList LoadMenuItems();

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible && !SPPageContentManager.IsClientScriptBlockRegistered(Page, "PopulateCallbackMenuItems"))
		{
			ScriptLink.Register(Page, "portal.js", false);
		}
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		base.CreateChildControls();
		if (Visible)
		{
			menuTemplate = new MenuTemplate();
			((Control)(object)menuTemplate).ID = ID + "MenuTemplate";
			menuTemplate.LargeIconMode = LargeIconMode;
			Controls.Add((Control)(object)menuTemplate);
			dropdownMenu = new Menu();
			((Control)(object)dropdownMenu).ID = ID + "Menu";
			dropdownMenu.Template = menuTemplate;
			dropdownMenu.MenuFormat = MenuFormat;
			dropdownMenu.PermissionTrimButton = false;
			dropdownMenu.Text = MenuTitle;
			if (!string.IsNullOrEmpty(ArrowImageUrl))
			{
				dropdownMenu.ArrowImageUrl = ArrowImageUrl;
			}
			if (!string.IsNullOrEmpty(HoverCellActiveCssClass))
			{
				dropdownMenu.HoverCellActiveCssClass = HoverCellActiveCssClass;
			}
			if (!string.IsNullOrEmpty(HoverCellInActiveCssClass))
			{
				dropdownMenu.HoverCellInActiveCssClass = HoverCellInActiveCssClass;
			}
			((WebControl)(object)dropdownMenu).AccessKey = StringResourceManager.GetString("CallbackMenu_AccessKey_Letter");
			dropdownMenu.SuffixHtml = m_SuffixHtml;
			if (HoverArrowImageUrl != null && !string.IsNullOrEmpty(HoverArrowImageUrl.AbsoluteUri))
			{
				dropdownMenu.HoverArrowImageUrl = HoverArrowImageUrl.AbsoluteUri;
			}
			dropdownMenu.UseDivForMenu = UseDivForMenu;
			Controls.Add((Control)(object)dropdownMenu);
			dropdownMenu.ClientOnClickPreMenuOpen = GetCallbackScript("");
			dropdownMenu.InitializeControlIds(NamingContainer);
			base.ChildControlsCreated = true;
		}
	}
}
