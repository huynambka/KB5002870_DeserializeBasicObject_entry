using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BCB RID: 3019
	[Obsolete("Query click through collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPClickthroughUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008028 RID: 32808 RVA: 0x003A0D2B File Offset: 0x0039EF2B
		public SPClickthroughUsageEntry()
		{
		}

		// Token: 0x06008029 RID: 32809 RVA: 0x003A0D34 File Offset: 0x0039EF34
		internal SPClickthroughUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<string>("browserSessionId", out this.m_BrowserSessionId);
			info.TryGetValue<string>("clickedAssetId", out this.m_ClickedAssetId);
			info.TryGetValue<string>("clickedAssetContentType", out this.m_ClickedAssetContentType);
			info.TryGetValue<Guid?>("clickedAssetWebId", out this.m_ClickedAssetWebId);
			info.TryGetValue<DateTime>("clickTime", out this.m_ClickTime);
			info.TryGetValue<string>("clickedTitle", out this.m_ClickedTitle);
			info.TryGetValue<string>("clickType", out this.m_ClickType);
			info.TryGetValue<object>("customData", out this.m_CustomData);
			info.TryGetValue<bool?>("isBestBetResult", out this.m_IsBestBetResult);
			info.TryGetValue<string>("origin", out this.m_Origin);
			info.TryGetValue<Guid?>("originWebId", out this.m_OriginWebId);
			info.TryGetValue<Guid?>("queryId", out this.m_QueryId);
			info.TryGetValue<long?>("resultPosition", out this.m_ResultPosition);
			info.TryGetValue<byte?>("sampleRate", out this.m_SampleRate);
			info.TryGetValue<Guid>("siteId", out this.m_SiteId);
			info.TryGetValue<string>("userDepartment", out this.m_UserDepartment);
			info.TryGetValue<string>("userId", out this.m_UserId);
			info.TryGetValue<string>("userTitle", out this.m_UserTitle);
		}

		// Token: 0x0600802A RID: 32810 RVA: 0x003A0E8C File Offset: 0x0039F08C
		public SPClickthroughUsageEntry(object[] value)
			: base(value)
		{
			this.m_BrowserSessionId = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_ClickedAssetId = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_ClickedAssetContentType = (string)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ClickedAssetWebId = (Guid?)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_ClickTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_ClickedTitle = (string)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_ClickType = (string)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_CustomData = value[SPUsageEntry.CommonColumnCount + 7];
			this.m_IsBestBetResult = (bool?)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_Origin = (string)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_OriginWebId = (Guid?)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_QueryId = (Guid?)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_ResultPosition = (long?)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_SampleRate = (byte?)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_UserDepartment = (string)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_UserId = (string)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_UserTitle = (string)value[SPUsageEntry.CommonColumnCount + 17];
		}

		// Token: 0x17002588 RID: 9608
		// (get) Token: 0x0600802B RID: 32811 RVA: 0x003A100A File Offset: 0x0039F20A
		public override Type ParentType
		{
			get
			{
				return typeof(SPClickthroughUsageDefinition);
			}
		}

		// Token: 0x17002589 RID: 9609
		// (get) Token: 0x0600802C RID: 32812 RVA: 0x003A1016 File Offset: 0x0039F216
		// (set) Token: 0x0600802D RID: 32813 RVA: 0x003A101E File Offset: 0x0039F21E
		public string BrowserSessionId
		{
			get
			{
				return this.m_BrowserSessionId;
			}
			set
			{
				this.m_BrowserSessionId = value;
			}
		}

		// Token: 0x1700258A RID: 9610
		// (get) Token: 0x0600802E RID: 32814 RVA: 0x003A1027 File Offset: 0x0039F227
		// (set) Token: 0x0600802F RID: 32815 RVA: 0x003A102F File Offset: 0x0039F22F
		public string ClickedAssetId
		{
			get
			{
				return this.m_ClickedAssetId;
			}
			set
			{
				this.m_ClickedAssetId = value;
			}
		}

		// Token: 0x1700258B RID: 9611
		// (get) Token: 0x06008030 RID: 32816 RVA: 0x003A1038 File Offset: 0x0039F238
		// (set) Token: 0x06008031 RID: 32817 RVA: 0x003A1040 File Offset: 0x0039F240
		public string ClickedAssetContentType
		{
			get
			{
				return this.m_ClickedAssetContentType;
			}
			set
			{
				this.m_ClickedAssetContentType = value;
			}
		}

		// Token: 0x1700258C RID: 9612
		// (get) Token: 0x06008032 RID: 32818 RVA: 0x003A1049 File Offset: 0x0039F249
		// (set) Token: 0x06008033 RID: 32819 RVA: 0x003A1051 File Offset: 0x0039F251
		public Guid? ClickedAssetWebId
		{
			get
			{
				return this.m_ClickedAssetWebId;
			}
			set
			{
				this.m_ClickedAssetWebId = value;
			}
		}

		// Token: 0x1700258D RID: 9613
		// (get) Token: 0x06008034 RID: 32820 RVA: 0x003A105A File Offset: 0x0039F25A
		// (set) Token: 0x06008035 RID: 32821 RVA: 0x003A1062 File Offset: 0x0039F262
		public DateTime ClickTime
		{
			get
			{
				return this.m_ClickTime;
			}
			set
			{
				this.m_ClickTime = value;
			}
		}

		// Token: 0x1700258E RID: 9614
		// (get) Token: 0x06008036 RID: 32822 RVA: 0x003A106B File Offset: 0x0039F26B
		// (set) Token: 0x06008037 RID: 32823 RVA: 0x003A1073 File Offset: 0x0039F273
		public string ClickedTitle
		{
			get
			{
				return this.m_ClickedTitle;
			}
			set
			{
				this.m_ClickedTitle = value;
			}
		}

		// Token: 0x1700258F RID: 9615
		// (get) Token: 0x06008038 RID: 32824 RVA: 0x003A107C File Offset: 0x0039F27C
		// (set) Token: 0x06008039 RID: 32825 RVA: 0x003A1084 File Offset: 0x0039F284
		public string ClickType
		{
			get
			{
				return this.m_ClickType;
			}
			set
			{
				this.m_ClickType = value;
			}
		}

		// Token: 0x17002590 RID: 9616
		// (get) Token: 0x0600803A RID: 32826 RVA: 0x003A108D File Offset: 0x0039F28D
		// (set) Token: 0x0600803B RID: 32827 RVA: 0x003A1095 File Offset: 0x0039F295
		public object CustomData
		{
			get
			{
				return this.m_CustomData;
			}
			set
			{
				this.m_CustomData = value;
			}
		}

		// Token: 0x17002591 RID: 9617
		// (get) Token: 0x0600803C RID: 32828 RVA: 0x003A109E File Offset: 0x0039F29E
		// (set) Token: 0x0600803D RID: 32829 RVA: 0x003A10A6 File Offset: 0x0039F2A6
		public bool? IsBestBetResult
		{
			get
			{
				return this.m_IsBestBetResult;
			}
			set
			{
				this.m_IsBestBetResult = value;
			}
		}

		// Token: 0x17002592 RID: 9618
		// (get) Token: 0x0600803E RID: 32830 RVA: 0x003A10AF File Offset: 0x0039F2AF
		// (set) Token: 0x0600803F RID: 32831 RVA: 0x003A10B7 File Offset: 0x0039F2B7
		public string Origin
		{
			get
			{
				return this.m_Origin;
			}
			set
			{
				this.m_Origin = value;
			}
		}

		// Token: 0x17002593 RID: 9619
		// (get) Token: 0x06008040 RID: 32832 RVA: 0x003A10C0 File Offset: 0x0039F2C0
		// (set) Token: 0x06008041 RID: 32833 RVA: 0x003A10C8 File Offset: 0x0039F2C8
		public Guid? OriginWebId
		{
			get
			{
				return this.m_OriginWebId;
			}
			set
			{
				this.m_OriginWebId = value;
			}
		}

		// Token: 0x17002594 RID: 9620
		// (get) Token: 0x06008042 RID: 32834 RVA: 0x003A10D1 File Offset: 0x0039F2D1
		// (set) Token: 0x06008043 RID: 32835 RVA: 0x003A10D9 File Offset: 0x0039F2D9
		public Guid? QueryId
		{
			get
			{
				return this.m_QueryId;
			}
			set
			{
				this.m_QueryId = value;
			}
		}

		// Token: 0x17002595 RID: 9621
		// (get) Token: 0x06008044 RID: 32836 RVA: 0x003A10E2 File Offset: 0x0039F2E2
		// (set) Token: 0x06008045 RID: 32837 RVA: 0x003A10EA File Offset: 0x0039F2EA
		public long? ResultPosition
		{
			get
			{
				return this.m_ResultPosition;
			}
			set
			{
				this.m_ResultPosition = value;
			}
		}

		// Token: 0x17002596 RID: 9622
		// (get) Token: 0x06008046 RID: 32838 RVA: 0x003A10F3 File Offset: 0x0039F2F3
		// (set) Token: 0x06008047 RID: 32839 RVA: 0x003A10FB File Offset: 0x0039F2FB
		public byte? SampleRate
		{
			get
			{
				return this.m_SampleRate;
			}
			set
			{
				this.m_SampleRate = value;
			}
		}

		// Token: 0x17002597 RID: 9623
		// (get) Token: 0x06008048 RID: 32840 RVA: 0x003A1104 File Offset: 0x0039F304
		// (set) Token: 0x06008049 RID: 32841 RVA: 0x003A110C File Offset: 0x0039F30C
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x17002598 RID: 9624
		// (get) Token: 0x0600804A RID: 32842 RVA: 0x003A1115 File Offset: 0x0039F315
		// (set) Token: 0x0600804B RID: 32843 RVA: 0x003A111D File Offset: 0x0039F31D
		public string UserDepartment
		{
			get
			{
				return this.m_UserDepartment;
			}
			set
			{
				this.m_UserDepartment = value;
			}
		}

		// Token: 0x17002599 RID: 9625
		// (get) Token: 0x0600804C RID: 32844 RVA: 0x003A1126 File Offset: 0x0039F326
		// (set) Token: 0x0600804D RID: 32845 RVA: 0x003A112E File Offset: 0x0039F32E
		public string UserId
		{
			get
			{
				return this.m_UserId;
			}
			set
			{
				this.m_UserId = value;
			}
		}

		// Token: 0x1700259A RID: 9626
		// (get) Token: 0x0600804E RID: 32846 RVA: 0x003A1137 File Offset: 0x0039F337
		// (set) Token: 0x0600804F RID: 32847 RVA: 0x003A113F File Offset: 0x0039F33F
		public string UserTitle
		{
			get
			{
				return this.m_UserTitle;
			}
			set
			{
				this.m_UserTitle = value;
			}
		}

		// Token: 0x06008050 RID: 32848 RVA: 0x003A1148 File Offset: 0x0039F348
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("browserSessionId", this.m_BrowserSessionId);
			info.AddValue("clickedAssetId", this.m_ClickedAssetId);
			info.AddValue("clickedAssetContentType", this.m_ClickedAssetContentType);
			info.AddValue("clickedAssetWebId", this.m_ClickedAssetWebId);
			info.AddValue("clickTime", this.m_ClickTime);
			info.AddValue("clickedTitle", this.m_ClickedTitle);
			info.AddValue("clickType", this.m_ClickType);
			info.AddValue("customData", this.m_CustomData);
			info.AddValue("isBestBetResult", this.m_IsBestBetResult);
			info.AddValue("origin", this.m_Origin);
			info.AddValue("originWebId", this.m_OriginWebId);
			info.AddValue("resultPosition", this.m_ResultPosition);
			info.AddValue("queryId", this.m_QueryId);
			info.AddValue("sampleRate", this.m_SampleRate);
			info.AddValue("siteId", this.m_SiteId);
			info.AddValue("userDepartment", this.m_UserDepartment);
			info.AddValue("userId", this.m_UserId);
			info.AddValue("userTitle", this.m_UserTitle);
		}

		// Token: 0x04004851 RID: 18513
		private string m_BrowserSessionId;

		// Token: 0x04004852 RID: 18514
		private string m_ClickedAssetId;

		// Token: 0x04004853 RID: 18515
		private string m_ClickedAssetContentType;

		// Token: 0x04004854 RID: 18516
		private Guid? m_ClickedAssetWebId;

		// Token: 0x04004855 RID: 18517
		private string m_ClickedTitle;

		// Token: 0x04004856 RID: 18518
		private DateTime m_ClickTime;

		// Token: 0x04004857 RID: 18519
		private string m_ClickType;

		// Token: 0x04004858 RID: 18520
		private object m_CustomData;

		// Token: 0x04004859 RID: 18521
		private bool? m_IsBestBetResult;

		// Token: 0x0400485A RID: 18522
		private string m_Origin;

		// Token: 0x0400485B RID: 18523
		private Guid? m_OriginWebId;

		// Token: 0x0400485C RID: 18524
		private Guid? m_QueryId;

		// Token: 0x0400485D RID: 18525
		private long? m_ResultPosition;

		// Token: 0x0400485E RID: 18526
		private byte? m_SampleRate;

		// Token: 0x0400485F RID: 18527
		private Guid m_SiteId;

		// Token: 0x04004860 RID: 18528
		private string m_UserDepartment;

		// Token: 0x04004861 RID: 18529
		private string m_UserId;

		// Token: 0x04004862 RID: 18530
		private string m_UserTitle;
	}
}
