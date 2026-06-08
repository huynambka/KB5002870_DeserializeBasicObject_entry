using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("990e2b4c-5681-427b-8b39-e3b41ee9eb97")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class CreateVariationHierarchiesJobDefinition : VariationsSpawnJobDefinitionBase
{
	internal static string DefaultTimerJobName => "VariationsCreateHierarchies";

	public override string Description => Resources.GetString("CreateVariationHierarchiesJobDefinitionDescription");

	internal static Guid CreateVariationHierarchiesWorkItemGuid => new Guid("e7496be8-22a8-45bf-843a-d1bd83aceb25");

	public override string DisplayName => Resources.GetString("TimerCreateVariationHierarchiesJobTitle");

	public override bool EnableBackup => true;

	internal override string JobName => "VariationCreateHierarchies";

	public CreateVariationHierarchiesJobDefinition()
	{
	}

	public CreateVariationHierarchiesJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return CreateVariationHierarchiesWorkItemGuid;
	}

	private static int GetPayLoad(string workItemPayload)
	{
		int result = 0;
		if (string.IsNullOrEmpty(workItemPayload))
		{
			return result;
		}
		if (!int.TryParse(workItemPayload, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			ULS.SendTraceTag(74648u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Payload data {0} could not be parsed. Falling back and creating hierarchies for all labels", workItemPayload);
			result = 0;
		}
		return result;
	}

	protected override void PerformVariationsSpawn(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings)
	{
		//IL_01e1: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(workItem, "workItem");
		CommonUtilities.ConfirmNotNull(currentWeb, "currentWeb");
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Variation_CreateVariationHierarchiesJob", TaggingUtilities.ReserveTag(17369025u), TaggingUtilities.ReserveTag(17369026u), TaggingUtilities.ReserveTag(17369027u), (SPLogType)0);
		SPSite rootSite = VariationContext.RootSite;
		SPWeb rootWeb = VariationContext.RootWeb;
		SPWeb variationRootWeb = VariationContext.VariationRootWeb;
		VariationLabel sourceLabel = variationSettings.SourceLabel;
		if (sourceLabel == null)
		{
			ULS.SendTraceTag(1651913833u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End CreateVariationHierarchiesJob for site '{0}'. Early termination because there is no source label. ", variationRootWeb.Url);
			sPReliabilityMonitor.Success();
			return;
		}
		if (variationSettings.UnspawnedLabels == null || variationSettings.UnspawnedLabels.Count <= 0)
		{
			ULS.SendTraceTag(74649u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End CreateVariationHierarchiesJob for site '{0}'. A create hierarchies job was started, but there were no outstanding labels to spawn", variationRootWeb.Url);
			sPReliabilityMonitor.Success();
			return;
		}
		int payLoad = GetPayLoad(workItem.TextPayload);
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(variationRootWeb);
		IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsCreateHierarchiesBackgroundJobTitle"), LongRunningOperationJob.OperationType.VariationCreateHierarchies, variationRootWeb);
		List<VariationCreateUpdateError> list = new List<VariationCreateUpdateError>();
		try
		{
			ULS.SendTraceTag(1651913832u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin CreateVariationHierarchiesJob for site '{0}'. ", variationRootWeb.Url);
			variationsLog.AddSuccess(Resources.GetFormattedString("CreateVariationHierarchiesStarted"));
			bool succeeded = true;
			PublishingWeb publishingWeb2 = null;
			try
			{
				publishingWeb2 = InitializeVariations(rootSite, rootWeb, publishingWeb, ref variationSettings, sourceLabel, variationsLog, list, ref succeeded);
				if (succeeded)
				{
					CreateHierarchies(publishingWeb2, variationSettings, payLoad, variationsLog, list);
				}
			}
			finally
			{
				publishingWeb2?.Close();
			}
			if (VariationContext.TimerJobUtility.Cancelled)
			{
				variationsLog.AddSuccess(Resources.GetFormattedString("CreateVariationHierarchiesPaused"));
			}
			else
			{
				variationsLog.AddSuccess(Resources.GetFormattedString("CreateVariationHierarchiesFinished"));
			}
			sPReliabilityMonitor.Success();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(1702454325u, ULSCat.msoulscat_CMS_SiteManagement, (Exception)(object)ex2, "CreateVariationHierarchiesJob catches SPException.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369028u), "CreateVariationHierarchiesJob catches SPException.");
			variationsLog.AddError(Resources.GetFormattedString("CreateVariationHierarchiesFailedMessage", ((Exception)(object)ex2).Message));
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1718366320u, ULSCat.msoulscat_CMS_SiteManagement, ex3, "CreateVariationHierarchiesJob catches Exception.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17369029u), "CreateVariationHierarchiesJob catches Exception.");
			variationsLog.AddError(Resources.GetFormattedString("CreateVariationHierarchiesFailedMessage", ex3.Message));
		}
		finally
		{
			ULS.SendTraceTag(1651913835u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End CreateVariationHierarchiesJob for site '{0}'. ", variationRootWeb.Url);
			if (list.Count > 0)
			{
				variationsLog.LogErrors(list);
			}
			variationsLog.CloseSiteAndWeb();
		}
	}

	private static void CreateVariationRootPage(PublishingWeb rootArea, List<VariationCreateUpdateError> errors)
	{
		//IL_01d7: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Invalid comparison between Unknown and I4
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		ULS.SendTraceTag(1651913837u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin CreateVariationRootPage for web '{0}'. ", rootArea.Url);
		try
		{
			PublishingSite publishingSite = new PublishingSite(rootArea.Web.Site);
			PageLayoutCollection pageLayouts = publishingSite.PageLayouts;
			SPList layoutsDocumentLibrary = (SPList)(object)pageLayouts.LayoutsDocumentLibrary;
			SPFolder rootFolder = layoutsDocumentLibrary.RootFolder;
			SPListItem item = ContentIterator.GetFileInFolder(rootFolder, "VariationRootPageLayout.aspx").Item;
			PageLayout layout = new PageLayout(item);
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationRootPage_BeforeAddingPage", (Exception)new SPException());
			PublishingPage publishingPage = rootArea.AddPublishingPage("VariationRoot.aspx", layout);
			SPFile file = publishingPage.ListItem.File;
			SPList pagesList = rootArea.PagesList;
			SPCheckinType val = (SPCheckinType)2;
			if (pagesList.EnableMinorVersions)
			{
				ULS.SendTraceTag(1651913838u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CreateVariationRootPage Performing minor version checkin since minor versions are enabled on pages list in web {0}. ", rootArea.Url);
				val = (SPCheckinType)0;
			}
			else if (pagesList.EnableVersioning)
			{
				ULS.SendTraceTag(1651913839u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CreateVariationRootPage Performing major version checkin since only major versions are enabled on pages list in web {0}. ", rootArea.Url);
				val = (SPCheckinType)1;
			}
			if ((int)file.CheckOutType != 2)
			{
				file.CheckIn("", val);
			}
			if (pagesList.EnableMinorVersions)
			{
				ULS.SendTraceTag(1651913840u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CreateVariationRootPage Performing Publish since minor versions are enabled on pages list in web {0}. ", rootArea.Url);
				VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationRootPage_BeforePublishingPage", (Exception)new SPException());
				file.Publish("");
			}
			if (pagesList.EnableModeration)
			{
				ULS.SendTraceTag(1651913841u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CreateVariationRootPage Performing Approve since moderation is enabled on pages list in web {0}. ", rootArea.Url);
				VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationRootPage_BeforeApprovingPage", (Exception)new SPException());
				file.Approve("");
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(1702454326u, ULSCat.msoulscat_CMS_SiteManagement, (Exception)(object)ex2, "CreateVariationRootPage for web '{0}' catches SPException. ", rootArea.Url);
			VariationCreateUpdateError variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException);
			string text = Resources.GetString("VariationFailedRootPageCreationText");
			if (!string.IsNullOrEmpty(((Exception)(object)ex2).Message))
			{
				text += ((Exception)(object)ex2).Message;
			}
			variationCreateUpdateError.ErrorMessage = text;
			errors.Add(variationCreateUpdateError);
		}
		finally
		{
			ULS.SendTraceTag(1651913842u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End CreateVariationRootPage for web '{0}'. ", rootArea.Url);
		}
	}

	private static PublishingWeb InitializeVariations(SPSite rootSite, SPWeb rootWeb, PublishingWeb varRootArea, ref CachedVariationSettings variationSettings, VariationLabel sourceLabel, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors, ref bool succeeded)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		SPWeb web = varRootArea.Web;
		succeeded = true;
		string secondPart = CommonUtilities.ConcatUrls(varRootArea.PagesListName, "VariationRoot.aspx");
		string strUrl = CommonUtilities.ConcatUrls(varRootArea.Url, secondPart);
		PublishingPage publishingPage = varRootArea.GetPublishingPage(strUrl);
		if (publishingPage == null)
		{
			CreateVariationRootPage(varRootArea, errors);
		}
		varRootArea.Web.Update();
		PublishingWeb publishingWeb = null;
		if (string.IsNullOrEmpty(sourceLabel.TopWebUrl))
		{
			publishingWeb = CreateVariationSourceTopWeb(rootWeb, varRootArea, sourceLabel, variationSettings, lroLogger, errors, ref succeeded);
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_InitializeVariations_BeforeCachedVarSetRefresh", (Exception)new SPException());
			variationSettings = CachedVariationSettings.CreateVariationSettings(rootSite, forceRefresh: true);
			CopySiteDefaultPageToSourceWeb(rootWeb, varRootArea, publishingWeb);
			VariationsEmail.SendEmailForVariationLabelCreationSuccess(variationSettings, sourceLabel, publishingWeb);
		}
		else
		{
			ULS.SendTraceTag(1651913834u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "CreateVariationHierarchiesJob for site '{0}'. The top web for source label '{1}' was set. Continuing to create hierarchies for targets", web.Url, sourceLabel.Title);
			publishingWeb = PublishingWeb.GetPublishingWeb(new Uri(sourceLabel.TopWebUrl, UriKind.Absolute), rootSite);
			succeeded = publishingWeb != null;
		}
		return publishingWeb;
	}

	private static void CopySiteDefaultPageToSourceWeb(SPWeb rootWeb, PublishingWeb varRootArea, PublishingWeb sourceTopArea)
	{
		ULS.SendTraceTag(2184027u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Begin CopySiteDefaultPageToSourceWeb");
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
		string defaultPageUrl = publishingWeb.DefaultPageUrl;
		string strUrl = CommonUtilities.ConcatUrls(varRootArea.Url, defaultPageUrl);
		PublishingPage publishingPage = varRootArea.GetPublishingPage(strUrl);
		string defaultPageUrl2 = sourceTopArea.DefaultPageUrl;
		string strUrl2 = CommonUtilities.ConcatUrls(sourceTopArea.Url, defaultPageUrl2);
		PublishingPage publishingPage2 = sourceTopArea.GetPublishingPage(strUrl2);
		publishingPage2.CheckOut();
		publishingPage2.PageLayoutName = publishingPage.PageLayoutName;
		publishingPage2.ListItem[FieldId.PageLayout] = publishingPage.ListItem[FieldId.PageLayout];
		publishingPage2.ListItem[FieldId.PublishingPageContent] = publishingPage.ListItem[FieldId.PublishingPageContent];
		SPLimitedWebPartManager limitedWebPartManager = publishingPage.ListItem.Web.GetLimitedWebPartManager(publishingPage.ListItem.Url, PersonalizationScope.Shared);
		SPLimitedWebPartManager limitedWebPartManager2 = publishingPage2.ListItem.Web.GetLimitedWebPartManager(publishingPage2.ListItem.Url, PersonalizationScope.Shared);
		limitedWebPartManager2.Web.AllowUnsafeUpdates = true;
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
		{
			WebPart val = (WebPart)(object)((item is WebPart) ? item : null);
			WebPart webPart2 = limitedWebPartManager2.WebParts[item.ID];
			if (webPart2 == null)
			{
				limitedWebPartManager2.AddWebPart(item, val.ZoneID, ((WebPart)(object)val).ZoneIndex);
			}
		}
		string serverRelativeUrlFromFullUrl = CommonUtilities.GetServerRelativeUrlFromFullUrl(publishingWeb.Url);
		string serverRelativeUrlFromFullUrl2 = CommonUtilities.GetServerRelativeUrlFromFullUrl(sourceTopArea.Url);
		foreach (WebPart item2 in (ReadOnlyCollectionBase)(object)limitedWebPartManager2.WebParts)
		{
			if (!(item2 is SummaryLinkWebPart summaryLinkWebPart))
			{
				continue;
			}
			foreach (SummaryLink summaryLink in summaryLinkWebPart.SummaryLinkValue.SummaryLinks)
			{
				ChangeSourceWebLinks(summaryLink, serverRelativeUrlFromFullUrl, serverRelativeUrlFromFullUrl2);
				ChangeSourceWebTitleAndDescription(summaryLink);
			}
			summaryLinkWebPart.SummaryLinkValue = summaryLinkWebPart.SummaryLinkValue;
			limitedWebPartManager2.SaveChanges(item2);
		}
		publishingPage2.ListItem.SystemUpdate();
		publishingPage2.CheckIn(string.Empty);
		string defaultPageUrl3 = CommonUtilities.ConcatUrls(varRootArea.PagesListName, "VariationRoot.aspx");
		varRootArea.DefaultPageUrl = defaultPageUrl3;
		varRootArea.Update();
		ULS.SendTraceTag(2184028u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End CopySiteDefaultPageToSourceWeb");
	}

	private static void ChangeSourceWebLinks(SummaryLink link, string rootRelativeUrl, string sourceRelativeUrl)
	{
		string linkUrl = link.LinkUrl;
		if (string.IsNullOrEmpty(linkUrl))
		{
			return;
		}
		string[] array = new string[6] { "IPPT_HelpLinks_SitePermissions_Title", "IPPT_HelpLinks_CreateContentTypes_Title", "IPPT_HelpLinks_ManageNavigation_Text_15", "IPPT_HelpLinks_CreateConfig_Title", "IPPT_HelpLinks_ManageCatSources_Title", "IPPT_HelpLinks_ManageSearch_Title" };
		string empty = string.Empty;
		string[] array2 = array;
		foreach (string text in array2)
		{
			empty = SPUtility.GetLocalizedString("$Resources:cmscore," + text + ";", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			if (string.Compare(link.Title, empty, StringComparison.OrdinalIgnoreCase) == 0)
			{
				string text2 = linkUrl.Substring(rootRelativeUrl.Length);
				if (!string.IsNullOrEmpty(text2))
				{
					link.LinkUrl = CommonUtilities.ConcatUrls(sourceRelativeUrl, text2);
				}
				break;
			}
		}
	}

	private static void ChangeSourceWebTitleAndDescription(SummaryLink link)
	{
		string linkUrl = link.LinkUrl;
		if (!string.IsNullOrEmpty(linkUrl))
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:cmscore,IPPT_HelpLinks_SetupMultilang_Title;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			if (string.Compare(link.Title, localizedString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				link.Title = Resources.GetString("VariationCreateTargetLabelsTitle15");
				link.Description = Resources.GetString("VariationCreateTargetLabelsDescription15");
			}
		}
	}

	private static PublishingWeb CreateVariationSourceTopWeb(SPWeb rootWeb, PublishingWeb varRootArea, VariationLabel sourceLabel, CachedVariationSettings variationSettings, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors, ref bool succeeded)
	{
		//IL_021a: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		SPWeb web = varRootArea.Web;
		ULS.SendTraceTag(1651913843u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin CreateVariationSourceTopWeb for web '{0}' on source label '{1}'. ", web.Url, sourceLabel.Title);
		PublishingWeb publishingWeb = null;
		try
		{
			CultureInfo cultureInfo = new CultureInfo(sourceLabel.Language);
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationSourceTopWeb_BeforeCreatingWeb", (Exception)new SPException());
			publishingWeb = varRootArea.GetPublishingWebs().Add(sourceLabel.Title, sourceLabel.DisplayName, checked((uint)cultureInfo.LCID), variationSettings.SourceRootWebTemplate);
			Guid iD = publishingWeb.Web.ID;
			publishingWeb.VariationGroupId = iD.ToString();
			publishingWeb.IsMarkedAsInVariationSourceHierarchy = true;
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationSourceTopWeb_BeforeSettingVarSettingsOnWeb", (Exception)new SPException());
			publishingWeb.Update();
			int num = Convert.ToInt32(sourceLabel.Locale, CultureInfo.InvariantCulture);
			publishingWeb.Web.Locale = new CultureInfo(num);
			PublishingWeb.SetDefaultRegionaSettingsBasedOnLocale(publishingWeb.Web, num);
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationSourceTopWeb_BeforeSettingRegionalSetOnWeb", (Exception)new SPException());
			publishingWeb.Web.Update();
			if (publishingWeb.Web.Features[FeatureIds.RollupPages] != null)
			{
				string termSetName = Resources.GetString("TaxonomyNavigationDefaultVariationsTermSetName");
				TaxonomySession taxonomySession = new TaxonomySession(publishingWeb.Web, updateCache: true);
				WebNavigationSettings webNavigationSettings = new WebNavigationSettings(publishingWeb.Web);
				FriendlyUrlUtilities.InitializeDefaultNavigationTermSet(webNavigationSettings, publishingWeb.Web, termSetName, taxonomySession, enableTagging: false);
				webNavigationSettings.Update(taxonomySession);
			}
			string serverRelativeUrl = publishingWeb.Web.ServerRelativeUrl;
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationSourceTopWeb_BeforeAddingWebToRelList", (Exception)new SPException());
			RelationshipListUtility.AddRelationshipListEntry(rootWeb, iD, serverRelativeUrl, web.ServerRelativeUrl, RelationshipType.SPWeb, string.Empty, sourceLabel.ItemUniqueId, VariationCreationStatus.Completed);
			VariationSettings.bihConsumer.BehaveAndThrow("CreateVariationHierarchiesJob_CreateVariationSourceTopWeb_BeforeUpdatingVarLabelItem", (Exception)new SPException());
			sourceLabel.Update(publishingWeb, rootWeb, markHierarchyAsCreated: true);
			PublishingWeb parentPublishingWeb = publishingWeb.ParentPublishingWeb;
			try
			{
				lroLogger.AddSuccess(Resources.GetFormattedString("VariationSuccessfulSiteCreationText", publishingWeb.Title, parentPublishingWeb.Url, sourceLabel.Title));
			}
			finally
			{
				parentPublishingWeb.Close();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(1651913844u, ULSCat.msoulscat_CMS_SiteManagement, (Exception)(object)ex2, "CreateVariationSourceTopWeb for web '{0}' on source label '{1}' catches SPException. ", web.ServerRelativeUrl, sourceLabel.Title);
			succeeded = false;
			VariationCreateUpdateError variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException);
			string text = Resources.GetFormattedString("VariationFailedSiteCreationText", sourceLabel.Title, sourceLabel.Title);
			if (!string.IsNullOrEmpty(((Exception)(object)ex2).Message))
			{
				text += ((Exception)(object)ex2).Message;
			}
			variationCreateUpdateError.ErrorMessage = text;
			errors.Add(variationCreateUpdateError);
			publishingWeb?.Close();
			publishingWeb = null;
		}
		finally
		{
			ULS.SendTraceTag(1651913845u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End CreateVariationSourceTopWeb for web '{0}' on source label '{1}'. ", web.Url, sourceLabel.Title);
		}
		return publishingWeb;
	}

	private static void CreateHierarchies(PublishingWeb sourceTopArea, CachedVariationSettings variationSettings, int lastItemId, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		CommonUtilities.ConfirmNotNull(sourceTopArea, "sourceTopArea");
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		ReadOnlyCollection<VariationLabel> readOnlyCollection = null;
		if (lastItemId != 0)
		{
			ULS.SendTraceTag(74650u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateHierarchies(): Labels with Id less that {0} will be spawned", lastItemId.ToString(NumberFormatInfo.InvariantInfo));
			Collection<VariationLabel> collection = new Collection<VariationLabel>();
			foreach (VariationLabel unspawnedLabel in variationSettings.UnspawnedLabels)
			{
				if (unspawnedLabel.BackingItemID <= lastItemId)
				{
					collection.Add(unspawnedLabel);
				}
			}
			if (collection.Count <= 0)
			{
				ULS.SendTraceTag(74651u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Create Hierarchies was initiated when there were no labels to spawn. If labels have been created since then re-initiate creation of hierarchies for those labels.");
				return;
			}
			readOnlyCollection = new ReadOnlyCollection<VariationLabel>(collection);
		}
		else
		{
			ULS.SendTraceTag(74652u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateHierarchies(): All unspawnedlabels will be spawned because no maximum id was set in the payload.");
			readOnlyCollection = variationSettings.UnspawnedLabels;
		}
		sourceTopArea.CreateVariationHierarchies(variationSettings, readOnlyCollection, lroLogger, errors);
	}
}
