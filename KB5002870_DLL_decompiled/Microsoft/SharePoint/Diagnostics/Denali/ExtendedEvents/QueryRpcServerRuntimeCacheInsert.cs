using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcServerRuntimeCacheInsert : SqlDenaliExtendedEvent
{
	public SqlserverRpcRequestType RequestType { get; set; }

	public uint DbId { get; set; }

	public uint TableId { get; set; }

	public uint IndexId { get; set; }

	public uint HashValue { get; set; }

	public bool Inserted { get; set; }

	public string CacheUniqueId { get; set; }

	public override string EventName => "sqlserver.query_rpc_server_runtime_cache_insert";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RequestType = (SqlserverRpcRequestType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DbId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			HashValue = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Inserted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			CacheUniqueId = value;
			break;
		}
	}
}
