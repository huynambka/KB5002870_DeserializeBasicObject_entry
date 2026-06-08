using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QnSubscription : SqlDenaliExtendedEvent
{
	public SqlserverQnSubscriptionActivity Activity { get; set; }

	public string QueryNotificationXmlInformation { get; set; }

	public override string EventName => "sqlserver.qn_subscription";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Activity = (SqlserverQnSubscriptionActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			QueryNotificationXmlInformation = value;
			break;
		}
	}
}
