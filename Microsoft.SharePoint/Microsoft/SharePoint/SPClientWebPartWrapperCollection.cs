using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020012F7 RID: 4855
	[ClientCallableType(Name = "ClientWebPartCollection", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{CFE00E6E-6A55-4EB2-9094-735202954D29}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPClientWebPartWrapper))]
	internal sealed class SPClientWebPartWrapperCollection : SPBaseCollection
	{
		// Token: 0x0600BFF1 RID: 49137 RVA: 0x004DA09C File Offset: 0x004D829C
		internal SPClientWebPartWrapperCollection(SPWeb web)
		{
			Page page = new Page();
			WebPartAdder.SPAppsWebPartGalleryProvider spappsWebPartGalleryProvider = new WebPartAdder.SPAppsWebPartGalleryProvider(page, web);
			this.Initialize(spappsWebPartGalleryProvider);
		}

		// Token: 0x0600BFF2 RID: 49138 RVA: 0x004DA0C4 File Offset: 0x004D82C4
		internal SPClientWebPartWrapperCollection(WebPartAdder.SPAppsWebPartGalleryProvider provider)
		{
			this.Initialize(provider);
		}

		// Token: 0x0600BFF3 RID: 49139 RVA: 0x004DA0F4 File Offset: 0x004D82F4
		private void Initialize(WebPartAdder.SPAppsWebPartGalleryProvider provider)
		{
			WebPartGalleryItem[] items = provider.GetItems();
			IEnumerable<SPClientWebPartWrapper> enumerable = (from item in items
				where item is WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem
				select new SPClientWebPartWrapper((WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem)item)).Distinct<SPClientWebPartWrapper>();
			this.clientWebPartsById = enumerable.ToDictionary<SPClientWebPartWrapper, Guid>((SPClientWebPartWrapper item) => item.Id);
			this.clientWebPartsArray = enumerable.ToArray<SPClientWebPartWrapper>();
			ULS.SendTraceTag(19752846U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartWrapperCollection.Initialize] {0} Client Web Parts found", new object[] { this.clientWebPartsArray.Length });
		}

		// Token: 0x0600BFF4 RID: 49140 RVA: 0x004DA1B6 File Offset: 0x004D83B6
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPClientWebPartWrapper GetById([ClientCallableParameter(Name = "id")] Guid id)
		{
			return this.clientWebPartsById[id];
		}

		// Token: 0x170039A9 RID: 14761
		// (get) Token: 0x0600BFF5 RID: 49141 RVA: 0x004DA1C4 File Offset: 0x004D83C4
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170039AA RID: 14762
		// (get) Token: 0x0600BFF6 RID: 49142 RVA: 0x004DA1C7 File Offset: 0x004D83C7
		public override int Count
		{
			get
			{
				return this.clientWebPartsArray.Length;
			}
		}

		// Token: 0x0600BFF7 RID: 49143 RVA: 0x004DA1D1 File Offset: 0x004D83D1
		internal override object ItemAtIndex(int iIndex)
		{
			return this.clientWebPartsArray[iIndex];
		}

		// Token: 0x0600BFF8 RID: 49144 RVA: 0x004DA1DB File Offset: 0x004D83DB
		internal override void Undirty()
		{
		}

		// Token: 0x04007125 RID: 28965
		private Dictionary<Guid, SPClientWebPartWrapper> clientWebPartsById;

		// Token: 0x04007126 RID: 28966
		private SPClientWebPartWrapper[] clientWebPartsArray;
	}
}
