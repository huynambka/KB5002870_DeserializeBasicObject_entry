using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("06664795-369D-4730-80FD-E267D1187AD0")]
[Obsolete("Use SPUsageSolutionSandboxResourceMeasureProvider instead.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageUserCodeRequestsMonitoredData : SPUsageProvider
{
	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "SandboxedRequestsMonitoredData";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("UsagePID", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SolutionId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SolutionHash", SqlDbType.NVarChar, 44));
				list.Add(new SPColumnDefinition("RequestId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("WorkerPID", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ProxyPID", SqlDbType.Int));
				list.Add(new SPColumnDefinition("PercentProcessorTime", SqlDbType.Float));
				list.Add(new SPColumnDefinition("ProcessVirtualBytes", SqlDbType.Float));
				list.Add(new SPColumnDefinition("ProcessHandleCount", SqlDbType.Float));
				list.Add(new SPColumnDefinition("ProcessThreadCount", SqlDbType.Float));
				list.Add(new SPColumnDefinition("ProcessIOBytes", SqlDbType.Float));
				list.Add(new SPColumnDefinition("CPUExecutionTime", SqlDbType.Float));
				list.Add(new SPColumnDefinition("ProcessCPUCycles", SqlDbType.Float));
				list.Add(new SPColumnDefinition("AbnormalProcessTerminationCount", SqlDbType.Float));
				list.Add(new SPColumnDefinition("CriticalExceptionCount", SqlDbType.Float));
				list.Add(new SPColumnDefinition("UnhandledExceptionCount", SqlDbType.Float));
				list.Add(new SPColumnDefinition("UnresponsiveprocessCount", SqlDbType.Float));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPUsageUserCodeRequestsMonitoredDataEntry);

	public override string Description => SPResource.GetString("SPUsageUserCodeRequestsMonitoredDataDescription");

	public SPUsageUserCodeRequestsMonitoredData()
	{
	}

	public SPUsageUserCodeRequestsMonitoredData(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPUsageUserCodeRequestsMonitoredDataEntry(value);
	}
}
