using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PolicyRuleDefinitionLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PolicyDefinitionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PolicyRuleDefinitionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WorkLoad { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Mode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid Version { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Enabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Scenario { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CreatedDateTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime ChangedDateTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Comment { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CreatedBy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LastModifiedBy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Priority { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ruleBlob { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Source { get; private set; }

	public PolicyRuleDefinitionLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PolicyDefinitionId", out var value) && value is Guid)
		{
			PolicyDefinitionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PolicyRuleDefinitionId", out value) && value is Guid)
		{
			PolicyRuleDefinitionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Name", out value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WorkLoad", out value) && value is int)
		{
			WorkLoad = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Mode", out value) && value is int)
		{
			Mode = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Version", out value) && value is Guid)
		{
			Version = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Enabled", out value) && value is bool)
		{
			Enabled = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("Scenario", out value) && value is int)
		{
			Scenario = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CreatedDateTime", out value) && value is DateTime)
		{
			CreatedDateTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ChangedDateTime", out value) && value is DateTime)
		{
			ChangedDateTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("Comment", out value))
		{
			Comment = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CreatedBy", out value))
		{
			CreatedBy = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LastModifiedBy", out value))
		{
			LastModifiedBy = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Priority", out value) && value is int)
		{
			Priority = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ruleBlob", out value))
		{
			ruleBlob = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Source", out value) && value is int)
		{
			Source = (int)value;
		}
	}
}
