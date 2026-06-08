using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebInfoCreationInformation", ServerTypeId = "{5143cf01-79b3-425c-96b2-6e8b34a45d03}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
internal class SPWebInfoCreationInformation
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Url { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint Language { get; set; }

	[ClientCallable]
	public string WebTemplate { get; set; }

	[ClientCallable]
	public bool UseUniquePermissions { get; set; }
}
