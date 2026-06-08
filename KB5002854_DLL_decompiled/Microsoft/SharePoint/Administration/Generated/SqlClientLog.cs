using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SqlClientLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SqlServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IsSqlAzure { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IsReadOnlyIntent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IsSproc { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LatencyMs { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ConnectionDurationMs { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorCode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProcessName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CallerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AppTitle { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string RequestType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DocumentPath { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Referrer { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string RequestId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Props { get; private set; }

	public SqlClientLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SqlServerName", out var value))
		{
			SqlServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseName", out value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsSqlAzure", out value) && value is int)
		{
			IsSqlAzure = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("IsReadOnlyIntent", out value) && value is int)
		{
			IsReadOnlyIntent = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("IsSproc", out value) && value is int)
		{
			IsSproc = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Name", out value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LatencyMs", out value) && value is long)
		{
			LatencyMs = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ConnectionDurationMs", out value) && value is long)
		{
			ConnectionDurationMs = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ErrorType", out value))
		{
			ErrorType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ErrorCode", out value))
		{
			ErrorCode = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProcessName", out value))
		{
			ProcessName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CallerName", out value))
		{
			CallerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AppTitle", out value))
		{
			AppTitle = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RequestType", out value))
		{
			RequestType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ServerUrl", out value))
		{
			ServerUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DocumentPath", out value))
		{
			DocumentPath = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Referrer", out value))
		{
			Referrer = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RequestId", out value))
		{
			RequestId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Props", out value))
		{
			Props = value as string;
		}
	}
}
