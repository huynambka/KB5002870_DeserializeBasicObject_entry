using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C0E RID: 3086
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPClientServiceActionUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008512 RID: 34066 RVA: 0x003B4E4C File Offset: 0x003B304C
		internal SPClientServiceActionUsageEntry()
		{
			this.m_StartTime = DateTime.UtcNow;
		}

		// Token: 0x06008513 RID: 34067 RVA: 0x003B4E60 File Offset: 0x003B3060
		internal SPClientServiceActionUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("RequestId", out this.m_RequestId);
			info.TryGetValue<DateTime>("StartTime", out this.m_StartTime);
			info.TryGetValue<long>("Duration", out this.m_Duration);
			info.TryGetValue<string>("ActionName", out this.m_ActionName);
			info.TryGetValue<string>("ExceptionDetails", out this.m_ExceptionDetails);
			info.TryGetValue<int>("ErrorCode", out this.m_ErrorCode);
			info.TryGetValue<int>("QueryCount", out this.m_QueryCount);
			info.TryGetValue<long>("QueryDurationSum", out this.m_QueryDurationSum);
			info.TryGetValue<int>("ActionOrder", out this.m_ActionOrder);
			info.TryGetValue<long>("CPUDuration", out this.m_CPUDuration);
			info.TryGetValue<long>("ManagedMemoryBytes", out this.m_CPUDuration);
			info.TryGetValue<long>("ManagedMemoryBytesLOH", out this.m_CPUDuration);
			info.TryGetValue<string>("Description", out this.m_Description);
		}

		// Token: 0x06008514 RID: 34068 RVA: 0x003B4F5E File Offset: 0x003B315E
		internal static SPClientServiceActionUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPClientServiceActionUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x06008515 RID: 34069 RVA: 0x003B4F6C File Offset: 0x003B316C
		public SPClientServiceActionUsageEntry(object[] value)
			: base(value)
		{
			this.m_RequestId = (Guid)value[SPUsageEntry.CommonColumnCount];
			this.m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_Duration = (long)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ActionName = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_ExceptionDetails = (string)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_ErrorCode = (int)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_QueryCount = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_QueryDurationSum = (long)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_ActionOrder = (int)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_CPUDuration = (long)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_ManagedMemoryBytes = (long)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_ManagedMemoryBytesLOH = (long)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_Description = (string)value[SPUsageEntry.CommonColumnCount + 12];
		}

		// Token: 0x1700279F RID: 10143
		// (get) Token: 0x06008516 RID: 34070 RVA: 0x003B5086 File Offset: 0x003B3286
		public override Type ParentType
		{
			get
			{
				return typeof(SPClientServiceActionUsageDefinition);
			}
		}

		// Token: 0x170027A0 RID: 10144
		// (get) Token: 0x06008517 RID: 34071 RVA: 0x003B5092 File Offset: 0x003B3292
		// (set) Token: 0x06008518 RID: 34072 RVA: 0x003B509A File Offset: 0x003B329A
		public Guid RequestId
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

		// Token: 0x170027A1 RID: 10145
		// (get) Token: 0x06008519 RID: 34073 RVA: 0x003B50A3 File Offset: 0x003B32A3
		// (set) Token: 0x0600851A RID: 34074 RVA: 0x003B50AB File Offset: 0x003B32AB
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

		// Token: 0x170027A2 RID: 10146
		// (get) Token: 0x0600851B RID: 34075 RVA: 0x003B50BA File Offset: 0x003B32BA
		// (set) Token: 0x0600851C RID: 34076 RVA: 0x003B50C2 File Offset: 0x003B32C2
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

		// Token: 0x170027A3 RID: 10147
		// (get) Token: 0x0600851D RID: 34077 RVA: 0x003B50CB File Offset: 0x003B32CB
		// (set) Token: 0x0600851E RID: 34078 RVA: 0x003B50D3 File Offset: 0x003B32D3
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

		// Token: 0x170027A4 RID: 10148
		// (get) Token: 0x0600851F RID: 34079 RVA: 0x003B50DC File Offset: 0x003B32DC
		// (set) Token: 0x06008520 RID: 34080 RVA: 0x003B50E4 File Offset: 0x003B32E4
		public long ManagedMemoryBytes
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

		// Token: 0x170027A5 RID: 10149
		// (get) Token: 0x06008521 RID: 34081 RVA: 0x003B50ED File Offset: 0x003B32ED
		// (set) Token: 0x06008522 RID: 34082 RVA: 0x003B50F5 File Offset: 0x003B32F5
		public long ManagedMemoryBytesLOH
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

		// Token: 0x170027A6 RID: 10150
		// (get) Token: 0x06008523 RID: 34083 RVA: 0x003B50FE File Offset: 0x003B32FE
		// (set) Token: 0x06008524 RID: 34084 RVA: 0x003B5106 File Offset: 0x003B3306
		public string ActionName
		{
			get
			{
				return this.m_ActionName;
			}
			set
			{
				this.m_ActionName = value;
			}
		}

		// Token: 0x170027A7 RID: 10151
		// (get) Token: 0x06008525 RID: 34085 RVA: 0x003B510F File Offset: 0x003B330F
		// (set) Token: 0x06008526 RID: 34086 RVA: 0x003B5117 File Offset: 0x003B3317
		public string ExceptionDetails
		{
			get
			{
				return this.m_ExceptionDetails;
			}
			set
			{
				this.m_ExceptionDetails = value;
			}
		}

		// Token: 0x170027A8 RID: 10152
		// (get) Token: 0x06008527 RID: 34087 RVA: 0x003B5120 File Offset: 0x003B3320
		// (set) Token: 0x06008528 RID: 34088 RVA: 0x003B5128 File Offset: 0x003B3328
		public int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x170027A9 RID: 10153
		// (get) Token: 0x06008529 RID: 34089 RVA: 0x003B5131 File Offset: 0x003B3331
		// (set) Token: 0x0600852A RID: 34090 RVA: 0x003B5139 File Offset: 0x003B3339
		public int QueryCount
		{
			get
			{
				return this.m_QueryCount;
			}
			set
			{
				this.m_QueryCount = value;
			}
		}

		// Token: 0x170027AA RID: 10154
		// (get) Token: 0x0600852B RID: 34091 RVA: 0x003B5142 File Offset: 0x003B3342
		// (set) Token: 0x0600852C RID: 34092 RVA: 0x003B514A File Offset: 0x003B334A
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

		// Token: 0x170027AB RID: 10155
		// (get) Token: 0x0600852D RID: 34093 RVA: 0x003B5153 File Offset: 0x003B3353
		// (set) Token: 0x0600852E RID: 34094 RVA: 0x003B515B File Offset: 0x003B335B
		public int ActionOrder
		{
			get
			{
				return this.m_ActionOrder;
			}
			set
			{
				this.m_ActionOrder = value;
			}
		}

		// Token: 0x170027AC RID: 10156
		// (get) Token: 0x0600852F RID: 34095 RVA: 0x003B5164 File Offset: 0x003B3364
		// (set) Token: 0x06008530 RID: 34096 RVA: 0x003B516C File Offset: 0x003B336C
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				this.m_Description = value;
			}
		}

		// Token: 0x06008531 RID: 34097 RVA: 0x003B5178 File Offset: 0x003B3378
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("RequestId", this.m_RequestId);
			info.AddValue("StartTime", this.m_StartTime);
			info.AddValue("Duration", this.m_Duration);
			info.AddValue("ActionName", this.m_ActionName);
			info.AddValue("ExceptionDetails", this.m_ExceptionDetails);
			info.AddValue("ErrorCode", this.m_ErrorCode);
			info.AddValue("QueryCount", this.m_QueryCount);
			info.AddValue("QueryDurationSum", this.m_QueryDurationSum);
			info.AddValue("ActionOrder", this.m_ActionOrder);
			info.AddValue("CPUDuration", this.m_CPUDuration);
			info.AddValue("ManagedMemoryBytes", this.m_ManagedMemoryBytes);
			info.AddValue("ManagedMemoryBytesLOH", this.m_ManagedMemoryBytesLOH);
			info.AddValue("Description", this.m_Description);
		}

		// Token: 0x04004AAB RID: 19115
		private Guid m_RequestId;

		// Token: 0x04004AAC RID: 19116
		private DateTime m_StartTime;

		// Token: 0x04004AAD RID: 19117
		private long m_Duration;

		// Token: 0x04004AAE RID: 19118
		private string m_ActionName;

		// Token: 0x04004AAF RID: 19119
		private string m_ExceptionDetails;

		// Token: 0x04004AB0 RID: 19120
		private int m_ErrorCode;

		// Token: 0x04004AB1 RID: 19121
		private int m_QueryCount;

		// Token: 0x04004AB2 RID: 19122
		private long m_QueryDurationSum;

		// Token: 0x04004AB3 RID: 19123
		private int m_ActionOrder;

		// Token: 0x04004AB4 RID: 19124
		private long m_CPUDuration;

		// Token: 0x04004AB5 RID: 19125
		private long m_ManagedMemoryBytes;

		// Token: 0x04004AB6 RID: 19126
		private long m_ManagedMemoryBytesLOH;

		// Token: 0x04004AB7 RID: 19127
		private string m_Description;
	}
}
