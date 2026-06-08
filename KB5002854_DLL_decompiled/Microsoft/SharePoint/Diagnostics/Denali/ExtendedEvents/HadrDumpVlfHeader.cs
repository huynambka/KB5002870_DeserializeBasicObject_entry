using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDumpVlfHeader : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public uint VlfStatus { get; set; }

	public ushort VlfFileid { get; set; }

	public ulong ScanGeneration { get; set; }

	public string VlfPhysicalFilename { get; set; }

	public string VlfLogicalFilename { get; set; }

	public Guid MessageLogId { get; set; }

	public byte[] LogBuffer { get; set; }

	public override string EventName => "sqlserver.hadr_dump_vlf_header";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			VlfStatus = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			VlfFileid = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			VlfPhysicalFilename = value;
			break;
		case 5:
			VlfLogicalFilename = value;
			break;
		case 6:
			MessageLogId = Guid.Parse(value);
			break;
		case 7:
			LogBuffer = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
