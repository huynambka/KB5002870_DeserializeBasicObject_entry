using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileThumbnailViewListItemIterator : SPMobileListItemIterator
{
	internal override SPQuery ListItemQuery
	{
		get
		{
			SPQuery listItemQuery = base.ListItemQuery;
			listItemQuery.ViewFields += "<FieldRef Name=\"ContentTypeId\"/>";
			listItemQuery.ViewFields += "<FieldRef Name=\"EncodedAbsThumbnailUrl\"/>";
			return listItemQuery;
		}
	}
}
