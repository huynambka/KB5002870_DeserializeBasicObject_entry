using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BEF RID: 3055
	[Guid("7F09E274-8E04-4d56-BC11-95A8805C1D9A")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTaskUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600837A RID: 33658 RVA: 0x003AD34A File Offset: 0x003AB54A
		public SPTaskUsageDefinition()
		{
			this.MaxTotalSizeInBytes = 10000000000000L;
		}

		// Token: 0x0600837B RID: 33659 RVA: 0x003AD361 File Offset: 0x003AB561
		public SPTaskUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.MaxTotalSizeInBytes = 10000000000000L;
		}

		// Token: 0x170026FD RID: 9981
		// (get) Token: 0x0600837C RID: 33660 RVA: 0x003AD379 File Offset: 0x003AB579
		public override string TableName
		{
			get
			{
				return "TaskUsage";
			}
		}

		// Token: 0x170026FE RID: 9982
		// (get) Token: 0x0600837D RID: 33661 RVA: 0x003AD380 File Offset: 0x003AB580
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("RequestCount", SqlDbType.SmallInt),
						new SPColumnDefinition("QueryCount", SqlDbType.SmallInt),
						new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt),
						new SPColumnDefinition("ServiceCallCount", SqlDbType.SmallInt),
						new SPColumnDefinition("ServiceCallDurationSum", SqlDbType.BigInt),
						new SPColumnDefinition("Duration", SqlDbType.BigInt),
						new SPColumnDefinition("Title", SqlDbType.NVarChar, 128),
						new SPColumnDefinition("SqlLogicalReads", SqlDbType.BigInt),
						new SPColumnDefinition("CPUMCycles", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheReads", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheReadsDuration", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheReadsSize", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheWrites", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheWritesDuration", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheWritesSize", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheMisses", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheHits", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheFailures", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCachedObjectsRequested", SqlDbType.BigInt),
						new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt),
						new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt),
						new SPColumnDefinition("CPUDuration", SqlDbType.BigInt),
						new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 128),
						new SPColumnDefinition("ProcessId", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170026FF RID: 9983
		// (get) Token: 0x0600837E RID: 33662 RVA: 0x003AD552 File Offset: 0x003AB752
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPTaskUsageEntry);
			}
		}

		// Token: 0x17002700 RID: 9984
		// (get) Token: 0x0600837F RID: 33663 RVA: 0x003AD55E File Offset: 0x003AB75E
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPTaskUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002701 RID: 9985
		// (get) Token: 0x06008380 RID: 33664 RVA: 0x003AD570 File Offset: 0x003AB770
		public static SPTaskUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPTaskUsageDefinition>();
			}
		}

		// Token: 0x06008381 RID: 33665 RVA: 0x003AD577 File Offset: 0x003AB777
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPTaskUsageEntry(value);
		}

		// Token: 0x040049E4 RID: 18916
		private const long TaskUsageMaxSizeInBytes = 10000000000000L;

		// Token: 0x040049E5 RID: 18917
		private const string ProviderName = "TaskUsage";

		// Token: 0x040049E6 RID: 18918
		private List<SPColumnDefinition> m_Columns;
	}
}
