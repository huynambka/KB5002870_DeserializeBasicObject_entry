using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class LatchAcquireTime : SqlExtendedEvent
{
	public long LatchAddress { get; set; }

	public ulong DurationCycles { get; set; }

	public uint SampleCount { get; set; }

	public uint ReferenceCount { get; set; }

	public ulong TotalDurationCycles { get; set; }

	public ulong PromotionThresholdCycles { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public SqlserverBstatsBits Status { get; set; }

	public override string EventName => "sqlserver.latch_acquire_time";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LatchAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DurationCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SampleCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ReferenceCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TotalDurationCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PromotionThresholdCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Status = (SqlserverBstatsBits)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
