using System.Runtime.Serialization;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
public enum MethodInstanceType
{
	[EnumMember]
	Finder = 1,
	[EnumMember]
	SpecificFinder = 2,
	[EnumMember]
	GenericInvoker = 4,
	[EnumMember]
	IdEnumerator = 5,
	[EnumMember]
	Scalar = 6,
	[EnumMember]
	AccessChecker = 7,
	[EnumMember]
	Creator = 8,
	[EnumMember]
	Updater = 9,
	[EnumMember]
	Deleter = 10,
	[EnumMember]
	ChangedIdEnumerator = 11,
	[EnumMember]
	DeletedIdEnumerator = 12,
	[EnumMember]
	AssociationNavigator = 13,
	[EnumMember]
	Associator = 14,
	[EnumMember]
	Disassociator = 15,
	[EnumMember]
	StreamAccessor = 16,
	[EnumMember]
	BinarySecurityDescriptorAccessor = 17,
	[EnumMember]
	BulkSpecificFinder = 20,
	[EnumMember]
	BulkAssociatedIdEnumerator = 22,
	[EnumMember]
	BulkAssociationNavigator = 23,
	[EnumMember]
	BulkIdEnumerator = 24,
	[EnumMember]
	EventSubscriber = 25,
	[EnumMember]
	EventUnsubscriber = 26
}
