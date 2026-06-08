using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
