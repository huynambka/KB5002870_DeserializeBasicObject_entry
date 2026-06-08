using System;
using System.Globalization;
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
public sealed class SPMobileCommentsListViewNavigation : SPMobileCommentsNavigation
{
	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "viewcomment.aspx";
		}
	}

	public override string Text
	{
		get
		{
			string fieldName = "NumComments";
			if (SPMobileUtility.IsValidField(Item, fieldName))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = Convert.ToString(Item[fieldName], invariantCulture);
				return base.Text + " (" + text + ")";
			}
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string url = base.GenerateUrl();
		return SPMobileUtility.AppendViewModeQueryString(url, SPMobilePageViewMode.Detail);
	}
}
