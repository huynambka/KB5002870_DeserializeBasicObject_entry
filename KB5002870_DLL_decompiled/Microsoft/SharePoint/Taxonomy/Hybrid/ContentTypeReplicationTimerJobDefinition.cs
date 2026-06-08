using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Cmdlet;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

public sealed class ContentTypeReplicationTimerJobDefinition : SPJobDefinition
{
	internal static readonly string TimerJobName = "Content Type Replication";

	[Persisted]
	private string graphApiEndpoint;

	[Persisted]
	private Uri localSiteUrl;

	[Persisted]
	private Guid localTermStoreId;

	public override string DisplayName => Resources.GetString("ContentTypeReplicationTimerJobName");

	public override string Description
	{
		get
		{
			TermStore localTermStoreById = TermStoreFactory.GetLocalTermStoreById(localSiteUrl, localTermStoreId);
			TaxonomyReplicationParameters replicationParameters = GetReplicationParameters(localTermStoreById);
			return Resources.GetFormattedString("ContentTypeReplicationTimerJobDescription", replicationParameters.RemoteHubUrl, localTermStoreById.Name, replicationParameters.IsReplicateAllPackages, replicationParameters.ContentTypeLastFullReplicationTimeUtc, replicationParameters.ContentTypeLastSuccessfulReplicationTimeUtc);
		}
	}

	public override bool EnableBackup => true;

	public string GraphApiEndpoint
	{
		get
		{
			return graphApiEndpoint;
		}
		set
		{
			graphApiEndpoint = value;
		}
	}

	internal Uri LocalSiteUrl => localSiteUrl;

	internal Guid LocalTermStoreId => localTermStoreId;

	public ContentTypeReplicationTimerJobDefinition()
	{
	}

	private ContentTypeReplicationTimerJobDefinition(Uri remoteHubSiteUrl, Uri localSiteUrl, TermStore localTermStore, string[] replicatedContentTypeNames, string[] replicatedContentTypeIds, bool isReplicateAllContentTypes)
		: base(TimerJobName, (SPService)(object)SPFarm.Local.TimerService, (SPServer)null, (SPJobLockType)2)
	{
		TaxonomyReplicationParameters replicationParameters = GetReplicationParameters(localTermStore);
		replicationParameters.RemoteHubUrl = remoteHubSiteUrl.AbsoluteUri;
		replicationParameters.IsReplicateAllPackages = isReplicateAllContentTypes;
		replicationParameters.ReplicatedPackagesIdAndMd5 = replicatedContentTypeIds;
		SetContentTypeReplicationParameters(replicationParameters, localTermStore);
		this.localSiteUrl = localSiteUrl;
		localTermStoreId = localTermStore.Id;
	}

	internal static void DeleteExistingJobDefinitions(TermStore localTermStore)
	{
		SPFarm local = SPFarm.Local;
		CommonUtilities.ConfirmNotNull(local, "farm");
		ContentTypeReplicationTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<ContentTypeReplicationTimerJobDefinition>(TimerJobName);
		TaxonomyReplicationParameters replicationParameters = new TaxonomyReplicationParameters();
		SetContentTypeReplicationParameters(replicationParameters, localTermStore);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			((SPPersistedObject)value).Delete();
			ULS.SendTraceTag(21862091u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted Content Type Replication timer job definition: {0}", ((SPPersistedObject)value).Id);
		}
	}

	public static ContentTypeReplicationTimerJobDefinition CreateDefinition(Uri remoteSiteUrl, Uri localSiteUrl, string localTermStoreName, string[] replicatedContentTypeNames)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(remoteSiteUrl, "remoteSiteUrl");
		CommonUtilities.ConfirmNotNull(localSiteUrl, "locaSiteUrl");
		CommonUtilities.ConfirmNotNull(localTermStoreName, "localTermStoreName");
		Uri uri = new Uri(remoteSiteUrl, "sites/contentTypeHub");
		checked
		{
			int num = Math.Abs(unchecked(uri.GetHashCode() % 5)) + 1;
			SPDailySchedule val = new SPDailySchedule();
			val.BeginHour = num - 1;
			val.BeginMinute = 0;
			val.BeginSecond = 0;
			val.EndHour = num + 1;
			val.EndMinute = 59;
			val.EndSecond = 59;
			TermStore localTermStore = TermStoreFactory.GetLocalTermStore(localSiteUrl, localTermStoreName);
			CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
			DeleteExistingJobDefinitions(localTermStore);
			bool flag = false;
			string[] array = null;
			TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore(remoteSiteUrl);
			CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
			RemoteService remoteService = new RemoteService(remoteTermStore);
			CommonUtilities.ConfirmNotNull(remoteService, "remoteService");
			if (replicatedContentTypeNames == null || replicatedContentTypeNames.Length == 0)
			{
				flag = true;
				array = new string[0];
			}
			else
			{
				for (int i = 0; i < replicatedContentTypeNames.Length; i++)
				{
					CommonUtilities.ConfirmNotNullOrEmpty(replicatedContentTypeNames[i], "replicatedContentTypeNames");
					replicatedContentTypeNames[i] = replicatedContentTypeNames[i].Trim();
				}
				HashSet<string> targetContentTypeNames = new HashSet<string>(replicatedContentTypeNames);
				array = new string[replicatedContentTypeNames.Length];
				flag = false;
				HashSet<string> hashSet = new HashSet<string>(remoteService.GetTargetContentTypeIds(targetContentTypeNames).Values);
				hashSet.CopyTo(array);
			}
			ContentTypeReplicationTimerJobDefinition contentTypeReplicationTimerJobDefinition = new ContentTypeReplicationTimerJobDefinition(uri, localSiteUrl, localTermStore, replicatedContentTypeNames, array, flag);
			((SPJobDefinition)contentTypeReplicationTimerJobDefinition).Schedule = (SPSchedule)(object)val;
			ContentTypeReplicationTimerJobDefinition contentTypeReplicationTimerJobDefinition2 = contentTypeReplicationTimerJobDefinition;
			((SPPersistedObject)contentTypeReplicationTimerJobDefinition2).Update();
			ULS.SendTraceTag(21862092u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished scheduling Content Type Replication timer job for remote site: {0}", uri.AbsoluteUri);
			if (localTermStore.ContentTypePublishingHub == null || !SPSite.Exists(localTermStore.ContentTypePublishingHub))
			{
				SPCmdletSetSiteSubscriptionMetadataConfig sPCmdletSetSiteSubscriptionMetadataConfig = new SPCmdletSetSiteSubscriptionMetadataConfig();
				SPSite val2 = new SPSite(contentTypeReplicationTimerJobDefinition2.LocalSiteUrl.AbsoluteUri);
				try
				{
					sPCmdletSetSiteSubscriptionMetadataConfig.Identity = new SPSiteSubscriptionPipeBind(val2.SiteSubscription);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				sPCmdletSetSiteSubscriptionMetadataConfig.ServiceProxy = new SPMetadataServiceProxyCmdletPipeBind(localTermStore.SharedServiceProxy);
				sPCmdletSetSiteSubscriptionMetadataConfig.HubUri = contentTypeReplicationTimerJobDefinition2.LocalSiteUrl.AbsoluteUri;
				if (!sPCmdletSetSiteSubscriptionMetadataConfig.ProvisionSiteSubscriptionMetadataConfig())
				{
					ULS.SendTraceTag(22869598u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: Failed to provision site: {0} to be hub site of termstore: {1}", localSiteUrl, localTermStoreName);
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(22869599u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: Succeeded to provision site: {0} to be hub site of termstore: {1}", localSiteUrl, localTermStoreName);
			}
			return contentTypeReplicationTimerJobDefinition2;
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		TermStore localTermStoreById = TermStoreFactory.GetLocalTermStoreById(localSiteUrl, localTermStoreId);
		CommonUtilities.ConfirmNotNull(localTermStoreById, "localTermStore");
		TaxonomyReplicationParameters replicationParameters = GetReplicationParameters(localTermStoreById);
		SPSite val = new SPSite(localSiteUrl.AbsoluteUri);
		try
		{
			CommonUtilities.ConfirmNotNull(val, "site");
			HubSharedContentTypeManager hubSharedContentTypeManager = new HubSharedContentTypeManager(val.RootWeb);
			ContentTypeReplicationStatus contentTypeReplicationStatus = ContentTypeReplicationStatus.Successful;
			Exception ex = null;
			try
			{
				Uri endPointUrl = new Uri(new Uri(replicationParameters.RemoteHubUrl), "/_layouts/15/WsaUpload.ashx");
				ManagedWsaClient client = new ManagedWsaClient(endPointUrl);
				TaxonomyUserEngagement.Client = client;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22902471u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Hybrid Content Type: Failed to initialize the SLAPI client before replication: {0}", ex2);
			}
			DateTime utcNow = DateTime.UtcNow;
			bool flag = utcNow - replicationParameters.ContentTypeLastFullReplicationTimeUtc > Constants.ContentTypeFullReplicationInterval;
			TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_ReplicationStart", new Dictionary<string, object>
			{
				{ "fullReplication", flag },
				{ "lastUpdateTimeUtc", replicationParameters.ContentTypeLastUpdateTimeUtc },
				{ "lastRunTimeUtc", replicationParameters.ContentTypeLastRunTimeUtc }
			});
			ULS.SendTraceTag(22684505u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: Replicating on {0}, fullReplication: {1}, lastUpdateTimeUtc: {2}, lastRunTimeUtc: {3}", localSiteUrl, flag, replicationParameters.ContentTypeLastUpdateTimeUtc, replicationParameters.ContentTypeLastRunTimeUtc);
			try
			{
				contentTypeReplicationStatus |= hubSharedContentTypeManager.Replicate(localTermStoreById, ref replicationParameters, flag, GraphApiEndpoint);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				TaxonomyUserEngagement.WriteException(flag ? "SharePointHybridContentType_FullReplicationException" : "SharePointHybridContentType_IncrementalReplicationException", ex3, null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
				contentTypeReplicationStatus = (ContentTypeReplicationStatus)((ulong)contentTypeReplicationStatus | (ulong)(flag ? 2 : 4));
				ULS.SendTraceTag(22684506u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: Replication failed due to exception: {0}", ex3.ToString());
			}
			if (contentTypeReplicationStatus == ContentTypeReplicationStatus.Successful)
			{
				replicationParameters.ContentTypeLastSuccessfulReplicationTimeUtc = utcNow;
				if (flag)
				{
					replicationParameters.ContentTypeLastFullReplicationTimeUtc = utcNow;
				}
			}
			replicationParameters.ContentTypeLastRunTimeUtc = utcNow;
			TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_ReplicationResult", new Dictionary<string, object> { { "result", contentTypeReplicationStatus } }, (DateTime.UtcNow - utcNow).TotalMilliseconds);
			TaxonomyUserEngagement.Flush();
			SetContentTypeReplicationParameters(replicationParameters, localTermStoreById);
			if (ex != null)
			{
				if (flag)
				{
					throw new SPException(Resources.GetFormattedString("ContentTypeFullReplicationFailure", ex.Message));
				}
				throw new SPException(Resources.GetFormattedString("ContentTypeIncrementalReplicationFailure", ex.Message));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static TaxonomyReplicationParameters GetReplicationParameters(TermStore localTermStore)
	{
		TaxonomyReplicationParameters taxonomyReplicationParameters = localTermStore.SharedServiceProxy.GetTaxonomyReplicationParameters(localTermStore.PartitionId);
		if (taxonomyReplicationParameters == null)
		{
			taxonomyReplicationParameters = new TaxonomyReplicationParameters();
		}
		return taxonomyReplicationParameters;
	}

	private static void SetContentTypeReplicationParameters(TaxonomyReplicationParameters replicationParameters, TermStore localTermStore)
	{
		TaxonomyReplicationParameters replicationParameters2 = GetReplicationParameters(localTermStore);
		replicationParameters2.CopyValueFrom(replicationParameters, copyTaxonomyParameters: false, copyContentTypeParameters: true);
		localTermStore.SharedServiceProxy.SetTaxonomyReplicationParameters(localTermStore.PartitionId, replicationParameters2);
	}
}
