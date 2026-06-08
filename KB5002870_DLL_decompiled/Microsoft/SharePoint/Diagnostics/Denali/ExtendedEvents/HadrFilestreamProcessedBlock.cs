using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamProcessedBlock : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public string LogBlockId { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_processed_block";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogBlockId = value;
			break;
		}
	}
}
