using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class AsyncIoRequested : SqlExtendedEvent
{
	public ulong Offset { get; set; }

	public long FileHandle { get; set; }

	public long CompletionRoutinePointer { get; set; }

	public long UserDataPointer { get; set; }

	public override string EventName => "sqlos.async_io_requested";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CompletionRoutinePointer = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			UserDataPointer = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
