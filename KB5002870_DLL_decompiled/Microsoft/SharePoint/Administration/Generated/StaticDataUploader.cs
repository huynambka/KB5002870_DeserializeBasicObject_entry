using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class StaticDataUploader : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DataType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ContentDBId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TimerJobRunningResult { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RunningTimeInSec { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RecordNumber { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorMessage { get; private set; }

	public StaticDataUploader(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DataType", out var value))
		{
			DataType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ContentDBId", out value) && value is Guid)
		{
			ContentDBId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TimerJobRunningResult", out value) && value is bool)
		{
			TimerJobRunningResult = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("RunningTimeInSec", out value) && value is int)
		{
			RunningTimeInSec = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RecordNumber", out value) && value is int)
		{
			RecordNumber = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ErrorMessage", out value))
		{
			ErrorMessage = value as string;
		}
	}
}
