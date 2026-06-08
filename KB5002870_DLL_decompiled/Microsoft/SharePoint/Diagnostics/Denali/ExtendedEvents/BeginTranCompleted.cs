using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BeginTranCompleted : SqlDenaliExtendedEvent
{
	public int ErrorNumber { get; set; }

	public bool Success { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.begin_tran_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Statement = value;
			break;
		}
	}
}
