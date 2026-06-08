using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("015518BB-5CD7-4fe3-BF32-7FDDBE2E70A8")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class PropogateVariationPageJobDefinition : VariationsSpawnJobDefinitionBase
{
	internal const string JobCreatedManualPayload = "FromUpdateButton";

	internal const string JobCreatedAutomaticPayload = "FromEventReceiver";

	internal static string DefaultTimerJobName => "VariationsPropagatePage";

	public override string Description => Resources.GetString("PropogateVariationPageJobDefinitionDescription");

	internal static Guid PropogateVariationPageWorkItemGuid => new Guid("EA95AB64-3857-4403-96D0-3AEB3DBDB123");

	public override string DisplayName => Resources.GetString("TimerSpawnPagesJobTitle");

	public override bool EnableBackup => true;

	internal override string JobName => "PropogateVariationPageJob";

	protected override IterationGranularity CancellationGranularity => IterationGranularity.SiteCollection;

	protected override IterationGranularity ResumeGranularity => IterationGranularity.SiteCollection;

	public PropogateVariationPageJobDefinition()
	{
	}

	public PropogateVariationPageJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return PropogateVariationPageWorkItemGuid;
	}

	internal static PropagatePagesPayLoadItem GetPayLoad(string textPayLoad)
	{
		if (string.IsNullOrEmpty(textPayLoad))
		{
			ULS.SendTraceTag(129222u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Unknown payload in propagate page work item. This work item will be dequeued");
			return null;
		}
		StringReader textReader = new StringReader(textPayLoad);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(PropagatePagesPayLoadItem));
		try
		{
			return xmlSerializer.Deserialize(textReader) as PropagatePagesPayLoadItem;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(129223u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Aborting propagate page operation because payload was not in the expected format: {0}. Exception: {1}", textPayLoad, ex.Message);
		}
		return null;
	}

	internal static PublishingPage GetSourcePage(PublishingWeb area, PropagatePagesPayLoadItem payLoadItem)
	{
		PublishingPage publishingPage = area.GetPublishingPage(payLoadItem.SourcePageUrl);
		if (publishingPage != null)
		{
			return publishingPage;
		}
		return area.GetPublishingPage(payLoadItem.SourcePageID);
	}

	protected override void PerformVariationsSpawn(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings)
	{
		CommonUtilities.ConfirmNotNull(workItem, "workItem");
		CommonUtilities.ConfirmNotNull(currentWeb, "currentWeb");
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		PropagatePagesPayLoadItem payLoad = GetPayLoad(workItem.TextPayload);
		if (payLoad != null)
		{
			ULS.SendTraceTag(2195785u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Entering PerformVariationsSpawn for class '{0}' .", ((object)this).GetType().ToString());
			if (payLoad.jobType == VariationJobType.CreateTargetPage)
			{
				CreateVariationPage(workItem, currentWeb, variationSettings);
			}
			else if (payLoad.jobType == VariationJobType.SyncPagesEventReceiver || payLoad.jobType == VariationJobType.SyncPagesButtonClick || payLoad.jobType == VariationJobType.SyncPagePullPage)
			{
				PropogateVariationPage(workItem, currentWeb, variationSettings);
			}
			ULS.SendTraceTag(2195786u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Leaving PerformVariationsSpawn for class '{0}' .", ((object)this).GetType().ToString());
		}
	}

	private static void CreateVariationPage(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(workItem, "workItem");
		CommonUtilities.ConfirmNotNull(currentWeb, "currentWeb");
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Variation_CreateVariationPage", TaggingUtilities.ReserveTag(17369035u), TaggingUtilities.ReserveTag(17369036u), TaggingUtilities.ReserveTag(17369037u), (SPLogType)0);
		PropagatePagesPayLoadItem payLoad = GetPayLoad(workItem.TextPayload);
		CommonUtilities.ConfirmNotNull(payLoad, "PropagatePagesPayLoadItem");
		SPSite val = new SPSite(workItem.SiteId);
		try
		{
			SPWeb rootWeb = val.RootWeb;
			try
			{
				SPWeb val2 = val.OpenWeb(CommonUtilities.GetSiteRelativeUrlFromFullUrl(variationSettings.RootPublishingWebUrl), false);
				try
				{
					using (new ThreadCultureScope(variationSettings.RootWebLocale, variationSettings.RootWebUICulture))
					{
						using (new VariationContext(val, rootWeb, val2))
						{
							IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsCreatePageBackgroundJobTitle"), LongRunningOperationJob.OperationType.VariationCreatePage, currentWeb);
							List<VariationCreateUpdateError> list = new List<VariationCreateUpdateError>();
							Uri uri = null;
							VariationLabel variationLabel = null;
							try
							{
								ULS.SendTraceTag(2195787u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin CreateVariationPageJob for page '{0}' on label '{1}'. ", payLoad.SourcePageUrl, payLoad.VariationLabel);
								VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationPageJob_ProcessWorkItem_BeforeGettingVarLabel", (Exception)new UnauthorizedAccessException());
								variationLabel = VariationLabel.GetVariationLabel(variationSettings, payLoad.VariationLabel);
								PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(currentWeb);
								PublishingPage publishingPage = GetSourcePage(publishingWeb, payLoad);
								BehaviorPointData val3 = VariationSettings.bihConsumer.BehaveAndGetData("CreateVariationPageJob_ProcessWorkItem_SourcePageIsNull");
								if (val3 != null && val3.IntData.HasValue)
								{
									publishingPage = null;
								}
								if (publishingPage != null)
								{
									uri = publishingPage.CreateVariationInner(variationLabel, payLoad.PageLayoutName, payLoad.DestPageName, payLoad.PageTitle, payLoad.Description, overrideStopUpdate: true, isCreateHierarchies: false, enforceMajorVersion: false, skipIdentityTargetConflictChecks: false, variationSettings, variationsLog, null, null, null);
									variationsLog.AddSuccess(Resources.GetFormattedString("CreatePageVariationsFinished", uri.ToString()));
									sPReliabilityMonitor.Success();
									return;
								}
								ULS.SendTraceTag(2195788u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "CreateVariationPageJob for page '{0}' on label '{1}' failed because the source page does not exist. ", payLoad.SourcePageUrl, payLoad.VariationLabel);
								VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageNotExists, variationSettings.SiteCompatibilityLevel, payLoad.SourcePageUrl, payLoad.VariationLabel);
								list.Add(item);
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17369038u), "CreateVariationPageJob SourcePageDoesNotExist.");
							}
							catch (UnauthorizedAccessException ex)
							{
								ULS.SendExceptionTag(2195789u, ULSCat.msoulscat_CMS_SiteManagement, ex, "CreateVariationPageJob for page '{0}' on label '{1}' catches UnauthorizedAccessException. ", payLoad.SourcePageUrl, payLoad.VariationLabel);
								VariationCreateUpdateError item2 = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnUnauthorizedAccess, variationSettings.SiteCompatibilityLevel, payLoad.SourcePageUrl, payLoad.VariationLabel, (variationLabel == null) ? string.Empty : variationLabel.TopWebUrl);
								list.Add(item2);
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369039u), "CreateVariationPageJob catches UnauthorizedAccessException.");
							}
							catch (VariationsOperationException ex2)
							{
								ULS.SendExceptionTag(2195790u, ULSCat.msoulscat_CMS_Publishing, ex2, "CreateVariationPageJob for page '{0}' on label '{1}' catches VariationsOperationException. ", payLoad.SourcePageUrl, payLoad.VariationLabel);
								list.Add(ex2.VariationsError);
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369040u), "CreateVariationPageJob catches VariationsOperationException.");
							}
							catch (Exception ex3)
							{
								ULS.SendExceptionTag(2195791u, ULSCat.msoulscat_CMS_SiteManagement, ex3, "CreateVariationPageJob for page '{0}' on label '{1}' catches Exception. ", payLoad.SourcePageUrl, payLoad.VariationLabel);
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369041u), "CreateVariationPageJob catches Exception.");
								if (CommonUtilities.IsFatalException(ex3))
								{
									throw;
								}
								if (variationSettings.SiteCompatibilityLevel >= 15)
								{
									VariationCreateUpdateError item3 = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnUnknownException, variationSettings.SiteCompatibilityLevel, payLoad.SourcePageUrl, payLoad.VariationLabel);
									list.Add(item3);
								}
								else
								{
									variationsLog.AddError(Resources.GetFormattedString("CreatePageVariationsFailedMessage", payLoad.SourcePageUrl, payLoad.VariationLabel, ex3.Message));
								}
							}
							finally
							{
								ULS.SendTraceTag(2195792u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End CreateVariationPageJob for page '{0}' on label '{1}'. ", payLoad.SourcePageUrl, payLoad.VariationLabel);
								if (list.Count > 0)
								{
									variationsLog.LogErrors(list);
								}
								variationsLog.CloseSiteAndWeb();
							}
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)rootWeb)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void PropogateVariationPage(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings)
	{
		CommonUtilities.ConfirmNotNull(workItem, "workItem");
		CommonUtilities.ConfirmNotNull(currentWeb, "currentWeb");
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Variation_PropogateVariationPage", TaggingUtilities.ReserveTag(17369042u), TaggingUtilities.ReserveTag(17369043u), TaggingUtilities.ReserveTag(17369044u), (SPLogType)0);
		if (string.IsNullOrEmpty(workItem.TextPayload) || workItem.TextPayload.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1731224689u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Variations Propagate Page Timer job discarded a work item from a previous version of this product");
			sPReliabilityMonitor.Success();
			return;
		}
		bool flag = workItem.TextPayload.Equals("FromUpdateButton", StringComparison.OrdinalIgnoreCase);
		bool flag2 = workItem.TextPayload.Equals("FromEventReceiver", StringComparison.OrdinalIgnoreCase);
		if (flag || flag2)
		{
			ULS.SendTraceTag(1731224690u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Variations Propagate Page Timer job discarded work item with payload '{0}' belonging to a previous version of the product", workItem.TextPayload);
			sPReliabilityMonitor.Success();
			return;
		}
		PropagatePagesPayLoadItem payLoad = GetPayLoad(workItem.TextPayload);
		if (payLoad == null)
		{
			return;
		}
		SPSite rootSite = VariationContext.RootSite;
		IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsSpawnPagesBackgroundJobTitle"), LongRunningOperationJob.OperationType.VariationPagePropagation, currentWeb);
		List<VariationCreateUpdateError> list = new List<VariationCreateUpdateError>();
		string text = string.Empty;
		try
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(currentWeb);
			PublishingPage publishingPage = publishingWeb.GetPublishingPage(workItem.ItemId);
			BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("PropogateVariationPageJobDefinition_PerformVariationsSpawn_PageIsNull");
			if (val != null && val.IntData.HasValue)
			{
				publishingPage = null;
			}
			if (publishingPage == null)
			{
				ULS.SendTraceTag(1651914086u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PropagateVariationPageJob in web '{0}', page with ID = '{1}' does not exist. ", currentWeb.Url, workItem.ItemId);
				VariationCreateUpdateError variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageNotExists);
				variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPropogatePageSourcePageNotExist", currentWeb.Url, workItem.ItemId);
				list.Add(variationCreateUpdateError);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17369045u), "PropogateVariationPageJob SourcePageDoesNotExist.");
				return;
			}
			ULS.SendTraceTag(1651914087u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PropogateVariationPageJob for page '{0}' in web {1}. ", publishingPage.Url, currentWeb.Url);
			text = publishingPage.Url;
			if (payLoad.jobType == VariationJobType.SyncPagesEventReceiver)
			{
				variationsLog.AddSuccess(Resources.GetFormattedString("UpdatePageVariationsAutoStarted", publishingPage.Uri.ToString()));
			}
			else
			{
				variationsLog.AddSuccess(Resources.GetFormattedString("UpdatePageVariationsManualStarted", publishingPage.Uri.ToString()));
			}
			DeploymentWrapper deploymentWrapper = new DeploymentWrapper(rootSite);
			deploymentWrapper.PropagateVariationSourcePage(publishingPage, payLoad, variationsLog, list);
			ULS.SendTraceTag(913322599u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PropogateVariationPageJob for page '{0}' in web {1}. ", publishingPage.Url, currentWeb.Url);
			variationsLog.AddSuccess(Resources.GetFormattedString("UpdatePageVariationsFinished", publishingPage.Uri.ToString()));
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1718366323u, ULSCat.msoulscat_CMS_SiteManagement, ex, "PropogateVariationPageJob in web '{0}', page with ID = '{1}' catches Exception. ", currentWeb.Url, workItem.ItemId);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369046u), "PropogateVariationPageJob catches Exception.");
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
			new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnUnknownException, variationSettings.SiteCompatibilityLevel, text, string.Empty);
		}
		finally
		{
			if (list.Count > 0)
			{
				variationsLog.LogErrors(list);
			}
			variationsLog.CloseSiteAndWeb();
		}
	}
}
