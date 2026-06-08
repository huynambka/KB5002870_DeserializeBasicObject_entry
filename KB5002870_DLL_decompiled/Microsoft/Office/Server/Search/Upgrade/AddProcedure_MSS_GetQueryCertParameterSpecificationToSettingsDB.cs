using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.100.0")]
internal class AddProcedure_MSS_GetQueryCertParameterSpecificationToSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add MSS_GetQueryCertParameterSpecification procedure.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(35414170u, string.Format(CultureInfo.InvariantCulture, "Add MSS_GetQueryCertParameterSpecification proc in SearchSettings database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddProcGetQueryCertParameterSpecification);
	}
}
