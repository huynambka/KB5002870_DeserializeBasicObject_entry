using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RpcStarting : SqlDenaliExtendedEvent
{
	public SqlserverConnectionResetOption ConnectionResetOption { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public byte[] DataStream { get; set; }

	public override string EventName => "sqlserver.rpc_starting";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ConnectionResetOption = (SqlserverConnectionResetOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectName = value;
			break;
		case 2:
			Statement = value;
			break;
		case 3:
			DataStream = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
