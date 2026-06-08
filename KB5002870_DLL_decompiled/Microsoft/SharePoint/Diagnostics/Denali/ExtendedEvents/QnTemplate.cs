using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QnTemplate : SqlDenaliExtendedEvent
{
	public SqlserverQnTemplateActivity Activity { get; set; }

	public string QueryNotificationXmlInformation { get; set; }

	public override string EventName => "sqlserver.qn_template";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Activity = (SqlserverQnTemplateActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			QueryNotificationXmlInformation = value;
			break;
		}
	}
}
