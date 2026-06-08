using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class HtcMenuItem : Control
{
	protected string _displayText;

	protected string _description;

	protected string _iconAlt;

	protected string _iconSrc;

	public string DisplayText
	{
		get
		{
			return _displayText;
		}
		set
		{
			_displayText = value;
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	public string IconAlt
	{
		get
		{
			return _iconAlt;
		}
		set
		{
			_iconAlt = value;
		}
	}

	public string IconSrc
	{
		get
		{
			return _iconSrc;
		}
		set
		{
			_iconSrc = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (HtcMenu.FMenuSupportedOnBrowser(Context))
		{
			RenderAsPopup(output);
		}
	}

	public abstract void RenderAsPopup(HtmlTextWriter output);
}
