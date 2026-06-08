using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002534 RID: 9524
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileMailToSpecificField : SPMobileBaseTextField
	{
		// Token: 0x06017648 RID: 95816 RVA: 0x008ED1EC File Offset: 0x008EB3EC
		protected override Control CreateControlForView()
		{
			string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
			if (string.IsNullOrEmpty(text))
			{
				return base.CreateControlForView();
			}
			if (!Regex.IsMatch(text, SPMobileUtility.EmailRegexString))
			{
				return new SPMobileLabel
				{
					Text = text
				};
			}
			string text2 = "mailto:";
			string text3 = SPHttpUtility.UrlPathEncode(text2 + text, true, true);
			return new SPMobileLink
			{
				Text = text,
				NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(text3)
			};
		}
	}
}
