using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003840 RID: 14400
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class AccessControlledMetadataObject : MetadataObject, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAccessControlledMetadataObjectInternal
	{
		// Token: 0x0602132E RID: 135982 RVA: 0x00B845CB File Offset: 0x00B827CB
		protected AccessControlledMetadataObject(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
		}

		// Token: 0x0602132F RID: 135983 RVA: 0x00B845E0 File Offset: 0x00B827E0
		IAccessControlList IAccessControlledMetadataObjectInternal.GetAccessControlListInternal()
		{
			IAccessControlListMaterializer accessControlListMaterializer = base.MaterializerFactory.CreateAccessControlListMaterializer();
			if (this.acl == null || this.aclCacheInvalidationStamp != accessControlListMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot)
				{
					if (this.acl == null || this.aclCacheInvalidationStamp != accessControlListMaterializer.RelationshipCacheInvalidationStamp)
					{
						this.acl = accessControlListMaterializer.GetAccessControlListForObject(this.CreateStruct());
						this.aclCacheInvalidationStamp = accessControlListMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			return this.acl;
		}

		// Token: 0x06021330 RID: 135984 RVA: 0x00B84678 File Offset: 0x00B82878
		public virtual IAccessControlList GetAccessControlList()
		{
			return ((IAccessControlledMetadataObjectInternal)this).GetAccessControlListInternal().Clone();
		}

		// Token: 0x06021331 RID: 135985
		protected abstract MetadataObjectStruct CreateStruct();

		// Token: 0x0401AE9E RID: 110238
		private IAccessControlList acl;

		// Token: 0x0401AE9F RID: 110239
		private object syncRoot = new object();

		// Token: 0x0401AEA0 RID: 110240
		private uint aclCacheInvalidationStamp;
	}
}
