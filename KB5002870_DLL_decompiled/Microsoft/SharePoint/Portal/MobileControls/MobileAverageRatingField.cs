using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileAverageRatingField : SPMobileBaseFieldControl
{
	protected override MobileControl CreateControlAsLabel()
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		double num = ((((SPMobileBaseFieldControl)this).ItemFieldValue != null) ? ((double)((SPMobileBaseFieldControl)this).ItemFieldValue) : 0.0);
		((SPMobileBaseFieldControl)this).LabelControl.Text = num.ToString("F2", invariantCulture);
		return ((SPMobileBaseFieldControl)this).LabelControl;
	}
}
