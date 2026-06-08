using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileDeleteNavigation : SPMobileButtonNavigation
{
	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (string.IsNullOrEmpty(base.RedirectUrl))
			{
				base.RedirectUrl = SPMobileUtility.GetViewUrl(List);
			}
			return base.RedirectUrl;
		}
		set
		{
			base.RedirectUrl = value;
		}
	}

	public virtual void DeleteItem()
	{
		if (base.RecycleBinEnabled)
		{
			ListItem.Recycle();
		}
		else
		{
			ListItem.Delete();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnClick(object sender, EventArgs e)
	{
		DeleteItem();
		SPMobileUtility.Redirect(RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
	}
}
