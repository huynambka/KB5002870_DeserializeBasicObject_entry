using System;

namespace Microsoft.Vroom.Helpers;

internal class MoveCopyJobProgress
{
	public double? Percentage { get; set; }

	public Guid ResourceId { get; set; }

	public string Status { get; set; }

	public string StatusDescription { get; set; }

	internal DateTime AsOfDateTime { get; set; }

	internal string RawLog { get; set; }

	public MoveCopyJobProgress(DateTime asOfDatetime, string status, string rawLog)
	{
		AsOfDateTime = asOfDatetime;
		RawLog = rawLog;
		Status = status;
	}
}
