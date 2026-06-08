using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QnDynamics : SqlDenaliExtendedEvent
{
	public SqlserverQnBackgroundThreadActivity Activity { get; set; }

	public string QueryNotificationXmlInformation { get; set; }

	public override string EventName => "sqlserver.qn_dynamics";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Activity = (SqlserverQnBackgroundThreadActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			QueryNotificationXmlInformation = value;
			break;
		}
	}
}
