using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F7C RID: 8060
	internal enum SPAssemblyMetaDataColumnType
	{
		// Token: 0x0400D077 RID: 53367
		None,
		// Token: 0x0400D078 RID: 53368
		TwoByteFlags,
		// Token: 0x0400D079 RID: 53369
		FourByteFlags,
		// Token: 0x0400D07A RID: 53370
		TwoByteConstant,
		// Token: 0x0400D07B RID: 53371
		OneByteConstantOneBytePadding,
		// Token: 0x0400D07C RID: 53372
		FourByteConstant,
		// Token: 0x0400D07D RID: 53373
		Int32,
		// Token: 0x0400D07E RID: 53374
		Int64,
		// Token: 0x0400D07F RID: 53375
		TwoByteReservedShouldBe0,
		// Token: 0x0400D080 RID: 53376
		BlobHeapIndex,
		// Token: 0x0400D081 RID: 53377
		BlobHeapIndexReservedShouldBe0,
		// Token: 0x0400D082 RID: 53378
		StringHeapIndex,
		// Token: 0x0400D083 RID: 53379
		StringHeapIndexReservedShouldBe0,
		// Token: 0x0400D084 RID: 53380
		GuidHeapIndex,
		// Token: 0x0400D085 RID: 53381
		GuidHeapIndexReservedShouldBe0,
		// Token: 0x0400D086 RID: 53382
		TableIndex,
		// Token: 0x0400D087 RID: 53383
		CodedTableIndex
	}
}
