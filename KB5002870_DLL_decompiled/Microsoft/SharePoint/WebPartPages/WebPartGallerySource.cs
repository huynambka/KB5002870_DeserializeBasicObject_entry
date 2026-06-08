using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class WebPartGallerySource
{
	public abstract string Id { get; }

	public abstract bool InvalidateAfterAdd { get; }

	public abstract void AddItemToPage(WebPartZoneBase zone, int zoneIndex, WebPartGalleryItem item, string wpid);

	public abstract WebPartGalleryItem[] GetItems();
}
