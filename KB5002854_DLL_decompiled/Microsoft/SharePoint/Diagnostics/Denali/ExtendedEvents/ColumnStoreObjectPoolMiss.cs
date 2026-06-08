using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ColumnStoreObjectPoolMiss : SqlDenaliExtendedEvent
{
	public SqlserverColumnstoreObjectType ObjectType { get; set; }

	public ulong DatabaseId { get; set; }

	public ulong HobtId { get; set; }

	public ulong ColumnId { get; set; }

	public ulong ObjectId { get; set; }

	public override string EventName => "sqlserver.column_store_object_pool_miss";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ObjectType = (SqlserverColumnstoreObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ColumnId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
