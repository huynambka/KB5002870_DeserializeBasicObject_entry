using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid.Cmdlet;

[Cmdlet("Stop", "SPTaxonomyReplication")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class SPCmdletStopSPTaxonomyReplication : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public PSCredential Credential { get; set; }

	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		CodeToRunWithRetries val = null;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.HybridTaxonomy))
		{
			throw new NotImplementedException();
		}
		SPFarm local = SPFarm.Local;
		CommonUtilities.ConfirmNotNull(local, "farm");
		TaxonomyGroupsReplicationTimerJobDefinition job = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<TaxonomyGroupsReplicationTimerJobDefinition>("Taxonomy Groups Replication");
		CommonUtilities.ConfirmNotNull(job, "job");
		Uri remoteSiteUrl = job.RemoteSiteUrl;
		Uri localSiteUrl = job.LocalSiteUrl;
		string localTermStoreName = job.LocalTermStoreName;
		DateTime lastGetChangesTimeForRemoteDatabase = job.LastGetChangesTimeForRemoteDatabase;
		ReadOnlyCollection<Guid> replicatedGroupGuids = job.ReplicatedGroupGuids;
		bool isReplicateAllGroups = job.IsReplicateAllGroups;
		if (!((SPJobDefinition)job).IsDisabled)
		{
			TaxonomyGroupsReplicationTimerJobDefinition taxonomyGroupsReplicationTimerJobDefinition = job;
			if (val == null)
			{
				val = (CodeToRunWithRetries)delegate
				{
					((SPJobDefinition)job).IsDisabled = true;
					((SPPersistedObject)job).Update();
				};
			}
			((SPPersistedObject)taxonomyGroupsReplicationTimerJobDefinition).RunWithConcurrencyRetries(val);
		}
		int num = 0;
		DateTime utcNow = DateTime.UtcNow;
		bool isIncremental = false;
		bool isFullProperties = true;
		HybridTaxonomyStatus hybridTaxonomyStatus;
		while (true)
		{
			try
			{
				TermStore localTermStore = TermStoreFactory.GetLocalTermStore(localSiteUrl, localTermStoreName);
				CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
				TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore(remoteSiteUrl, Credential.UserName, Credential.Password);
				CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
				HashSet<Guid> targetGroupIds;
				if (isReplicateAllGroups)
				{
					RemoteService remoteService = new RemoteService(remoteTermStore);
					HashSet<Guid> allGroupIds = remoteService.GetAllGroupIds();
					targetGroupIds = new HashSet<Guid>(replicatedGroupGuids.Union(allGroupIds));
				}
				else
				{
					targetGroupIds = new HashSet<Guid>(replicatedGroupGuids);
				}
				hybridTaxonomyStatus = localTermStore.Replicate(remoteTermStore, isIncremental, isFullProperties, targetGroupIds, lastGetChangesTimeForRemoteDatabase, out var _);
			}
			catch (Exception ex)
			{
				num = checked(num + 1);
				if (num == 3)
				{
					TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_StopReplicationException", ex, null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
					ULS.SendExceptionTag(18940748u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Full taxonomy replication failed in Stop-SPTaxonomyGroups!");
					TaxonomyUserEngagement.Flush();
					throw;
				}
				continue;
			}
			break;
		}
		IList<string> list = new List<string>();
		if ((hybridTaxonomyStatus & HybridTaxonomyStatus.IDMappingFailure) != 0)
		{
			ULS.SendTraceTag(19482265u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Stop taxonomy replication: Taxonomy replication has been performed but hits IDMapping failure");
		}
		if ((hybridTaxonomyStatus & HybridTaxonomyStatus.ItemOperationFailure) != 0)
		{
			list.Add(Resources.GetString("TaxonomyReplicationItemOperationFailure"));
		}
		if (list.Count > 0)
		{
			TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_StopReplicationExpectedException", new Dictionary<string, object>
			{
				{ "errorCode", list },
				{ "retryTimes", num }
			}, (DateTime.UtcNow - utcNow).TotalMilliseconds);
			TaxonomyUserEngagement.Flush();
			throw new SPException(Resources.GetFormattedString("TaxonomyReplicationExpectedFailureMessage", string.Join(string.Empty, list)));
		}
		ULS.SendTraceTag(18940749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy replication: the taxonomy groups replication is now stopped!");
		TaxonomyGroupsReplicationTimerJobDefinition.DeleteExistingJobDefinitions();
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_TimerJobStopped", new Dictionary<string, object> { { "retryTimes", num } }, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		TaxonomyUserEngagement.Flush();
	}
}
