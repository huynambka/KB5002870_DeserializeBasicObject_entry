using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePhoneCallSpecificField : SPMobileBaseTextField
{
	protected override Control CreateControlForView()
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string text = Convert.ToString(ItemFieldValue, invariantCulture);
		if (!string.IsNullOrEmpty(text))
		{
			SPMobileLabel sPMobileLabel = new SPMobileLabel();
			sPMobileLabel.Text = SPMobileUtility.GetEllipsisString(text, TextLengthLimit);
			return sPMobileLabel;
		}
		return base.CreateControlForView();
	}
}
