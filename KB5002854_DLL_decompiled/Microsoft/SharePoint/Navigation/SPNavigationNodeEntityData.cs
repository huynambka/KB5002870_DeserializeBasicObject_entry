using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "NavigationNodeEntityData", ServerTypeId = "{bbadad58-037c-4d0d-8f81-e6090cae80df}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
internal class SPNavigationNodeEntityData
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string Url { get; set; }

	[ClientCallable]
	public bool IsVisible { get; set; }
}
