using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200082F RID: 2095
	public sealed class SPAvailabilityGroupCollection : SPPersistedChildCollection<SPAvailabilityGroup>
	{
		// Token: 0x0600563C RID: 22076 RVA: 0x0029BF58 File Offset: 0x0029A158
		public SPAvailabilityGroupCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
