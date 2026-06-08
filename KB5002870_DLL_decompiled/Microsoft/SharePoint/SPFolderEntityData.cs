using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FolderEntityData", ServerTypeId = "{0ffbd1db-e28a-42aa-a6ba-ccf4f2626a6b}", ClientLibraryTargets = (ClientLibraryTargets.JavaScript | ClientLibraryTargets.IntrinsicRESTful), ValueObject = true)]
internal class SPFolderEntityData
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	[PoundPercentUnsafe(ID = "a81cecf6-6c7c-4f8f-a264-382ff21c03ef")]
	public string ServerRelativeUrl { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public bool Overwrite { get; set; }
}
