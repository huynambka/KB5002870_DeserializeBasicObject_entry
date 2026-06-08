using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C4C RID: 3148
	[Obsolete("Use SPUsageSandboxRequestEntry instead.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUsageUserCodeRequestsEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008797 RID: 34711 RVA: 0x003C14BD File Offset: 0x003BF6BD
		internal SPUsageUserCodeRequestsEntry()
		{
		}

		// Token: 0x06008798 RID: 34712 RVA: 0x003C14C8 File Offset: 0x003BF6C8
		public SPUsageUserCodeRequestsEntry(object[] value)
			: base(value)
		{
			this.m_UsagePID = (int)value[SPUsageEntry.CommonColumnCount];
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_SolutionId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_SolutionHash = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_RequestId = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_Tier = (string)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_WorkerPid = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_ProxyPid = (int)value[SPUsageEntry.CommonColumnCount + 7];
		}

		// Token: 0x06008799 RID: 34713 RVA: 0x003C157C File Offset: 0x003BF77C
		internal SPUsageUserCodeRequestsEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<int>("UsagePID", out this.m_UsagePID);
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid>("SolutionId", out this.m_SolutionId);
			info.TryGetValue<string>("SolutionHash", out this.m_SolutionHash);
			info.TryGetValue<int>("RequestId", out this.m_RequestId);
			info.TryGetValue<string>("Tier", out this.m_Tier);
			info.TryGetValue<int>("WorkerPID", out this.m_WorkerPid);
			info.TryGetValue<int>("ProxyPID", out this.m_ProxyPid);
		}

		// Token: 0x17002877 RID: 10359
		// (get) Token: 0x0600879A RID: 34714 RVA: 0x003C1620 File Offset: 0x003BF820
		public override Type ParentType
		{
			get
			{
				return typeof(SPUsageUserCodeRequests);
			}
		}

		// Token: 0x17002878 RID: 10360
		// (get) Token: 0x0600879B RID: 34715 RVA: 0x003C162C File Offset: 0x003BF82C
		// (set) Token: 0x0600879C RID: 34716 RVA: 0x003C1634 File Offset: 0x003BF834
		public int UsagePid
		{
			get
			{
				return this.m_UsagePID;
			}
			set
			{
				this.m_UsagePID = value;
			}
		}

		// Token: 0x17002879 RID: 10361
		// (get) Token: 0x0600879D RID: 34717 RVA: 0x003C163D File Offset: 0x003BF83D
		// (set) Token: 0x0600879E RID: 34718 RVA: 0x003C1645 File Offset: 0x003BF845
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

		// Token: 0x1700287A RID: 10362
		// (get) Token: 0x0600879F RID: 34719 RVA: 0x003C164E File Offset: 0x003BF84E
		// (set) Token: 0x060087A0 RID: 34720 RVA: 0x003C1656 File Offset: 0x003BF856
		public Guid SolutionId
		{
			get
			{
				return this.m_SolutionId;
			}
			set
			{
				this.m_SolutionId = value;
			}
		}

		// Token: 0x1700287B RID: 10363
		// (get) Token: 0x060087A1 RID: 34721 RVA: 0x003C165F File Offset: 0x003BF85F
		// (set) Token: 0x060087A2 RID: 34722 RVA: 0x003C1667 File Offset: 0x003BF867
		public string SolutionHash
		{
			get
			{
				return this.m_SolutionHash;
			}
			set
			{
				this.m_SolutionHash = value;
			}
		}

		// Token: 0x1700287C RID: 10364
		// (get) Token: 0x060087A3 RID: 34723 RVA: 0x003C1670 File Offset: 0x003BF870
		// (set) Token: 0x060087A4 RID: 34724 RVA: 0x003C1678 File Offset: 0x003BF878
		public int RequestId
		{
			get
			{
				return this.m_RequestId;
			}
			set
			{
				this.m_RequestId = value;
			}
		}

		// Token: 0x1700287D RID: 10365
		// (get) Token: 0x060087A5 RID: 34725 RVA: 0x003C1681 File Offset: 0x003BF881
		// (set) Token: 0x060087A6 RID: 34726 RVA: 0x003C1689 File Offset: 0x003BF889
		public string Tier
		{
			get
			{
				return this.m_Tier;
			}
			set
			{
				this.m_Tier = value;
			}
		}

		// Token: 0x1700287E RID: 10366
		// (get) Token: 0x060087A7 RID: 34727 RVA: 0x003C1692 File Offset: 0x003BF892
		// (set) Token: 0x060087A8 RID: 34728 RVA: 0x003C169A File Offset: 0x003BF89A
		public int WorkerPid
		{
			get
			{
				return this.m_WorkerPid;
			}
			set
			{
				this.m_WorkerPid = value;
			}
		}

		// Token: 0x1700287F RID: 10367
		// (get) Token: 0x060087A9 RID: 34729 RVA: 0x003C16A3 File Offset: 0x003BF8A3
		// (set) Token: 0x060087AA RID: 34730 RVA: 0x003C16AB File Offset: 0x003BF8AB
		public int ProxyPid
		{
			get
			{
				return this.m_ProxyPid;
			}
			set
			{
				this.m_ProxyPid = value;
			}
		}

		// Token: 0x060087AB RID: 34731 RVA: 0x003C16B4 File Offset: 0x003BF8B4
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("UsagePID", this.m_UsagePID);
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("SolutionId", this.m_SolutionId);
			info.AddValue("SolutionHash", this.m_SolutionHash);
			info.AddValue("RequestId", this.m_RequestId);
			info.AddValue("Tier", this.m_Tier);
			info.AddValue("WorkerPID", this.m_WorkerPid);
			info.AddValue("ProxyPID", this.m_ProxyPid);
		}

		// Token: 0x04004C1A RID: 19482
		private int m_UsagePID;

		// Token: 0x04004C1B RID: 19483
		private Guid m_SiteId;

		// Token: 0x04004C1C RID: 19484
		private Guid m_SolutionId;

		// Token: 0x04004C1D RID: 19485
		private string m_SolutionHash;

		// Token: 0x04004C1E RID: 19486
		private int m_RequestId;

		// Token: 0x04004C1F RID: 19487
		private string m_Tier;

		// Token: 0x04004C20 RID: 19488
		private int m_WorkerPid;

		// Token: 0x04004C21 RID: 19489
		private int m_ProxyPid;
	}
}
