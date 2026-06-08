using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class NewLogInterestFlip : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public bool Interest { get; set; }

	public override string EventName => "sqlserver.new_log_interest_flip";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Interest = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
