using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderAddCompensationRange : SqlDenaliExtendedEvent
{
	public uint XdesidLow { get; set; }

	public ushort XdesidHigh { get; set; }

	public SqlserverLogOp LastOpCode { get; set; }

	public string FirstLsn { get; set; }

	public string LastLsn { get; set; }

	public override string EventName => "sqlserver.logreader_add_compensation_range";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			XdesidLow = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			XdesidHigh = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LastOpCode = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FirstLsn = value;
			break;
		case 4:
			LastLsn = value;
			break;
		}
	}
}
