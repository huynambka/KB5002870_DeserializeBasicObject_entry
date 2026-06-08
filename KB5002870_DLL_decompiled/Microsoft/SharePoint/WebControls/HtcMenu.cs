using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtcMenu : Control
{
	protected HtcMenuItemCollection _menuChildren = new HtcMenuItemCollection();

	protected string _menuID;

	protected string _title;

	protected string _caption;

	protected string _type;

	protected bool _largeIconMode;

	public HtcMenuItemCollection MenuChildren => _menuChildren;

	public string MenuID
	{
		get
		{
			return _menuID;
		}
		set
		{
			_menuID = value;
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public string Caption
	{
		get
		{
			return _caption;
		}
		set
		{
			_caption = value;
		}
	}

	public bool LargeIconMode
	{
		get
		{
			return _largeIconMode;
		}
		set
		{
			_largeIconMode = value;
		}
	}

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddParsedSubObject(object obj)
	{
		if (obj is HtcMenuItem newMenuItem)
		{
			AddChild(newMenuItem);
		}
	}

	public void AddChild(HtcMenuItem NewMenuItem)
	{
		_menuChildren.Add(NewMenuItem);
	}

	public void ResetMenuList()
	{
		_menuChildren.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (FMenuSupportedOnBrowser(Context))
		{
			RenderAsPopup(output, isSubMenu: false);
		}
	}

	public void RenderAsPopup(HtmlTextWriter output, bool isSubMenu)
	{
		string menuID = ((_menuID != null && _menuID.Length > 0) ? _menuID : ClientID);
		RenderPopupBeginTag(output, isSubMenu, menuID, _type, _largeIconMode);
		int i = 0;
		for (int count = _menuChildren.Count; i < count; i++)
		{
			_menuChildren.Item(i).RenderAsPopup(output);
		}
		RenderPopupEndTag(output, isSubMenu);
	}

	public static void RenderPopupBeginTag(HtmlTextWriter output, bool isSubMenu, string menuID, string type, bool largeIconMode)
	{
		if (!isSubMenu)
		{
			if (menuID != null && menuID.Length > 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Id, menuID);
			}
			if (type != null && type.Length > 0)
			{
				output.AddAttribute("type", type);
			}
			if (largeIconMode)
			{
				output.AddAttribute("largeiconmode", "true");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-hide");
			output.RenderBeginTag("menu");
		}
	}

	public static void RenderPopupBeginTag(HtmlTextWriter output, bool isSubMenu, string menuID)
	{
		RenderPopupBeginTag(output, isSubMenu, menuID, null, largeIconMode: false);
	}

	public static void RenderPopupEndTag(HtmlTextWriter output, bool isSubMenu)
	{
		if (!isSubMenu)
		{
			output.RenderEndTag();
		}
	}

	public static bool FMenuSupportedOnBrowser(HttpContext context)
	{
		if (context == null)
		{
			context = HttpContext.Current;
		}
		bool result = false;
		if (context != null)
		{
			HttpRequest request = context.Request;
			if (request != null)
			{
				HttpBrowserCapabilities browser = request.Browser;
				if (browser != null)
				{
					string browser2 = browser.Browser;
					double num = 0.0;
					try
					{
						num = browser.MajorVersion;
					}
					catch (ArgumentException)
					{
					}
					if (string.Compare(browser2, "IE", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						result = num >= 5.5;
					}
					else if (string.Compare(browser2, "Opera", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						result = false;
					}
					else
					{
						BrowserType browserType = Utility.GetBrowserType(context);
						result = ((browserType == BrowserType.Type1 || browserType == BrowserType.Type2) ? true : false);
					}
				}
			}
		}
		return result;
	}
}
