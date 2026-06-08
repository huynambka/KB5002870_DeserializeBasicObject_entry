using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200126B RID: 4715
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalCredentialReference
	{
		// Token: 0x0600BAB8 RID: 47800 RVA: 0x004BCB3C File Offset: 0x004BAD3C
		internal SPAppPrincipalCredentialReference(string nameIdentifier, Guid id, DateTime notBefore, DateTime notAfter)
		{
			this.m_NameIdentifier = nameIdentifier;
			this.m_ID = id;
			this.m_NotBefore = notBefore;
			this.m_NotAfter = notAfter;
		}

		// Token: 0x170037CC RID: 14284
		// (get) Token: 0x0600BAB9 RID: 47801 RVA: 0x004BCB61 File Offset: 0x004BAD61
		internal string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170037CD RID: 14285
		// (get) Token: 0x0600BABA RID: 47802 RVA: 0x004BCB69 File Offset: 0x004BAD69
		public Guid ID
		{
			get
			{
				return this.m_ID;
			}
		}

		// Token: 0x170037CE RID: 14286
		// (get) Token: 0x0600BABB RID: 47803 RVA: 0x004BCB71 File Offset: 0x004BAD71
		public DateTime NotBefore
		{
			get
			{
				return this.m_NotBefore;
			}
		}

		// Token: 0x170037CF RID: 14287
		// (get) Token: 0x0600BABC RID: 47804 RVA: 0x004BCB79 File Offset: 0x004BAD79
		public DateTime NotAfter
		{
			get
			{
				return this.m_NotAfter;
			}
		}

		// Token: 0x04006E07 RID: 28167
		private string m_NameIdentifier;

		// Token: 0x04006E08 RID: 28168
		private Guid m_ID;

		// Token: 0x04006E09 RID: 28169
		private DateTime m_NotBefore;

		// Token: 0x04006E0A RID: 28170
		private DateTime m_NotAfter;
	}
}
