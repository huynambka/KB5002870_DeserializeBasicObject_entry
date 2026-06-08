using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UalInstrumentCalled : SqlDenaliExtendedEvent
{
	public int Hresult { get; set; }

	public Guid RoleGuid { get; set; }

	public string IpAddress { get; set; }

	public string UserName { get; set; }

	public override string EventName => "sqlserver.ual_instrument_called";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RoleGuid = Guid.Parse(value);
			break;
		case 2:
			IpAddress = value;
			break;
		case 3:
			UserName = value;
			break;
		}
	}
}
