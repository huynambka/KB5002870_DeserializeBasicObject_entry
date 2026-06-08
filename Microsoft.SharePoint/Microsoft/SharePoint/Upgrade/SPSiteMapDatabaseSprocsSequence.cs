using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003351 RID: 13137
	[TargetSchemaVersion("16.0.14.0")]
	[Phase(1)]
	[BackwardsCompatibleSchemaVersion("16.0.0.0")]
	[ActionBaseType(typeof(SPSiteMapDatabaseSprocsAction))]
	[TargetUpgradableObject(typeof(SPSiteMapDatabase))]
	[Guid("0DECA304-F1D8-4625-ADF6-2B538B3FCDD2")]
	internal sealed class SPSiteMapDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009F3F RID: 40767
		// (get) Token: 0x0601ED19 RID: 126233 RVA: 0x00A9C5BE File Offset: 0x00A9A7BE
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[7]);
			}
		}

		// Token: 0x17009F40 RID: 40768
		// (get) Token: 0x0601ED1A RID: 126234 RVA: 0x00A9C5CC File Offset: 0x00A9A7CC
		private SPSiteMapDatabase SiteMapDatabase
		{
			get
			{
				return base.UpgradableObject as SPSiteMapDatabase;
			}
		}

		// Token: 0x0601ED1B RID: 126235 RVA: 0x00A9C5DC File Offset: 0x00A9A7DC
		public override void PostUpgrade()
		{
			base.PostUpgrade();
			try
			{
				if (this.SiteMapDatabase != null)
				{
					this.SiteMapDatabase.CreateContentSafeStoredProcedureRole();
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(6832212U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to set permissions on sprocs for some unexpected reason. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x040195CC RID: 103884
		internal const string SupportsSingletonSubscriptionLookups = "16.0.5.0";

		// Token: 0x040195CD RID: 103885
		internal const string SupportsRetrievingDeletedSiteInfoDatabases = "16.0.6.0";

		// Token: 0x040195CE RID: 103886
		internal const string SupportsGetContentDatabaseIds = "16.0.7.0";

		// Token: 0x040195CF RID: 103887
		internal const string SupportsExcludePathFilterInGetSiteInfoDatabases = "16.0.8.0";

		// Token: 0x040195D0 RID: 103888
		internal const string SupportsGetSiteCountBySubscriptionIdAndPathPrefix = "16.0.9.0";

		// Token: 0x040195D1 RID: 103889
		internal const string SupportsMovedSites = "16.0.10.0";

		// Token: 0x040195D2 RID: 103890
		internal const string GrantPermissionToMovedSitesSprocs = "16.0.11.0";

		// Token: 0x040195D3 RID: 103891
		internal const string SupportsExtensionMapV2 = "16.0.14.0";
	}
}
