using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000939 RID: 2361
	[Guid("F136C998-E403-4F41-903C-40577CE12C09")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFarmManagedAccountCollection : ICollection<SPManagedAccount>, IEnumerable<SPManagedAccount>, IEnumerable
	{
		// Token: 0x06006226 RID: 25126 RVA: 0x002E440B File Offset: 0x002E260B
		public SPFarmManagedAccountCollection(SPFarm farm)
		{
			this.m_Accounts = new SPPersistedTypeCollection<SPManagedAccount>(farm);
			this.m_Farm = farm;
		}

		// Token: 0x06006227 RID: 25127 RVA: 0x002E4426 File Offset: 0x002E2626
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Add(SPManagedAccount acct)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06006228 RID: 25128 RVA: 0x002E442D File Offset: 0x002E262D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Clear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06006229 RID: 25129 RVA: 0x002E4434 File Offset: 0x002E2634
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Contains(SPManagedAccount acct)
		{
			if (null == acct)
			{
				throw new ArgumentNullException("acct");
			}
			return null != this[acct.Username];
		}

		// Token: 0x0600622A RID: 25130 RVA: 0x002E445C File Offset: 0x002E265C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(SPManagedAccount[] array, int arrayIndex)
		{
			checked
			{
				foreach (SPManagedAccount spmanagedAccount in this)
				{
					array[arrayIndex] = spmanagedAccount;
					arrayIndex++;
				}
			}
		}

		// Token: 0x17001BBC RID: 7100
		// (get) Token: 0x0600622B RID: 25131 RVA: 0x002E44A8 File Offset: 0x002E26A8
		public int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				int num = 0;
				foreach (SPManagedAccount spmanagedAccount in this)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x17001BBD RID: 7101
		// (get) Token: 0x0600622C RID: 25132 RVA: 0x002E44F0 File Offset: 0x002E26F0
		public bool IsReadOnly
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x0600622D RID: 25133 RVA: 0x002E44F3 File Offset: 0x002E26F3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Remove(SPManagedAccount acct)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600622E RID: 25134 RVA: 0x002E44FA File Offset: 0x002E26FA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPManagedAccount> GetEnumerator()
		{
			return this.m_Accounts.GetEnumerator();
		}

		// Token: 0x0600622F RID: 25135 RVA: 0x002E4507 File Offset: 0x002E2707
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17001BBE RID: 7102
		public SPManagedAccount this[string username]
		{
			get
			{
				SecurityIdentifier securityIdentifier = SPUserUtility.AccountNameToSid(username);
				return this[securityIdentifier];
			}
		}

		// Token: 0x17001BBF RID: 7103
		internal SPManagedAccount this[SecurityIdentifier sid]
		{
			get
			{
				if (null == sid)
				{
					return null;
				}
				SPManagedAccount spmanagedAccount = null;
				foreach (SPManagedAccount spmanagedAccount2 in this)
				{
					if (!(null == spmanagedAccount2) && sid.CompareTo(spmanagedAccount2.Sid) == 0)
					{
						spmanagedAccount = spmanagedAccount2;
						break;
					}
				}
				return spmanagedAccount;
			}
		}

		// Token: 0x06006232 RID: 25138 RVA: 0x002E4598 File Offset: 0x002E2798
		internal SPManagedAccount FindOrCreateAccount(SecurityIdentifier sid, out bool alreadyExists)
		{
			alreadyExists = true;
			SPManagedAccount spmanagedAccount = this[sid];
			if (null != spmanagedAccount)
			{
				return spmanagedAccount;
			}
			alreadyExists = false;
			string text = "managed-account-" + sid.ToString();
			return new SPManagedAccount(text, this.m_Farm)
			{
				Sid = sid
			};
		}

		// Token: 0x06006233 RID: 25139 RVA: 0x002E45E4 File Offset: 0x002E27E4
		internal SPManagedAccount FindOrCreateAccount(SecurityIdentifier sid)
		{
			bool flag;
			return this.FindOrCreateAccount(sid, out flag);
		}

		// Token: 0x06006234 RID: 25140 RVA: 0x002E45FC File Offset: 0x002E27FC
		internal SPManagedAccount FindOrCreateAccount(string username, out bool alreadyExists)
		{
			SecurityIdentifier securityIdentifier = SPUserUtility.AccountNameToSid(username);
			return this.FindOrCreateAccount(securityIdentifier, out alreadyExists);
		}

		// Token: 0x06006235 RID: 25141 RVA: 0x002E4618 File Offset: 0x002E2818
		public SPManagedAccount FindOrCreateAccount(string username)
		{
			bool flag;
			return this.FindOrCreateAccount(username, out flag);
		}

		// Token: 0x04003A90 RID: 14992
		private SPPersistedTypeCollection<SPManagedAccount> m_Accounts;

		// Token: 0x04003A91 RID: 14993
		private SPFarm m_Farm;
	}
}
