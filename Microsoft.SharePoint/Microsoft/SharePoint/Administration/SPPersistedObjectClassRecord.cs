using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000964 RID: 2404
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 32)]
	internal struct SPPersistedObjectClassRecord
	{
		// Token: 0x060063BB RID: 25531 RVA: 0x002EEE76 File Offset: 0x002ED076
		public SPPersistedObjectClassRecord(Guid id, Guid baseClassId)
		{
			this.Id = id;
			this.BaseClassId = baseClassId;
		}

		// Token: 0x060063BC RID: 25532 RVA: 0x002EEE88 File Offset: 0x002ED088
		public override string ToString()
		{
			Type type = SPTypeSerializer.s_TypeGuidMap[this.BaseClassId];
			return string.Format(CultureInfo.InvariantCulture, "Id={0}, BaseClassId={1} [{2}]", new object[]
			{
				this.Id,
				this.BaseClassId,
				(type == null) ? string.Empty : type.FullName
			});
		}

		// Token: 0x04003B82 RID: 15234
		[FieldOffset(0)]
		public Guid Id;

		// Token: 0x04003B83 RID: 15235
		[FieldOffset(16)]
		public Guid BaseClassId;
	}
}
