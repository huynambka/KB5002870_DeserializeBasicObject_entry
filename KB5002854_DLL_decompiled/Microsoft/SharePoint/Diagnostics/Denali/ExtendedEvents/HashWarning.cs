using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HashWarning : SqlDenaliExtendedEvent
{
	public SqlserverHashWarningType HashWarningType { get; set; }

	public uint QueryOperationNodeId { get; set; }

	public uint RecursionLevel { get; set; }

	public override string EventName => "sqlserver.hash_warning";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			HashWarningType = (SqlserverHashWarningType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			QueryOperationNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			RecursionLevel = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
