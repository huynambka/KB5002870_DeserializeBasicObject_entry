using System;
using System.DirectoryServices;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200211C RID: 8476
	internal class SPActiveDirectoryDomainWithPath : SPActiveDirectoryDomain
	{
		// Token: 0x06014CA3 RID: 85155 RVA: 0x008033AC File Offset: 0x008015AC
		public SPActiveDirectoryDomainWithPath(string path, ReferralChasingOption referralChasingOption)
		{
			this.m_path = path;
			this.m_referralChasingOption = referralChasingOption;
		}

		// Token: 0x06014CA4 RID: 85156 RVA: 0x008033C4 File Offset: 0x008015C4
		public override DirectorySearcher GetDirectorySearcher()
		{
			string text = "LDAP://" + this.m_path;
			DirectoryEntry directoryEntry = new DirectoryEntry(text);
			return new DirectorySearcher(directoryEntry)
			{
				ReferralChasing = this.m_referralChasingOption
			};
		}

		// Token: 0x170063CD RID: 25549
		// (get) Token: 0x06014CA5 RID: 85157 RVA: 0x008033FD File Offset: 0x008015FD
		public override string Name
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x0400D863 RID: 55395
		private string m_path;

		// Token: 0x0400D864 RID: 55396
		private ReferralChasingOption m_referralChasingOption;
	}
}
