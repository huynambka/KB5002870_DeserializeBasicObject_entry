using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000763 RID: 1891
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPBandwidthUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600496D RID: 18797 RVA: 0x0023F781 File Offset: 0x0023D981
		internal SPBandwidthUsageEntry()
		{
		}

		// Token: 0x0600496E RID: 18798 RVA: 0x0023F78C File Offset: 0x0023D98C
		internal SPBandwidthUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<int>("ComponentId", out this.m_ComponentId);
			info.TryGetValue<Guid>("ProductId", out this.m_ProductId);
			info.TryGetValue<string>("RequestUrl", out this.m_RequestUrl);
			info.TryGetValue<int>("AccessType", out this.m_AccessType);
			info.TryGetValue<int>("RequestContentLen", out this.m_RequestContentLen);
			info.TryGetValue<int>("ResponseContentLen", out this.m_ResponseContentLen);
			info.TryGetValue<int>("Result", out this.m_Result);
			info.TryGetValue<long?>("Latency", out this.m_Latency);
		}

		// Token: 0x0600496F RID: 18799 RVA: 0x0023F830 File Offset: 0x0023DA30
		public SPBandwidthUsageEntry(object[] value)
			: base(value)
		{
			this.Initialize((int)value[SPUsageEntry.CommonColumnCount], (Guid)value[SPUsageEntry.CommonColumnCount + 1], (string)value[SPUsageEntry.CommonColumnCount + 2], (int)value[SPUsageEntry.CommonColumnCount + 3], (int)value[SPUsageEntry.CommonColumnCount + 4], (int)value[SPUsageEntry.CommonColumnCount + 5], (int)value[SPUsageEntry.CommonColumnCount + 6], (long?)value[SPUsageEntry.CommonColumnCount + 7]);
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x0023F8B8 File Offset: 0x0023DAB8
		public SPBandwidthUsageEntry(int componentId, Guid productId, string url, int accessType, int requestContentLen, int responseContentLen, int result, long? latency)
		{
			this.Initialize(componentId, productId, url, accessType, requestContentLen, responseContentLen, result, latency);
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x0023F8DE File Offset: 0x0023DADE
		private void Initialize(int componentId, Guid productId, string url, int accessType, int requestContentLen, int responseContentLen, int result, long? latency)
		{
			this.m_ComponentId = componentId;
			this.m_ProductId = productId;
			this.m_RequestUrl = url;
			this.m_AccessType = accessType;
			this.m_RequestContentLen = requestContentLen;
			this.m_ResponseContentLen = responseContentLen;
			this.m_Result = result;
			this.m_Latency = latency;
		}

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06004972 RID: 18802 RVA: 0x0023F91D File Offset: 0x0023DB1D
		public override Type ParentType
		{
			get
			{
				return typeof(SPBandwidthUsageDefinition);
			}
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06004973 RID: 18803 RVA: 0x0023F929 File Offset: 0x0023DB29
		// (set) Token: 0x06004974 RID: 18804 RVA: 0x0023F931 File Offset: 0x0023DB31
		public int ComponentId
		{
			get
			{
				return this.m_ComponentId;
			}
			set
			{
				this.m_ComponentId = value;
			}
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x06004975 RID: 18805 RVA: 0x0023F93A File Offset: 0x0023DB3A
		// (set) Token: 0x06004976 RID: 18806 RVA: 0x0023F942 File Offset: 0x0023DB42
		public Guid ProductId
		{
			get
			{
				return this.m_ProductId;
			}
			set
			{
				this.m_ProductId = value;
			}
		}

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06004977 RID: 18807 RVA: 0x0023F94B File Offset: 0x0023DB4B
		// (set) Token: 0x06004978 RID: 18808 RVA: 0x0023F953 File Offset: 0x0023DB53
		public string RequestUrl
		{
			get
			{
				return this.m_RequestUrl;
			}
			set
			{
				this.m_RequestUrl = value;
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06004979 RID: 18809 RVA: 0x0023F95C File Offset: 0x0023DB5C
		// (set) Token: 0x0600497A RID: 18810 RVA: 0x0023F964 File Offset: 0x0023DB64
		public int AccessType
		{
			get
			{
				return this.m_AccessType;
			}
			set
			{
				this.m_AccessType = value;
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x0600497B RID: 18811 RVA: 0x0023F96D File Offset: 0x0023DB6D
		// (set) Token: 0x0600497C RID: 18812 RVA: 0x0023F975 File Offset: 0x0023DB75
		public int RequestContentLen
		{
			get
			{
				return this.m_RequestContentLen;
			}
			set
			{
				this.m_RequestContentLen = value;
			}
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x0600497D RID: 18813 RVA: 0x0023F97E File Offset: 0x0023DB7E
		// (set) Token: 0x0600497E RID: 18814 RVA: 0x0023F986 File Offset: 0x0023DB86
		public int ResponseContentLen
		{
			get
			{
				return this.m_ResponseContentLen;
			}
			set
			{
				this.m_ResponseContentLen = value;
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x0600497F RID: 18815 RVA: 0x0023F98F File Offset: 0x0023DB8F
		// (set) Token: 0x06004980 RID: 18816 RVA: 0x0023F997 File Offset: 0x0023DB97
		public int Result
		{
			get
			{
				return this.m_Result;
			}
			set
			{
				this.m_Result = value;
			}
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06004981 RID: 18817 RVA: 0x0023F9A0 File Offset: 0x0023DBA0
		// (set) Token: 0x06004982 RID: 18818 RVA: 0x0023F9A8 File Offset: 0x0023DBA8
		public long? Latency
		{
			get
			{
				return this.m_Latency;
			}
			set
			{
				this.m_Latency = value;
			}
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x0023F9B4 File Offset: 0x0023DBB4
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			base.GetBaseObjectData(info);
			info.AddValue("ComponentId", this.m_ComponentId);
			info.AddValue("ProductId", this.m_ProductId);
			info.AddValue("RequestUrl", this.m_RequestUrl);
			info.AddValue("AccessType", this.m_AccessType);
			info.AddValue("RequestContentLen", this.m_RequestContentLen);
			info.AddValue("ResponseContentLen", this.m_ResponseContentLen);
			info.AddValue("Result", this.m_Result);
			info.AddValue("Latency", this.m_Latency);
		}

		// Token: 0x04002DE1 RID: 11745
		private int m_ComponentId;

		// Token: 0x04002DE2 RID: 11746
		private Guid m_ProductId;

		// Token: 0x04002DE3 RID: 11747
		private string m_RequestUrl;

		// Token: 0x04002DE4 RID: 11748
		private int m_AccessType;

		// Token: 0x04002DE5 RID: 11749
		private int m_RequestContentLen;

		// Token: 0x04002DE6 RID: 11750
		private int m_ResponseContentLen;

		// Token: 0x04002DE7 RID: 11751
		private int m_Result;

		// Token: 0x04002DE8 RID: 11752
		private long? m_Latency;
	}
}
