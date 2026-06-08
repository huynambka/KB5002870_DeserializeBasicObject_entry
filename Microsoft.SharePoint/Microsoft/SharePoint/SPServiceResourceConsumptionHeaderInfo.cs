using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B74 RID: 2932
	[DataContract(Name = "ServiceResourceConsumption", Namespace = "http://schemas.microsoft.com/sharepoint/servicecontext")]
	internal sealed class SPServiceResourceConsumptionHeaderInfo
	{
		// Token: 0x1700244A RID: 9290
		// (get) Token: 0x06007CCE RID: 31950 RVA: 0x00393503 File Offset: 0x00391703
		public int TotalSqlQueryCount
		{
			get
			{
				return this.m_TotalSqlQueryCount;
			}
		}

		// Token: 0x1700244B RID: 9291
		// (get) Token: 0x06007CCF RID: 31951 RVA: 0x0039350B File Offset: 0x0039170B
		public int TotalSqlQueryDuration
		{
			get
			{
				return this.m_TotalSqlQueryDuration;
			}
		}

		// Token: 0x1700244C RID: 9292
		// (get) Token: 0x06007CD0 RID: 31952 RVA: 0x00393513 File Offset: 0x00391713
		public long CPUMCycles
		{
			get
			{
				return this.m_CPUMCycles;
			}
		}

		// Token: 0x1700244D RID: 9293
		// (get) Token: 0x06007CD1 RID: 31953 RVA: 0x0039351B File Offset: 0x0039171B
		public long CPUDuration
		{
			get
			{
				return this.m_CPUDuration;
			}
		}

		// Token: 0x1700244E RID: 9294
		// (get) Token: 0x06007CD2 RID: 31954 RVA: 0x00393523 File Offset: 0x00391723
		public long? ManagedMemoryBytes
		{
			get
			{
				return this.m_ManagedMemoryBytes;
			}
		}

		// Token: 0x1700244F RID: 9295
		// (get) Token: 0x06007CD3 RID: 31955 RVA: 0x0039352B File Offset: 0x0039172B
		public long? ManagedMemoryBytesLOH
		{
			get
			{
				return this.m_ManagedMemoryBytesLOH;
			}
		}

		// Token: 0x17002450 RID: 9296
		// (get) Token: 0x06007CD4 RID: 31956 RVA: 0x00393533 File Offset: 0x00391733
		public long ServerDuration
		{
			get
			{
				return this.m_ServerDuration;
			}
		}

		// Token: 0x17002451 RID: 9297
		// (get) Token: 0x06007CD5 RID: 31957 RVA: 0x0039353B File Offset: 0x0039173B
		public string ServerName
		{
			get
			{
				return this.m_ServerName;
			}
		}

		// Token: 0x06007CD6 RID: 31958 RVA: 0x00393544 File Offset: 0x00391744
		private SPServiceResourceConsumptionHeaderInfo(int sqlQueryCount, int sqlQueryDuration, long cpuCycles, long cpuDuration, long? managedMemoryBytes, long? managedMemoryBytesLOH, long serverDuration, string serverName)
		{
			this.m_TotalSqlQueryCount = sqlQueryCount;
			this.m_TotalSqlQueryDuration = sqlQueryDuration;
			this.m_CPUMCycles = cpuCycles;
			this.m_CPUDuration = cpuDuration;
			this.m_ManagedMemoryBytes = managedMemoryBytes;
			this.m_ManagedMemoryBytesLOH = managedMemoryBytesLOH;
			this.m_ServerDuration = serverDuration;
			this.m_ServerName = serverName;
		}

		// Token: 0x06007CD7 RID: 31959 RVA: 0x00393594 File Offset: 0x00391794
		public static SPServiceResourceConsumptionHeaderInfo Create(SPRequestUsageEntry requestUsageEntry)
		{
			string text = string.Empty;
			try
			{
				text = SPServer.LocalOrThrow.Name;
			}
			catch
			{
			}
			return new SPServiceResourceConsumptionHeaderInfo((int)requestUsageEntry.QueryCount, (int)requestUsageEntry.QueryDurationSum, requestUsageEntry.CPUMCycles, requestUsageEntry.CPUDuration, requestUsageEntry.ManagedMemoryBytes, requestUsageEntry.ManagedMemoryBytesLOH, requestUsageEntry.Duration, text);
		}

		// Token: 0x0400463A RID: 17978
		internal const string HeaderName = "ServiceResourceConsumption";

		// Token: 0x0400463B RID: 17979
		internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/servicecontext";

		// Token: 0x0400463C RID: 17980
		[DataMember(Name = "TotalSqlQueryCount")]
		private int m_TotalSqlQueryCount;

		// Token: 0x0400463D RID: 17981
		[DataMember(Name = "TotalSqlQueryDuration")]
		private int m_TotalSqlQueryDuration;

		// Token: 0x0400463E RID: 17982
		[DataMember(Name = "CPUMCycles")]
		private long m_CPUMCycles;

		// Token: 0x0400463F RID: 17983
		[DataMember(Name = "CPUDuration")]
		private long m_CPUDuration;

		// Token: 0x04004640 RID: 17984
		[DataMember(Name = "ManagedMemoryBytes")]
		private long? m_ManagedMemoryBytes;

		// Token: 0x04004641 RID: 17985
		[DataMember(Name = "ManagedMemoryBytesLOH")]
		private long? m_ManagedMemoryBytesLOH;

		// Token: 0x04004642 RID: 17986
		[DataMember(Name = "ServerDuration")]
		private long m_ServerDuration;

		// Token: 0x04004643 RID: 17987
		[DataMember(Name = "ServerName")]
		private string m_ServerName;
	}
}
