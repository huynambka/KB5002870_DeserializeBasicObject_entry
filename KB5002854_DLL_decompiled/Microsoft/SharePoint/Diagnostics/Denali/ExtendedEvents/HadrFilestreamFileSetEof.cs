using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamFileSetEof : SqlDenaliExtendedEvent
{
	public uint ErrorNumber { get; set; }

	public ulong FileSize { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_file_set_eof";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FilePath = value;
			break;
		}
	}
}
