using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200211D RID: 8477
	internal class SPActiveDirectoryPrincipalResolver : SPPrincipalResolver
	{
		// Token: 0x06014CA6 RID: 85158 RVA: 0x00803405 File Offset: 0x00801605
		public SPActiveDirectoryPrincipalResolver(SPActiveDirectoryDomain globalCatalog, string customSearchQuery, string customSearchFilter, TimeSpan searchTimeout, bool bSearchDistributionList, bool bIncludeUpnInOperations)
		{
			this.m_domain = globalCatalog;
			this.m_customSearchQuery = customSearchQuery;
			this.m_customSearchFilter = customSearchFilter;
			this.m_searchTimeout = searchTimeout;
			this.m_bSearchDistributionList = bSearchDistributionList;
			this.m_bIncludeUpnInOperations = bIncludeUpnInOperations;
		}

		// Token: 0x170063CE RID: 25550
		// (get) Token: 0x06014CA7 RID: 85159 RVA: 0x0080343C File Offset: 0x0080163C
		public override string Information
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "SPActiveDirectoryPrincipalResolver, DomainName: '{0}', DomainIsForest: '{1}', DomainLoginName: '{2}', CustomSearchQuery: '{3}', CustomSearchFilter: '{4}', Timeout: '{5}', IncludeDistributionList: '{6}'", new object[]
				{
					(this.m_domain == null) ? string.Empty : this.m_domain.Name,
					this.m_domain != null && this.m_domain.IsForest,
					(this.m_domain == null) ? string.Empty : this.m_domain.LoginName,
					this.m_customSearchQuery ?? string.Empty,
					this.m_customSearchFilter ?? string.Empty,
					this.m_searchTimeout,
					this.m_bSearchDistributionList
				});
			}
		}

		// Token: 0x170063CF RID: 25551
		// (get) Token: 0x06014CA8 RID: 85160 RVA: 0x008034FA File Offset: 0x008016FA
		public SPActiveDirectoryDomain Domain
		{
			get
			{
				return this.m_domain;
			}
		}

		// Token: 0x170063D0 RID: 25552
		// (get) Token: 0x06014CA9 RID: 85161 RVA: 0x00803502 File Offset: 0x00801702
		public TimeSpan SearchTimeout
		{
			get
			{
				return this.m_searchTimeout;
			}
		}

		// Token: 0x06014CAA RID: 85162 RVA: 0x0080350A File Offset: 0x0080170A
		public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
		{
			return (sources & SPPrincipalSource.Windows) != SPPrincipalSource.None && (scopes & (SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup)) != SPPrincipalType.None;
		}

		// Token: 0x06014CAB RID: 85163 RVA: 0x00803519 File Offset: 0x00801719
		public override SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer)
		{
			if (!this.SupportsPrincipal(scopes, sources))
			{
				return null;
			}
			return SPUserUtility.ResolveAgainstAD(input, inputIsEmailOnly, this.m_bIncludeUpnInOperations, this.Domain, scopes, usersContainer, this.SearchTimeout, this.m_customSearchFilter);
		}

		// Token: 0x06014CAC RID: 85164 RVA: 0x0080354C File Offset: 0x0080174C
		public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
		{
			reachMaxCount = false;
			if (!this.m_bSearchDistributionList)
			{
				scopes &= ~SPPrincipalType.DistributionList;
			}
			new List<SPPrincipalInfo>();
			if (!this.SupportsPrincipal(scopes, sources))
			{
				return new List<SPPrincipalInfo>();
			}
			string text = this.m_customSearchQuery;
			if (text == null)
			{
				text = string.Empty;
			}
			return SPUserUtility.SearchAgainstAD(input, this.m_bIncludeUpnInOperations, this.Domain, scopes, usersContainer, maxCount, text, this.m_customSearchFilter, this.SearchTimeout, out reachMaxCount);
		}

		// Token: 0x0400D865 RID: 55397
		private SPActiveDirectoryDomain m_domain;

		// Token: 0x0400D866 RID: 55398
		private string m_customSearchQuery;

		// Token: 0x0400D867 RID: 55399
		private string m_customSearchFilter;

		// Token: 0x0400D868 RID: 55400
		private bool m_bSearchDistributionList;

		// Token: 0x0400D869 RID: 55401
		private bool m_bIncludeUpnInOperations;

		// Token: 0x0400D86A RID: 55402
		private TimeSpan m_searchTimeout;
	}
}
