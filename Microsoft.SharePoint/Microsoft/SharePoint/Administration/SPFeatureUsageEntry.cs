using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BBF RID: 3007
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007F58 RID: 32600 RVA: 0x0039E459 File Offset: 0x0039C659
		internal SPFeatureUsageEntry()
		{
		}

		// Token: 0x06007F59 RID: 32601 RVA: 0x0039E461 File Offset: 0x0039C661
		internal SPFeatureUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<Guid>("FeatureId", out this.m_FeatureId);
			info.TryGetValue<string>("SiteUrl", out this.m_SiteUrl);
			info.TryGetValue<string>("FeatureName", out this.m_FeatureName);
		}

		// Token: 0x06007F5A RID: 32602 RVA: 0x0039E4A0 File Offset: 0x0039C6A0
		public SPFeatureUsageEntry(object[] value)
			: base(value)
		{
			this.m_FeatureId = (Guid)value[SPUsageEntry.CommonColumnCount];
			this.m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_FeatureName = (string)value[SPUsageEntry.CommonColumnCount + 2];
		}

		// Token: 0x1700252A RID: 9514
		// (get) Token: 0x06007F5B RID: 32603 RVA: 0x0039E4EE File Offset: 0x0039C6EE
		public override Type ParentType
		{
			get
			{
				return typeof(SPFeatureUsageDefinition);
			}
		}

		// Token: 0x1700252B RID: 9515
		// (get) Token: 0x06007F5C RID: 32604 RVA: 0x0039E4FA File Offset: 0x0039C6FA
		// (set) Token: 0x06007F5D RID: 32605 RVA: 0x0039E502 File Offset: 0x0039C702
		public Guid FeatureId
		{
			get
			{
				return this.m_FeatureId;
			}
			set
			{
				this.m_FeatureId = value;
			}
		}

		// Token: 0x1700252C RID: 9516
		// (get) Token: 0x06007F5E RID: 32606 RVA: 0x0039E50B File Offset: 0x0039C70B
		// (set) Token: 0x06007F5F RID: 32607 RVA: 0x0039E513 File Offset: 0x0039C713
		public string FeatureName
		{
			get
			{
				return this.m_FeatureName;
			}
			set
			{
				this.m_FeatureName = value;
			}
		}

		// Token: 0x1700252D RID: 9517
		// (get) Token: 0x06007F60 RID: 32608 RVA: 0x0039E51C File Offset: 0x0039C71C
		// (set) Token: 0x06007F61 RID: 32609 RVA: 0x0039E524 File Offset: 0x0039C724
		public string SiteUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
			set
			{
				this.m_SiteUrl = value;
			}
		}

		// Token: 0x06007F62 RID: 32610 RVA: 0x0039E52D File Offset: 0x0039C72D
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("FeatureId", this.m_FeatureId);
			info.AddValue("SiteUrl", this.m_SiteUrl);
			info.AddValue("FeatureName", this.m_FeatureName);
		}

		// Token: 0x040047F7 RID: 18423
		private Guid m_FeatureId;

		// Token: 0x040047F8 RID: 18424
		private string m_SiteUrl;

		// Token: 0x040047F9 RID: 18425
		private string m_FeatureName;
	}
}
