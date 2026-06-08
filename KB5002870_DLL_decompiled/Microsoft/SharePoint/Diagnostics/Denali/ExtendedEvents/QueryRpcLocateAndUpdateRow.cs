using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcLocateAndUpdateRow : SqlDenaliExtendedEvent
{
	public ulong KeyAccessor { get; set; }

	public ulong KeyAccessorBindings { get; set; }

	public uint KeyAccessorBufferSize { get; set; }

	public ulong DataAccessor { get; set; }

	public ulong DataAccessorBindings { get; set; }

	public uint DataAccessorBufferSize { get; set; }

	public bool UseLocalRowset { get; set; }

	public override string EventName => "sqlserver.query_rpc_locate_and_update_row";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			KeyAccessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			KeyAccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			KeyAccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DataAccessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DataAccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DataAccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
