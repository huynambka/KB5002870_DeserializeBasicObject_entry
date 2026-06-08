using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ScriptType("Microsoft.SharePoint.Marketplace.CorporateCuratedGallery.TenantCorporateCatalogAccessor", ServerTypeId = "{97e1fa65-794c-4fe8-8d64-8c91d18cacab}")]
public class TenantCorporateCatalogAccessor : ClientObject
{
	[Remote]
	public SiteCollectionAppCatalogAllowedCollection SiteCollectionAppCatalogsSites
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SiteCollectionAppCatalogAllowedCollection siteCollectionAppCatalogAllowedCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SiteCollectionAppCatalogsSites", out var value))
			{
				siteCollectionAppCatalogAllowedCollection = (SiteCollectionAppCatalogAllowedCollection)value;
			}
			else
			{
				siteCollectionAppCatalogAllowedCollection = new SiteCollectionAppCatalogAllowedCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SiteCollectionAppCatalogsSites"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SiteCollectionAppCatalogsSites"] = siteCollectionAppCatalogAllowedCollection;
			}
			return siteCollectionAppCatalogAllowedCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TenantCorporateCatalogAccessor(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		string text;
		if ((text = peekedName) != null && text == "SiteCollectionAppCatalogsSites")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SiteCollectionAppCatalogsSites", (object)SiteCollectionAppCatalogsSites, reader);
			((ClientObject)SiteCollectionAppCatalogsSites).FromJson(reader);
		}
		return flag;
	}
}
