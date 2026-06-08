using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FlushFileBuffers : SqlDenaliExtendedEvent
{
	public string FileHandle { get; set; }

	public bool Succeeded { get; set; }

	public override string EventName => "sqlserver.flush_file_buffers";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FileHandle = value;
			break;
		case 1:
			Succeeded = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
