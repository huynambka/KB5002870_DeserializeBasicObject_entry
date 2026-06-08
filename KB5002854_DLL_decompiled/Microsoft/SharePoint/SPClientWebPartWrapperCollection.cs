using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ClientWebPartCollection", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{CFE00E6E-6A55-4EB2-9094-735202954D29}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPClientWebPartWrapper))]
internal sealed class SPClientWebPartWrapperCollection : SPBaseCollection
{
	private Dictionary<Guid, SPClientWebPartWrapper> clientWebPartsById;

	private SPClientWebPartWrapper[] clientWebPartsArray;

	internal override bool IsDirty => false;

	public override int Count => clientWebPartsArray.Length;

	internal SPClientWebPartWrapperCollection(SPWeb web)
	{
		Page page = new Page();
		WebPartAdder.SPAppsWebPartGalleryProvider provider = new WebPartAdder.SPAppsWebPartGalleryProvider(page, web);
		Initialize(provider);
	}

	internal SPClientWebPartWrapperCollection(WebPartAdder.SPAppsWebPartGalleryProvider provider)
	{
		Initialize(provider);
	}

	private void Initialize(WebPartAdder.SPAppsWebPartGalleryProvider provider)
	{
		WebPartGalleryItem[] items = provider.GetItems();
		IEnumerable<SPClientWebPartWrapper> source = (from item in items
			where item is WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem
			select new SPClientWebPartWrapper((WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem)item)).Distinct();
		clientWebPartsById = source.ToDictionary((SPClientWebPartWrapper item) => item.Id);
		clientWebPartsArray = source.ToArray();
		ULS.SendTraceTag(19752846u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartWrapperCollection.Initialize] {0} Client Web Parts found", clientWebPartsArray.Length);
	}

	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
	internal SPClientWebPartWrapper GetById([ClientCallableParameter(Name = "id")] Guid id)
	{
		return clientWebPartsById[id];
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return clientWebPartsArray[iIndex];
	}

	internal override void Undirty()
	{
	}
}
