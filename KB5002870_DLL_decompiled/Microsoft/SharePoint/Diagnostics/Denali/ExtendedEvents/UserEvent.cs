using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UserEvent : SqlDenaliExtendedEvent
{
	public int EventId { get; set; }

	public string UserInfo { get; set; }

	public byte[] UserData { get; set; }

	public override string EventName => "sqlserver.user_event";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			EventId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			UserInfo = value;
			break;
		case 2:
			UserData = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
