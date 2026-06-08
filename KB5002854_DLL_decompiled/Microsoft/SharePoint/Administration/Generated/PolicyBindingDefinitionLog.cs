using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PolicyBindingDefinitionLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PolicyBindingDefinitionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PolicyDefinitionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PolicyRuleDefinitionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PolicyAssociationId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WorkLoad { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Mode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid Version { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Source { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CreatedDateTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime ChangedDateTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsExempt { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Scope { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AlternativeScope { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PolicyApplyStatus { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BindingType { get; private set; }

	public PolicyBindingDefinitionLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PolicyBindingDefinitionId", out var value) && value is Guid)
		{
			PolicyBindingDefinitionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PolicyDefinitionId", out value) && value is Guid)
		{
			PolicyDefinitionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PolicyRuleDefinitionId", out value) && value is Guid)
		{
			PolicyRuleDefinitionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PolicyAssociationId", out value) && value is Guid)
		{
			PolicyAssociationId = (Guid)value;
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
		if (entry.CustomProperties.TryGetValue("Source", out value) && value is int)
		{
			Source = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CreatedDateTime", out value) && value is DateTime)
		{
			CreatedDateTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ChangedDateTime", out value) && value is DateTime)
		{
			ChangedDateTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("IsExempt", out value) && value is bool)
		{
			IsExempt = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("Scope", out value))
		{
			Scope = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AlternativeScope", out value))
		{
			AlternativeScope = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PolicyApplyStatus", out value) && value is int)
		{
			PolicyApplyStatus = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("BindingType", out value) && value is int)
		{
			BindingType = (int)value;
		}
	}
}
