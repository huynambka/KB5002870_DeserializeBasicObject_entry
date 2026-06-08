using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderAddTranInfo : SqlDenaliExtendedEvent
{
	public uint XdesidLow { get; set; }

	public ushort XdesidHigh { get; set; }

	public uint NumHashedTrans { get; set; }

	public uint NumCompensatedTrans { get; set; }

	public uint DatabaseId { get; set; }

	public string BeginXactLsn { get; set; }

	public string LastXactLsn { get; set; }

	public string HardenedLsn { get; set; }

	public string FirstBeginXactLsn { get; set; }

	public string LastEndXactLsn { get; set; }

	public override string EventName => "sqlserver.logreader_add_tran_info";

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
			NumHashedTrans = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			NumCompensatedTrans = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			BeginXactLsn = value;
			break;
		case 6:
			LastXactLsn = value;
			break;
		case 7:
			HardenedLsn = value;
			break;
		case 8:
			FirstBeginXactLsn = value;
			break;
		case 9:
			LastEndXactLsn = value;
			break;
		}
	}
}
