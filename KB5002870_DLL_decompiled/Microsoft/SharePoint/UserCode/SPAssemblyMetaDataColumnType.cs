namespace Microsoft.SharePoint.UserCode;

internal enum SPAssemblyMetaDataColumnType
{
	None,
	TwoByteFlags,
	FourByteFlags,
	TwoByteConstant,
	OneByteConstantOneBytePadding,
	FourByteConstant,
	Int32,
	Int64,
	TwoByteReservedShouldBe0,
	BlobHeapIndex,
	BlobHeapIndexReservedShouldBe0,
	StringHeapIndex,
	StringHeapIndexReservedShouldBe0,
	GuidHeapIndex,
	GuidHeapIndexReservedShouldBe0,
	TableIndex,
	CodedTableIndex
}
