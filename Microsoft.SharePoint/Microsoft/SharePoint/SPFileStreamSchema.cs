using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001466 RID: 5222
	[Flags]
	internal enum SPFileStreamSchema : byte
	{
		// Token: 0x040085DC RID: 34268
		FileSchemaMask = 3,
		// Token: 0x040085DD RID: 34269
		InternalDoNotUseMask = 12,
		// Token: 0x040085DE RID: 34270
		CellSchemaMask = 48,
		// Token: 0x040085DF RID: 34271
		HostBlobStoreSchemaMask = 192,
		// Token: 0x040085E0 RID: 34272
		FileSchemaNoStream = 0,
		// Token: 0x040085E1 RID: 34273
		FileSchemaNative = 1,
		// Token: 0x040085E2 RID: 34274
		FileSchemaShredded = 2,
		// Token: 0x040085E3 RID: 34275
		CellSchemaIsGenericFda = 0,
		// Token: 0x040085E4 RID: 34276
		CellSchemaIsNonGenericFda = 16,
		// Token: 0x040085E5 RID: 34277
		CellSchemaIsOneNoteToc = 32,
		// Token: 0x040085E6 RID: 34278
		HostBlobStoreSchemaPreBeta1Tagging = 0,
		// Token: 0x040085E7 RID: 34279
		HostBlobStoreSchemaRtmTagging = 64,
		// Token: 0x040085E8 RID: 34280
		Unknown = 255
	}
}
