using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200095C RID: 2396
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPPeoplePickerSearchActiveDirectoryDomain : SPAutoSerializingObject
	{
		// Token: 0x17001C14 RID: 7188
		// (get) Token: 0x06006349 RID: 25417 RVA: 0x002EB5A5 File Offset: 0x002E97A5
		// (set) Token: 0x0600634A RID: 25418 RVA: 0x002EB5AD File Offset: 0x002E97AD
		public string DomainName
		{
			get
			{
				return this.m_DomainName;
			}
			set
			{
				this.m_DomainName = value;
			}
		}

		// Token: 0x17001C15 RID: 7189
		// (get) Token: 0x0600634B RID: 25419 RVA: 0x002EB5B6 File Offset: 0x002E97B6
		// (set) Token: 0x0600634C RID: 25420 RVA: 0x002EB5BE File Offset: 0x002E97BE
		public string ShortDomainName
		{
			get
			{
				return this.m_ShortDomainName;
			}
			set
			{
				this.m_ShortDomainName = value;
			}
		}

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x0600634D RID: 25421 RVA: 0x002EB5C7 File Offset: 0x002E97C7
		// (set) Token: 0x0600634E RID: 25422 RVA: 0x002EB5CF File Offset: 0x002E97CF
		public bool IsForest
		{
			get
			{
				return this.m_IsForest;
			}
			set
			{
				this.m_IsForest = value;
			}
		}

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x0600634F RID: 25423 RVA: 0x002EB5D8 File Offset: 0x002E97D8
		// (set) Token: 0x06006350 RID: 25424 RVA: 0x002EB5E0 File Offset: 0x002E97E0
		public string LoginName
		{
			get
			{
				return this.m_LoginName;
			}
			set
			{
				this.m_LoginName = value;
			}
		}

		// Token: 0x17001C18 RID: 7192
		// (get) Token: 0x06006351 RID: 25425 RVA: 0x002EB5E9 File Offset: 0x002E97E9
		// (set) Token: 0x06006352 RID: 25426 RVA: 0x002EB5F1 File Offset: 0x002E97F1
		public string CustomFilter
		{
			get
			{
				return this.m_CustomFilter;
			}
			set
			{
				this.m_CustomFilter = value;
			}
		}

		// Token: 0x06006353 RID: 25427 RVA: 0x002EB5FA File Offset: 0x002E97FA
		public void SetPassword(SecureString password)
		{
			if (password == null)
			{
				this.EncryptedPassword = null;
				return;
			}
			this.EncryptedPassword = SPCredentialManager.EncryptWithApplicationCredentialKey(password);
		}

		// Token: 0x17001C19 RID: 7193
		// (get) Token: 0x06006354 RID: 25428 RVA: 0x002EB613 File Offset: 0x002E9813
		// (set) Token: 0x06006355 RID: 25429 RVA: 0x002EB61B File Offset: 0x002E981B
		private byte[] EncryptedPassword
		{
			get
			{
				return this.m_EncryptedPassword;
			}
			set
			{
				this.m_EncryptedPassword = value;
				this.m_DecryptedPassword = null;
			}
		}

		// Token: 0x17001C1A RID: 7194
		// (get) Token: 0x06006356 RID: 25430 RVA: 0x002EB62C File Offset: 0x002E982C
		internal SecureString Password
		{
			get
			{
				byte[] encryptedPassword = this.EncryptedPassword;
				if (encryptedPassword == null)
				{
					return null;
				}
				SecureString secureString = this.m_DecryptedPassword;
				if (secureString == null)
				{
					secureString = SPCredentialManager.DecryptWithApplicationCredentialKey(encryptedPassword);
					this.m_DecryptedPassword = secureString;
				}
				return secureString;
			}
		}

		// Token: 0x04003B58 RID: 15192
		[Persisted]
		private string m_DomainName;

		// Token: 0x04003B59 RID: 15193
		[Persisted]
		private string m_ShortDomainName;

		// Token: 0x04003B5A RID: 15194
		[Persisted]
		private bool m_IsForest;

		// Token: 0x04003B5B RID: 15195
		[Persisted]
		private string m_LoginName;

		// Token: 0x04003B5C RID: 15196
		[Persisted]
		private byte[] m_EncryptedPassword;

		// Token: 0x04003B5D RID: 15197
		[Persisted]
		private string m_CustomFilter;

		// Token: 0x04003B5E RID: 15198
		private SecureString m_DecryptedPassword;
	}
}
