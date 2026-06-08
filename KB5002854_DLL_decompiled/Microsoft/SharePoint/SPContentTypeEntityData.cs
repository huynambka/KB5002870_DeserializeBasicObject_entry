using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ContentTypeEntityData", ServerTypeId = "30e94405-dfd3-472e-b5d7-637ce8e9586c", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
internal class SPContentTypeEntityData
{
	[ClientCallable]
	public string ParentContentTypeId { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinLength, Value = 1)]
	[ClientCallable]
	public string Group { get; set; }

	[ClientCallable]
	public string Description { get; set; }
}
