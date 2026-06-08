using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ClientCallableType(Name = "CorporateCatalogAppMetadataCollection", CollectionChildItemType = typeof(SPCorporateCatalogAppMetadata), CollectionIndexerMethodClientName = "GetById", ServerTypeId = "4E676688-CEDD-481A-ACF6-78BDA4B08211", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPCorporateCatalogAppMetadataCollection : IEnumerable<SPCorporateCatalogAppMetadata>, IEnumerable
{
	private List<SPCorporateCatalogAppMetadata> appMetadataCollection;

	public SPCorporateCatalogAppMetadataCollection(List<SPCorporateCatalogAppMetadata> appMetadata)
	{
		appMetadataCollection = appMetadata;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal SPCorporateCatalogAppMetadata GetById(string id)
	{
		foreach (SPCorporateCatalogAppMetadata item in appMetadataCollection)
		{
			if (item.ID_Client == id)
			{
				return item;
			}
		}
		throw new ResourceNotFoundException();
	}

	public IEnumerator<SPCorporateCatalogAppMetadata> GetEnumerator()
	{
		return appMetadataCollection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
