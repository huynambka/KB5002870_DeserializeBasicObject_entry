using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF7 RID: 3063
	[Guid("e808539b-76db-4caa-8388-ee6ef7360c53")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPTimerJobUsageDefinition : SPUsageProvider
	{
		// Token: 0x060083F0 RID: 33776 RVA: 0x003AFB2E File Offset: 0x003ADD2E
		public SPTimerJobUsageDefinition()
		{
		}

		// Token: 0x060083F1 RID: 33777 RVA: 0x003AFB36 File Offset: 0x003ADD36
		public SPTimerJobUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700272A RID: 10026
		// (get) Token: 0x060083F2 RID: 33778 RVA: 0x003AFB3F File Offset: 0x003ADD3F
		public override string TableName
		{
			get
			{
				return "TimerJobUsage";
			}
		}

		// Token: 0x1700272B RID: 10027
		// (get) Token: 0x060083F3 RID: 33779 RVA: 0x003AFB48 File Offset: 0x003ADD48
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("ServiceId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("JobId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ServerId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Status", SqlDbType.Int),
						new SPColumnDefinition("StartTime", SqlDbType.DateTime),
						new SPColumnDefinition("EndTime", SqlDbType.DateTime),
						new SPColumnDefinition("WebApplicationName", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("JobTitle", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("RequestCount", SqlDbType.Int),
						new SPColumnDefinition("QueryCount", SqlDbType.Int),
						new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt),
						new SPColumnDefinition("ServiceCallCount", SqlDbType.SmallInt),
						new SPColumnDefinition("ServiceCallDurationSum", SqlDbType.BigInt),
						new SPColumnDefinition("Duration", SqlDbType.BigInt),
						new SPColumnDefinition("CPUMCycles", SqlDbType.BigInt),
						new SPColumnDefinition("CPUDuration", SqlDbType.BigInt),
						new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt),
						new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700272C RID: 10028
		// (get) Token: 0x060083F4 RID: 33780 RVA: 0x003AFCC7 File Offset: 0x003ADEC7
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPTimerJobUsageEntry);
			}
		}

		// Token: 0x1700272D RID: 10029
		// (get) Token: 0x060083F5 RID: 33781 RVA: 0x003AFCD3 File Offset: 0x003ADED3
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPTimerJobUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x1700272E RID: 10030
		// (get) Token: 0x060083F6 RID: 33782 RVA: 0x003AFCE5 File Offset: 0x003ADEE5
		public static SPTimerJobUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPTimerJobUsageDefinition>();
			}
		}

		// Token: 0x060083F7 RID: 33783 RVA: 0x003AFCEC File Offset: 0x003ADEEC
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPTimerJobUsageEntry(value);
		}

		// Token: 0x060083F8 RID: 33784 RVA: 0x003AFCF4 File Offset: 0x003ADEF4
		public override void OnProvisioning()
		{
			base.OnProvisioning();
			SPUsageUtility.CreateTableValuedFunction(this.TableName, "MachineName_LogTime", "@MachineName as nvarchar(128), @StartTime as DateTime, @EndTime as DateTime", "IX_MachineName", "MachineName = @MachineName AND LogTime >= @StartTime AND LogTime < @EndTime");
		}

		// Token: 0x04004A1D RID: 18973
		private const string ProviderName = "TimerJobUsage";

		// Token: 0x04004A1E RID: 18974
		private List<SPColumnDefinition> m_Columns;
	}
}
