using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E1 RID: 5345
	[ClientCallableType(Name = "ChangeLogItemQuery", ValueObject = true, ServerTypeId = "820ED5A1-95F7-493B-88FA-266E9DB920AF")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeLogItemQuery
	{
		// Token: 0x1700423A RID: 16954
		// (get) Token: 0x0600D822 RID: 55330 RVA: 0x00552373 File Offset: 0x00550573
		// (set) Token: 0x0600D823 RID: 55331 RVA: 0x0055237B File Offset: 0x0055057B
		[ClientCallable]
		public string ViewName
		{
			get
			{
				return this.m_viewName;
			}
			set
			{
				this.m_viewName = value;
			}
		}

		// Token: 0x1700423B RID: 16955
		// (get) Token: 0x0600D824 RID: 55332 RVA: 0x00552384 File Offset: 0x00550584
		// (set) Token: 0x0600D825 RID: 55333 RVA: 0x0055238C File Offset: 0x0055058C
		[ClientCallable]
		public string Query
		{
			get
			{
				return this.m_query;
			}
			set
			{
				this.m_query = value;
			}
		}

		// Token: 0x1700423C RID: 16956
		// (get) Token: 0x0600D826 RID: 55334 RVA: 0x00552395 File Offset: 0x00550595
		// (set) Token: 0x0600D827 RID: 55335 RVA: 0x0055239D File Offset: 0x0055059D
		[ClientCallable]
		public string QueryOptions
		{
			get
			{
				return this.m_queryOptions;
			}
			set
			{
				this.m_queryOptions = value;
			}
		}

		// Token: 0x1700423D RID: 16957
		// (get) Token: 0x0600D828 RID: 55336 RVA: 0x005523A6 File Offset: 0x005505A6
		// (set) Token: 0x0600D829 RID: 55337 RVA: 0x005523AE File Offset: 0x005505AE
		[ClientCallable]
		public string ChangeToken
		{
			get
			{
				return this.m_changeToken;
			}
			set
			{
				this.m_changeToken = value;
			}
		}

		// Token: 0x1700423E RID: 16958
		// (get) Token: 0x0600D82A RID: 55338 RVA: 0x005523B7 File Offset: 0x005505B7
		// (set) Token: 0x0600D82B RID: 55339 RVA: 0x005523BF File Offset: 0x005505BF
		[ClientCallable]
		public string Contains
		{
			get
			{
				return this.m_contains;
			}
			set
			{
				this.m_contains = value;
			}
		}

		// Token: 0x1700423F RID: 16959
		// (get) Token: 0x0600D82C RID: 55340 RVA: 0x005523C8 File Offset: 0x005505C8
		// (set) Token: 0x0600D82D RID: 55341 RVA: 0x005523D0 File Offset: 0x005505D0
		[ClientCallable]
		public string RowLimit
		{
			get
			{
				return this.m_rowLimit;
			}
			set
			{
				this.m_rowLimit = value;
			}
		}

		// Token: 0x17004240 RID: 16960
		// (get) Token: 0x0600D82E RID: 55342 RVA: 0x005523D9 File Offset: 0x005505D9
		// (set) Token: 0x0600D82F RID: 55343 RVA: 0x005523E1 File Offset: 0x005505E1
		[ClientCallable]
		public string ViewFields
		{
			get
			{
				return this.m_viewFields;
			}
			set
			{
				this.m_viewFields = value;
			}
		}

		// Token: 0x04008913 RID: 35091
		private string m_viewName;

		// Token: 0x04008914 RID: 35092
		private string m_query;

		// Token: 0x04008915 RID: 35093
		private string m_queryOptions;

		// Token: 0x04008916 RID: 35094
		private string m_changeToken;

		// Token: 0x04008917 RID: 35095
		private string m_contains;

		// Token: 0x04008918 RID: 35096
		private string m_rowLimit;

		// Token: 0x04008919 RID: 35097
		private string m_viewFields;
	}
}
