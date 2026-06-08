using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExchangeSpill : SqlDenaliExtendedEvent
{
	public uint QueryOperationNodeId { get; set; }

	public SqlserverEventOpcode Opcode { get; set; }

	public override string EventName => "sqlserver.exchange_spill";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			QueryOperationNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
