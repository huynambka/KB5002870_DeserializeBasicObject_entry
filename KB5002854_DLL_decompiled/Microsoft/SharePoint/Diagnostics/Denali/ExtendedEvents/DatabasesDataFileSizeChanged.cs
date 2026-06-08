using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabasesDataFileSizeChanged : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public ushort DatabaseId { get; set; }

	public override string EventName => "sqlserver.databases_data_file_size_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
