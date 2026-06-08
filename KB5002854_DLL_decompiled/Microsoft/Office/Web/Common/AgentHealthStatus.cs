using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class AgentHealthStatus
{
	public Uri AgentUri { get; private set; }

	public OfficeServiceType AgentType { get; private set; }

	public IEnumerable<AgentWatchdogReport> AllReports { get; private set; }

	public HealthStatus CurrentHealth { get; private set; }

	public HealthStatus PersistentHealth { get; private set; }

	public AgentHealthStatus(Uri agentUri, IList<AgentWatchdogReport> allReports)
		: this((OfficeServiceType)null, allReports)
	{
		AgentUri = agentUri;
	}

	public AgentHealthStatus(OfficeServiceType agentType, IList<AgentWatchdogReport> allReports)
	{
		if (allReports == null)
		{
			throw new ArgumentNullException("allReports");
		}
		if (allReports.Any((AgentWatchdogReport report) => report.AgentType != agentType))
		{
			throw new ArgumentException("One or more reports is not for the specified agent", "allReports");
		}
		AgentType = agentType;
		AllReports = new ReadOnlyCollection<AgentWatchdogReport>(allReports);
		if (allReports.Any((AgentWatchdogReport report) => report.Health == HealthStatus.Error))
		{
			CurrentHealth = HealthStatus.Error;
		}
		else if (allReports.Any((AgentWatchdogReport report) => report.Health == HealthStatus.Warning))
		{
			CurrentHealth = HealthStatus.Warning;
		}
		else
		{
			CurrentHealth = HealthStatus.Okay;
		}
		if (allReports.Any((AgentWatchdogReport report) => report.PersistentHealth == HealthStatus.Error))
		{
			PersistentHealth = HealthStatus.Error;
		}
		else if (allReports.Any((AgentWatchdogReport report) => report.PersistentHealth == HealthStatus.Warning))
		{
			PersistentHealth = HealthStatus.Warning;
		}
		else
		{
			PersistentHealth = HealthStatus.Okay;
		}
	}

	public override string ToString()
	{
		StringBuilder sb = new StringBuilder();
		StringBuilder stringBuilder = sb;
		OfficeServiceType agentType = AgentType;
		stringBuilder.AppendFormat("Agent type: {0}\n", (agentType != null) ? agentType.Name : null);
		sb.AppendFormat("Agent Uri: {0}\n", AgentUri?.AbsolutePath);
		sb.AppendFormat("Current health: {0}\n", CurrentHealth);
		sb.AppendFormat("Persistent health: {0}\n", PersistentHealth);
		sb.AppendFormat("Watchdog Reports: \n");
		List<AgentWatchdogReport> list = new List<AgentWatchdogReport>(AllReports);
		list.Sort((AgentWatchdogReport a, AgentWatchdogReport b) => a.CategoryId.CompareTo(b.CategoryId));
		list.ForEach(delegate(AgentWatchdogReport r)
		{
			sb.AppendFormat("\t {0}\n", r.ToString());
		});
		return sb.ToString();
	}
}
