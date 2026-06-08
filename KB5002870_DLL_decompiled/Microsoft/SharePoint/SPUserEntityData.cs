using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserEntityData", ServerTypeId = "{a8f3dda1-bc41-46fa-a5e5-683853a83d5a}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
internal class SPUserEntityData
{
	[ClientCallable(Name = "Title")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	public string Name { get; set; }

	[ClientCallable]
	public string Email { get; set; }

	[ClientCallable]
	public string LoginName { get; set; }
}
