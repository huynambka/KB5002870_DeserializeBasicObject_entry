using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200262B RID: 9771
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileThumbnailViewListItemIterator : SPMobileListItemIterator
	{
		// Token: 0x17007298 RID: 29336
		// (get) Token: 0x06017C2A RID: 97322 RVA: 0x009042D4 File Offset: 0x009024D4
		internal override SPQuery ListItemQuery
		{
			get
			{
				SPQuery listItemQuery = base.ListItemQuery;
				SPQuery spquery = listItemQuery;
				spquery.ViewFields += "<FieldRef Name=\"ContentTypeId\"/>";
				SPQuery spquery2 = listItemQuery;
				spquery2.ViewFields += "<FieldRef Name=\"EncodedAbsThumbnailUrl\"/>";
				return listItemQuery;
			}
		}
	}
}
