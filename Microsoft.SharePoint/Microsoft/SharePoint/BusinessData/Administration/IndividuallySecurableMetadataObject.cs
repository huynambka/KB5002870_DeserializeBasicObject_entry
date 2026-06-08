using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B9 RID: 13753
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class IndividuallySecurableMetadataObject : AccessControlledMetadataObject
	{
		// Token: 0x0601FF73 RID: 130931 RVA: 0x00B14293 File Offset: 0x00B12493
		protected IndividuallySecurableMetadataObject(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
		}

		// Token: 0x0601FF74 RID: 130932 RVA: 0x00B142A2 File Offset: 0x00B124A2
		public override IAccessControlList GetAccessControlList(string settingId)
		{
			return this.GetAccessControlList(settingId, true);
		}

		// Token: 0x0601FF75 RID: 130933 RVA: 0x00B142AC File Offset: 0x00B124AC
		public virtual IAccessControlList GetAccessControlList(string settingId, bool fallback)
		{
			return new BdcAccessControlList(this.CreateStruct(), settingId, fallback, this.MetadataCatalog.ServiceApplicationProxy);
		}

		// Token: 0x0601FF76 RID: 130934 RVA: 0x00B142D3 File Offset: 0x00B124D3
		public virtual void SetAccessControlList(IAccessControlList acl)
		{
			this.SetAccessControlList(acl, null);
		}

		// Token: 0x0601FF77 RID: 130935 RVA: 0x00B142E0 File Offset: 0x00B124E0
		public virtual void SetAccessControlList(IAccessControlList acl, string settingId)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			BdcAccessControlList bdcAccessControlList = acl as BdcAccessControlList;
			if (bdcAccessControlList == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_IndividuallySecurable_UnsupportedAclType"), new object[0]));
			}
			bdcAccessControlList.SaveAs(this.CreateStruct(), settingId, this.MetadataCatalog.ServiceApplicationProxy);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x0601FF78 RID: 130936 RVA: 0x00B14352 File Offset: 0x00B12552
		public void CopyAclToSetting(string settingId)
		{
			this.MetadataCatalog.ServiceApplicationProxy.CopyAclToSetting(this.CreateStruct(), settingId);
		}

		// Token: 0x0601FF79 RID: 130937 RVA: 0x00B1436B File Offset: 0x00B1256B
		public virtual void CopyAclAcrossChildren()
		{
			this.MetadataCatalog.ServiceApplicationProxy.CopyAclAcrossChildren(this.CreateStruct());
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x0601FF7A RID: 130938 RVA: 0x00B14393 File Offset: 0x00B12593
		public virtual void CopyAclAcrossChildrenForSetting(string settingId)
		{
			FormDigestWrapper.ValidateFormDigest();
			this.MetadataCatalog.ServiceApplicationProxy.CopyAclAcrossChildrenForSetting(this.CreateStruct(), settingId);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}
	}
}
