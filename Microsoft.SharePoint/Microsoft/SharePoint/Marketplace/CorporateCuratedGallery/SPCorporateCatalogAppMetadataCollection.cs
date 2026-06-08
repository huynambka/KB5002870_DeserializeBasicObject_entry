using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C9E RID: 7326
	[ClientCallableType(Name = "CorporateCatalogAppMetadataCollection", CollectionChildItemType = typeof(SPCorporateCatalogAppMetadata), CollectionIndexerMethodClientName = "GetById", ServerTypeId = "4E676688-CEDD-481A-ACF6-78BDA4B08211", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPCorporateCatalogAppMetadataCollection : IEnumerable<SPCorporateCatalogAppMetadata>, IEnumerable
	{
		// Token: 0x06012216 RID: 74262 RVA: 0x006F7FC1 File Offset: 0x006F61C1
		public SPCorporateCatalogAppMetadataCollection(List<SPCorporateCatalogAppMetadata> appMetadata)
		{
			this.appMetadataCollection = appMetadata;
		}

		// Token: 0x06012217 RID: 74263 RVA: 0x006F7FD0 File Offset: 0x006F61D0
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal SPCorporateCatalogAppMetadata GetById(string id)
		{
			foreach (SPCorporateCatalogAppMetadata spcorporateCatalogAppMetadata in this.appMetadataCollection)
			{
				if (spcorporateCatalogAppMetadata.ID_Client == id)
				{
					return spcorporateCatalogAppMetadata;
				}
			}
			throw new ResourceNotFoundException();
		}

		// Token: 0x06012218 RID: 74264 RVA: 0x006F8038 File Offset: 0x006F6238
		public IEnumerator<SPCorporateCatalogAppMetadata> GetEnumerator()
		{
			return this.appMetadataCollection.GetEnumerator();
		}

		// Token: 0x06012219 RID: 74265 RVA: 0x006F804A File Offset: 0x006F624A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400BCF2 RID: 48370
		private List<SPCorporateCatalogAppMetadata> appMetadataCollection;
	}
}
