using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AlwaysonDdlExecuted : SqlDenaliExtendedEvent
{
	public SqlserverAlwaysonDdlAction DdlAction { get; set; }

	public SqlserverDdlOpcode DdlPhase { get; set; }

	public string Statement { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public string AvailabilityGroupName { get; set; }

	public override string EventName => "sqlserver.alwayson_ddl_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DdlAction = (SqlserverAlwaysonDdlAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DdlPhase = (SqlserverDdlOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Statement = value;
			break;
		case 3:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 4:
			AvailabilityGroupName = value;
			break;
		}
	}
}
