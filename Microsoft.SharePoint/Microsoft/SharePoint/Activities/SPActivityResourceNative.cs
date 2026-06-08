using System;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000269 RID: 617
	internal class SPActivityResourceNative : ActivityResource
	{
		// Token: 0x06001F63 RID: 8035 RVA: 0x001D38F0 File Offset: 0x001D1AF0
		public SPActivityResourceNative(SharePointFileOperationAuditRecord auditData)
		{
			this.m_siteId = new Guid?(auditData.Site.Value);
			this.m_webId = auditData.WebId;
			this.m_webId = auditData.WebId;
			this.m_listId = auditData.ListId;
			this.m_uniqueId = auditData.ListItemUniqueId;
			this.m_orgId = new Guid?(auditData.OrganizationId);
			this.m_siteCollectionUrl = auditData.SiteUrl;
			this.m_webPath = SPResourcePath.FromDecodedUrl(auditData.SiteUrl);
			this.m_path = SPResourcePath.FromDecodedUrl(auditData.ObjectId);
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x001D398C File Offset: 0x001D1B8C
		public SPActivityResourceNative(SharePointFileOperationAuditRecord auditData, SPResourcePath serverRelativePath, SPResourcePath webPath, SPResourcePath hostPath)
		{
			this.m_siteId = new Guid?(auditData.Site.Value);
			this.m_webId = auditData.WebId;
			this.m_webId = auditData.WebId;
			this.m_listId = auditData.ListId;
			this.m_uniqueId = auditData.ListItemUniqueId;
			this.m_orgId = new Guid?(auditData.OrganizationId);
			this.m_webPath = webPath;
			this.m_serverRelativePath = serverRelativePath;
			Uri uri = new Uri(webPath.DecodedUrl);
			SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(hostPath, this.m_serverRelativePath);
			Uri uri2 = uri.MakeRelativeUri(spresourcePath.ToUri());
			this.m_path = SPResourcePath.FromUri(uri2);
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001F65 RID: 8037 RVA: 0x001D3A3A File Offset: 0x001D1C3A
		public override Guid UniqueId
		{
			get
			{
				if (this.m_uniqueId == null)
				{
					return Guid.Empty;
				}
				return this.m_uniqueId.Value;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x001D3A5A File Offset: 0x001D1C5A
		public override Guid ListId
		{
			get
			{
				if (this.m_listId == null)
				{
					return Guid.Empty;
				}
				return this.m_listId.Value;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x001D3A7A File Offset: 0x001D1C7A
		public override Guid WebId
		{
			get
			{
				if (this.m_webId == null)
				{
					return Guid.Empty;
				}
				return this.m_webId.Value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x001D3A9A File Offset: 0x001D1C9A
		public override Guid SiteId
		{
			get
			{
				if (this.m_siteId == null)
				{
					return Guid.Empty;
				}
				return this.m_siteId.Value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001F69 RID: 8041 RVA: 0x001D3ABA File Offset: 0x001D1CBA
		public override Guid OrgId
		{
			get
			{
				if (this.m_orgId == null)
				{
					return Guid.Empty;
				}
				return this.m_orgId.Value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x001D3ADA File Offset: 0x001D1CDA
		public override bool HaveItemId
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001F6B RID: 8043 RVA: 0x001D3ADD File Offset: 0x001D1CDD
		public override int ItemId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x001D3AE0 File Offset: 0x001D1CE0
		public override bool IsFolder
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x001D3AE3 File Offset: 0x001D1CE3
		public override string ContentTypeId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x001D3AE6 File Offset: 0x001D1CE6
		public override string Title
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x001D3AE9 File Offset: 0x001D1CE9
		public override SPResourcePath Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x001D3AF1 File Offset: 0x001D1CF1
		public override SPResourcePath WebPath
		{
			get
			{
				return this.m_webPath;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x001D3AF9 File Offset: 0x001D1CF9
		public override string SiteCollectionUrl
		{
			get
			{
				return this.m_siteCollectionUrl;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x001D3B01 File Offset: 0x001D1D01
		public override SPResourcePath ServerRelativePath
		{
			get
			{
				return this.m_serverRelativePath;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001F73 RID: 8051 RVA: 0x001D3B09 File Offset: 0x001D1D09
		public override Uri LinkingUri
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x001D3B0C File Offset: 0x001D1D0C
		public override long? BSN
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x001D3B22 File Offset: 0x001D1D22
		public override string GetDirectUrl(bool encode)
		{
			if (encode)
			{
				return SPHttpUtility.UrlPathEncode(this.m_webPath.ToString(), false);
			}
			return this.m_webPath.ToString();
		}

		// Token: 0x04001586 RID: 5510
		private Guid? m_uniqueId;

		// Token: 0x04001587 RID: 5511
		private Guid? m_listId;

		// Token: 0x04001588 RID: 5512
		private Guid? m_webId;

		// Token: 0x04001589 RID: 5513
		private Guid? m_siteId;

		// Token: 0x0400158A RID: 5514
		private Guid? m_orgId;

		// Token: 0x0400158B RID: 5515
		private SPResourcePath m_webPath;

		// Token: 0x0400158C RID: 5516
		private SPResourcePath m_path;

		// Token: 0x0400158D RID: 5517
		private SPResourcePath m_serverRelativePath;

		// Token: 0x0400158E RID: 5518
		private string m_siteCollectionUrl;
	}
}
