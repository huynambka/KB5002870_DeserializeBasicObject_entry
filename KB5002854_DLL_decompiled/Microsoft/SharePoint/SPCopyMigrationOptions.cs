using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{E9C85D2D-0451-4B77-AE22-76365A2E9F0C}", ValueObject = true, Name = "CopyMigrationOptions")]
[SubsetCallableType]
public class SPCopyMigrationOptions
{
	[ClientCallable]
	public bool IgnoreVersionHistory { get; set; }

	[ClientCallable]
	public bool IsMoveMode { get; set; }

	[ClientCallable]
	public bool AllowSchemaMismatch { get; set; }

	[ClientCallable]
	public bool AllowSmallerVersionLimitOnDestination { get; set; }

	[ClientCallable]
	public SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }
}
