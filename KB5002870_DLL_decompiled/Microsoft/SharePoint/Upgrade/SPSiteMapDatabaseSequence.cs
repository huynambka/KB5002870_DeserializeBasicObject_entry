using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSiteMapDatabaseAction))]
[BackwardsCompatibleSchemaVersion("16.0.0.0")]
[Guid("2AB5DA25-9A32-4148-9C4B-8B6FD7222E6A")]
[Phase(0)]
[TargetSchemaVersion("16.0.7.0")]
[TargetUpgradableObject(typeof(SPSiteMapDatabase))]
internal sealed class SPSiteMapDatabaseSequence : SPDatabaseWssSequence
{
	internal const string SiteMapTVFsForOrphanCheck = "16.0.3.0";

	internal const string SiteMapVersionColumn = "16.0.4.0";

	internal const string AddIndexOnVersionColumnSiteMapTable = "16.0.5.0";

	internal const string AddIndexOnVersionColumnExtensionMapTable = "16.0.6.0";

	internal const string AddMovedSitesTable = "16.0.7.0";

	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPSiteMapDBSqlSchema.SchemaBase.Copy();

	internal override SqlSchema UpgradedSqlSchema => SPSiteMapDBSqlSchema.SchemaLatest;

	private SPSiteMapDatabase SiteMapDatabase => base.UpgradableObject as SPSiteMapDatabase;

	protected override string DatabaseConnectionString => SiteMapDatabase.DatabaseConnectionString;
}
