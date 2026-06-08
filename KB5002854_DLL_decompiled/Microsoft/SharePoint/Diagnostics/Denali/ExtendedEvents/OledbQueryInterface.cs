using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class OledbQueryInterface : SqlDenaliExtendedEvent
{
	public SqlserverEventOpcode Opcode { get; set; }

	public int Hresult { get; set; }

	public ulong Duration { get; set; }

	public string LinkedServerName { get; set; }

	public string ProviderName { get; set; }

	public string MethodName { get; set; }

	public string Parameters { get; set; }

	public override string EventName => "sqlserver.oledb_query_interface";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LinkedServerName = value;
			break;
		case 4:
			ProviderName = value;
			break;
		case 5:
			MethodName = value;
			break;
		case 6:
			Parameters = value;
			break;
		}
	}
}
