using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000968 RID: 2408
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 32)]
	internal struct SPPersistedObjectDependencyRecord
	{
		// Token: 0x060063C7 RID: 25543 RVA: 0x002EF154 File Offset: 0x002ED354
		public SPPersistedObjectDependencyRecord(Guid objectId, Guid dependantId)
		{
			this.ObjectId = objectId;
			this.DependantId = dependantId;
		}

		// Token: 0x060063C8 RID: 25544 RVA: 0x002EF164 File Offset: 0x002ED364
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "ObjectId={0}, DependantId={1}", new object[] { this.ObjectId, this.DependantId });
		}

		// Token: 0x04003B88 RID: 15240
		[FieldOffset(0)]
		public Guid ObjectId;

		// Token: 0x04003B89 RID: 15241
		[FieldOffset(16)]
		public Guid DependantId;
	}
}
