using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AdditionalMemoryGrant : SqlDenaliExtendedEvent
{
	public long RequestedMemoryKb { get; set; }

	public long GrantedMemoryKb { get; set; }

	public uint ResourcePoolId { get; set; }

	public override string EventName => "sqlserver.additional_memory_grant";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RequestedMemoryKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			GrantedMemoryKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ResourcePoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
