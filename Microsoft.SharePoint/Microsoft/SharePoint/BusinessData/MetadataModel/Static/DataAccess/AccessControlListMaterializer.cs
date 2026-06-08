using System;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200380C RID: 14348
	internal class AccessControlListMaterializer : IAccessControlListMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021218 RID: 135704 RVA: 0x00B7F395 File Offset: 0x00B7D595
		internal AccessControlListMaterializer(MaterializerFactory materializerFactory)
		{
			this.materializerFactory = materializerFactory;
		}

		// Token: 0x1700A7E2 RID: 42978
		// (get) Token: 0x06021219 RID: 135705 RVA: 0x00B7F3A4 File Offset: 0x00B7D5A4
		public uint RelationshipCacheInvalidationStamp
		{
			get
			{
				return this.cacheInvalidateStamp;
			}
		}

		// Token: 0x0602121A RID: 135706 RVA: 0x00B7F3AC File Offset: 0x00B7D5AC
		public void InvalidateCachedRelationships()
		{
			if (this.cacheInvalidateStamp < 4294967295U)
			{
				this.cacheInvalidateStamp += 1U;
			}
			else
			{
				this.cacheInvalidateStamp = 0U;
			}
			BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(typeof(IAccessControlList));
		}

		// Token: 0x0602121B RID: 135707 RVA: 0x00B7F3E4 File Offset: 0x00B7D5E4
		public IAccessControlList GetAccessControlListForObject(MetadataObjectStruct metadataObjectStruct)
		{
			return new BdcAccessControlList(metadataObjectStruct, this.materializerFactory.MetadataCatalog.ServiceApplicationProxy);
		}

		// Token: 0x0401AE32 RID: 110130
		private uint cacheInvalidateStamp;

		// Token: 0x0401AE33 RID: 110131
		private MaterializerFactory materializerFactory;
	}
}
