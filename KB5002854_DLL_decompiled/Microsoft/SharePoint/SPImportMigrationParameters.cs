using System;

namespace Microsoft.SharePoint;

[Serializable]
public class SPImportMigrationParameters : SPMigrationParameters
{
	public Guid WebId { get; set; }

	public SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }
}
