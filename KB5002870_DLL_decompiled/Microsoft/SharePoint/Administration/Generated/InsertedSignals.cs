using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class InsertedSignals : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string InsertionPoint { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfSignals { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long NumberOfCharactersInBatch { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Exception { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfWrittenSignals { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime InsertionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DurationInMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsClientError { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SignalsSource { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfDifferentUsers { get; private set; }

	public InsertedSignals(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("InsertionPoint", out var value))
		{
			InsertionPoint = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfSignals", out value) && value is int)
		{
			NumberOfSignals = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfCharactersInBatch", out value) && value is long)
		{
			NumberOfCharactersInBatch = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Exception", out value))
		{
			Exception = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfWrittenSignals", out value) && value is int)
		{
			NumberOfWrittenSignals = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("InsertionTime", out value) && value is DateTime)
		{
			InsertionTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("DurationInMilliseconds", out value) && value is long)
		{
			DurationInMilliseconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("IsClientError", out value) && value is bool)
		{
			IsClientError = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SignalsSource", out value))
		{
			SignalsSource = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfDifferentUsers", out value) && value is int)
		{
			NumberOfDifferentUsers = (int)value;
		}
	}
}
