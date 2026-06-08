using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ErrorReported : SqlDenaliExtendedEvent
{
	public int ErrorNumber { get; set; }

	public int Severity { get; set; }

	public int State { get; set; }

	public bool UserDefined { get; set; }

	public SqlserverErrorCategory Category { get; set; }

	public SqlserverErrorDestination Destination { get; set; }

	public bool IsIntercepted { get; set; }

	public string Message { get; set; }

	public override string EventName => "sqlserver.error_reported";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Severity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			State = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			UserDefined = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Category = (SqlserverErrorCategory)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Destination = (SqlserverErrorDestination)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			IsIntercepted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Message = value;
			break;
		}
	}
}
