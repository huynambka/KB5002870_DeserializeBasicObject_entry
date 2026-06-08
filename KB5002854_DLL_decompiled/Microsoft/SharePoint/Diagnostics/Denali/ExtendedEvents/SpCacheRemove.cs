using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SpCacheRemove : SqlDenaliExtendedEvent
{
	public SqlserverObjectType ObjectType { get; set; }

	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public SqlserverSpCacheRemoveMethod RemoveMethod { get; set; }

	public string ObjectName { get; set; }

	public string CachedText { get; set; }

	public string DatabaseName { get; set; }

	public byte[] PlanHandle { get; set; }

	public override string EventName => "sqlserver.sp_cache_remove";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RemoveMethod = (SqlserverSpCacheRemoveMethod)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ObjectName = value;
			break;
		case 5:
			CachedText = value;
			break;
		case 6:
			DatabaseName = value;
			break;
		case 7:
			PlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
