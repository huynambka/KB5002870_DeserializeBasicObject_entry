using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("e808539b-76db-4caa-8388-ee6ef7360c53")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTimerJobUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "TimerJobUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "TimerJobUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("ServiceId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("JobId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ServerId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Status", SqlDbType.Int));
				list.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("EndTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("WebApplicationName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("JobTitle", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("RequestCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("QueryCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ServiceCallCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("ServiceCallDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Duration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CPUMCycles", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CPUDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPTimerJobUsageEntry);

	public override string Description => SPResource.GetString("SPTimerJobUsageDefinitionDescription");

	public static SPTimerJobUsageDefinition Local => SPUsageDefinition.GetLocal<SPTimerJobUsageDefinition>();

	public SPTimerJobUsageDefinition()
	{
	}

	public SPTimerJobUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPTimerJobUsageEntry(value);
	}

	public override void OnProvisioning()
	{
		base.OnProvisioning();
		SPUsageUtility.CreateTableValuedFunction(TableName, "MachineName_LogTime", "@MachineName as nvarchar(128), @StartTime as DateTime, @EndTime as DateTime", "IX_MachineName", "MachineName = @MachineName AND LogTime >= @StartTime AND LogTime < @EndTime");
	}
}
