using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

public abstract class SmallBusinessWebsiteControlBase : Control
{
	protected SPWeb web;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		web = SPContext.Current.Web;
		if (!web.IsRootWeb || !SPContext.Current.Site.IsSmallBusinessWebsite())
		{
			Control parent = Parent;
			parent.Controls.Remove(this);
		}
		else
		{
			base.OnInit(e);
		}
	}
}
