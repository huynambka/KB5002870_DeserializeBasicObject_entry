using System.Runtime.Serialization;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
public enum FilterType
{
	[EnumMember]
	Comparison = 1,
	[EnumMember]
	LastId = 3,
	[EnumMember]
	Limit = 4,
	[EnumMember]
	PageNumber = 5,
	[EnumMember]
	Password = 6,
	[EnumMember]
	SsoTicket = 8,
	[EnumMember]
	Timestamp = 9,
	[EnumMember]
	UserContext = 10,
	[EnumMember]
	Username = 11,
	[EnumMember]
	UserProfile = 12,
	[EnumMember]
	Wildcard = 13,
	[EnumMember]
	Input = 14,
	[EnumMember]
	Output = 15,
	[EnumMember]
	InputOutput = 16,
	[EnumMember]
	Batching = 17,
	[EnumMember]
	BatchingTermination = 18,
	[EnumMember]
	UserCulture = 19,
	[EnumMember]
	ActivityId = 20,
	[EnumMember]
	Sorting = 21
}
