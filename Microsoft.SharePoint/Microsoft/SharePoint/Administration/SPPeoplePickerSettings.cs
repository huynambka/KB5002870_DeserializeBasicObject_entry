using System;
using System.Collections.ObjectModel;
using System.DirectoryServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200095D RID: 2397
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPeoplePickerSettings : SPAutoSerializingObject
	{
		// Token: 0x17001C1B RID: 7195
		// (get) Token: 0x06006358 RID: 25432 RVA: 0x002EB668 File Offset: 0x002E9868
		public Collection<SPPeoplePickerSearchActiveDirectoryDomain> SearchActiveDirectoryDomains
		{
			get
			{
				Collection<SPPeoplePickerSearchActiveDirectoryDomain> collection = this.m_SearchActiveDirectoryDomains;
				if (collection == null)
				{
					collection = new Collection<SPPeoplePickerSearchActiveDirectoryDomain>();
					this.m_SearchActiveDirectoryDomains = collection;
				}
				return collection;
			}
		}

		// Token: 0x17001C1C RID: 7196
		// (get) Token: 0x06006359 RID: 25433 RVA: 0x002EB68D File Offset: 0x002E988D
		// (set) Token: 0x0600635A RID: 25434 RVA: 0x002EB695 File Offset: 0x002E9895
		public string ActiveDirectoryCustomQuery
		{
			get
			{
				return this.m_ActiveDirectoryCustomQuery;
			}
			set
			{
				this.m_ActiveDirectoryCustomQuery = value;
			}
		}

		// Token: 0x17001C1D RID: 7197
		// (get) Token: 0x0600635B RID: 25435 RVA: 0x002EB69E File Offset: 0x002E989E
		// (set) Token: 0x0600635C RID: 25436 RVA: 0x002EB6A6 File Offset: 0x002E98A6
		public string ActiveDirectoryCustomFilter
		{
			get
			{
				return this.m_ActiveDirectoryCustomFilter;
			}
			set
			{
				this.m_ActiveDirectoryCustomFilter = value;
			}
		}

		// Token: 0x17001C1E RID: 7198
		// (get) Token: 0x0600635D RID: 25437 RVA: 0x002EB6AF File Offset: 0x002E98AF
		// (set) Token: 0x0600635E RID: 25438 RVA: 0x002EB6B7 File Offset: 0x002E98B7
		public bool OnlySearchWithinSiteCollection
		{
			get
			{
				return this.m_OnlySearchWithinSiteCollection;
			}
			set
			{
				this.m_OnlySearchWithinSiteCollection = value;
			}
		}

		// Token: 0x17001C1F RID: 7199
		// (get) Token: 0x0600635F RID: 25439 RVA: 0x002EB6C0 File Offset: 0x002E98C0
		// (set) Token: 0x06006360 RID: 25440 RVA: 0x002EB6C8 File Offset: 0x002E98C8
		public bool PeopleEditorOnlyResolveWithinSiteCollection
		{
			get
			{
				return this.m_PeopleEditorOnlyResolveWithinSiteCollection;
			}
			set
			{
				this.m_PeopleEditorOnlyResolveWithinSiteCollection = value;
			}
		}

		// Token: 0x17001C20 RID: 7200
		// (get) Token: 0x06006361 RID: 25441 RVA: 0x002EB6D4 File Offset: 0x002E98D4
		public Collection<string> DistributionListSearchDomains
		{
			get
			{
				Collection<string> collection = this.m_DistributionListSearchDomains;
				if (collection == null)
				{
					collection = new Collection<string>();
					this.m_DistributionListSearchDomains = collection;
				}
				return collection;
			}
		}

		// Token: 0x17001C21 RID: 7201
		// (get) Token: 0x06006362 RID: 25442 RVA: 0x002EB6F9 File Offset: 0x002E98F9
		// (set) Token: 0x06006363 RID: 25443 RVA: 0x002EB708 File Offset: 0x002E9908
		public TimeSpan ActiveDirectorySearchTimeout
		{
			get
			{
				return new TimeSpan(0, 0, this.m_ActiveDirectorySearchTimeout);
			}
			set
			{
				this.m_ActiveDirectorySearchTimeout = (int)value.TotalSeconds;
			}
		}

		// Token: 0x17001C22 RID: 7202
		// (get) Token: 0x06006364 RID: 25444 RVA: 0x002EB718 File Offset: 0x002E9918
		// (set) Token: 0x06006365 RID: 25445 RVA: 0x002EB720 File Offset: 0x002E9920
		public bool NoWindowsAccountsForNonWindowsAuthenticationMode
		{
			get
			{
				return this.m_NoWindowsAccountsForNonWindowsAuthenticationMode;
			}
			set
			{
				this.m_NoWindowsAccountsForNonWindowsAuthenticationMode = value;
			}
		}

		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x06006366 RID: 25446 RVA: 0x002EB72C File Offset: 0x002E992C
		public Collection<string> ServiceAccountDirectoryPaths
		{
			get
			{
				Collection<string> collection = this.m_ServiceAccountDirectoryPaths;
				if (collection == null)
				{
					collection = new Collection<string>();
					this.m_ServiceAccountDirectoryPaths = collection;
				}
				return collection;
			}
		}

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x06006367 RID: 25447 RVA: 0x002EB751 File Offset: 0x002E9951
		// (set) Token: 0x06006368 RID: 25448 RVA: 0x002EB759 File Offset: 0x002E9959
		public ReferralChasingOption ReferralChasingOption
		{
			get
			{
				return this.m_ReferralChasingOption;
			}
			set
			{
				this.m_ReferralChasingOption = value;
			}
		}

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x06006369 RID: 25449 RVA: 0x002EB762 File Offset: 0x002E9962
		// (set) Token: 0x0600636A RID: 25450 RVA: 0x002EB76A File Offset: 0x002E996A
		public bool ActiveDirectoryRestrictIsolatedNameLevel
		{
			get
			{
				return this.m_ActiveDirectoryRestrictIsolatedLevel;
			}
			set
			{
				this.m_ActiveDirectoryRestrictIsolatedLevel = value;
			}
		}

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x0600636B RID: 25451 RVA: 0x002EB773 File Offset: 0x002E9973
		// (set) Token: 0x0600636C RID: 25452 RVA: 0x002EB77B File Offset: 0x002E997B
		public bool AllowLocalAccount
		{
			get
			{
				return this.m_AllowLocalAccount;
			}
			set
			{
				this.m_AllowLocalAccount = value;
			}
		}

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x0600636D RID: 25453 RVA: 0x002EB784 File Offset: 0x002E9984
		// (set) Token: 0x0600636E RID: 25454 RVA: 0x002EB78C File Offset: 0x002E998C
		public bool NoUpnResolveWhenResolvingEmailAddress
		{
			get
			{
				return this.m_NoUpnResolveWhenResolvingEmailAddress;
			}
			set
			{
				this.m_NoUpnResolveWhenResolvingEmailAddress = value;
			}
		}

		// Token: 0x04003B5F RID: 15199
		[Persisted]
		private Collection<SPPeoplePickerSearchActiveDirectoryDomain> m_SearchActiveDirectoryDomains;

		// Token: 0x04003B60 RID: 15200
		[Persisted]
		private string m_ActiveDirectoryCustomQuery;

		// Token: 0x04003B61 RID: 15201
		[Persisted]
		private string m_ActiveDirectoryCustomFilter;

		// Token: 0x04003B62 RID: 15202
		[Persisted]
		private bool m_OnlySearchWithinSiteCollection;

		// Token: 0x04003B63 RID: 15203
		[Persisted]
		private bool m_PeopleEditorOnlyResolveWithinSiteCollection;

		// Token: 0x04003B64 RID: 15204
		[Persisted]
		private bool m_NoWindowsAccountsForNonWindowsAuthenticationMode = true;

		// Token: 0x04003B65 RID: 15205
		[Persisted]
		private Collection<string> m_DistributionListSearchDomains;

		// Token: 0x04003B66 RID: 15206
		[Persisted]
		private Collection<string> m_ServiceAccountDirectoryPaths;

		// Token: 0x04003B67 RID: 15207
		[Persisted]
		private int m_ActiveDirectorySearchTimeout = SPUserUtility.DefaultActiveDirectorySearchTimeout;

		// Token: 0x04003B68 RID: 15208
		[Persisted]
		private ReferralChasingOption m_ReferralChasingOption;

		// Token: 0x04003B69 RID: 15209
		[Persisted]
		private bool m_ActiveDirectoryRestrictIsolatedLevel;

		// Token: 0x04003B6A RID: 15210
		[Persisted]
		private bool m_AllowLocalAccount = true;

		// Token: 0x04003B6B RID: 15211
		[Persisted]
		private bool m_NoUpnResolveWhenResolvingEmailAddress;
	}
}
