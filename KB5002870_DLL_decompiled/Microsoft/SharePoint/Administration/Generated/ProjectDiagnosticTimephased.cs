using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectDiagnosticTimephased : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteSubscriptionId2 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ProjectUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid AssignmentUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SourceComparison { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WorkField { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime Date { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Result { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double Value1 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double Value2 { get; private set; }

	public ProjectDiagnosticTimephased(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteSubscriptionId2", out value) && value is Guid)
		{
			SiteSubscriptionId2 = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ProjectUid", out value) && value is Guid)
		{
			ProjectUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("AssignmentUid", out value) && value is Guid)
		{
			AssignmentUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SourceComparison", out value))
		{
			SourceComparison = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WorkField", out value))
		{
			WorkField = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Date", out value) && value is DateTime)
		{
			Date = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("Result", out value))
		{
			Result = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Value1", out value) && value is double)
		{
			Value1 = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("Value2", out value) && value is double)
		{
			Value2 = (double)value;
		}
	}
}
