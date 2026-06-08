using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class OledbError : SqlDenaliExtendedEvent
{
	public int Hresult { get; set; }

	public string Message { get; set; }

	public string LinkedServerName { get; set; }

	public string ProviderName { get; set; }

	public string MethodName { get; set; }

	public string Parameters { get; set; }

	public override string EventName => "sqlserver.oledb_error";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Message = value;
			break;
		case 2:
			LinkedServerName = value;
			break;
		case 3:
			ProviderName = value;
			break;
		case 4:
			MethodName = value;
			break;
		case 5:
			Parameters = value;
			break;
		}
	}
}
