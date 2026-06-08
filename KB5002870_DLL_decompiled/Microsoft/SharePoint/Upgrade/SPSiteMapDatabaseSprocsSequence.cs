using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSiteMapDatabaseSprocsAction))]
[BackwardsCompatibleSchemaVersion("16.0.0.0")]
[Guid("0DECA304-F1D8-4625-ADF6-2B538B3FCDD2")]
[Phase(1)]
[TargetSchemaVersion("16.0.14.0")]
[TargetUpgradableObject(typeof(SPSiteMapDatabase))]
internal sealed class SPSiteMapDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	internal const string SupportsSingletonSubscriptionLookups = "16.0.5.0";

	internal const string SupportsRetrievingDeletedSiteInfoDatabases = "16.0.6.0";

	internal const string SupportsGetContentDatabaseIds = "16.0.7.0";

	internal const string SupportsExcludePathFilterInGetSiteInfoDatabases = "16.0.8.0";

	internal const string SupportsGetSiteCountBySubscriptionIdAndPathPrefix = "16.0.9.0";

	internal const string SupportsMovedSites = "16.0.10.0";

	internal const string GrantPermissionToMovedSitesSprocs = "16.0.11.0";

	internal const string SupportsExtensionMapV2 = "16.0.14.0";

	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[7]);

	private SPSiteMapDatabase SiteMapDatabase => base.UpgradableObject as SPSiteMapDatabase;

	public override void PostUpgrade()
	{
		base.PostUpgrade();
		try
		{
			if (SiteMapDatabase != null)
			{
				SiteMapDatabase.CreateContentSafeStoredProcedureRole();
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6832212u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to set permissions on sprocs for some unexpected reason. {0}", ex.ToString());
		}
	}
}
