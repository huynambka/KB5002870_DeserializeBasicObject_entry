using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200271A RID: 10010
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPScaleOutDatabaseDataState
	{
		// Token: 0x0601823E RID: 98878 RVA: 0x0091E79A File Offset: 0x0091C99A
		internal SPScaleOutDatabaseDataState(int partitionCount, long totalWeight, SPScaleOutDatabaseDataRange range, SPDatabase database)
		{
			this.PartitionCount = partitionCount;
			this.TotalWeight = totalWeight;
			this.Range = range;
			this.Database = database;
		}

		// Token: 0x17007456 RID: 29782
		// (get) Token: 0x0601823F RID: 98879 RVA: 0x0091E7BF File Offset: 0x0091C9BF
		// (set) Token: 0x06018240 RID: 98880 RVA: 0x0091E7C7 File Offset: 0x0091C9C7
		public int PartitionCount { get; private set; }

		// Token: 0x17007457 RID: 29783
		// (get) Token: 0x06018241 RID: 98881 RVA: 0x0091E7D0 File Offset: 0x0091C9D0
		// (set) Token: 0x06018242 RID: 98882 RVA: 0x0091E7D8 File Offset: 0x0091C9D8
		public long TotalWeight { get; private set; }

		// Token: 0x17007458 RID: 29784
		// (get) Token: 0x06018243 RID: 98883 RVA: 0x0091E7E1 File Offset: 0x0091C9E1
		// (set) Token: 0x06018244 RID: 98884 RVA: 0x0091E7E9 File Offset: 0x0091C9E9
		public SPScaleOutDatabaseDataRange Range { get; private set; }

		// Token: 0x17007459 RID: 29785
		// (get) Token: 0x06018245 RID: 98885 RVA: 0x0091E7F2 File Offset: 0x0091C9F2
		// (set) Token: 0x06018246 RID: 98886 RVA: 0x0091E7FA File Offset: 0x0091C9FA
		public SPDatabase Database { get; private set; }
	}
}
