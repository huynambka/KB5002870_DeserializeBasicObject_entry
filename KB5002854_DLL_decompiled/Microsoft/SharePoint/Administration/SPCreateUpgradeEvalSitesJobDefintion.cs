using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("599DF92A-B3AE-4B35-891D-581A70689713")]
[Obfuscation(Exclude = true, Feature = "previewsites", StripAfterObfuscation = true)]
internal class SPCreateUpgradeEvalSitesJobDefintion : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-create-upgrade-eval-sites";

	public override string DisplayName => SPResource.GetString("CreatePreviewSitesJobName");

	public override string Description => SPResource.GetString("CreatePreviewSitesJobDescription");

	public SPCreateUpgradeEvalSitesJobDefintion()
	{
	}

	public SPCreateUpgradeEvalSitesJobDefintion(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		IEnumerable<SPPreviewSiteRequest> pendingRequestsBatch = SPPreviewSitesManager.GetPendingRequestsBatch(contentDatabase);
		SPDatabaseSnapshot sPDatabaseSnapshot = null;
		try
		{
			foreach (SPPreviewSiteRequest item in pendingRequestsBatch)
			{
				if (jobState.ShouldStop)
				{
					break;
				}
				try
				{
					if (sPDatabaseSnapshot == null && contentDatabase.Snapshots.IsSnapshotSupported)
					{
						sPDatabaseSnapshot = contentDatabase.Snapshots.CreateSnapshot();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(911496u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Unable to create db snapshot for db [{0}]. Cannot create eval sites for site collections in this db. Exception: {1}", contentDatabase.Name, ex.ToString());
					throw;
				}
				using SPEvalSiteCreator sPEvalSiteCreator = new SPEvalSiteCreator(item, contentDatabase);
				try
				{
					sPEvalSiteCreator.Create(sPDatabaseSnapshot);
				}
				catch (FileNotFoundException)
				{
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(3551808u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Create eval sites job: Error while processing eval site requests for db [{0}]. Cannot create eval sites for site id {1} with site subscription id {2} and retry count {3}. Exception: {4}", contentDatabase.Name, item.SiteId, item.SiteSubscriptionId, item.RetryCount, ex3.ToString());
				}
			}
		}
		finally
		{
			sPDatabaseSnapshot?.Delete();
		}
	}
}
