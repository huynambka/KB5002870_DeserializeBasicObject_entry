using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200155B RID: 5467
	[AttributeUsage(AttributeTargets.Class)]
	internal sealed class ParentAttribute : Attribute
	{
		// Token: 0x0600E00E RID: 57358 RVA: 0x00588D97 File Offset: 0x00586F97
		public ParentAttribute(Type typ)
		{
			this.ParentClass = typ;
		}

		// Token: 0x04008CFC RID: 36092
		public readonly Type ParentClass;
	}
}
