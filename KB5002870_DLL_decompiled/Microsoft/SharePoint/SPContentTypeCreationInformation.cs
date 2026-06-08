using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ContentTypeCreationInformation", ServerTypeId = "168f3091-4554-4f14-8866-b20d48e45b54", ValueObject = true)]
internal class SPContentTypeCreationInformation
{
	[ClientCallableConstraint(FixedId = "listNotNull", Type = ClientCallableConstraintType.Custom, Value = "The list the parent content type belongs to MUST be null.")]
	[ClientCallable]
	public SPContentType ParentContentType { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinLength, Value = 1)]
	[ClientCallable]
	public string Group { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public string Id { get; set; }
}
