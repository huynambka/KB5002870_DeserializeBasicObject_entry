using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C0D RID: 3085
	[Guid("1db69968-54db-414e-8859-1e301da67eb5")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClientServiceActionUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600850A RID: 34058 RVA: 0x003B4CE2 File Offset: 0x003B2EE2
		public SPClientServiceActionUsageDefinition()
		{
		}

		// Token: 0x0600850B RID: 34059 RVA: 0x003B4CEA File Offset: 0x003B2EEA
		public SPClientServiceActionUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x1700279A RID: 10138
		// (get) Token: 0x0600850C RID: 34060 RVA: 0x003B4CFA File Offset: 0x003B2EFA
		public override string TableName
		{
			get
			{
				return "ClientServiceActionUsage";
			}
		}

		// Token: 0x1700279B RID: 10139
		// (get) Token: 0x0600850D RID: 34061 RVA: 0x003B4D04 File Offset: 0x003B2F04
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("RequestId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("StartTime", SqlDbType.DateTime),
						new SPColumnDefinition("Duration", SqlDbType.BigInt),
						new SPColumnDefinition("ActionName", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("ExceptionDetails", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("ErrorCode", SqlDbType.Int),
						new SPColumnDefinition("QueryCount", SqlDbType.Int),
						new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt),
						new SPColumnDefinition("ActionOrder", SqlDbType.Int),
						new SPColumnDefinition("CPUDuration", SqlDbType.BigInt),
						new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt),
						new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt),
						new SPColumnDefinition("Description", SqlDbType.NVarChar, 3800)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700279C RID: 10140
		// (get) Token: 0x0600850E RID: 34062 RVA: 0x003B4E1F File Offset: 0x003B301F
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPClientServiceActionUsageEntry);
			}
		}

		// Token: 0x1700279D RID: 10141
		// (get) Token: 0x0600850F RID: 34063 RVA: 0x003B4E2B File Offset: 0x003B302B
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPClientServiceActionUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x1700279E RID: 10142
		// (get) Token: 0x06008510 RID: 34064 RVA: 0x003B4E3D File Offset: 0x003B303D
		public static SPClientServiceActionUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPClientServiceActionUsageDefinition>();
			}
		}

		// Token: 0x06008511 RID: 34065 RVA: 0x003B4E44 File Offset: 0x003B3044
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPClientServiceActionUsageEntry(value);
		}

		// Token: 0x04004AA9 RID: 19113
		private const string ProviderName = "ClientServiceActionUsage";

		// Token: 0x04004AAA RID: 19114
		private List<SPColumnDefinition> m_Columns;
	}
}
