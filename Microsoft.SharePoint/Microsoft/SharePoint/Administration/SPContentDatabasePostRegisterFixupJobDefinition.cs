using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000819 RID: 2073
	[Guid("4DC3D422-D9CC-4ED1-8598-6B30822F227A")]
	[Obfuscation(Exclude = true, Feature = "notouchmount", StripAfterObfuscation = true)]
	internal class SPContentDatabasePostRegisterFixupJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06005529 RID: 21801 RVA: 0x0029263F File Offset: 0x0029083F
		public SPContentDatabasePostRegisterFixupJobDefinition()
		{
		}

		// Token: 0x0600552A RID: 21802 RVA: 0x00292647 File Offset: 0x00290847
		public SPContentDatabasePostRegisterFixupJobDefinition(string name, SPWebApplication webApp)
			: base(name, webApp)
		{
		}

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x0600552B RID: 21803 RVA: 0x00292651 File Offset: 0x00290851
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ContentDatabasePostRegisterFixupJobName", new object[0]);
			}
		}

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x0600552C RID: 21804 RVA: 0x00292663 File Offset: 0x00290863
		public override string Description
		{
			get
			{
				return SPResource.GetString("ContentDatabasePostRegisterFixupJobDescription", new object[0]);
			}
		}

		// Token: 0x0600552D RID: 21805 RVA: 0x00292678 File Offset: 0x00290878
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(4322443U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting post register fixup early because the timer service signaled the job to stop.", new object[] { this.Name, contentDatabase });
				return;
			}
			if (contentDatabase.PostRegisterFixupFlags == 0)
			{
				ULS.SendTraceTag(4322444U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "{0} for [{1}]: Exiting post register fixup early there is nothing needed to fixup.", new object[] { this.Name, contentDatabase });
				return;
			}
			if (contentDatabase.IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag.ContentDatabaseObjectGeneralUpdate))
			{
				this.PostRegisterSPContentDatabaseObjectFixup(contentDatabase);
			}
			if (contentDatabase.IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag.ProjectWebInstanceObjectGeneralUpdate))
			{
				this.PostRegisterSPProjectWebInstanceObjectFixup();
			}
		}

		// Token: 0x0600552E RID: 21806 RVA: 0x0029270C File Offset: 0x0029090C
		private void PostRegisterSPContentDatabaseObjectFixup(SPContentDatabase database)
		{
			try
			{
				ULS.SendTraceTag(4322445U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start fixing up content database {0} of Id {1} after registering the object ...", new object[] { database.Name, database.Id });
				if (database.Exists)
				{
					SPDatabase.FarmAccountTakeOwnership(database);
					SPDatabase.WebApplicationTakeOwnership(database.WebApplication, database);
					SPUserCodeService.OnContentDatabaseAdd(database);
				}
				database.DatabaseId = database.Id;
				database.PromoteProperties();
				database.ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote);
				if (database.NeedsRefreshSiteMapOnAttach(SPFarm.Local.Id, database.WebApplication.Id))
				{
					database.RestoreSiteMap(database.WebApplication);
				}
				database.RemoteBlobStorageSettings.OnAttach();
				database.ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.RemoteBlobStorageSettingsUpdate);
				database.UpdateAlternateAccessMapping(database.WebApplication.AlternateUrls);
				try
				{
					database.CleanupAfterMount("dbo");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6329494U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to clean up content database {0} of Id {1}.  Exception: {2}", new object[]
					{
						database.Name,
						database.Id,
						ex.ToString()
					});
				}
				database.ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.ContentDatabaseObjectGeneralUpdate);
				database.Update();
				ULS.SendTraceTag(4322446U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Finish successfully fixing up content database {0} of Id {1} after registering the object.", new object[] { database.Name, database.Id });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4322447U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to fixing up content database {0} of Id {1} after registering the object. Timer job will retry later.  Exception: {2}", new object[]
				{
					database.Name,
					database.Id,
					ex2.ToString()
				});
			}
		}

		// Token: 0x0600552F RID: 21807 RVA: 0x002928E4 File Offset: 0x00290AE4
		private void PostRegisterSPProjectWebInstanceObjectFixup()
		{
		}

		// Token: 0x04003437 RID: 13367
		internal const string DefaultName = "job-post-register-fixup-contentdbs";
	}
}
