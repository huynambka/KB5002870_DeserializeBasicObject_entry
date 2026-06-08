using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("4DC3D422-D9CC-4ED1-8598-6B30822F227A")]
[Obfuscation(Exclude = true, Feature = "notouchmount", StripAfterObfuscation = true)]
internal class SPContentDatabasePostRegisterFixupJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-post-register-fixup-contentdbs";

	public override string DisplayName => SPResource.GetString("ContentDatabasePostRegisterFixupJobName");

	public override string Description => SPResource.GetString("ContentDatabasePostRegisterFixupJobDescription");

	public SPContentDatabasePostRegisterFixupJobDefinition()
	{
	}

	public SPContentDatabasePostRegisterFixupJobDefinition(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(4322443u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting post register fixup early because the timer service signaled the job to stop.", Name, contentDatabase);
			return;
		}
		if (contentDatabase.PostRegisterFixupFlags == 0)
		{
			ULS.SendTraceTag(4322444u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "{0} for [{1}]: Exiting post register fixup early there is nothing needed to fixup.", Name, contentDatabase);
			return;
		}
		if (contentDatabase.IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag.ContentDatabaseObjectGeneralUpdate))
		{
			PostRegisterSPContentDatabaseObjectFixup(contentDatabase);
		}
		if (contentDatabase.IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag.ProjectWebInstanceObjectGeneralUpdate))
		{
			PostRegisterSPProjectWebInstanceObjectFixup();
		}
	}

	private void PostRegisterSPContentDatabaseObjectFixup(SPContentDatabase database)
	{
		try
		{
			ULS.SendTraceTag(4322445u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start fixing up content database {0} of Id {1} after registering the object ...", database.Name, database.Id);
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
				ULS.SendTraceTag(6329494u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to clean up content database {0} of Id {1}.  Exception: {2}", database.Name, database.Id, ex.ToString());
			}
			database.ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.ContentDatabaseObjectGeneralUpdate);
			database.Update();
			ULS.SendTraceTag(4322446u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Finish successfully fixing up content database {0} of Id {1} after registering the object.", database.Name, database.Id);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4322447u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to fixing up content database {0} of Id {1} after registering the object. Timer job will retry later.  Exception: {2}", database.Name, database.Id, ex2.ToString());
		}
	}

	private void PostRegisterSPProjectWebInstanceObjectFixup()
	{
	}
}
