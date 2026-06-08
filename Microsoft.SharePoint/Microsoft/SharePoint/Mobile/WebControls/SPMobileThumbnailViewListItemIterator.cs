using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002583 RID: 9603
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileThumbnailViewListItemIterator : SPMobileListItemIterator
	{
		// Token: 0x170070CC RID: 28876
		// (get) Token: 0x06017821 RID: 96289 RVA: 0x008F4B3C File Offset: 0x008F2D3C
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
