using System;
using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class HealthReportingAdapterBase : IHealthReportingAdapter
{
	public virtual bool HealthyStateAttained
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ReportHealthProperties(OfficeServiceType watchdogService, IEnumerable<HealthResult> resultsToReport)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportWatchdogDisabledState(OfficeServiceType watchdogService)
	{
		throw new NotImplementedException();
	}

	public virtual IEnumerable<AgentHealthStatus> GetFullHealthStatus()
	{
		throw new NotImplementedException();
	}
}
