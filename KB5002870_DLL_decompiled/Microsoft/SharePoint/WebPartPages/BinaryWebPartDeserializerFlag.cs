using System;

namespace Microsoft.SharePoint.WebPartPages;

[Flags]
internal enum BinaryWebPartDeserializerFlag
{
	None = 0,
	DataNeedsValidation = 1,
	TreatPropertyNamesAsCaseSensitive = 2,
	IVersioningSupportForPropertySetValueErrors = 4,
	IgnoreAttachedProperties = 8,
	ValidateDataIsNotVersion1 = 0x10
}
