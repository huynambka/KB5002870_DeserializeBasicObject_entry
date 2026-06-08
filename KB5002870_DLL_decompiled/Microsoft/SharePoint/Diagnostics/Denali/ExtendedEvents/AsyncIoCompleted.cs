using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AsyncIoCompleted : SqlDenaliExtendedEvent
{
	public ulong Offset { get; set; }

	public string FileHandle { get; set; }

	public string CompletionRoutinePointer { get; set; }

	public string UserDataPointer { get; set; }

	public override string EventName => "sqlos.async_io_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileHandle = value;
			break;
		case 2:
			CompletionRoutinePointer = value;
			break;
		case 3:
			UserDataPointer = value;
			break;
		}
	}
}
