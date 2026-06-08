using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200155C RID: 5468
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class ChildAttribute : Attribute
	{
		// Token: 0x0600E00F RID: 57359 RVA: 0x00588DA6 File Offset: 0x00586FA6
		public ChildAttribute(Type typ)
		{
			this.ChildClass = typ;
		}

		// Token: 0x04008CFD RID: 36093
		public readonly Type ChildClass;
	}
}
