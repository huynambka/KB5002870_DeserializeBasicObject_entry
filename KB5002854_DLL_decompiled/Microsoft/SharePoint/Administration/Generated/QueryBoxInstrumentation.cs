using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryBoxInstrumentation : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EncodedData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid QueryId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string JsonData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ServerElapsedMillis { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SessionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double SessionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TypeName { get; private set; }

	public QueryBoxInstrumentation(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ClientType", out var value))
		{
			ClientType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EncodedData", out value))
		{
			EncodedData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryId", out value) && value is Guid)
		{
			QueryId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("JsonData", out value))
		{
			JsonData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ServerElapsedMillis", out value) && value is int)
		{
			ServerElapsedMillis = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SessionId", out value) && value is Guid)
		{
			SessionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SessionTime", out value) && value is double)
		{
			SessionTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("TypeName", out value))
		{
			TypeName = value as string;
		}
	}
}
