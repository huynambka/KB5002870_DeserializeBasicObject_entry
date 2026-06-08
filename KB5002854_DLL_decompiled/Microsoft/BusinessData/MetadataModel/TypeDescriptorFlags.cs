using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
[Flags]
public enum TypeDescriptorFlags : short
{
	[EnumMember]
	None = 0,
	[EnumMember]
	CreatorField = 1,
	[EnumMember]
	UpdaterField = 2,
	[EnumMember]
	PreUpdaterField = 4,
	[EnumMember]
	IsCollection = 8,
	[EnumMember]
	ReadOnly = 0x10,
	[EnumMember]
	Significant = 0x20,
	[EnumMember]
	IsSortInput = 0x40
}
