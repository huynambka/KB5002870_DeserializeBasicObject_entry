using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class FlushFileBuffers : SqlExtendedEvent
{
	public long FileHandle { get; set; }

	public bool Succeeded { get; set; }

	public override string EventName => "sqlserver.flush_file_buffers";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Succeeded = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
