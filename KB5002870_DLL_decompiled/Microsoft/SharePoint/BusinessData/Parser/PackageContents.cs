using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Parser;

[DataContract(Name = "PackageContents", Namespace = "Microsoft.SharePoint.BusinessData")]
[Flags]
public enum PackageContents
{
	[EnumMember]
	None = 0,
	[EnumMember]
	Model = 1,
	[EnumMember]
	LocalizedNames = 2,
	[EnumMember]
	Permissions = 4,
	[EnumMember]
	Properties = 8,
	[EnumMember]
	InlineProxies = 0x10,
	[EnumMember]
	All = 0x1F
}
