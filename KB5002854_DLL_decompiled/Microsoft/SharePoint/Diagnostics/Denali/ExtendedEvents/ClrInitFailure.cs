using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ClrInitFailure : SqlDenaliExtendedEvent
{
	public SqlclrInitFailureType FailureType { get; set; }

	public uint FailureHresult { get; set; }

	public uint ErrorState { get; set; }

	public override string EventName => "sqlclr.clr_init_failure";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FailureType = (SqlclrInitFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FailureHresult = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ErrorState = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
