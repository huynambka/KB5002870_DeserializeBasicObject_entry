using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[Flags]
internal enum TypeDescriptorFlagsInternal : short
{
	None = 0,
	ChildrenContainRules = 0x800,
	ContainsReadOnly = 0x1000,
	ContainsFilterDescriptor = 0x2000,
	ContainsIdentifier = 0x4000
}
