using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ContextSelector<T> : WebControl, IPostBackEventHandler, INamingContainer
{
	private const string CURRENT_ID = "CurrentId";

	private const string CHANGE_LINK_ID = "ContextSelectorChangeLink";

	private const string CLEAR_LINK_ID = "ContextSelectorClearLink";

	private const string MENU_TEMPLATE_ID = "MenuTemplate";

	private const string REDIRECT_ACTION = "_REDIRECT_ACTION";

	protected Menu MenuControl;

	protected MenuTemplate DropDownMenu;

	protected MenuItemTemplate ChangeItem;

	private string m_currentId;

	private string clearSelectionText;

	private string typeLabelCssClass = "ms-authoringcontrols";

	private string typeOuterCssClass = "ms-viewselector";

	private string hoverCellActiveCssClass = "ms-viewselectorhover";

	private string hoverCellInActiveCssClass = "ms-viewselector";

	private uint m_dialogWidth = 550u;

	private uint m_dialogHeight = 400u;

	private ContentDirection m_nameDirection;

	private T m_currentItem = default(T);

	private string[] m_removeQueryStringParameters;

	public bool AllowPopup
	{
		get
		{
			object obj = ViewState["AllowPopup"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowPopup"] = value;
		}
	}

	public string NoSelectionText
	{
		get
		{
			if (ViewState["NoSelectionText"] is string result)
			{
				return result;
			}
			return SPResource.GetString("ContextSelectorNoSelection");
		}
		set
		{
			ViewState["NoSelectionText"] = value;
		}
	}

	public string CurrentId
	{
		get
		{
			if (m_currentId == null)
			{
				m_currentId = (string)ViewState["CurrentId"];
			}
			return m_currentId;
		}
		set
		{
			if (!SPUtility.StsCompareStrings(CurrentId, value))
			{
				T currentItem = m_currentItem;
				m_currentId = value;
				m_currentItem = GetItem();
				CookieCurrentId = m_currentId;
				ViewState["CurrentId"] = m_currentId;
				if (m_currentItem != null || currentItem != null)
				{
					OnContextChange(new EventArgs());
				}
			}
		}
	}

	internal static string CookieCurrentId
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return null;
			}
			string name = typeof(T).ToString();
			return current.Request.Cookies[name]?.Values["CurrentId"];
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			string name = typeof(T).ToString();
			HttpCookie httpCookie = current.Response.Cookies[name];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie(name);
				httpCookie.HttpOnly = true;
				if (!SPFarm.CheckFlag((ServerDebugFlags)114))
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
					{
						httpCookie.Secure = true;
					}
				}
				else if (current.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				httpCookie.Expires = DateTime.Now.AddYears(1);
				SPUtility.MarkCookieAsShareable(httpCookie, isShareable: true);
				current.Response.Cookies.Add(httpCookie);
			}
			httpCookie.Values["CurrentId"] = value;
		}
	}

	public bool AllowChange
	{
		get
		{
			object obj = ViewState["AllowChange"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return true;
		}
		set
		{
			ViewState["AllowChange"] = value;
		}
	}

	public string ClearSelectionText
	{
		get
		{
			return clearSelectionText;
		}
		set
		{
			clearSelectionText = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string TypeLabelCssClass
	{
		get
		{
			return typeLabelCssClass;
		}
		set
		{
			typeLabelCssClass = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string TypeOuterCssClass
	{
		get
		{
			return typeOuterCssClass;
		}
		set
		{
			typeOuterCssClass = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string HoverCellActiveCssClass
	{
		get
		{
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
			return hoverCellInActiveCssClass;
		}
		set
		{
			hoverCellInActiveCssClass = value;
		}
	}

	public uint DialogWidth
	{
		get
		{
			return m_dialogWidth;
		}
		set
		{
			m_dialogWidth = value;
		}
	}

	public uint DialogHeight
	{
		get
		{
			return m_dialogHeight;
		}
		set
		{
			m_dialogHeight = value;
		}
	}

	protected virtual string NavigateUrl => string.Empty;

	protected virtual string TypeName => typeof(T).ToString();

	public abstract string CurrentName { get; }

	[Category("Appearance")]
	[DefaultValue(ContentDirection.NotSet)]
	internal ContentDirection NameDirection
	{
		get
		{
			return m_nameDirection;
		}
		set
		{
			m_nameDirection = value;
		}
	}

	public T CurrentItem
	{
		get
		{
			if (m_currentItem != null)
			{
				ref T currentItem = ref m_currentItem;
				object obj = default(T);
				if (!currentItem.Equals(obj) || string.IsNullOrEmpty(CurrentId))
				{
					goto IL_0047;
				}
			}
			m_currentItem = GetItem();
			goto IL_0047;
			IL_0047:
			return m_currentItem;
		}
	}

	protected virtual string Key => "ItemId";

	public string[] RemoveQueryStringParameters
	{
		get
		{
			return m_removeQueryStringParameters;
		}
		set
		{
			m_removeQueryStringParameters = value;
		}
	}

	public bool UseDefaultSelection
	{
		get
		{
			object obj = ViewState["UseDefaultSelection"];
			if (obj == null)
			{
				return string.IsNullOrEmpty(ClearSelectionText);
			}
			return (bool)obj;
		}
		set
		{
			ViewState["UseDefaultSelection"] = value;
		}
	}

	protected virtual string IdFromQueryString => SPRequestParameterUtility.GetValue<string>(Page.Request, Key);

	public event EventHandler ContextChange;

	protected abstract T GetItem();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack || (CurrentItem != null && !CurrentItem.Equals(default(T))))
		{
			return;
		}
		string idFromQueryString = IdFromQueryString;
		if (idFromQueryString != null)
		{
			CurrentId = idFromQueryString;
			return;
		}
		CurrentId = CookieCurrentId;
		if ((CurrentItem == null || CurrentItem.Equals(default(T))) && UseDefaultSelection)
		{
			CurrentId = DefaultSelectionId();
		}
	}

	protected virtual string DefaultSelectionId()
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (!SPUtility.StsCompareStrings(eventArgument, "_REDIRECT_ACTION"))
		{
			return;
		}
		string text = SPAlternateUrl.ContextUri.AbsolutePath;
		string[] allKeys = Page.Request.QueryString.AllKeys;
		for (int i = 0; i < allKeys.Length; i++)
		{
			if (string.Compare(allKeys[i], Key, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, allKeys[i], Page.Request.QueryString[i]);
			}
		}
		string strUrl = ((CurrentItem == null) ? NavigateUrl : SPUtilityInternal.AppendQueryStringParameterToUrl(NavigateUrl, Key, CurrentId));
		SPUtility.Redirect(SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "ReturnSelectionPage", text), SPRedirectFlags.Default, Context);
	}

	public void RefreshCurrentItem()
	{
		m_currentItem = GetItem();
	}

	protected virtual void OnContextChange(EventArgs e)
	{
		if (this.ContextChange != null)
		{
			this.ContextChange(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		DropDownMenu = new MenuTemplate();
		DropDownMenu.ID = "MenuTemplate";
		Controls.Add(DropDownMenu);
		MenuControl = new Menu();
		MenuControl.ClientIdOverride = SPUtility.GetNewIdPrefix(Context) + "_" + ID;
		MenuControl.TemplateId = "MenuTemplate";
		MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisible;
		MenuControl.AccessKey = SPResource.GetString("ContextSelectorAccessKey");
		Controls.Add(MenuControl);
		base.CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!AllowChange)
		{
			return;
		}
		string text = "SelectContext_" + ID;
		string scriptLiteralToEncode = ((CurrentItem == null) ? NavigateUrl : SPUtilityInternal.AppendQueryStringParameterToUrl(NavigateUrl, Key, CurrentId));
		string text2 = SPResource.GetString("ContextSelectorChange", (TypeName != null) ? TypeName : string.Empty);
		ChangeItem = new MenuItemTemplate();
		ChangeItem.ID = "ContextSelectorChangeLink";
		ChangeItem.Text = text2;
		ChangeItem.MenuGroupId = 100;
		ChangeItem.Sequence = 100;
		DropDownMenu.Controls.Add(ChangeItem);
		if (CurrentItem != null && !string.IsNullOrEmpty(ClearSelectionText))
		{
			MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
			menuItemTemplate.ID = "ContextSelectorClearLink";
			menuItemTemplate.Text = ClearSelectionText;
			menuItemTemplate.MenuGroupId = 100;
			menuItemTemplate.Sequence = 200;
			menuItemTemplate.ClientOnClickScript = string.Format(CultureInfo.InvariantCulture, "STSNavigate(StURLSetVar2(window.location.href, '{0}', ''));", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(Key) });
			DropDownMenu.Controls.Add(menuItemTemplate);
		}
		if (AllowPopup)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ContextSelector<T>), text))
			{
				string text3 = string.Empty;
				if (RemoveQueryStringParameters != null)
				{
					string[] removeQueryStringParameters = RemoveQueryStringParameters;
					foreach (string text4 in removeQueryStringParameters)
					{
						text3 += string.Format(CultureInfo.InvariantCulture, "strUrl = RemoveQueryParameterFromUrl(strUrl,'{0}');", new object[1] { text4 });
					}
				}
				string script = "\r\n                        function " + text + "(returnValue)\r\n                        {\r\n                            if (typeof(returnValue)!= 'undefined' && returnValue != '" + SPHttpUtility.EcmaScriptStringLiteralEncode(CurrentId) + "' ) \r\n                            {\r\n                                var strUrl = window.location.href;\r\n                                " + text3 + "\r\n                                STSNavigate(StURLSetVar2(strUrl, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Key) + "' , returnValue));\r\n                            }\r\n                        }\r\n";
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ContextSelector<T>), text, script);
			}
			string valueToEncode = string.Format(CultureInfo.InvariantCulture, "commonShowModalDialog('{0}','resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {1}pt; dialogHeight : {2}pt;',{3});", SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), DialogWidth, DialogHeight, SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			ChangeItem.ClientOnClickScript = SPHttpUtility.NoEncode(valueToEncode);
			PickerDialog.RegisterPickerReturnValueHiddenFields(Page);
		}
		else
		{
			ChangeItem.ClientOnClickScript = Page.ClientScript.GetPostBackEventReference(this, "_REDIRECT_ACTION");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter output)
	{
		output.Write("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style='margin-right: 4px'>\r\n                <tr>\r\n                  <td>&#160;</td>\r\n                  <td nowrap=\"nowrap\" class='" + SPHttpUtility.HtmlEncode(TypeLabelCssClass) + "'>" + SPHttpUtility.HtmlEncode(TypeName) + ":</td>\r\n                  <td>&#160;</td>");
		string text = ((CurrentItem == null) ? NoSelectionText : CurrentName);
		if (AllowChange)
		{
			output.Write("<td nowrap=\"nowrap\"");
			if (!string.IsNullOrEmpty(TypeOuterCssClass))
			{
				output.Write(" class='" + SPHttpUtility.HtmlEncode(TypeOuterCssClass) + "' ");
			}
			output.Write(">");
			MenuControl.HoverCellActiveCssClass = HoverCellActiveCssClass;
			MenuControl.HoverCellInActiveCssClass = HoverCellInActiveCssClass;
			MenuControl.Text = text;
			MenuControl.TextDirection = NameDirection;
			MenuControl.RenderControl(output);
			DropDownMenu.RenderControl(output);
		}
		else
		{
			output.Write("<td class='{0}' nowrap=\"nowrap\" style='cursor:text'><nobr>", SPHttpUtility.HtmlEncode(HoverCellInActiveCssClass));
			if (NameDirection != ContentDirection.NotSet)
			{
				output.Write("<span dir=\"{0}\">", (NameDirection == ContentDirection.LeftToRight) ? "ltr" : "rtl");
			}
			output.Write(SPHttpUtility.HtmlEncode(text));
			if (NameDirection != ContentDirection.NotSet)
			{
				output.Write("</span>");
			}
			output.Write("</nobr>");
		}
		output.Write("</td></tr></table>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Dispose()
	{
		ReleaseCurrentItem();
		GC.SuppressFinalize(this);
		base.Dispose();
	}

	private void ReleaseCurrentItem()
	{
		if (m_currentItem == null)
		{
			return;
		}
		ref T currentItem = ref m_currentItem;
		object obj = default(T);
		if (!currentItem.Equals(obj))
		{
			if (m_currentItem is IDisposable disposable)
			{
				disposable.Dispose();
			}
			m_currentItem = default(T);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		ReleaseCurrentItem();
		base.OnUnload(e);
	}
}
