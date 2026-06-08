using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImageRegistration : Image
{
	private bool hide;

	private bool cssRelated;

	public bool Hide
	{
		get
		{
			return hide;
		}
		set
		{
			hide = value;
		}
	}

	public bool IsCssRelated
	{
		get
		{
			return cssRelated;
		}
		set
		{
			cssRelated = value;
		}
	}

	public ImageRegistration()
	{
	}

	internal ImageRegistration(string url)
	{
		ImageUrl = url;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ImageLink.AddImageToPage(this);
		if (Hide)
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}
}
