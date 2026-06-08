using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMailToSpecificField : SPMobileBaseTextField
{
	protected override MobileControl CreateControlForView()
	{
		string text = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
		if (!string.IsNullOrEmpty(text))
		{
			MobileCapabilities capability = (MobileCapabilities)Page.Request.Browser;
			return SPMobileUtility.CreateMailToControl(text, capability);
		}
		return base.CreateControlForView();
	}
}
