using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.93.0")]
internal class Update2147418090CrawledPropertyAsEnumAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema to mark crawled property 00020329-0000-0000-C000-000000000046:#2147418090 as enum.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18133776u, string.Format(CultureInfo.InvariantCulture, "Update crawled property '00020329-0000-0000-C000-000000000046:#2147418090' to become enum."));
		using SqlCommand sqlCommand = new SqlCommand("UPDATE dbo.MSSCrawledProperties SET PropertyNameIsEnum = 1, LastModified = CURRENT_TIMESTAMP   WHERE Propset = '00020329-0000-0000-C000-000000000046' AND PropertyName = '2147418090' AND SchemaId = 0");
		sqlCommand.CommandType = CommandType.Text;
		((SPDatabaseAction)this).SqlSession.ExecuteNonQuery(sqlCommand);
	}
}
