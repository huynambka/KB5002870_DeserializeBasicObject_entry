using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("08D6326C-A0D2-4da1-951D-97DA6B3078BF")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SpawnSitesJobDefinition : VariationsSpawnJobDefinitionBase
{
	internal static readonly Hashtable BulkOperationContext = new Hashtable();

	internal static readonly TimeSpan ContextLifeTime = new TimeSpan(5, 0, 0);

	internal static string DefaultTimerJobName => "VariationsSpawnSites";

	public override string Description => Resources.GetString("SpawnSitesJobDefinitionDescription");

	internal static Guid SpawnSitesWorkItemGuid => new Guid("5A4B0E0E-0579-4a5d-B233-C2932F031912");

	internal override string JobName => "SpawnVariationSitesJob";

	public override string DisplayName => Resources.GetString("TimerSpawnSitesJobTitle");

	public SpawnSitesJobDefinition()
	{
	}

	public SpawnSitesJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return SpawnSitesWorkItemGuid;
	}

	private static SpawnSitesPayLoadItem GetPayLoad(string textPayLoad)
	{
		if (string.IsNullOrEmpty(textPayLoad))
		{
			ULS.SendTraceTag(74000u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Unknown payload in Spawn sites work item. This work item will be dequeued");
			return null;
		}
		StringReader textReader = new StringReader(textPayLoad);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SpawnSitesPayLoadItem));
		try
		{
			return xmlSerializer.Deserialize(textReader) as SpawnSitesPayLoadItem;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(74001u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Aborting site spawn operation because payload was not in the expected format: {0}. Exception: {1}", textPayLoad, ex.Message);
		}
		return null;
	}

	protected override void PerformVariationsSpawn(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings)
	{
		CommonUtilities.ConfirmNotNull(workItem, "workItem");
		CommonUtilities.ConfirmNotNull(currentWeb, "currentWeb");
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Variation_SpawnSitesJob", TaggingUtilities.ReserveTag(17369047u), TaggingUtilities.ReserveTag(17369048u), TaggingUtilities.ReserveTag(17369049u), (SPLogType)0);
		SpawnSitesPayLoadItem payLoad = GetPayLoad(workItem.TextPayload);
		if (payLoad == null)
		{
			ULS.SendTraceTag(74002u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Aborting site spawn operation because payload could not be determined for site {0} possibly because this is pre-upgrade work item", currentWeb.ServerRelativeUrl);
			sPReliabilityMonitor.Success();
			return;
		}
		ReadOnlyCollection<VariationLabel> readOnlyCollection = VariationWorkItemHelper.DeserializeLabels(payLoad.targetVariationLabels, variationSettings);
		RelationshipsListUpgrader.EnsureFieldsIndexed(VariationContext.RootWeb);
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			SPLog instance = SPLog.GetInstance(typeof(PublishingFeatureHandler));
			RelationshipsListUpgrader relationshipsListUpgrader = new RelationshipsListUpgrader(instance);
			relationshipsListUpgrader.UpgradeRelationshipListV4(VariationContext.RootWeb);
		}
		IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsSiteAndListsLogCategory"), LongRunningOperationJob.OperationType.VariationSitePropagation, currentWeb);
		List<VariationCreateUpdateError> list = new List<VariationCreateUpdateError>();
		try
		{
			ULS.SendTraceTag(1651914097u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin SpawnVariationSitesJob for web '{0}'. ", currentWeb.Url);
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(currentWeb);
			SPSite rootSite = VariationContext.RootSite;
			switch (payLoad.jobType)
			{
			case VariationJobType.CreateNewSite:
				variationsLog.AddSuccess(Resources.GetFormattedString("VariationPerformNewSiteJobSubmitted", currentWeb.Url));
				PerformNewSiteSpawn(rootSite, currentWeb, payLoad, variationSettings);
				break;
			case VariationJobType.CreateNewList:
				PerformNewVariationListSpawn(publishingWeb, payLoad, readOnlyCollection, variationSettings, variationsLog, list);
				break;
			case VariationJobType.CreateList:
			{
				if (readOnlyCollection == null || readOnlyCollection.Count != 1)
				{
					ULS.SendTraceTag(74003u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Do not know how to create multiple labels {0}", payLoad.targetVariationLabels);
					VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException);
					list.Add(item);
					return;
				}
				VariationLabel variationLabel = readOnlyCollection[0];
				try
				{
					PerformVariationListSpawn(publishingWeb, payLoad, variationLabel, variationSettings, variationsLog, list);
				}
				finally
				{
					if (list.Count > 0)
					{
						VariationsEmail.SendEmailForListFailure(variationSettings, variationLabel, rootSite);
					}
				}
				break;
			}
			case VariationJobType.CreateAll:
			case VariationJobType.CreateContentOnly:
				foreach (VariationLabel item3 in readOnlyCollection)
				{
					variationsLog.AddSuccess(Resources.GetFormattedString("VariationSitePropagationStarted", currentWeb.Url));
					publishingWeb.CreateVariationSiteHierarchy(variationSettings, item3, payLoad.jobType == VariationJobType.CreateAll, payLoad.isCreateHierarchies, variationsLog, list);
					if (VariationContext.TimerJobUtility.Cancelled)
					{
						variationsLog.AddSuccess(Resources.GetFormattedString("VariationSitePropagationPaused", payLoad.sourceUrl));
						ULS.SendTraceTag(860448u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SpawnVariationSitesJob paused.", currentWeb.Url);
						break;
					}
					variationsLog.AddSuccess(Resources.GetFormattedString("VariationSitePropagationFinished", payLoad.sourceUrl));
				}
				break;
			case VariationJobType.DeleteLabel:
				PerformLabelDelete(readOnlyCollection, variationsLog);
				break;
			case VariationJobType.DeleteVariationArtifactsFromWeb:
				PerformDeleteVariationArtifactsFromWeb(currentWeb, payLoad.sourceUrl, variationsLog);
				break;
			default:
				ULS.SendTraceTag(74005u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Do not know how to perform unknown job with payload {0}", workItem.TextPayload);
				throw new VariationsOperationException(new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException));
			case VariationJobType.CreateRootSitesOnly:
			case VariationJobType.CreateSiteOnly:
				break;
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1718366324u, ULSCat.msoulscat_CMS_SiteManagement, ex, "SpawnVariationSitesJob for web '{0}' catches Exception when processing job type {1}", currentWeb.Url, payLoad.jobType);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369050u), "SpawnVariationSitesJob catches Exception.");
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
			if (!(ex is VariationsOperationException ex2))
			{
				VariationCreateUpdateError item2 = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnJobFailedUnexpected, variationSettings.SiteCompatibilityLevel, currentWeb.Url, payLoad.targetVariationLabels.ToString());
				list.Add(item2);
			}
			else
			{
				list.Add(ex2.VariationsError);
			}
		}
		finally
		{
			ULS.SendTraceTag(1651914098u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End SpawnVariationSitesJob for web '{0}'. ", currentWeb.Url);
			if (list.Count > 0)
			{
				variationsLog.LogErrors(list);
			}
			variationsLog.CloseSiteAndWeb();
		}
	}

	private static void PerformLabelDelete(ReadOnlyCollection<VariationLabel> varlabels, IVariationsLog lroLogger)
	{
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("DeleteLabel");
		SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
		try
		{
			SPList relationshipList = RelationshipListUtility.GetRelationshipList(VariationContext.RootWeb);
			SPList variationLabelsList = CachedVariationSettings.GetVariationLabelsList(VariationContext.RootWeb);
			foreach (VariationLabel varlabel in varlabels)
			{
				RelationshipListUtility.DeleteAllEntriesForLabel(relationshipList, varlabel.ItemUniqueId);
				EnqueueCleanupJobs(VariationContext.RootSite, varlabel.TopWebUrl);
				variationLabelsList.Items.DeleteItemById(varlabel.BackingItemID);
				lroLogger.AddSuccess(Resources.GetFormattedString("VariationLabelSuccessfullyDeleted", varlabel.TopWebUrl));
				ULS.SendTraceTag(1445920u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "deleted label {0}", varlabel.DisplayName);
				if (VariationContext.TimerJobUtility.Cancelled)
				{
					lroLogger.AddSuccess(Resources.GetFormattedString("VariationSitePropagationPaused", varlabel.TopWebUrl));
					ULS.SendTraceTag(1445921u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SpawnVariationSitesJob paused while deleting labels.");
					break;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void PerformDeleteVariationArtifactsFromWeb(SPWeb currentWeb, string sourceUrl, IVariationsLog lroLogger)
	{
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("DeleteVariationArtifactsFromWeb");
		SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
		try
		{
			if (currentWeb != null)
			{
				lroLogger.AddSuccess(Resources.GetFormattedString("VariationsLogScrubbingWebStart", sourceUrl));
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(currentWeb);
				VariationsCleanup.RemoveVariationArtifactsForWeb(publishingWeb, recurse: false, RelationshipListUtility.GetRelationshipList(VariationContext.RootWeb), cleanWebProperties: true, cleanIsSourceHierarchy: true);
				lroLogger.AddSuccess(Resources.GetFormattedString("VariationsLogScrubbingWebEnd", sourceUrl));
				ULS.SendTraceTag(1445922u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Processed post label deletion tasks for web {0} ", currentWeb.ServerRelativeUrl);
			}
			else
			{
				lroLogger.AddSuccess(Resources.GetFormattedString("VariationsLogScrubbingWebNotFound", sourceUrl));
				ULS.SendTraceTag(1445923u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "could not perform post label deletion tasks for web because that web was likely already deleted {0}", sourceUrl);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void EnqueueCleanupJobs(SPSite site, string labelTopWeb)
	{
		VariationContext.TimerJobUtility.ProcessSite(site, delegate(SPSite rootSite)
		{
			VariationContext.TimerJobUtility.ProcessSite(rootSite, delegate(SPWeb web)
			{
				string text = CommonUtilities.EnsureEndsWithPathSeparator(web.Url);
				if (PublishingWeb.IsPublishingWeb(web) && text.StartsWith(labelTopWeb, StringComparison.OrdinalIgnoreCase))
				{
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
					if (publishingWeb.IsInVariationHierarchy)
					{
						VariationWorkItemHelper.EnqueueWebScrubWorkItem(rootSite, web);
					}
				}
			}, null);
		});
	}

	private void PerformNewSiteSpawn(SPSite rootSite, SPWeb webToSpawn, SpawnSitesPayLoadItem spawnProperties, CachedVariationSettings variationSettings)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		if (spawnProperties.jobType != VariationJobType.CreateNewSite)
		{
			ULS.SendTraceTag(74006u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Do not know how to perform job {0}", spawnProperties.jobType.ToString());
			return;
		}
		CommonUtilities.ConfirmNotNull(rootSite, "rootSite");
		CommonUtilities.ConfirmNotNull(webToSpawn, "webToSpawn");
		if (variationSettings.SpawnedLabels == null || variationSettings.SpawnedLabels.Count <= 1)
		{
			return;
		}
		ULS.SendTraceTag(2466756u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PerformNewSiteSpawn");
		foreach (VariationLabel spawnedLabel in variationSettings.SpawnedLabels)
		{
			if (!spawnedLabel.IsSource)
			{
				List<VariationLabel> list = new List<VariationLabel>();
				list.Add(spawnedLabel);
				VariationSettings.bihConsumer.BehaveAndThrow("SpawnSitesJobDefinition_PerformNewSiteSpawn_BeforeEnqueueWorkItem", (Exception)new SPException());
				VariationWorkItemHelper.EnqueueCreateTargetWebWorkItem(rootSite, webToSpawn, VariationJobType.CreateContentOnly, string.Empty, isCreateHierarchies: false, new ReadOnlyCollection<VariationLabel>(list), variationSettings);
			}
		}
		ULS.SendTraceTag(2466757u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PerformNewSiteSpawn");
	}

	private static void PerformNewVariationListSpawn(PublishingWeb currentArea, SpawnSitesPayLoadItem spawnProperties, ReadOnlyCollection<VariationLabel> varLabels, CachedVariationSettings settings, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		if (string.IsNullOrEmpty(spawnProperties.sourceUrl))
		{
			ULS.SendTraceTag(129224u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PerformNewVariationListSpawn: Do not know how to perform this job since the work item properties were unexpected");
			return;
		}
		if (varLabels == null || varLabels.Count <= 0)
		{
			ULS.SendTraceTag(129225u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PerformNewVariationListSpawn: Early return. There were no target labels specified for this job.");
			return;
		}
		string sourceUrl = spawnProperties.sourceUrl;
		CommonUtilities.TryGetListByServerRelativeUrl(currentArea.Web, sourceUrl, out var list);
		BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("SpawnSitesJobDefinition_PerformNewVariationListSpawn_SourceListNull");
		if (val != null && val.IntData.HasValue)
		{
			list = null;
		}
		if (list == null)
		{
			ULS.SendTraceTag(129226u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PerformNewVariationListSpawn: A list with url {0} could not be found. This list will not be spawned.", sourceUrl);
			VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnSourceNotFound, settings.SiteCompatibilityLevel, sourceUrl);
			errors.Add(item);
			return;
		}
		MultiLingualResourceList resourceList = new MultiLingualResourceList(list);
		if (VariationContext.TimerJobUtility.Cancelled)
		{
			lroLogger.AddSuccess(Resources.GetFormattedString("VariationListPropagationPaused", sourceUrl));
			return;
		}
		foreach (VariationLabel varLabel in varLabels)
		{
			List<VariationLabel> list2 = new List<VariationLabel>();
			list2.Add(varLabel);
			VariationSettings.bihConsumer.BehaveAndThrow("SpawnSitesJobDefinition_PerformNewVariationListSpawn_BeforeEnqueueWorkItem", (Exception)new InvalidOperationException());
			VariationWorkItemHelper.EnqueueCreateListWorkItem(VariationContext.RootSite, currentArea.Web, resourceList, isCreateHierarchies: false, new ReadOnlyCollection<VariationLabel>(list2));
			ULS.SendTraceTag(129227u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Enqueued a work item for list {0} for label {1}", sourceUrl, varLabel.Title);
		}
		lroLogger.AddSuccess(Resources.GetFormattedString("VariationListPropagationFinished", sourceUrl));
	}

	private static void PerformVariationListSpawn(PublishingWeb currentArea, SpawnSitesPayLoadItem spawnProperties, VariationLabel varLabel, CachedVariationSettings settings, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		if (spawnProperties == null || spawnProperties.jobType != VariationJobType.CreateList)
		{
			return;
		}
		string sourceUrl = spawnProperties.sourceUrl;
		CommonUtilities.TryGetListByServerRelativeUrl(currentArea.Web, sourceUrl, out var list);
		BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("SpawnSitesJobDefinition_PerformVariationListSpawn_SourceListNull");
		if (val != null && val.IntData.HasValue)
		{
			list = null;
		}
		if (list == null)
		{
			ULS.SendTraceTag(74007u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PerformVariationListSpawn: A list with url {0} could not be found. This list will not be spawned.", sourceUrl);
			VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnSourceNotFound, settings.SiteCompatibilityLevel, sourceUrl);
			errors.Add(item);
			return;
		}
		ULS.SendTraceTag(2184091u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin SpawnSitesJobDefinition::PerformVariationListSpawn() on sourceList = '{0}', SourceWeb = '{1}', label = '{2}'", list.Title, currentArea.Url, varLabel.Title);
		lroLogger.AddSuccess(Resources.GetFormattedString("VariationListPropagationStarted", sourceUrl));
		if (!spawnProperties.isCreateHierarchies || varLabel.HierarchyCreationMode == VariationLabel.HierarchyCreation.SitesAndPages)
		{
			MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(list);
			multiLingualResourceList.CreateMultiLingualVariations(currentArea, varLabel, settings, lroLogger, errors);
		}
		ULS.SendTraceTag(2184092u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End SpawnSitesJobDefinition::PerformVariationListSpawn() on sourceList = '{0}', SourceWeb = '{1}', label = '{2}'", list.Title, currentArea.Url, varLabel.Title);
	}
}
