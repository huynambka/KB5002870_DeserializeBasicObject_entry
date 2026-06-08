using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PJContentDatabaseVersionLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ContentDatabaseId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ContentDatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string NormalizedDataSource { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BuildVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseVersion { get; private set; }

	public PJContentDatabaseVersionLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ContentDatabaseId", out var value) && value is Guid)
		{
			ContentDatabaseId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ContentDatabaseName", out value))
		{
			ContentDatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NormalizedDataSource", out value))
		{
			NormalizedDataSource = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BuildVersion", out value))
		{
			BuildVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseVersion", out value))
		{
			DatabaseVersion = value as string;
		}
	}
}
