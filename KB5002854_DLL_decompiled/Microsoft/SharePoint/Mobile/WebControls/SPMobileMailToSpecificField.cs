using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMailToSpecificField : SPMobileBaseTextField
{
	protected override Control CreateControlForView()
	{
		string text = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
		if (!string.IsNullOrEmpty(text))
		{
			if (!Regex.IsMatch(text, SPMobileUtility.EmailRegexString))
			{
				SPMobileLabel sPMobileLabel = new SPMobileLabel();
				sPMobileLabel.Text = text;
				return sPMobileLabel;
			}
			string text2 = "mailto:";
			string urlAttributeToEncode = SPHttpUtility.UrlPathEncode(text2 + text, allowHashParameter: true, encodeUnicodeCharacters: true);
			SPMobileLink sPMobileLink = new SPMobileLink();
			sPMobileLink.Text = text;
			sPMobileLink.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode);
			return sPMobileLink;
		}
		return base.CreateControlForView();
	}
}
