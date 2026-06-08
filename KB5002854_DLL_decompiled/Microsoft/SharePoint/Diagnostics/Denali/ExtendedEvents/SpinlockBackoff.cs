using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SpinlockBackoff : SqlDenaliExtendedEvent
{
	public string SpinlockAddress { get; set; }

	public string Worker { get; set; }

	public uint Backoffs { get; set; }

	public uint Duration { get; set; }

	public SqlosSpinlockTypes Type { get; set; }

	public override string EventName => "sqlos.spinlock_backoff";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SpinlockAddress = value;
			break;
		case 1:
			Worker = value;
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
