using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
[Flags]
public enum RelationshipType
{
	[EnumMember]
	None = 1,
	[EnumMember]
	Creator = 2,
	[EnumMember]
	Mentioned = 4,
	[EnumMember]
	RepliedTo = 8,
	[EnumMember]
	InThread = 0x10
}
