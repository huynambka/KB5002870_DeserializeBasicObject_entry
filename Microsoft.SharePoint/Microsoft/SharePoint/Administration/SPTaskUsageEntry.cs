using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF0 RID: 3056
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPTaskUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008382 RID: 33666 RVA: 0x003AD57F File Offset: 0x003AB77F
		internal SPTaskUsageEntry()
		{
		}

		// Token: 0x06008383 RID: 33667 RVA: 0x003AD588 File Offset: 0x003AB788
		internal SPTaskUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<short>("RequestCount", out this.m_Requests);
			info.TryGetValue<short>("QueryCount", out this.m_Queries);
			info.TryGetValue<long>("QueryDurationSum", out this.m_QueryDurationSum);
			info.TryGetValue<short>("ServiceCallCount", out this.m_ServiceCalls);
			info.TryGetValue<long>("ServiceCallDurationSum", out this.m_ServiceCallDurationSum);
			info.TryGetValue<long>("Duration", out this.m_Duration);
			info.TryGetValue<string>("Title", out this.m_Title);
			info.TryGetValue<long>("SqlLogicalReads", out this.m_SqlLogicalReads);
			info.TryGetValue<long>("CPUMCycles", out this.m_CPUMCycles);
			info.TryGetValue<long>("DistributedCacheReads", out this.m_distributedCacheReads);
			info.TryGetValue<long>("DistributedCacheReadsDuration", out this.m_distributedCacheReadsDuration);
			info.TryGetValue<long>("DistributedCacheReadsSize", out this.m_distributedCacheReadsSize);
			info.TryGetValue<long>("DistributedCacheWrites", out this.m_distributedCacheWrites);
			info.TryGetValue<long>("DistributedCacheWritesDuration", out this.m_distributedCacheWritesDuration);
			info.TryGetValue<long>("DistributedCacheWritesSize", out this.m_distributedCacheWritesSize);
			info.TryGetValue<long>("DistributedCacheMisses", out this.m_distributedCacheMisses);
			info.TryGetValue<long>("DistributedCacheHits", out this.m_distributedCacheHits);
			info.TryGetValue<long>("DistributedCacheFailures", out this.m_distributedCacheFailures);
			info.TryGetValue<long>("DistributedCachedObjectsRequested", out this.m_distributedCachedObjectsRequested);
			info.TryGetValue<long?>("ManagedMemoryBytes", out this.m_ManagedMemoryBytes);
			info.TryGetValue<long?>("ManagedMemoryBytesLOH", out this.m_ManagedMemoryBytesLOH);
			info.TryGetValue<long>("CPUDuration", out this.m_CPUDuration);
			info.TryGetValue<string>("ProcessName", out this.m_ProcessName);
			info.TryGetValue<int>("ProcessId", out this.m_ProcessId);
		}

		// Token: 0x06008384 RID: 33668 RVA: 0x003AD74C File Offset: 0x003AB94C
		internal static SPTaskUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPTaskUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x06008385 RID: 33669 RVA: 0x003AD75C File Offset: 0x003AB95C
		public SPTaskUsageEntry(object[] values)
			: base(values)
		{
			SPUsageValueIterator spusageValueIterator = new SPUsageValueIterator(values);
			spusageValueIterator.Skip(SPUsageEntry.CommonColumnCount);
			this.RequestCount = spusageValueIterator.Next<short>();
			this.QueryCount = spusageValueIterator.Next<short>();
			this.m_QueryDurationSum = spusageValueIterator.Next<long>();
			this.ServiceCallCount = spusageValueIterator.Next<short>();
			this.m_ServiceCallDurationSum = spusageValueIterator.Next<long>();
			this.m_Duration = spusageValueIterator.Next<long>();
			this.m_Title = spusageValueIterator.Next<string>();
			this.m_SqlLogicalReads = spusageValueIterator.Next<long>();
			this.m_CPUMCycles = spusageValueIterator.Next<long>();
			this.m_distributedCacheReads = spusageValueIterator.Next<long>();
			this.m_distributedCacheReadsDuration = spusageValueIterator.Next<long>();
			this.m_distributedCacheReadsSize = spusageValueIterator.Next<long>();
			this.m_distributedCacheWrites = spusageValueIterator.Next<long>();
			this.m_distributedCacheWritesDuration = spusageValueIterator.Next<long>();
			this.m_distributedCacheWritesSize = spusageValueIterator.Next<long>();
			this.m_distributedCacheMisses = spusageValueIterator.Next<long>();
			this.m_distributedCacheHits = spusageValueIterator.Next<long>();
			this.m_distributedCacheFailures = spusageValueIterator.Next<long>();
			this.m_distributedCachedObjectsRequested = spusageValueIterator.Next<long>();
			this.m_ManagedMemoryBytes = spusageValueIterator.Next<long?>();
			this.m_ManagedMemoryBytesLOH = spusageValueIterator.Next<long?>();
			this.m_CPUDuration = spusageValueIterator.Next<long>();
			this.m_ProcessName = spusageValueIterator.Next<string>();
			this.m_ProcessId = spusageValueIterator.Next<int>();
		}

		// Token: 0x17002702 RID: 9986
		// (get) Token: 0x06008386 RID: 33670 RVA: 0x003AD8A2 File Offset: 0x003ABAA2
		public override Type ParentType
		{
			get
			{
				return typeof(SPTaskUsageDefinition);
			}
		}

		// Token: 0x17002703 RID: 9987
		// (get) Token: 0x06008387 RID: 33671 RVA: 0x003AD8AE File Offset: 0x003ABAAE
		// (set) Token: 0x06008388 RID: 33672 RVA: 0x003AD8B6 File Offset: 0x003ABAB6
		public string Title
		{
			get
			{
				return this.m_Title;
			}
			set
			{
				this.m_Title = value;
			}
		}

		// Token: 0x17002704 RID: 9988
		// (get) Token: 0x06008389 RID: 33673 RVA: 0x003AD8BF File Offset: 0x003ABABF
		// (set) Token: 0x0600838A RID: 33674 RVA: 0x003AD8C7 File Offset: 0x003ABAC7
		public short RequestCount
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

		// Token: 0x17002705 RID: 9989
		// (get) Token: 0x0600838B RID: 33675 RVA: 0x003AD8D0 File Offset: 0x003ABAD0
		// (set) Token: 0x0600838C RID: 33676 RVA: 0x003AD8D8 File Offset: 0x003ABAD8
		public short QueryCount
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

		// Token: 0x17002706 RID: 9990
		// (get) Token: 0x0600838D RID: 33677 RVA: 0x003AD8E1 File Offset: 0x003ABAE1
		// (set) Token: 0x0600838E RID: 33678 RVA: 0x003AD8E9 File Offset: 0x003ABAE9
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

		// Token: 0x17002707 RID: 9991
		// (get) Token: 0x0600838F RID: 33679 RVA: 0x003AD8F2 File Offset: 0x003ABAF2
		// (set) Token: 0x06008390 RID: 33680 RVA: 0x003AD8FA File Offset: 0x003ABAFA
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

		// Token: 0x17002708 RID: 9992
		// (get) Token: 0x06008391 RID: 33681 RVA: 0x003AD903 File Offset: 0x003ABB03
		// (set) Token: 0x06008392 RID: 33682 RVA: 0x003AD90B File Offset: 0x003ABB0B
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

		// Token: 0x17002709 RID: 9993
		// (get) Token: 0x06008393 RID: 33683 RVA: 0x003AD914 File Offset: 0x003ABB14
		// (set) Token: 0x06008394 RID: 33684 RVA: 0x003AD91C File Offset: 0x003ABB1C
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

		// Token: 0x1700270A RID: 9994
		// (get) Token: 0x06008395 RID: 33685 RVA: 0x003AD925 File Offset: 0x003ABB25
		// (set) Token: 0x06008396 RID: 33686 RVA: 0x003AD92D File Offset: 0x003ABB2D
		public long SqlLogicalReads
		{
			get
			{
				return this.m_SqlLogicalReads;
			}
			set
			{
				this.m_SqlLogicalReads = value;
			}
		}

		// Token: 0x1700270B RID: 9995
		// (get) Token: 0x06008397 RID: 33687 RVA: 0x003AD936 File Offset: 0x003ABB36
		// (set) Token: 0x06008398 RID: 33688 RVA: 0x003AD93E File Offset: 0x003ABB3E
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

		// Token: 0x1700270C RID: 9996
		// (get) Token: 0x06008399 RID: 33689 RVA: 0x003AD947 File Offset: 0x003ABB47
		// (set) Token: 0x0600839A RID: 33690 RVA: 0x003AD94F File Offset: 0x003ABB4F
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

		// Token: 0x1700270D RID: 9997
		// (get) Token: 0x0600839B RID: 33691 RVA: 0x003AD958 File Offset: 0x003ABB58
		// (set) Token: 0x0600839C RID: 33692 RVA: 0x003AD960 File Offset: 0x003ABB60
		public long DistributedCacheReads
		{
			get
			{
				return this.m_distributedCacheReads;
			}
			set
			{
				this.m_distributedCacheReads = value;
			}
		}

		// Token: 0x1700270E RID: 9998
		// (get) Token: 0x0600839D RID: 33693 RVA: 0x003AD969 File Offset: 0x003ABB69
		// (set) Token: 0x0600839E RID: 33694 RVA: 0x003AD971 File Offset: 0x003ABB71
		public long DistributedCacheReadsDuration
		{
			get
			{
				return this.m_distributedCacheReadsDuration;
			}
			set
			{
				this.m_distributedCacheReadsDuration = value;
			}
		}

		// Token: 0x1700270F RID: 9999
		// (get) Token: 0x0600839F RID: 33695 RVA: 0x003AD97A File Offset: 0x003ABB7A
		// (set) Token: 0x060083A0 RID: 33696 RVA: 0x003AD982 File Offset: 0x003ABB82
		public long DistributedCacheWrites
		{
			get
			{
				return this.m_distributedCacheWrites;
			}
			set
			{
				this.m_distributedCacheWrites = value;
			}
		}

		// Token: 0x17002710 RID: 10000
		// (get) Token: 0x060083A1 RID: 33697 RVA: 0x003AD98B File Offset: 0x003ABB8B
		// (set) Token: 0x060083A2 RID: 33698 RVA: 0x003AD993 File Offset: 0x003ABB93
		public long DistributedCacheWritesDuration
		{
			get
			{
				return this.m_distributedCacheWritesDuration;
			}
			set
			{
				this.m_distributedCacheWritesDuration = value;
			}
		}

		// Token: 0x17002711 RID: 10001
		// (get) Token: 0x060083A3 RID: 33699 RVA: 0x003AD99C File Offset: 0x003ABB9C
		// (set) Token: 0x060083A4 RID: 33700 RVA: 0x003AD9A4 File Offset: 0x003ABBA4
		public long DistributedCacheWritesSize
		{
			get
			{
				return this.m_distributedCacheWritesSize;
			}
			set
			{
				this.m_distributedCacheWritesSize = value;
			}
		}

		// Token: 0x17002712 RID: 10002
		// (get) Token: 0x060083A5 RID: 33701 RVA: 0x003AD9AD File Offset: 0x003ABBAD
		// (set) Token: 0x060083A6 RID: 33702 RVA: 0x003AD9B5 File Offset: 0x003ABBB5
		public long DistributedCacheReadsSize
		{
			get
			{
				return this.m_distributedCacheReadsSize;
			}
			set
			{
				this.m_distributedCacheReadsSize = value;
			}
		}

		// Token: 0x17002713 RID: 10003
		// (get) Token: 0x060083A7 RID: 33703 RVA: 0x003AD9BE File Offset: 0x003ABBBE
		// (set) Token: 0x060083A8 RID: 33704 RVA: 0x003AD9C6 File Offset: 0x003ABBC6
		public long DistributedCacheMisses
		{
			get
			{
				return this.m_distributedCacheMisses;
			}
			set
			{
				this.m_distributedCacheMisses = value;
			}
		}

		// Token: 0x17002714 RID: 10004
		// (get) Token: 0x060083A9 RID: 33705 RVA: 0x003AD9CF File Offset: 0x003ABBCF
		// (set) Token: 0x060083AA RID: 33706 RVA: 0x003AD9D7 File Offset: 0x003ABBD7
		public long DistributedCacheHits
		{
			get
			{
				return this.m_distributedCacheHits;
			}
			set
			{
				this.m_distributedCacheHits = value;
			}
		}

		// Token: 0x17002715 RID: 10005
		// (get) Token: 0x060083AB RID: 33707 RVA: 0x003AD9E0 File Offset: 0x003ABBE0
		// (set) Token: 0x060083AC RID: 33708 RVA: 0x003AD9E8 File Offset: 0x003ABBE8
		public long DistributedCacheFailures
		{
			get
			{
				return this.m_distributedCacheFailures;
			}
			set
			{
				this.m_distributedCacheFailures = value;
			}
		}

		// Token: 0x17002716 RID: 10006
		// (get) Token: 0x060083AD RID: 33709 RVA: 0x003AD9F1 File Offset: 0x003ABBF1
		// (set) Token: 0x060083AE RID: 33710 RVA: 0x003AD9F9 File Offset: 0x003ABBF9
		public long DistributedCachedObjectsRequested
		{
			get
			{
				return this.m_distributedCachedObjectsRequested;
			}
			set
			{
				this.m_distributedCachedObjectsRequested = value;
			}
		}

		// Token: 0x17002717 RID: 10007
		// (get) Token: 0x060083AF RID: 33711 RVA: 0x003ADA02 File Offset: 0x003ABC02
		// (set) Token: 0x060083B0 RID: 33712 RVA: 0x003ADA0A File Offset: 0x003ABC0A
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

		// Token: 0x17002718 RID: 10008
		// (get) Token: 0x060083B1 RID: 33713 RVA: 0x003ADA13 File Offset: 0x003ABC13
		// (set) Token: 0x060083B2 RID: 33714 RVA: 0x003ADA1B File Offset: 0x003ABC1B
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

		// Token: 0x17002719 RID: 10009
		// (get) Token: 0x060083B3 RID: 33715 RVA: 0x003ADA24 File Offset: 0x003ABC24
		// (set) Token: 0x060083B4 RID: 33716 RVA: 0x003ADA2C File Offset: 0x003ABC2C
		public string ProcessName
		{
			get
			{
				return this.m_ProcessName;
			}
			set
			{
				this.m_ProcessName = value;
			}
		}

		// Token: 0x1700271A RID: 10010
		// (get) Token: 0x060083B5 RID: 33717 RVA: 0x003ADA35 File Offset: 0x003ABC35
		// (set) Token: 0x060083B6 RID: 33718 RVA: 0x003ADA3D File Offset: 0x003ABC3D
		public int ProcessId
		{
			get
			{
				return this.m_ProcessId;
			}
			set
			{
				this.m_ProcessId = value;
			}
		}

		// Token: 0x060083B7 RID: 33719 RVA: 0x003ADA48 File Offset: 0x003ABC48
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			base.GetBaseObjectData(info);
			info.AddValue("RequestCount", this.m_Requests);
			info.AddValue("QueryCount", this.m_Queries);
			info.AddValue("QueryDurationSum", this.m_QueryDurationSum);
			info.AddValue("ServiceCallCount", this.m_ServiceCalls);
			info.AddValue("ServiceCallDurationSum", this.m_ServiceCallDurationSum);
			info.AddValue("Duration", this.m_Duration);
			info.AddValue("Title", this.m_Title);
			info.AddValue("SqlLogicalReads", this.m_SqlLogicalReads);
			info.AddValue("CPUMCycles", this.m_CPUMCycles);
			info.AddValue("DistributedCacheReads", this.m_distributedCacheReads);
			info.AddValue("DistributedCacheReadsDuration", this.m_distributedCacheReadsDuration);
			info.AddValue("DistributedCacheWrites", this.m_distributedCacheWrites);
			info.AddValue("DistributedCacheWritesDuration", this.m_distributedCacheWritesDuration);
			info.AddValue("DistributedCacheReadsSize", this.m_distributedCacheReadsSize);
			info.AddValue("DistributedCacheWritesSize", this.m_distributedCacheWritesSize);
			info.AddValue("DistributedCacheMisses", this.m_distributedCacheMisses);
			info.AddValue("DistributedCacheHits", this.m_distributedCacheHits);
			info.AddValue("DistributedCacheFailures", this.m_distributedCacheFailures);
			info.AddValue("DistributedCachedObjectsRequested", this.m_distributedCachedObjectsRequested);
			info.AddValue("ManagedMemoryBytes", this.m_ManagedMemoryBytes);
			info.AddValue("ManagedMemoryBytesLOH", this.m_ManagedMemoryBytesLOH);
			info.AddValue("CPUDuration", this.m_CPUDuration);
			info.AddValue("ProcessName", this.m_ProcessName);
			info.AddValue("ProcessId", this.m_ProcessId);
		}

		// Token: 0x040049E7 RID: 18919
		private short m_Requests;

		// Token: 0x040049E8 RID: 18920
		private short m_Queries;

		// Token: 0x040049E9 RID: 18921
		private long m_QueryDurationSum;

		// Token: 0x040049EA RID: 18922
		private short m_ServiceCalls;

		// Token: 0x040049EB RID: 18923
		private long m_ServiceCallDurationSum;

		// Token: 0x040049EC RID: 18924
		private long m_Duration;

		// Token: 0x040049ED RID: 18925
		private string m_Title;

		// Token: 0x040049EE RID: 18926
		private long m_SqlLogicalReads;

		// Token: 0x040049EF RID: 18927
		private long m_CPUMCycles;

		// Token: 0x040049F0 RID: 18928
		private long m_CPUDuration;

		// Token: 0x040049F1 RID: 18929
		private long m_distributedCacheReads;

		// Token: 0x040049F2 RID: 18930
		private long m_distributedCacheReadsDuration;

		// Token: 0x040049F3 RID: 18931
		private long m_distributedCacheWrites;

		// Token: 0x040049F4 RID: 18932
		private long m_distributedCacheWritesDuration;

		// Token: 0x040049F5 RID: 18933
		private long m_distributedCacheMisses;

		// Token: 0x040049F6 RID: 18934
		private long m_distributedCacheReadsSize;

		// Token: 0x040049F7 RID: 18935
		private long m_distributedCacheWritesSize;

		// Token: 0x040049F8 RID: 18936
		private long m_distributedCacheHits;

		// Token: 0x040049F9 RID: 18937
		private long m_distributedCacheFailures;

		// Token: 0x040049FA RID: 18938
		private long m_distributedCachedObjectsRequested;

		// Token: 0x040049FB RID: 18939
		private long? m_ManagedMemoryBytes;

		// Token: 0x040049FC RID: 18940
		private long? m_ManagedMemoryBytesLOH;

		// Token: 0x040049FD RID: 18941
		private string m_ProcessName;

		// Token: 0x040049FE RID: 18942
		private int m_ProcessId;
	}
}
