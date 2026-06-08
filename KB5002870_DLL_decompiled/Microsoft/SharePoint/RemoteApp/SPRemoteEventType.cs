using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteEventType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.SharePoint.Test")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum SPRemoteEventType
{
	[EnumMember]
	AppInstalled = 10701,
	[EnumMember]
	AppUpgraded = 10702,
	[EnumMember]
	AppUninstalling = 10703,
	[EnumMember]
	ItemAdding = 1,
	[EnumMember]
	ItemUpdating = 2,
	[EnumMember]
	ItemDeleting = 3,
	[EnumMember]
	ItemCheckingIn = 4,
	[EnumMember]
	ItemCheckingOut = 5,
	[EnumMember]
	ItemUncheckingOut = 6,
	[EnumMember]
	ItemAttachmentAdding = 7,
	[EnumMember]
	ItemAttachmentDeleting = 8,
	[EnumMember]
	ItemFileMoving = 9,
	[EnumMember]
	ItemVersionDeleting = 11,
	[EnumMember]
	FieldAdding = 101,
	[EnumMember]
	FieldUpdating = 102,
	[EnumMember]
	FieldDeleting = 103,
	[EnumMember]
	ListAdding = 104,
	[EnumMember]
	ListDeleting = 105,
	[EnumMember]
	SiteDeleting = 201,
	[EnumMember]
	WebDeleting = 202,
	[EnumMember]
	WebMoving = 203,
	[EnumMember]
	WebAdding = 204,
	[EnumMember]
	GroupAdding = 301,
	[EnumMember]
	GroupUpdating = 302,
	[EnumMember]
	GroupDeleting = 303,
	[EnumMember]
	GroupUserAdding = 304,
	[EnumMember]
	GroupUserDeleting = 305,
	[EnumMember]
	RoleDefinitionAdding = 306,
	[EnumMember]
	RoleDefinitionUpdating = 307,
	[EnumMember]
	RoleDefinitionDeleting = 308,
	[EnumMember]
	RoleAssignmentAdding = 309,
	[EnumMember]
	RoleAssignmentDeleting = 310,
	[EnumMember]
	InheritanceBreaking = 311,
	[EnumMember]
	InheritanceResetting = 312,
	[EnumMember]
	ItemAdded = 10001,
	[EnumMember]
	ItemUpdated = 10002,
	[EnumMember]
	ItemDeleted = 10003,
	[EnumMember]
	ItemCheckedIn = 10004,
	[EnumMember]
	ItemCheckedOut = 10005,
	[EnumMember]
	ItemUncheckedOut = 10006,
	[EnumMember]
	ItemAttachmentAdded = 10007,
	[EnumMember]
	ItemAttachmentDeleted = 10008,
	[EnumMember]
	ItemFileMoved = 10009,
	[EnumMember]
	ItemFileConverted = 10010,
	[EnumMember]
	ItemVersionDeleted = 10011,
	[EnumMember]
	FieldAdded = 10101,
	[EnumMember]
	FieldUpdated = 10102,
	[EnumMember]
	FieldDeleted = 10103,
	[EnumMember]
	ListAdded = 10104,
	[EnumMember]
	ListDeleted = 10105,
	[EnumMember]
	SiteDeleted = 10201,
	[EnumMember]
	WebDeleted = 10202,
	[EnumMember]
	WebMoved = 10203,
	[EnumMember]
	WebProvisioned = 10204,
	[EnumMember]
	WebRestored = 10205,
	[EnumMember]
	EntityInstanceAdded = 10601,
	[EnumMember]
	EntityInstanceUpdated = 10602,
	[EnumMember]
	EntityInstanceDeleted = 10603,
	[EnumMember]
	GroupAdded = 10301,
	[EnumMember]
	GroupUpdated = 10302,
	[EnumMember]
	GroupDeleted = 10303,
	[EnumMember]
	GroupUserAdded = 10304,
	[EnumMember]
	GroupUserDeleted = 10305,
	[EnumMember]
	RoleDefinitionAdded = 10306,
	[EnumMember]
	RoleDefinitionUpdated = 10307,
	[EnumMember]
	RoleDefinitionDeleted = 10308,
	[EnumMember]
	RoleAssignmentAdded = 10309,
	[EnumMember]
	RoleAssignmentDeleted = 10310,
	[EnumMember]
	InheritanceBroken = 10311,
	[EnumMember]
	InheritanceReset = 10312
}
