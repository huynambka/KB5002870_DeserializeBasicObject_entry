using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QnParameterTable : SqlDenaliExtendedEvent
{
	public SqlserverQnParameterTableActivity Activity { get; set; }

	public string QueryNotificationXmlInformation { get; set; }

	public override string EventName => "sqlserver.qn_parameter_table";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Activity = (SqlserverQnParameterTableActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			QueryNotificationXmlInformation = value;
			break;
		}
	}
}
