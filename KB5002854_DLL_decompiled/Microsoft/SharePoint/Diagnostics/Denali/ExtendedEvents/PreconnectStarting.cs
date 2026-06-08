using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PreconnectStarting : SqlDenaliExtendedEvent
{
	public SqlserverPreconnectType PreconnectType { get; set; }

	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public SqlserverObjectType ObjectType { get; set; }

	public string ObjectName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.preconnect_starting";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PreconnectType = (SqlserverPreconnectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ObjectName = value;
			break;
		case 5:
			DatabaseName = value;
			break;
		}
	}
}
