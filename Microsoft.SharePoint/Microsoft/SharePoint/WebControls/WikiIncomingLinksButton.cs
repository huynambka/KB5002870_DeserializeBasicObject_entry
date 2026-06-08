using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002378 RID: 9080
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WikiIncomingLinksButton : FormButton
	{
		// Token: 0x06016335 RID: 90933 RVA: 0x008823F0 File Offset: 0x008805F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible && string.IsNullOrEmpty(base.NavigateUrl))
			{
				base.NavigateUrl = string.Concat(new string[]
				{
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/BackLinks.aspx"),
					"?List=",
					base.ListIdForUrlKeyValue,
					"&ID=",
					SPHttpUtility.UrlKeyValueEncode(Convert.ToString(base.ItemId, CultureInfo.InvariantCulture))
				});
			}
		}
	}
}
