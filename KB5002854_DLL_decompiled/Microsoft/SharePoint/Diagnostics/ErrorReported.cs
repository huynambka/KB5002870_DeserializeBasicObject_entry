using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ErrorReported : SqlExtendedEvent
{
	public int Error { get; set; }

	public int Severity { get; set; }

	public int State { get; set; }

	public bool UserDefined { get; set; }

	public string Message { get; set; }

	public override string EventName => "sqlserver.error_reported";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Error = Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
			Message = value;
			break;
		}
	}
}
