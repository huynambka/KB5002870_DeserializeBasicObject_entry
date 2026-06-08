using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003009 RID: 12297
	[Flags]
	internal enum BinaryWebPartSerializerFlag
	{
		// Token: 0x04018F1E RID: 102174
		None = 0,
		// Token: 0x04018F1F RID: 102175
		SerializeDefaultValues = 1,
		// Token: 0x04018F20 RID: 102176
		NoLinkFixup = 2,
		// Token: 0x04018F21 RID: 102177
		AllowNullWebPartManager = 4,
		// Token: 0x04018F22 RID: 102178
		PropertyMaskPersonalized = 16,
		// Token: 0x04018F23 RID: 102179
		PropertyMaskNonPersonalized = 32,
		// Token: 0x04018F24 RID: 102180
		PropertyMaskIPersonalizable = 64,
		// Token: 0x04018F25 RID: 102181
		PropertyMaskAttachedProperty = 128,
		// Token: 0x04018F26 RID: 102182
		PropertyMaskAll = 240
	}
}
