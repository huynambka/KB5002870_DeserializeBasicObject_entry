using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A2 RID: 13730
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class AccessControlledMetadataObject : MetadataObject
	{
		// Token: 0x0601FEFC RID: 130812 RVA: 0x00B122A6 File Offset: 0x00B104A6
		protected AccessControlledMetadataObject(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
		}

		// Token: 0x0601FEFD RID: 130813 RVA: 0x00B122B5 File Offset: 0x00B104B5
		public IAccessControlList GetAccessControlList()
		{
			return this.GetAccessControlList(null);
		}

		// Token: 0x0601FEFE RID: 130814 RVA: 0x00B122C0 File Offset: 0x00B104C0
		public virtual IAccessControlList GetAccessControlList(string settingId)
		{
			return new BdcAccessControlList(this.CreateStruct(), settingId, this.MetadataCatalog.ServiceApplicationProxy);
		}
	}
}
