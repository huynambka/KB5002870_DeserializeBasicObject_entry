using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ObjectCreated : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public SqlserverObjectType ObjectType { get; set; }

	public uint IndexId { get; set; }

	public int RelatedObjectId { get; set; }

	public SqlserverDdlOpcode DdlPhase { get; set; }

	public long TransactionId { get; set; }

	public string ObjectName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.object_created";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			RelatedObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DdlPhase = (SqlserverDdlOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ObjectName = value;
			break;
		case 8:
			DatabaseName = value;
			break;
		}
	}
}
