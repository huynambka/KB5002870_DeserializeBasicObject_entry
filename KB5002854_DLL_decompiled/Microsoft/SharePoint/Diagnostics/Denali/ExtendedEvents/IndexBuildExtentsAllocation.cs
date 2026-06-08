using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class IndexBuildExtentsAllocation : SqlDenaliExtendedEvent
{
	public uint ThreadInternalId { get; set; }

	public uint FileId { get; set; }

	public uint ExtentsNumber { get; set; }

	public uint BreaksNumber { get; set; }

	public uint FirstExtentId { get; set; }

	public override string EventName => "sqlserver.index_build_extents_allocation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ThreadInternalId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ExtentsNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			BreaksNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FirstExtentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
