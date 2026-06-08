using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AvailabilityGroupLeaseExpired : SqlDenaliExtendedEvent
{
	public Guid AvailabilityGroupId { get; set; }

	public string AvailabilityGroupName { get; set; }

	public override string EventName => "sqlserver.availability_group_lease_expired";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 1:
			AvailabilityGroupName = value;
			break;
		}
	}
}
