using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleDefinitionEntityData", ServerTypeId = "{0fe30e07-e34c-4e7f-b268-181000618a50}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class SPRoleDefinitionEntityData
{
	[ClientCallableConstraint(FixedId = "InvalidChars", Type = ClientCallableConstraintType.Custom, Value = "MUST not contain any of the following characters: /\\[]:|<>+=;,?*'\"@", Sequence = 3)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallable]
	public string Name { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable(Name = "BasePermissions")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPBasePermissions_Client BasePermissions { get; set; }
}
