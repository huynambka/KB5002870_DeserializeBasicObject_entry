using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid.Cmdlet;

[Cmdlet("Stop", "SPContentTypeReplication")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class SPCmdletStopSPContentTypeReplication : SPCmdlet
{
	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		CodeToRunWithRetries val = null;
		SPFarm local = SPFarm.Local;
		CommonUtilities.ConfirmNotNull(local, "farm");
		ContentTypeReplicationTimerJobDefinition job = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<ContentTypeReplicationTimerJobDefinition>(ContentTypeReplicationTimerJobDefinition.TimerJobName);
		CommonUtilities.ConfirmNotNull(job, "job");
		Uri localSiteUrl = job.LocalSiteUrl;
		Guid localTermStoreId = job.LocalTermStoreId;
		bool flag = true;
		if (!((SPJobDefinition)job).IsDisabled)
		{
			ContentTypeReplicationTimerJobDefinition contentTypeReplicationTimerJobDefinition = job;
			if (val == null)
			{
				val = (CodeToRunWithRetries)delegate
				{
					((SPJobDefinition)job).IsDisabled = true;
					((SPPersistedObject)job).Update();
				};
			}
			((SPPersistedObject)contentTypeReplicationTimerJobDefinition).RunWithConcurrencyRetries(val);
		}
		TermStore localTermStoreById = TermStoreFactory.GetLocalTermStoreById(localSiteUrl, localTermStoreId);
		CommonUtilities.ConfirmNotNull(localTermStoreById, "localTermStore");
		TaxonomyReplicationParameters replicationParameters = ContentTypeReplicationTimerJobDefinition.GetReplicationParameters(localTermStoreById);
		DateTime utcNow = DateTime.UtcNow;
		SPSite val2 = new SPSite(localSiteUrl.AbsoluteUri);
		try
		{
			CommonUtilities.ConfirmNotNull(val2, "site");
			HubSharedContentTypeManager hubSharedContentTypeManager = new HubSharedContentTypeManager(val2.RootWeb);
			ContentTypeReplicationStatus contentTypeReplicationStatus = ContentTypeReplicationStatus.Successful;
			TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_ReplicationStart", new Dictionary<string, object>
			{
				{ "fullReplication", flag },
				{ "lastUpdateTimeUtc", replicationParameters.ContentTypeLastUpdateTimeUtc },
				{ "lastRunTimeUtc", replicationParameters.ContentTypeLastRunTimeUtc }
			});
			ULS.SendTraceTag(22869594u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: Replicating on {0}, fullReplication: {1}, lastUpdateTimeUtc: {2}, lastRunTimeUtc: {3}", localSiteUrl, flag, replicationParameters.ContentTypeLastUpdateTimeUtc, replicationParameters.ContentTypeLastRunTimeUtc);
			try
			{
				Console.WriteLine(Resources.GetString("ContentTypeStopReplicationBegin"));
				contentTypeReplicationStatus |= hubSharedContentTypeManager.Replicate(localTermStoreById, ref replicationParameters, flag, job.GraphApiEndpoint);
				if ((contentTypeReplicationStatus & ContentTypeReplicationStatus.IdMappingFailure) == ContentTypeReplicationStatus.IdMappingFailure)
				{
					Console.WriteLine(Resources.GetString("ContentTypeStopReplicationIdMappingFailure"));
				}
			}
			catch (Exception ex)
			{
				contentTypeReplicationStatus |= ContentTypeReplicationStatus.FullReplicationFailure;
				TaxonomyUserEngagement.WriteException("SharePointHybridContentType_StopReplicationException", ex, null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
				ULS.SendExceptionTag(22869595u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Hybrid Content Type: Full replication failed in Stop-SPContentTypeReplication!");
				TaxonomyUserEngagement.Flush();
				throw new SPException(Resources.GetFormattedString("ContentTypeFullReplicationFailure", ex.Message));
			}
			TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_ReplicationResult", new Dictionary<string, object> { { "result", contentTypeReplicationStatus } }, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		Console.WriteLine(Resources.GetString("ContentTypeStopReplicationBeginDelete"));
		ContentTypeReplicationTimerJobDefinition.DeleteExistingJobDefinitions(localTermStoreById);
		Console.WriteLine(Resources.GetString("ContentTypeStopReplicationFinish"));
		ULS.SendTraceTag(22869597u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Content type replicaiton: the content type replication is now stopped!");
		TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_TimerJobStopped", null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		TaxonomyUserEngagement.Flush();
	}
}
