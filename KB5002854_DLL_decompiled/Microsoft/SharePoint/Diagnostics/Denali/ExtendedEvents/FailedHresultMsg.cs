using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FailedHresultMsg : SqlDenaliExtendedEvent
{
	public int Hresult { get; set; }

	public string Description { get; set; }

	public override string EventName => "sqlserver.failed_hresult_msg";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Description = value;
			break;
		}
	}
}
