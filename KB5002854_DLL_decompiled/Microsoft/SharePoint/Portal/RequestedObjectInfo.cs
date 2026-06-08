namespace Microsoft.SharePoint.Portal;

internal struct RequestedObjectInfo
{
	public readonly SPSecurableObject SecurableObject;

	public readonly SPList List;

	public readonly SPListItem ListItem;

	public readonly SPSite Site;

	public readonly SPWeb Web;

	public RequestedObjectInfo(SPSecurableObject securableObject, SPList list, SPListItem listItem, SPSite site)
	{
		SecurableObject = securableObject;
		List = list;
		ListItem = listItem;
		Site = site;
		Web = null;
	}

	public RequestedObjectInfo(SPSecurableObject securableObject, SPList list, SPListItem listItem, SPSite site, SPWeb web)
	{
		SecurableObject = securableObject;
		List = list;
		ListItem = listItem;
		Site = site;
		Web = web;
	}
}
