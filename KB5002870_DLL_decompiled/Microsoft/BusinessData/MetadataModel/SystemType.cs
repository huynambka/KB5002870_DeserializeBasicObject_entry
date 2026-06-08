using System.Runtime.Serialization;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
public enum SystemType
{
	[EnumMember]
	Database = 1,
	[EnumMember]
	WebService = 2,
	[EnumMember]
	Custom = 6,
	[EnumMember]
	Wcf = 8,
	[EnumMember]
	DotNetAssembly = 9,
	[EnumMember]
	OData = 10
}
