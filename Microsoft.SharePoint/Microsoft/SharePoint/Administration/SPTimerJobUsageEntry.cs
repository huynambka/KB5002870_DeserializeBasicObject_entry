using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF8 RID: 3064
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPTimerJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060083F9 RID: 33785 RVA: 0x003AFD1C File Offset: 0x003ADF1C
		internal SPTimerJobUsageEntry()
		{
			this.m_StartTime = (this.m_EndTime = DateTime.UtcNow);
		}

		// Token: 0x060083FA RID: 33786 RVA: 0x003AFD44 File Offset: 0x003ADF44
		internal SPTimerJobUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("ServiceId", out this.m_ServiceId);
			info.TryGetValue<Guid>("WebApplicationId", out this.m_WebApplicationId);
			info.TryGetValue<Guid>("JobId", out this.m_JobId);
			info.TryGetValue<Guid>("ServerId", out this.m_ServerId);
			info.TryGetValue<int>("Status", out this.m_Status);
			info.TryGetValue<DateTime>("StartTime", out this.m_StartTime);
			info.TryGetValue<DateTime>("EndTime", out this.m_EndTime);
			info.TryGetValue<string>("WebApplicationName", out this.m_WebApplicationName);
			info.TryGetValue<string>("JobTitle", out this.m_JobTitle);
			info.TryGetValue<int>("RequestCount", out this.m_Requests);
			info.TryGetValue<int>("QueryCount", out this.m_Queries);
			info.TryGetValue<long>("QueryDurationSum", out this.m_QueryDurationSum);
			info.TryGetValue<short>("ServiceCallCount", out this.m_ServiceCalls);
			info.TryGetValue<long>("ServiceCallDurationSum", out this.m_ServiceCallDurationSum);
			info.TryGetValue<long>("Duration", out this.m_Duration);
			info.TryGetValue<long>("CPUMCycles", out this.m_CPUMCycles);
			info.TryGetValue<long>("CPUDuration", out this.m_CPUDuration);
			info.TryGetValue<long?>("ManagedMemoryBytes", out this.m_ManagedMemoryBytes);
			info.TryGetValue<long?>("ManagedMemoryBytesLOH", out this.m_ManagedMemoryBytesLOH);
		}

		// Token: 0x060083FB RID: 33787 RVA: 0x003AFEAE File Offset: 0x003AE0AE
		internal static SPTimerJobUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPTimerJobUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x060083FC RID: 33788 RVA: 0x003AFEBC File Offset: 0x003AE0BC
		public SPTimerJobUsageEntry(object[] value)
			: base(value)
		{
			this.m_ServiceId = (Guid)value[SPUsageEntry.CommonColumnCount];
			this.m_WebApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_JobId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ServerId = (Guid)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_Status = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_WebApplicationName = (string)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_JobTitle = (string)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_Requests = (int)value[SPUsageEntry.CommonColumnCount + 9];
			this.QueryCount = (int)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_QueryDurationSum = (long)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_ServiceCalls = (short)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_ServiceCallDurationSum = (long)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_Duration = (long)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_CPUMCycles = (long)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_CPUDuration = (long)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_ManagedMemoryBytes = (long?)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_ManagedMemoryBytesLOH = (long?)value[SPUsageEntry.CommonColumnCount + 18];
		}

		// Token: 0x1700272F RID: 10031
		// (get) Token: 0x060083FD RID: 33789 RVA: 0x003B0054 File Offset: 0x003AE254
		public override Type ParentType
		{
			get
			{
				return typeof(SPTimerJobUsageDefinition);
			}
		}

		// Token: 0x17002730 RID: 10032
		// (get) Token: 0x060083FE RID: 33790 RVA: 0x003B0060 File Offset: 0x003AE260
		// (set) Token: 0x060083FF RID: 33791 RVA: 0x003B0068 File Offset: 0x003AE268
		public Guid ServiceId
		{
			get
			{
				return this.m_ServiceId;
			}
			set
			{
				this.m_ServiceId = value;
			}
		}

		// Token: 0x17002731 RID: 10033
		// (get) Token: 0x06008400 RID: 33792 RVA: 0x003B0071 File Offset: 0x003AE271
		// (set) Token: 0x06008401 RID: 33793 RVA: 0x003B0079 File Offset: 0x003AE279
		public Guid WebApplicationId
		{
			get
			{
				return this.m_WebApplicationId;
			}
			set
			{
				this.m_WebApplicationId = value;
			}
		}

		// Token: 0x17002732 RID: 10034
		// (get) Token: 0x06008402 RID: 33794 RVA: 0x003B0082 File Offset: 0x003AE282
		// (set) Token: 0x06008403 RID: 33795 RVA: 0x003B008A File Offset: 0x003AE28A
		public Guid JobId
		{
			get
			{
				return this.m_JobId;
			}
			set
			{
				this.m_JobId = value;
			}
		}

		// Token: 0x17002733 RID: 10035
		// (get) Token: 0x06008404 RID: 33796 RVA: 0x003B0093 File Offset: 0x003AE293
		// (set) Token: 0x06008405 RID: 33797 RVA: 0x003B009B File Offset: 0x003AE29B
		public Guid ServerId
		{
			get
			{
				return this.m_ServerId;
			}
			set
			{
				this.m_ServerId = value;
			}
		}

		// Token: 0x17002734 RID: 10036
		// (get) Token: 0x06008406 RID: 33798 RVA: 0x003B00A4 File Offset: 0x003AE2A4
		// (set) Token: 0x06008407 RID: 33799 RVA: 0x003B00AC File Offset: 0x003AE2AC
		public int Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				this.m_Status = value;
			}
		}

		// Token: 0x17002735 RID: 10037
		// (get) Token: 0x06008408 RID: 33800 RVA: 0x003B00B5 File Offset: 0x003AE2B5
		// (set) Token: 0x06008409 RID: 33801 RVA: 0x003B00BD File Offset: 0x003AE2BD
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime;
			}
			set
			{
				this.m_StartTime = value.ToUniversalTime();
			}
		}

		// Token: 0x17002736 RID: 10038
		// (get) Token: 0x0600840A RID: 33802 RVA: 0x003B00CC File Offset: 0x003AE2CC
		// (set) Token: 0x0600840B RID: 33803 RVA: 0x003B00D4 File Offset: 0x003AE2D4
		public DateTime EndTime
		{
			get
			{
				return this.m_EndTime;
			}
			set
			{
				this.m_EndTime = value.ToUniversalTime();
			}
		}

		// Token: 0x17002737 RID: 10039
		// (get) Token: 0x0600840C RID: 33804 RVA: 0x003B00E3 File Offset: 0x003AE2E3
		// (set) Token: 0x0600840D RID: 33805 RVA: 0x003B00EB File Offset: 0x003AE2EB
		public string WebApplicationName
		{
			get
			{
				return this.m_WebApplicationName;
			}
			set
			{
				this.m_WebApplicationName = value;
			}
		}

		// Token: 0x17002738 RID: 10040
		// (get) Token: 0x0600840E RID: 33806 RVA: 0x003B00F4 File Offset: 0x003AE2F4
		// (set) Token: 0x0600840F RID: 33807 RVA: 0x003B00FC File Offset: 0x003AE2FC
		public string JobTitle
		{
			get
			{
				return this.m_JobTitle;
			}
			set
			{
				this.m_JobTitle = value;
			}
		}

		// Token: 0x17002739 RID: 10041
		// (get) Token: 0x06008410 RID: 33808 RVA: 0x003B0105 File Offset: 0x003AE305
		// (set) Token: 0x06008411 RID: 33809 RVA: 0x003B010D File Offset: 0x003AE30D
		public int RequestCount
		{
			get
			{
				return this.m_Requests;
			}
			set
			{
				this.m_Requests = value;
			}
		}

		// Token: 0x1700273A RID: 10042
		// (get) Token: 0x06008412 RID: 33810 RVA: 0x003B0116 File Offset: 0x003AE316
		// (set) Token: 0x06008413 RID: 33811 RVA: 0x003B011E File Offset: 0x003AE31E
		public int QueryCount
		{
			get
			{
				return this.m_Queries;
			}
			set
			{
				this.m_Queries = value;
			}
		}

		// Token: 0x1700273B RID: 10043
		// (get) Token: 0x06008414 RID: 33812 RVA: 0x003B0127 File Offset: 0x003AE327
		// (set) Token: 0x06008415 RID: 33813 RVA: 0x003B012F File Offset: 0x003AE32F
		public long QueryDurationSum
		{
			get
			{
				return this.m_QueryDurationSum;
			}
			set
			{
				this.m_QueryDurationSum = value;
			}
		}

		// Token: 0x1700273C RID: 10044
		// (get) Token: 0x06008416 RID: 33814 RVA: 0x003B0138 File Offset: 0x003AE338
		// (set) Token: 0x06008417 RID: 33815 RVA: 0x003B0140 File Offset: 0x003AE340
		public short ServiceCallCount
		{
			get
			{
				return this.m_ServiceCalls;
			}
			set
			{
				this.m_ServiceCalls = value;
			}
		}

		// Token: 0x1700273D RID: 10045
		// (get) Token: 0x06008418 RID: 33816 RVA: 0x003B0149 File Offset: 0x003AE349
		// (set) Token: 0x06008419 RID: 33817 RVA: 0x003B0151 File Offset: 0x003AE351
		public long ServiceCallDurationSum
		{
			get
			{
				return this.m_ServiceCallDurationSum;
			}
			set
			{
				this.m_ServiceCallDurationSum = value;
			}
		}

		// Token: 0x1700273E RID: 10046
		// (get) Token: 0x0600841A RID: 33818 RVA: 0x003B015A File Offset: 0x003AE35A
		// (set) Token: 0x0600841B RID: 33819 RVA: 0x003B0162 File Offset: 0x003AE362
		public long Duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x1700273F RID: 10047
		// (get) Token: 0x0600841C RID: 33820 RVA: 0x003B016B File Offset: 0x003AE36B
		// (set) Token: 0x0600841D RID: 33821 RVA: 0x003B0173 File Offset: 0x003AE373
		public long CPUMCycles
		{
			get
			{
				return this.m_CPUMCycles;
			}
			set
			{
				this.m_CPUMCycles = value;
			}
		}

		// Token: 0x17002740 RID: 10048
		// (get) Token: 0x0600841E RID: 33822 RVA: 0x003B017C File Offset: 0x003AE37C
		// (set) Token: 0x0600841F RID: 33823 RVA: 0x003B0184 File Offset: 0x003AE384
		public long CPUDuration
		{
			get
			{
				return this.m_CPUDuration;
			}
			set
			{
				this.m_CPUDuration = value;
			}
		}

		// Token: 0x17002741 RID: 10049
		// (get) Token: 0x06008420 RID: 33824 RVA: 0x003B018D File Offset: 0x003AE38D
		// (set) Token: 0x06008421 RID: 33825 RVA: 0x003B0195 File Offset: 0x003AE395
		public long? ManagedMemoryBytes
		{
			get
			{
				return this.m_ManagedMemoryBytes;
			}
			set
			{
				this.m_ManagedMemoryBytes = value;
			}
		}

		// Token: 0x17002742 RID: 10050
		// (get) Token: 0x06008422 RID: 33826 RVA: 0x003B019E File Offset: 0x003AE39E
		// (set) Token: 0x06008423 RID: 33827 RVA: 0x003B01A6 File Offset: 0x003AE3A6
		public long? ManagedMemoryBytesLOH
		{
			get
			{
				return this.m_ManagedMemoryBytesLOH;
			}
			set
			{
				this.m_ManagedMemoryBytesLOH = value;
			}
		}

		// Token: 0x06008424 RID: 33828 RVA: 0x003B01B0 File Offset: 0x003AE3B0
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("ServiceId", this.m_ServiceId);
			info.AddValue("WebApplicationId", this.m_WebApplicationId);
			info.AddValue("JobId", this.m_JobId);
			info.AddValue("ServerId", this.m_ServerId);
			info.AddValue("Status", this.m_Status);
			info.AddValue("StartTime", this.m_StartTime);
			info.AddValue("EndTime", this.m_EndTime);
			info.AddValue("WebApplicationName", this.m_WebApplicationName);
			info.AddValue("JobTitle", this.m_JobTitle);
			info.AddValue("RequestCount", this.m_Requests);
			info.AddValue("QueryCount", this.m_Queries);
			info.AddValue("QueryDurationSum", this.m_QueryDurationSum);
			info.AddValue("ServiceCallCount", this.m_ServiceCalls);
			info.AddValue("ServiceCallDurationSum", this.m_ServiceCallDurationSum);
			info.AddValue("Duration", this.m_Duration);
			info.AddValue("CPUMCycles", this.m_CPUMCycles);
			info.AddValue("CPUDuration", this.m_CPUDuration);
			info.AddValue("ManagedMemoryBytes", this.m_ManagedMemoryBytes);
			info.AddValue("ManagedMemoryBytesLOH", this.m_ManagedMemoryBytesLOH);
		}

		// Token: 0x04004A1F RID: 18975
		private Guid m_ServiceId;

		// Token: 0x04004A20 RID: 18976
		private Guid m_WebApplicationId;

		// Token: 0x04004A21 RID: 18977
		private Guid m_JobId;

		// Token: 0x04004A22 RID: 18978
		private Guid m_ServerId;

		// Token: 0x04004A23 RID: 18979
		private int m_Status;

		// Token: 0x04004A24 RID: 18980
		private DateTime m_StartTime;

		// Token: 0x04004A25 RID: 18981
		private DateTime m_EndTime;

		// Token: 0x04004A26 RID: 18982
		private string m_WebApplicationName;

		// Token: 0x04004A27 RID: 18983
		private string m_JobTitle;

		// Token: 0x04004A28 RID: 18984
		private int m_Requests;

		// Token: 0x04004A29 RID: 18985
		private int m_Queries;

		// Token: 0x04004A2A RID: 18986
		private long m_QueryDurationSum;

		// Token: 0x04004A2B RID: 18987
		private short m_ServiceCalls;

		// Token: 0x04004A2C RID: 18988
		private long m_ServiceCallDurationSum;

		// Token: 0x04004A2D RID: 18989
		private long m_Duration;

		// Token: 0x04004A2E RID: 18990
		private long m_CPUMCycles;

		// Token: 0x04004A2F RID: 18991
		private long m_CPUDuration;

		// Token: 0x04004A30 RID: 18992
		private long? m_ManagedMemoryBytes;

		// Token: 0x04004A31 RID: 18993
		private long? m_ManagedMemoryBytesLOH;
	}
}
