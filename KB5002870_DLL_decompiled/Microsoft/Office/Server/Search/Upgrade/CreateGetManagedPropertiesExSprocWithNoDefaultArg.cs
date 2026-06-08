using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.26.0")]
internal class CreateGetManagedPropertiesExSprocWithNoDefaultArg : SearchAdminDatabaseAction
{
	public override string Description => "Create GetManagedPropertiesEx sproc with NoDefaultSchema argument.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5001808u, string.Format(CultureInfo.InvariantCulture, "Create GetManagedPropertiesEx sproc with NoDefaultSchema argument in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.CreateGetManagedPropertiesExSprocWithNoDefaultArg);
	}
}
