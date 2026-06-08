using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPFileStreamSchema : byte
{
	FileSchemaMask = 3,
	InternalDoNotUseMask = 0xC,
	CellSchemaMask = 0x30,
	HostBlobStoreSchemaMask = 0xC0,
	FileSchemaNoStream = 0,
	FileSchemaNative = 1,
	FileSchemaShredded = 2,
	CellSchemaIsGenericFda = 0,
	CellSchemaIsNonGenericFda = 0x10,
	CellSchemaIsOneNoteToc = 0x20,
	HostBlobStoreSchemaPreBeta1Tagging = 0,
	HostBlobStoreSchemaRtmTagging = 0x40,
	Unknown = byte.MaxValue
}
