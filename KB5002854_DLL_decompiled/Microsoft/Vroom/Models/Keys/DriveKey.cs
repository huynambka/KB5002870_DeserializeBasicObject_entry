using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.Vroom.ModelBinders;

namespace Microsoft.Vroom.Models.Keys;

internal class DriveKey : IDriveKey, IKey
{
	public static DriveKey DefaultFromContext => new DriveKey(VroomSPConstants.RootSiteId, VroomSPConstants.RootWebId, VroomSPConstants.DefaultDocumentLibraryListId);

	public static DriveKey MeFromContext => new DriveKey(VroomSPConstants.RootSiteId, VroomSPConstants.RootWebId, VroomSPConstants.MySiteDefaultListId);

	[BindChildModel("siteKey")]
	public SiteKey SiteKey { get; set; }

	[BindChildModel("listKey")]
	public ListKey ListKey { get; set; }

	public DriveKey(Guid siteId, Guid webId, Guid listId)
	{
		SiteKey = new SiteKey((HttpContext.Current == null) ? string.Empty : SPAlternateUrl.ContextUri.Host, siteId, webId);
		ListKey = new ListKey(listId);
	}
}
