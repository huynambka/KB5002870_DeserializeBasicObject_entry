using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamFileClose : SqlDenaliExtendedEvent
{
	public uint ErrorNumber { get; set; }

	public SqlserverHadrFilestreamOpenMode OpenMode { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_file_close";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			OpenMode = (SqlserverHadrFilestreamOpenMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FilePath = value;
			break;
		}
	}
}
