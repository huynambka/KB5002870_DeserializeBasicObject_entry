using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true, Name = "MigrationNameConflictBehavior", ServerTypeId = "{7f6dd339-858e-4899-ab15-a2a03014b2ae}")]
[SubsetCallableType]
public enum SPMigrationNameConflictBehavior
{
	Fail,
	Replace,
	Rename
}
