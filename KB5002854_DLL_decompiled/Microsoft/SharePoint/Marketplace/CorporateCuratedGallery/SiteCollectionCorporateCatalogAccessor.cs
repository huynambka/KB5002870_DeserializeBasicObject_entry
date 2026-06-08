using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ScriptType("Microsoft.SharePoint.Marketplace.CorporateCuratedGallery.SiteCollectionCorporateCatalogAccessor", ServerTypeId = "{d7c291f0-684b-4295-b64f-7610f5e4086a}")]
public class SiteCollectionCorporateCatalogAccessor : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SiteCollectionCorporateCatalogAccessor(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
