using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02002719 RID: 10009
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPScaleOutDatabaseDataRange : SPScaleOutDataRange
	{
		// Token: 0x0601823A RID: 98874 RVA: 0x0091E731 File Offset: 0x0091C931
		internal SPScaleOutDatabaseDataRange(Guid scaleOutDatabaseId, byte[] rangeStart, byte[] rangeEnd, byte[] lowerSubRangePoint, SPScaleOutDatabaseSubRangeMode lowerSubRangeMode, byte[] upperSubRangePoint, SPScaleOutDatabaseSubRangeMode upperSubRangeMode)
			: base(rangeStart, rangeEnd, lowerSubRangePoint, lowerSubRangeMode, upperSubRangePoint, upperSubRangeMode)
		{
			this.ScaleOutDatabaseId = scaleOutDatabaseId;
		}

		// Token: 0x17007455 RID: 29781
		// (get) Token: 0x0601823B RID: 98875 RVA: 0x0091E74A File Offset: 0x0091C94A
		// (set) Token: 0x0601823C RID: 98876 RVA: 0x0091E752 File Offset: 0x0091C952
		public Guid ScaleOutDatabaseId { get; private set; }

		// Token: 0x0601823D RID: 98877 RVA: 0x0091E75C File Offset: 0x0091C95C
		internal SPScaleOutDatabaseDataRange Clone()
		{
			return new SPScaleOutDatabaseDataRange(this.ScaleOutDatabaseId, base.RangeStart, base.RangeEnd, base.LowerSubRangePoint, base.LowerSubRangeMode, base.UpperSubRangePoint, base.UpperSubRangeMode);
		}
	}
}
