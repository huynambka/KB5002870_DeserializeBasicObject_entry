using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryPreExecutionShowplan : SqlDenaliExtendedEvent
{
	public uint SourceDatabaseId { get; set; }

	public SqlserverObjectType ObjectType { get; set; }

	public int ObjectId { get; set; }

	public ushort NestLevel { get; set; }

	public int EstimatedRows { get; set; }

	public int EstimatedCost { get; set; }

	public string ObjectName { get; set; }

	public string ShowplanXml { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.query_pre_execution_showplan";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EstimatedRows = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			EstimatedCost = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ObjectName = value;
			break;
		case 7:
			ShowplanXml = value;
			break;
		case 8:
			DatabaseName = value;
			break;
		}
	}
}
