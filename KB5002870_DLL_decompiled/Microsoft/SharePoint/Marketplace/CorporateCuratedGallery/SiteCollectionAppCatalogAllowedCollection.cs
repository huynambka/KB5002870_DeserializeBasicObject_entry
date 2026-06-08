using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ScriptType("Microsoft.SharePoint.Marketplace.CorporateCuratedGallery.SiteCollectionAppCatalogAllowedCollection", ServerTypeId = "{e6a14f02-4a7b-4bd2-b869-23a0a63283db}")]
public class SiteCollectionAppCatalogAllowedCollection : ClientObjectCollection<SiteCollectionAppCatalogAllowedItem>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SiteCollectionAppCatalogAllowedCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public SiteCollectionAppCatalogAllowedItem Add(string absolutePath)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new SiteCollectionAppCatalogAllowedItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { absolutePath }));
	}

	[Remote]
	public SiteCollectionAppCatalogAllowedItem GetByAbsoluteUrl(string absolutePath)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new SiteCollectionAppCatalogAllowedItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByAbsoluteUrl", new object[1] { absolutePath }));
	}

	[Remote]
	public void RemoveById(Guid siteId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RemoveById", new object[1] { siteId });
		context.AddQuery(val);
	}

	[Remote]
	public void Remove(string absolutePath)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { absolutePath });
		context.AddQuery(val);
	}
}
