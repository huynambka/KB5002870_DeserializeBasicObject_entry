using System;

namespace Microsoft.SharePoint;

[Serializable]
public class SPImportIngestionMigrationParameters : SPImportMigrationParameters
{
	public IngestionTaskKey IngestionTaskKey { get; set; }
}
