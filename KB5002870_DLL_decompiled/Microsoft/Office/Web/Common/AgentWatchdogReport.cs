using System;
using System.Globalization;

namespace Microsoft.Office.Web.Common;

public class AgentWatchdogReport
{
	public OfficeServiceType AgentType { get; private set; }

	public short CategoryId { get; private set; }

	public string Category { get; private set; }

	public HealthStatus Health { get; set; }

	public DateTime LastUpdate { get; set; }

	public string LastMessage { get; set; }

	public HealthStatus? HealthPrevious { get; set; }

	public DateTime LastTransition { get; set; }

	public HealthStatus PersistentHealth { get; set; }

	public DateTime PersistentHealthUpdate { get; set; }

	public string ComponentOwner { get; set; }

	public int Severity { get; set; }

	public AgentWatchdogReport(OfficeServiceType agentType, string category, short categoryId)
		: this(agentType, categoryId)
	{
		Category = category;
	}

	public AgentWatchdogReport(OfficeServiceType agentType, short categoryId)
	{
		AgentType = agentType;
		CategoryId = categoryId;
		LastUpdate = DateTime.MinValue;
		LastTransition = DateTime.MinValue;
		PersistentHealthUpdate = DateTime.MinValue;
	}

	public string GetWatchdogFailureId()
	{
		return AgentType.Name + " (Category: " + CategoryId + ")";
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}({1}): Health: {2}, Last Update: {3}, Previous Health = {4}, Last Transition Time: {5}, Last persistent health: {6}, Last persistent update: {7}, Last Message = \"{8}\"", AgentType, CategoryId, Health, LastUpdate, HealthPrevious, LastTransition, PersistentHealth, PersistentHealthUpdate, LastMessage);
	}
}
