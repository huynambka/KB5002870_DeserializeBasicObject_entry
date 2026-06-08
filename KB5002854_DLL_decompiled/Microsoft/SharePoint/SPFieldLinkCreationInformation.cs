using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldLinkCreationInformation", ServerTypeId = "63fb2c92-8f65-4bbb-a658-b6cd294403f4", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ValueObject = true)]
internal class SPFieldLinkCreationInformation
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPField Field { get; set; }
}
