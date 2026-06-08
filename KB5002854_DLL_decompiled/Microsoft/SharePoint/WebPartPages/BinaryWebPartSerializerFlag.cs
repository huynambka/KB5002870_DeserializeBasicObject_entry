using System;

namespace Microsoft.SharePoint.WebPartPages;

[Flags]
internal enum BinaryWebPartSerializerFlag
{
	None = 0,
	SerializeDefaultValues = 1,
	NoLinkFixup = 2,
	AllowNullWebPartManager = 4,
	PropertyMaskPersonalized = 0x10,
	PropertyMaskNonPersonalized = 0x20,
	PropertyMaskIPersonalizable = 0x40,
	PropertyMaskAttachedProperty = 0x80,
	PropertyMaskAll = 0xF0
}
