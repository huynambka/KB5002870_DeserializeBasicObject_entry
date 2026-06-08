using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScaleOutDatabaseDataRange : SPScaleOutDataRange
{
	public Guid ScaleOutDatabaseId { get; private set; }

	internal SPScaleOutDatabaseDataRange(Guid scaleOutDatabaseId, byte[] rangeStart, byte[] rangeEnd, byte[] lowerSubRangePoint, SPScaleOutDatabaseSubRangeMode lowerSubRangeMode, byte[] upperSubRangePoint, SPScaleOutDatabaseSubRangeMode upperSubRangeMode)
		: base(rangeStart, rangeEnd, lowerSubRangePoint, lowerSubRangeMode, upperSubRangePoint, upperSubRangeMode)
	{
		ScaleOutDatabaseId = scaleOutDatabaseId;
	}

	internal SPScaleOutDatabaseDataRange Clone()
	{
		return new SPScaleOutDatabaseDataRange(ScaleOutDatabaseId, base.RangeStart, base.RangeEnd, base.LowerSubRangePoint, base.LowerSubRangeMode, base.UpperSubRangePoint, base.UpperSubRangeMode);
	}
}
