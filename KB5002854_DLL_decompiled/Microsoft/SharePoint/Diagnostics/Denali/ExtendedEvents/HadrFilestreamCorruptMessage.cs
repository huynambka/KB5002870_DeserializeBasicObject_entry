using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamCorruptMessage : SqlDenaliExtendedEvent
{
	public uint ErrorNumber { get; set; }

	public string ErrorMessage { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_corrupt_message";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ErrorMessage = value;
			break;
		}
	}
}
