using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ConstantPageCorruptionDetected : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.constant_page_corruption_detected";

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
			FilePath = value;
			break;
		}
	}
}
