using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006BD RID: 1725
	internal sealed class SPKeyPairHistoryEntry : SPAutoSerializingObject
	{
		// Token: 0x060043AB RID: 17323 RVA: 0x002180A8 File Offset: 0x002162A8
		public SPKeyPairHistoryEntry()
		{
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x002180B0 File Offset: 0x002162B0
		public SPKeyPairHistoryEntry(string publicKey, string privateKeyObjectName, DateTime expires)
		{
			if (string.IsNullOrEmpty(publicKey))
			{
				throw new ArgumentNullException("publicKey");
			}
			if (privateKeyObjectName == null)
			{
				throw new ArgumentNullException("privateKeyObjectName");
			}
			this.m_publicKey = publicKey;
			this.m_privateKeyObjectName = privateKeyObjectName;
			this.m_expires = expires;
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x060043AD RID: 17325 RVA: 0x002180EE File Offset: 0x002162EE
		public string PublicKey
		{
			get
			{
				return this.m_publicKey;
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x060043AE RID: 17326 RVA: 0x002180F6 File Offset: 0x002162F6
		public string PrivateKeyObjectName
		{
			get
			{
				return this.m_privateKeyObjectName;
			}
		}

		// Token: 0x060043AF RID: 17327 RVA: 0x002180FE File Offset: 0x002162FE
		public bool Expired(DateTime currentTimeUtc)
		{
			return currentTimeUtc >= this.m_expires;
		}

		// Token: 0x04002B29 RID: 11049
		[Persisted]
		private string m_publicKey;

		// Token: 0x04002B2A RID: 11050
		[Persisted]
		private string m_privateKeyObjectName;

		// Token: 0x04002B2B RID: 11051
		[Persisted]
		private DateTime m_expires;
	}
}
