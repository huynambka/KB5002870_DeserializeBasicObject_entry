using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[MdsCompliant(IsCompliant = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingRibbon : WebControl
{
	private const string MobileChannelVisibilityContext = "MobileChannelVisibilityContext";

	private const string DeleteConfirmationMessageUpdaterScriptKey = "DeleteConfirmationMessageUpdaterScriptKey";

	private const string DeleteConfirmationMessageUpdaterTemplate = "SP.SOD.executeOrDelayUntilScriptLoaded(function(){{SP.ListOperation.Overrides.overrideDeleteConfirmation('{0}','{1}');}},'SP.Core.js');";

	internal const string variationsPageTabId = "Ribbon.VariationsTab";

	internal const string variationsListTabId = "Ribbon.VariationsListTabGroup.VariationsListTab";

	internal const string variationsDoclibTabId = "Ribbon.VariationsTabGroup.VariationsDoclibTab";

	private static readonly Guid KillSwitchShowSiteActionsToReaders = new Guid("5a0e4518-0c4b-47fa-8bcc-151f48ef3eba");

	private static string scriptListEnsuringFunctionRegistrationKey = "scriptListEnsuringFunctionRegistrationKey";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ConsoleUtilities.InitializeFormMode(Page);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (SPContext.Current.Web.UIVersion == 3 || current == null)
		{
			return;
		}
		base.OnLoad(e);
		DoDeviceChannelsListDefaultViewRelatedConfiguration(current);
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedArea cachedArea = managerForContextSite.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(SPContext.Current.Web));
		bool flag = !string.IsNullOrEmpty(cachedArea.VariationGroupId);
		bool isMarkedAsInVariationSourceHierarchy = cachedArea.IsMarkedAsInVariationSourceHierarchy;
		bool isArea = cachedArea.IsArea;
		if (isArea && DeltaPage.IsRenderingDelta(Page))
		{
			ControlCollection controls = Controls;
			PageRenderMode val = new PageRenderMode();
			val.RenderModeType = (PageRenderModeType)0;
			controls.Add((Control)(object)val);
		}
		bool flag2 = false;
		if (!ConsoleVisibleUtilities.ConsoleAppliesInCurrentContext() || (flag2 = ConsoleUtilities.IsFormPage(Page)))
		{
			if (SPContext.Current.Site.CompatibilityLevel > 14 && !ConsoleUtilities.IsDocLibListItem() && !ConsoleUtilities.IsNewListItem())
			{
				LoadListViewRibbon(current, flag, isMarkedAsInVariationSourceHierarchy);
			}
			else if (flag2 && RTEV4Action.IsRteRenderingInEditMode())
			{
				AddRTEControls();
			}
			return;
		}
		bool flag3 = !HttpContext.Current.User.Identity.IsAuthenticated;
		bool flag4 = !ConsoleVisibleUtilities.CanShowSiteActionsMenuItems;
		if (ConsoleVisibleUtilities.InPreviewMode || (isArea && (flag3 || flag4)))
		{
			bool hideSiteActionsMenu = true;
			if (!SPKillSwitch.IsActivated(KillSwitchShowSiteActionsToReaders, "11/22/2016", "Bug OfficeMain:3259322 - Show SiteActions menu to readers on publishing site"))
			{
				hideSiteActionsMenu = ConsoleVisibleUtilities.InPreviewMode || (isArea && flag3);
			}
			HideRibbonAndStatusBarAndSiteActionsMenu(hideSiteActionsMenu);
			return;
		}
		if (ConsoleUtilities.ContextualListItemCached != null && ConsoleUtilities.ContextualListItemCached.IsPublishingPage)
		{
			SetRibbonAndStatusBarVisibility(current);
		}
		if (IsRibbonVisible())
		{
			if (flag && !isMarkedAsInVariationSourceHierarchy)
			{
				((Ribbon)(object)current).MakeTabAvailable("Ribbon.VariationsTab", "WSSPageStateVisibilityContext");
			}
			TrimUnnecessaryRibbonElements(current);
			Controls.Add(new PageLayoutAction());
			Controls.Add(new SchedulingAction());
			Controls.Add(new CreatePageVariationAction());
			Controls.Add(new UpdateVariationsAction());
			Controls.Add(new PullPageVariationsAction());
			Controls.Add(new ReconcileChangesVariationsAction());
			Controls.Add(new ViewChangesPageVariationAction());
			Controls.Add(new QuickDeployAction());
			Controls.Add(new ShowUnapprovedResourcesAction());
			Controls.Add(new WorkflowStartAction());
			Controls.Add(new WorkflowStatusAction());
			Controls.Add(new WorkflowTasksAction());
			Controls.Add(new PreviewAction());
			Controls.Add(new EditPropertiesAction());
			Controls.Add(new EditSeoPropertiesAction());
			AddRTEControls();
			AddTranslationControls(current, isListView: false);
			ConfigureRibbonForFriendlyUrlPages(current);
		}
	}

	private void LoadListViewRibbon(SPRibbon ribbon, bool inVariationsWeb, bool inVariationsSourceWeb)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		Controls.Add(new ImageRenditionsDocLibAction());
		if (!inVariationsWeb)
		{
			return;
		}
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualList == null)
		{
			return;
		}
		string text = string.Empty;
		if (MultiLingualResourceList.IsValidResourceList(contextualList.BaseType, contextualList.BaseTemplate) && needsVariationsUpdateButtons())
		{
			if ((int)contextualList.BaseType == 1)
			{
				((Ribbon)(object)ribbon).MakeContextualGroupInitiallyVisible("Ribbon.VariationsTabGroup", "WSSGeneral");
				((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.VariationsTabGroup.VariationsDoclibTab", "WSSListAndLibrary");
				text = "Ribbon.VariationsDoclibTab";
			}
			else
			{
				((Ribbon)(object)ribbon).MakeContextualGroupInitiallyVisible("Ribbon.VariationsListTabGroup", "WSSGeneral");
				((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.VariationsListTabGroup.VariationsListTab", "WSSListAndLibrary");
				text = "Ribbon.VariationsListTab";
			}
			ConsoleAction.RegisterConsoleScripts(Page);
			ScriptLink.RegisterOnDemand(Page, "SP.Publishing.js", false);
		}
		if (!inVariationsSourceWeb)
		{
			((Ribbon)(object)ribbon).TrimById(text + ".Variations.Update");
			if (!MultiLingualResourceList.IsMultiLingualResource(contextualList))
			{
				((Ribbon)(object)ribbon).TrimById(text + ".Variations.Settings");
			}
		}
		if (!inVariationsWeb || inVariationsSourceWeb)
		{
			TrimTranslationRibbon(ribbon);
		}
		else
		{
			AddTranslationControls(ribbon, isListView: true);
		}
	}

	private void AddTranslationControls(SPRibbon ribbon, bool isListView)
	{
		CommonUtilities.ConfirmNotNull(ribbon, "ribbon");
		using IsMachineTranslationEnabledCustomAction isMachineTranslationEnabledCustomAction = new IsMachineTranslationEnabledCustomAction();
		using IsVendorTranslationEnabledCustomAction isVendorTranslationEnabledCustomAction = new IsVendorTranslationEnabledCustomAction();
		if (isMachineTranslationEnabledCustomAction.IsMachineTranslationEnabled)
		{
			if (isListView)
			{
				Controls.Add(isMachineTranslationEnabledCustomAction);
				Controls.Add(new MachineTranslateTranslationInferAction(checkTranslationEnabled: false));
			}
			Controls.Add(new MachineTranslateTranslationAction(checkTranslationEnabled: false));
		}
		if (isVendorTranslationEnabledCustomAction.IsVendorTranslationEnabled)
		{
			if (isListView)
			{
				Controls.Add(isVendorTranslationEnabledCustomAction);
				Controls.Add(new ExportInferTranslationAction(checkTranslationEnabled: false));
			}
			Controls.Add(new ExportExplicitTranslationAction(checkTranslationEnabled: false));
		}
		if (!isVendorTranslationEnabledCustomAction.IsVendorTranslationEnabled && !isMachineTranslationEnabledCustomAction.IsMachineTranslationEnabled)
		{
			TrimTranslationRibbon(ribbon);
			return;
		}
		Controls.Add(new ImportTranslationAction());
		Controls.Add(new DisplayTranslationStatusAction());
	}

	private static void TrimTranslationRibbon(SPRibbon ribbon)
	{
		CommonUtilities.ConfirmNotNull(ribbon, "ribbon");
		((Ribbon)(object)ribbon).TrimById("Ribbon.VariationsTabGroup.VariationsDoclibTab.Translation");
		((Ribbon)(object)ribbon).TrimById("Ribbon.VariationsListTabGroup.VariationsListTab.Translation");
		((Ribbon)(object)ribbon).TrimById("Ribbon.VariationsTab.Translation");
	}

	private static bool needsVariationsUpdateButtons()
	{
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualList != null && ((SPSecurableObject)contextualList).DoesUserHavePermissions((SPBasePermissions)4))
		{
			return true;
		}
		return false;
	}

	private void DoDeviceChannelsListDefaultViewRelatedConfiguration(SPRibbon ribbon)
	{
		if (SPContext.Current.Site.CompatibilityLevel >= 15)
		{
			SPList contextualList = ConsoleUtilities.ContextualList;
			if (contextualList != null && contextualList.RootFolder.Url == "DeviceChannels")
			{
				((Ribbon)(object)ribbon).EnableVisibilityContext("MobileChannelVisibilityContext");
				((Ribbon)(object)ribbon).Minimized = false;
				((Ribbon)(object)ribbon).ServerRendered = true;
				((Control)(object)ribbon).Visible = true;
				Controls.Add(new DeviceChannelReorderingAction());
				RegisterDeleteConfirmationMessageForDeviceChannels();
			}
		}
	}

	private void RegisterDeleteConfirmationMessageForDeviceChannels()
	{
		SPWeb web = SPContext.Current.Web;
		SPList mobileChannelsList = Microsoft.SharePoint.Publishing.Mobile.Utilities.GetMobileChannelsList(web);
		if (mobileChannelsList != null)
		{
			string text = mobileChannelsList.ID.ToString("B").ToUpperInvariant();
			string text2 = ((!web.RecycleBinEnabled) ? Resources.GetString("DeleteConfirmationMessageForDeviceChannels") : Resources.GetString("RecycleConfirmationMessageForDeviceChannels"));
			string text3 = string.Format(CultureInfo.InvariantCulture, "SP.SOD.executeOrDelayUntilScriptLoaded(function(){{SP.ListOperation.Overrides.overrideDeleteConfirmation('{0}','{1}');}},'SP.Core.js');", new object[2]
			{
				text,
				SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
			});
			SPPageContentManager.RegisterStartupScript(Page, typeof(PublishingRibbon), "DeleteConfirmationMessageUpdaterScriptKey", text3);
		}
		else
		{
			string text4 = string.Empty;
			if (web != null && web.ServerRelativeUrl != null)
			{
				text4 = web.ServerRelativeUrl;
			}
			ULS.SendTraceTag(1857156u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The device channels list wasn't found in web '{0}'. Please check that the device channels list exists. If it doesn't, recreate the list by disabling and enabling the PublishingMobile hidden feature at the site level.", text4);
		}
	}

	private static void TrimUnnecessaryRibbonElements(SPRibbon ribbon)
	{
		((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.PageActions");
		if (ConsoleUtilities.ContextualListItemCached != null && !ConsoleUtilities.ContextualListItemCached.IsPublishingPage)
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.PubPageActions.ChangePageLayout");
		}
		if (Microsoft.SharePoint.Publishing.Mobile.Utilities.IsPublishingMobileInUse)
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.PubPageActions.Preview");
		}
		else
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.PubPageActions.PreviewMenu");
		}
		if (!SPContext.Current.Site.IsSmallBusinessWebsite())
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.EditAndCheckout.SaveAndPublish");
			((Ribbon)(object)ribbon).TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout.SaveAndPublish");
		}
	}

	internal bool IsRibbonVisible()
	{
		return ((Ribbon)(object)SPRibbon.GetCurrent(Page))?.CommandUIVisible ?? false;
	}

	internal void HideRibbonAndStatusBarAndSiteActionsMenu(bool hideSiteActionsMenu)
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = false;
		}
		if (hideSiteActionsMenu)
		{
			SiteActions current2 = SiteActions.GetCurrent(Page);
			if (current2 != null)
			{
				((Control)(object)current2).Visible = false;
			}
		}
		HideStatusBar();
	}

	internal void SetRibbonAndStatusBarVisibility(SPRibbon ribbon)
	{
		bool flag = SPContext.Current.Web != null && ConsoleVisibleUtilities.IsRibbonAlwaysShownByDefault(SPContext.Current.Web);
		if (ConsoleVisibleUtilities.GetConsoleFullyVisible() || flag)
		{
			((Ribbon)(object)ribbon).CommandUIVisible = true;
			return;
		}
		((Ribbon)(object)ribbon).CommandUIVisible = false;
		if (!ConsoleVisibleUtilities.ForceShowStatusBar)
		{
			HideStatusBar();
		}
	}

	internal void HideStatusBar()
	{
		string text = "document.onreadystatechange=fnRemoveAllStatus; function fnRemoveAllStatus(){removeAllStatus(true)};";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PublishingRibbon), "statusBarRemover", text);
	}

	private void ConfigureRibbonForFriendlyUrlPages(SPRibbon ribbon)
	{
		if (TaxonomyNavigation.AreFriendlyUrlsEnabledForWeb(SPContext.Current.Web))
		{
			Controls.Add(new EditPageUrlsAction());
			TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
			if (current != null && current.HasFriendlyUrl)
			{
				((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.Manage.DeletePage");
				Controls.Add(new DeleteFriendlyUrlPageAction());
				Controls.Add(new EditTermPropertiesAction());
			}
			else
			{
				((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.Manage.DeleteFriendlyUrlPage");
				((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.Manage.PageProperties.Menu.PageProperties.EditTermProperties");
			}
		}
		else
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.EditAndCheckout.CopySharedPage");
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.Manage.PageProperties.Menu.PageProperties.EditTermProperties");
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.Manage.PageUrls");
			((Ribbon)(object)ribbon).TrimById("Ribbon.WikiPageTab.Manage.DeleteFriendlyUrlPage");
		}
	}

	private void AddRTEControls()
	{
		Controls.Add(new SpellCheckV4Action());
		Controls.Add(new RTEV4Action());
		Controls.Add(new ImageRenditionsRTEAction());
	}

	internal static void RegisterScriptListEnsuringFunction(Page page)
	{
		if (!SPPageContentManager.IsStartupScriptRegistered(page, typeof(PublishingRibbon), scriptListEnsuringFunctionRegistrationKey))
		{
			string text = "\r\nfunction EnsureScripts(scriptInfoList, finalFunction)\r\n{\r\nif (scriptInfoList.length == 0)\r\n{\r\nfinalFunction();\r\n}\r\nelse\r\n{\r\nvar scriptInfo = scriptInfoList.shift();\r\nvar rest = function () { EnsureScripts(scriptInfoList, finalFunction); };\r\nvar defd;\r\ntry\r\n{\r\neval('defd = typeof(' + scriptInfo[1] + ');');\r\n}\r\ncatch (e)\r\n{\r\ndefd = 'undefined';\r\n}\r\nvar ensureKey = scriptInfo[0];\r\nif (ensureKey == 'SP.Ribbon.js')\r\n{\r\nensureKey = 'ribbon';\r\n}\r\nif (scriptInfo[2])\r\n{\r\nEnsureScript(ensureKey, defd, null);\r\nExecuteOrDelayUntilScriptLoaded(rest, scriptInfo[0]);\r\n}\r\nelse\r\n{\r\nEnsureScript(ensureKey, defd, rest);\r\n}\r\n}\r\n}\r\nfunction PublishingRibbonUpdateRibbon()\r\n{\r\nvar pageManager = SP.Ribbon.PageManager.get_instance();\r\nif (pageManager)\r\n{\r\npageManager.get_commandDispatcher().executeCommand('appstatechanged', null);\r\n}\r\n}";
			SPPageContentManager.RegisterStartupScript(page, typeof(PublishingRibbon), scriptListEnsuringFunctionRegistrationKey, text);
		}
	}

	internal static string GetScriptLoadingScriptCode(string functionName, string scriptInfoList, string finalFunction)
	{
		string format = "\r\nfunction {0}()\r\n{{\r\nEnsureScripts({1}, {2});\r\n}}\r\nif (_spBodyOnLoadFunctionNames != null && !_spBodyOnLoadCalled)\r\n{{\r\n_spBodyOnLoadFunctionNames.push('{0}');\r\n}}\r\nelse\r\n{{\r\n{0}();\r\n}}";
		return string.Format(CultureInfo.InvariantCulture, format, new object[3] { functionName, scriptInfoList, finalFunction });
	}

	internal static void RegisterFilesOnDemand(Page page, Type type, Dictionary<string, bool> scriptList, string scriptKey, string scriptLoadingScript)
	{
		CommonUtilities.ConfirmNotNull(page, "page");
		CommonUtilities.ConfirmNotNull(type, "type");
		CommonUtilities.ConfirmNotNull(scriptList, "scriptList");
		CommonUtilities.ConfirmNotNullOrEmptyString(scriptKey, "scriptKey");
		CommonUtilities.ConfirmNotNullOrEmptyString(scriptLoadingScript, "scriptLoadingScript");
		if (SPPageContentManager.IsStartupScriptRegistered(page, type, scriptKey))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		WikiEditPage val = (WikiEditPage)(object)((page is WikiEditPage) ? page : null);
		foreach (KeyValuePair<string, bool> script in scriptList)
		{
			if (val != null)
			{
				stringBuilder.Append(ScriptLink.GetRegisterOnDemandScriptStatement(page, script.Key, script.Value));
			}
			else
			{
				ScriptLink.RegisterOnDemand(page, script.Key, script.Value);
			}
		}
		RegisterScriptListEnsuringFunction(page);
		stringBuilder.Append(scriptLoadingScript);
		SPPageContentManager.RegisterStartupScript(page, type, scriptKey, stringBuilder.ToString());
	}
}
