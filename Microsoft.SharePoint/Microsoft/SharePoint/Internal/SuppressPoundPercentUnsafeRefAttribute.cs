using System;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x02002E2F RID: 11823
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	public sealed class SuppressPoundPercentUnsafeRefAttribute : Attribute
	{
		// Token: 0x0601C973 RID: 117107 RVA: 0x009C1DB1 File Offset: 0x009BFFB1
		public SuppressPoundPercentUnsafeRefAttribute(params string[] ids)
		{
			this.SuppressedIds = ids;
		}

		// Token: 0x1700947E RID: 38014
		// (get) Token: 0x0601C974 RID: 117108 RVA: 0x009C1DC0 File Offset: 0x009BFFC0
		// (set) Token: 0x0601C975 RID: 117109 RVA: 0x009C1DC8 File Offset: 0x009BFFC8
		public string[] SuppressedIds { get; private set; }
	}
}
