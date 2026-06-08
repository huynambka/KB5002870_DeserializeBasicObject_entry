using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

internal abstract class UpdateIsDeletedColumnOnMspWebAdminTable : PDEUpgraderAction
{
	public override void Upgrade()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		((SPAction)this).Log.WriteLog("Upgrading content database from a project sequence: Updating WADMIN_IS_DELETED column based on SPSite state.", (LogLevel)3);
		object upgradableObject = ((SPAction)this).UpgradableObject;
		SPContentDatabase val = (SPContentDatabase)((upgradableObject is SPContentDatabase) ? upgradableObject : null);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			SPSiteQuery val2 = new SPSiteQuery(val);
			IEnumerable<Guid> enumerable = ((IEnumerable<SPSiteInfo>)val2.Execute()).Select((SPSiteInfo siteInfo) => siteInfo.SiteId);
			string cmdText = $"UPDATE [{DataStoreEnum.PublishedStore.GetSchemaName(DatabaseType.Content)}].MSP_WEB_ADMIN SET WADMIN_IS_DELETED = 1, WADMIN_SETTINGS_VERSION = NEWID() WHERE SiteId NOT IN (SELECT Item from @SiteIds)";
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.Parameters.Add(PSDatabaseUtility.CreateSqlTableParameter("@siteIds", PSDatabaseUtility.IEnumerableToSqlDataRecords(enumerable, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), DataStoreEnum.TypeStore.GetSchemaName(DatabaseType.Content) + ".UniqueGuidArray"));
			((SPDatabaseAction)this).SqlSession.ExecuteNonQuery(sqlCommand);
		}
		((SPAction)this).Log.WriteLog("Done upgrading content database from a project sequence: Updating WADMIN_IS_DELETED column based on SPSite state.", (LogLevel)3);
	}
}
