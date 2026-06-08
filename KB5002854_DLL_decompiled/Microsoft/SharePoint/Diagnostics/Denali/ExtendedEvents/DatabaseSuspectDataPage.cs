using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabaseSuspectDataPage : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public SqlserverPageError PageError { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.database_suspect_data_page";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PageError = (SqlserverPageError)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseName = value;
			break;
		}
	}
}
