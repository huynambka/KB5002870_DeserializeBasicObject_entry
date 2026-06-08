using System;
using System.Collections;
using System.ComponentModel;
using System.DirectoryServices;
using System.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200211B RID: 8475
	internal class SPActiveDirectoryDomain
	{
		// Token: 0x06014C9B RID: 85147 RVA: 0x0080325E File Offset: 0x0080145E
		public SPActiveDirectoryDomain()
		{
		}

		// Token: 0x06014C9C RID: 85148 RVA: 0x00803266 File Offset: 0x00801466
		public SPActiveDirectoryDomain(string name, bool isForest, string loginName, SecureString password)
		{
			this.m_name = name;
			this.m_isForest = isForest;
			this.m_loginName = loginName;
			this.m_password = password;
		}

		// Token: 0x06014C9D RID: 85149 RVA: 0x0080328B File Offset: 0x0080148B
		public SPActiveDirectoryDomain(SPPeoplePickerSearchActiveDirectoryDomain peoplePickerDomain)
		{
			this.m_name = peoplePickerDomain.DomainName;
			this.m_isForest = peoplePickerDomain.IsForest;
			this.m_loginName = peoplePickerDomain.LoginName;
			this.m_password = peoplePickerDomain.Password;
		}

		// Token: 0x170063C9 RID: 25545
		// (get) Token: 0x06014C9E RID: 85150 RVA: 0x008032C3 File Offset: 0x008014C3
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170063CA RID: 25546
		// (get) Token: 0x06014C9F RID: 85151 RVA: 0x008032CB File Offset: 0x008014CB
		public bool IsForest
		{
			get
			{
				return this.m_isForest;
			}
		}

		// Token: 0x170063CB RID: 25547
		// (get) Token: 0x06014CA0 RID: 85152 RVA: 0x008032D3 File Offset: 0x008014D3
		public string LoginName
		{
			get
			{
				return this.m_loginName;
			}
		}

		// Token: 0x170063CC RID: 25548
		// (get) Token: 0x06014CA1 RID: 85153 RVA: 0x008032DB File Offset: 0x008014DB
		public SecureString Password
		{
			get
			{
				return this.m_password;
			}
		}

		// Token: 0x06014CA2 RID: 85154 RVA: 0x008032E4 File Offset: 0x008014E4
		public virtual DirectorySearcher GetDirectorySearcher()
		{
			DirectoryEntry directoryEntry;
			if (string.IsNullOrEmpty(this.Name))
			{
				string text = "GC:";
				directoryEntry = new DirectoryEntry(text);
				IEnumerator enumerator = directoryEntry.Children.GetEnumerator();
				if (!enumerator.MoveNext())
				{
					throw new Win32Exception(8217);
				}
				directoryEntry = (DirectoryEntry)enumerator.Current;
			}
			else
			{
				string text;
				if (this.IsForest)
				{
					text = "GC://" + this.Name;
				}
				else
				{
					text = "LDAP://" + this.Name;
				}
				directoryEntry = new DirectoryEntry(text);
				if (!string.IsNullOrEmpty(this.LoginName) && this.Password != null)
				{
					directoryEntry.Username = this.LoginName;
					directoryEntry.Password = SPSecureString.ToString(this.Password);
				}
			}
			return new DirectorySearcher(directoryEntry)
			{
				ReferralChasing = ReferralChasingOption.None
			};
		}

		// Token: 0x0400D85F RID: 55391
		private bool m_isForest;

		// Token: 0x0400D860 RID: 55392
		private string m_name;

		// Token: 0x0400D861 RID: 55393
		private string m_loginName;

		// Token: 0x0400D862 RID: 55394
		private SecureString m_password;
	}
}
