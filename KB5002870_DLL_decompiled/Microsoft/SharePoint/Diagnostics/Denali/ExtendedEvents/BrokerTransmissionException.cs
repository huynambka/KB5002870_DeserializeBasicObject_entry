using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerTransmissionException : SqlDenaliExtendedEvent
{
	public int ErrorNumber { get; set; }

	public int ErrorSeverity { get; set; }

	public int ErrorState { get; set; }

	public bool IsInitiator { get; set; }

	public Guid ConversationId { get; set; }

	public override string EventName => "sqlserver.broker_transmission_exception";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConversationId = Guid.Parse(value);
			break;
		}
	}
}
