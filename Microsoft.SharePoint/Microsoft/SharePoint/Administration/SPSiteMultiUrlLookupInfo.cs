using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000644 RID: 1604
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteMultiUrlLookupInfo
	{
		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06003F92 RID: 16274 RVA: 0x0020149C File Offset: 0x001FF69C
		// (set) Token: 0x06003F93 RID: 16275 RVA: 0x002014A4 File Offset: 0x001FF6A4
		[DataMember]
		public Guid SiteId { get; set; }

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06003F94 RID: 16276 RVA: 0x002014AD File Offset: 0x001FF6AD
		// (set) Token: 0x06003F95 RID: 16277 RVA: 0x002014B5 File Offset: 0x001FF6B5
		[DataMember]
		public SPUrlZone Zone { get; set; }

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06003F96 RID: 16278 RVA: 0x002014BE File Offset: 0x001FF6BE
		// (set) Token: 0x06003F97 RID: 16279 RVA: 0x002014C6 File Offset: 0x001FF6C6
		[DataMember]
		internal string AppSiteDomainId { get; set; }

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06003F98 RID: 16280 RVA: 0x002014CF File Offset: 0x001FF6CF
		// (set) Token: 0x06003F99 RID: 16281 RVA: 0x002014D7 File Offset: 0x001FF6D7
		[DataMember]
		internal string SiteUrl { get; set; }

		// Token: 0x06003F9A RID: 16282 RVA: 0x002014E0 File Offset: 0x001FF6E0
		public SPSiteMultiUrlLookupInfo()
		{
			this.Zone = SPUrlZone.Default;
			this.AppSiteDomainId = null;
			this.SiteUrl = null;
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06003F9B RID: 16283 RVA: 0x00201500 File Offset: 0x001FF700
		internal static SPSiteMultiUrlLookupInfo Empty
		{
			get
			{
				return new SPSiteMultiUrlLookupInfo
				{
					SiteId = Guid.Empty,
					Zone = SPUrlZone.Default,
					SiteUrl = string.Empty
				};
			}
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x00201534 File Offset: 0x001FF734
		internal bool EqualsTo(object obj)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = obj as SPSiteMultiUrlLookupInfo;
			return spsiteMultiUrlLookupInfo != null && (this.SiteId == spsiteMultiUrlLookupInfo.SiteId && this.Zone == spsiteMultiUrlLookupInfo.Zone && string.Compare(this.AppSiteDomainId, spsiteMultiUrlLookupInfo.AppSiteDomainId, StringComparison.InvariantCultureIgnoreCase) == 0) && 0 == string.Compare(this.SiteUrl, spsiteMultiUrlLookupInfo.SiteUrl, StringComparison.InvariantCultureIgnoreCase);
		}
	}
}
