using System;

namespace Cobalt.Zip;

[Flags]
public enum ZipGeneralPurposeBitFlag : ushort
{
	Encryption = 1,
	CompressionOption1 = 2,
	CompressionOption2 = 4,
	DataDescriptor = 8,
	EnhancedDeflate = 0x10,
	CompressedPatchedData = 0x20,
	StrongEncryption = 0x40,
	Bit07Unused = 0x80,
	Bit08Unused = 0x100,
	Bit09Unused = 0x200,
	Bit10Unused = 0x400,
	Utf8FileNameAndComments = 0x800,
	Bit12Reserved = 0x1000,
	MaskHeaderValues = 0x2000,
	Bit14Reserved = 0x4000,
	Bit15Reserved = 0x8000
}
