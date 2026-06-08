using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200102A RID: 4138
	internal sealed class SPApplicationPrincipalCredentialReference
	{
		// Token: 0x0600A737 RID: 42807 RVA: 0x0043BD04 File Offset: 0x00439F04
		internal SPApplicationPrincipalCredentialReference(string nameIdentifier, Guid id, DateTime notBefore, DateTime notAfter)
		{
			this.m_NameIdentifier = nameIdentifier;
			this.m_ID = id;
			this.m_NotBefore = notBefore;
			this.m_NotAfter = notAfter;
		}

		// Token: 0x170032D2 RID: 13010
		// (get) Token: 0x0600A738 RID: 42808 RVA: 0x0043BD29 File Offset: 0x00439F29
		internal string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170032D3 RID: 13011
		// (get) Token: 0x0600A739 RID: 42809 RVA: 0x0043BD31 File Offset: 0x00439F31
		internal Guid ID
		{
			get
			{
				return this.m_ID;
			}
		}

		// Token: 0x170032D4 RID: 13012
		// (get) Token: 0x0600A73A RID: 42810 RVA: 0x0043BD39 File Offset: 0x00439F39
		internal DateTime NotBefore
		{
			get
			{
				return this.m_NotBefore;
			}
		}

		// Token: 0x170032D5 RID: 13013
		// (get) Token: 0x0600A73B RID: 42811 RVA: 0x0043BD41 File Offset: 0x00439F41
		internal DateTime NotAfter
		{
			get
			{
				return this.m_NotAfter;
			}
		}

		// Token: 0x040060A3 RID: 24739
		private string m_NameIdentifier;

		// Token: 0x040060A4 RID: 24740
		private Guid m_ID;

		// Token: 0x040060A5 RID: 24741
		private DateTime m_NotBefore;

		// Token: 0x040060A6 RID: 24742
		private DateTime m_NotAfter;
	}
}
