using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class RedirectPage : UnsecuredLayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		string text = ((Page)this).Request.QueryString["Target"];
		if (text != null)
		{
			string newValue = CommonUtilities.EnsureEndsWithPathSeparator(SPContext.Current.Site.ServerRelativeUrl);
			string newValue2 = CommonUtilities.EnsureEndsWithPathSeparator(SPUtility.GetLayoutsFolder(SPContext.Current.Site));
			string text2 = text.Replace("{SiteCollectionUrl}", newValue);
			text2 = text2.Replace("{LayoutsFolder}", newValue2);
			SPUtility.Redirect(text2, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
	}
}
