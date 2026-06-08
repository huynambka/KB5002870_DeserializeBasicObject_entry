using System.Runtime.Serialization;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
public enum DirectionType
{
	[EnumMember]
	In = 1,
	[EnumMember]
	Out,
	[EnumMember]
	InOut,
	[EnumMember]
	Return
}
