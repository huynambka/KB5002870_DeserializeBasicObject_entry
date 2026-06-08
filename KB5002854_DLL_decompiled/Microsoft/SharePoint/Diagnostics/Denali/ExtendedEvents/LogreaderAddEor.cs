using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderAddEor : SqlDenaliExtendedEvent
{
	public uint XdesidLow { get; set; }

	public ushort XdesidHigh { get; set; }

	public uint DatabaseId { get; set; }

	public uint OriginatorDbVersion { get; set; }

	public uint OriginatorPubid { get; set; }

	public string Originator { get; set; }

	public string OriginatorDb { get; set; }

	public byte[] OriginatorLsn { get; set; }

	public string CurrentLsn { get; set; }

	public override string EventName => "sqlserver.logreader_add_eor";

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
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			OriginatorDbVersion = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			OriginatorPubid = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Originator = value;
			break;
		case 6:
			OriginatorDb = value;
			break;
		case 7:
			OriginatorLsn = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 8:
			CurrentLsn = value;
			break;
		}
	}
}
