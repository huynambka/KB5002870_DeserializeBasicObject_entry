using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldLinkEntityData", ServerTypeId = "60ef85b1-1d32-49a1-8d99-c6f66f84fb0a", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class SPFieldLinkEntityData
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string FieldInternalName { get; set; }

	[ClientCallable]
	public bool Hidden { get; set; }

	[ClientCallable]
	public bool Required { get; set; }
}
