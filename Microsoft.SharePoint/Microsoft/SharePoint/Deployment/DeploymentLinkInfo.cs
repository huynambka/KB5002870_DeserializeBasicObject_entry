using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200179B RID: 6043
	internal class DeploymentLinkInfo
	{
		// Token: 0x0600FAFE RID: 64254 RVA: 0x0062A135 File Offset: 0x00628335
		internal DeploymentLinkInfo(Guid fileId, Guid webId, string fileUrl, Guid targetFileId, string targetFileUrl)
		{
			this.FileId = fileId;
			this.WebId = webId;
			this.FileUrl = fileUrl;
			this.TargetFileId = targetFileId;
			this.TargetFileUrl = targetFileUrl;
		}

		// Token: 0x17004D3E RID: 19774
		// (get) Token: 0x0600FAFF RID: 64255 RVA: 0x0062A162 File Offset: 0x00628362
		// (set) Token: 0x0600FB00 RID: 64256 RVA: 0x0062A16A File Offset: 0x0062836A
		internal Guid FileId
		{
			get
			{
				return this.m_fileId;
			}
			set
			{
				this.m_fileId = value;
			}
		}

		// Token: 0x17004D3F RID: 19775
		// (get) Token: 0x0600FB01 RID: 64257 RVA: 0x0062A173 File Offset: 0x00628373
		// (set) Token: 0x0600FB02 RID: 64258 RVA: 0x0062A17B File Offset: 0x0062837B
		internal Guid WebId
		{
			get
			{
				return this.m_webId;
			}
			set
			{
				this.m_webId = value;
			}
		}

		// Token: 0x17004D40 RID: 19776
		// (get) Token: 0x0600FB03 RID: 64259 RVA: 0x0062A184 File Offset: 0x00628384
		// (set) Token: 0x0600FB04 RID: 64260 RVA: 0x0062A18C File Offset: 0x0062838C
		internal string FileUrl
		{
			get
			{
				return this.m_fileUrl;
			}
			set
			{
				this.m_fileUrl = value;
			}
		}

		// Token: 0x17004D41 RID: 19777
		// (get) Token: 0x0600FB05 RID: 64261 RVA: 0x0062A195 File Offset: 0x00628395
		// (set) Token: 0x0600FB06 RID: 64262 RVA: 0x0062A19D File Offset: 0x0062839D
		internal Guid TargetFileId
		{
			get
			{
				return this.m_targetFileId;
			}
			set
			{
				this.m_targetFileId = value;
			}
		}

		// Token: 0x17004D42 RID: 19778
		// (get) Token: 0x0600FB07 RID: 64263 RVA: 0x0062A1A6 File Offset: 0x006283A6
		// (set) Token: 0x0600FB08 RID: 64264 RVA: 0x0062A1AE File Offset: 0x006283AE
		internal string TargetFileUrl
		{
			get
			{
				return this.m_targetFileUrl;
			}
			set
			{
				this.m_targetFileUrl = value;
			}
		}

		// Token: 0x17004D43 RID: 19779
		// (get) Token: 0x0600FB09 RID: 64265 RVA: 0x0062A1B7 File Offset: 0x006283B7
		// (set) Token: 0x0600FB0A RID: 64266 RVA: 0x0062A1BF File Offset: 0x006283BF
		internal bool IsFixed
		{
			get
			{
				return this.m_isFixed;
			}
			set
			{
				this.m_isFixed = value;
			}
		}

		// Token: 0x04009B1B RID: 39707
		private Guid m_fileId;

		// Token: 0x04009B1C RID: 39708
		private Guid m_webId;

		// Token: 0x04009B1D RID: 39709
		private string m_fileUrl;

		// Token: 0x04009B1E RID: 39710
		private Guid m_targetFileId;

		// Token: 0x04009B1F RID: 39711
		private string m_targetFileUrl;

		// Token: 0x04009B20 RID: 39712
		private bool m_isFixed;
	}
}
