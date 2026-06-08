using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B3A RID: 6970
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProviderSearchArguments
	{
		// Token: 0x06011569 RID: 71017 RVA: 0x006BF6EF File Offset: 0x006BD8EF
		private SPProviderSearchArguments()
		{
			this.m_ProviderName = string.Empty;
		}

		// Token: 0x0601156A RID: 71018 RVA: 0x006BF702 File Offset: 0x006BD902
		public SPProviderSearchArguments(string providerName)
		{
			if (providerName == null)
			{
				throw new ArgumentNullException("providerName");
			}
			this.m_ProviderName = providerName;
		}

		// Token: 0x0601156B RID: 71019 RVA: 0x006BF71F File Offset: 0x006BD91F
		public SPProviderSearchArguments(string providerName, string hierarchyNodeID)
			: this(providerName)
		{
			if (hierarchyNodeID == null)
			{
				throw new ArgumentNullException("hierarchyNodeID");
			}
			this.m_HierarchyNodeID = hierarchyNodeID;
		}

		// Token: 0x170054A6 RID: 21670
		// (get) Token: 0x0601156C RID: 71020 RVA: 0x006BF73D File Offset: 0x006BD93D
		// (set) Token: 0x0601156D RID: 71021 RVA: 0x006BF745 File Offset: 0x006BD945
		public string ProviderName
		{
			get
			{
				return this.m_ProviderName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProviderName = value;
			}
		}

		// Token: 0x170054A7 RID: 21671
		// (get) Token: 0x0601156E RID: 71022 RVA: 0x006BF75C File Offset: 0x006BD95C
		// (set) Token: 0x0601156F RID: 71023 RVA: 0x006BF764 File Offset: 0x006BD964
		public string HierarchyNodeID
		{
			get
			{
				return this.m_HierarchyNodeID;
			}
			set
			{
				this.m_HierarchyNodeID = value;
			}
		}

		// Token: 0x170054A8 RID: 21672
		// (get) Token: 0x06011570 RID: 71024 RVA: 0x006BF76D File Offset: 0x006BD96D
		// (set) Token: 0x06011571 RID: 71025 RVA: 0x006BF775 File Offset: 0x006BD975
		public int MaxCount
		{
			get
			{
				return this.m_MaxCount;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaxCount = value;
			}
		}

		// Token: 0x0400B739 RID: 46905
		[DataMember]
		private string m_ProviderName;

		// Token: 0x0400B73A RID: 46906
		[DataMember]
		private string m_HierarchyNodeID;

		// Token: 0x0400B73B RID: 46907
		[DataMember]
		private int m_MaxCount;
	}
}
