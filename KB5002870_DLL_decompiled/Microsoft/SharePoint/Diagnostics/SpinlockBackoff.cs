using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SpinlockBackoff : SqlExtendedEvent
{
	public long SpinlockAddress { get; set; }

	public long Worker { get; set; }

	public uint Backoffs { get; set; }

	public uint Duration { get; set; }

	public SqlosSpinlockTypes Type { get; set; }

	public override string EventName => "sqlos.spinlock_backoff";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SpinlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Worker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Backoffs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Duration = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Type = (SqlosSpinlockTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
