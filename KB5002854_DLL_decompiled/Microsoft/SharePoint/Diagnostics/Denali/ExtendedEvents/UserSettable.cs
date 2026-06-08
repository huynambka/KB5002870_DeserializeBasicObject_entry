using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UserSettable : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public long Increment { get; set; }

	public ulong UserCounter { get; set; }

	public override string EventName => "sqlserver.user_settable";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			UserCounter = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
