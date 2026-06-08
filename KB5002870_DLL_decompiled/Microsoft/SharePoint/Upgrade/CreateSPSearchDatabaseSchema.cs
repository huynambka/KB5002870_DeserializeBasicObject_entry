using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class CreateSPSearchDatabaseSchema : SPSearchDatabaseAction
{
	public override string Description => "Provision spsearch.sql file in [spsearch] schema.";

	public override void Upgrade()
	{
		using StreamReader sqlReader = SPSearchDatabaseExtension.GetFullSchemaStreamReader("Template\\sql\\spsearch.sql");
		ExecuteSql(sqlReader, 0);
	}
}
