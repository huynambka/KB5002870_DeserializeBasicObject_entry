using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectDataDiagnostics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DbName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DbServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteSubscriptionId2 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TestName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TestResult { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TestValue { get; private set; }

	public ProjectDataDiagnostics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DbName", out var value))
		{
			DbName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DbServerName", out value))
		{
			DbServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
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
		if (entry.CustomProperties.TryGetValue("EntityType", out value))
		{
			EntityType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TestName", out value))
		{
			TestName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TestResult", out value))
		{
			TestResult = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TestValue", out value) && value is int)
		{
			TestValue = (int)value;
		}
	}
}
