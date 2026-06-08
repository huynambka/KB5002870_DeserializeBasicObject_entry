using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageStateControl : SPPageStateControl
{
	private const string PageIsPublishingPageStateName = "ItemIsPublishingPage";

	private const string PageIsExpiredStateName = "ItemIsExpired";

	private const string WebIsPublishingSiteStateName = "WebIsPublishingSite";

	private const string UserHasViewVersionsRightsStateName = "UserHasViewVersionsRights";

	private const string UserHasEnumeratePermissionsRightsStateName = "UserHasEnumeratePermissionsRights";

	private const string PageIsAwaitingApprovalFromCurrentUserStateName = "ItemIsAwaitingApprovalFromCurrentUser";

	private const string ItemIsLockedStateName = "ItemIsLocked";

	private const string IndicatorTitleResourceFile = "cms";

	private const string DismissErrorDialogJavascript = "SP.Ribbon.PageState.PageStateHandler.dismissErrorDialog();";

	private static StateFlagToStateStringEntry[] statesToStringArray = new StateFlagToStateStringEntry[29]
	{
		new StateFlagToStateStringEntry(AuthoringStates.IsPublishingPageTrue, "ItemIsPublishingPage"),
		new StateFlagToStateStringEntry(AuthoringStates.PageIsExpiredTrue, "ItemIsExpired"),
		new StateFlagToStateStringEntry(AuthoringStates.CheckedInVersionExistsTrue, "ItemHasCheckedInVersion"),
		new StateFlagToStateStringEntry(AuthoringStates.IsMasterPageGalleryFileTrue, "ItemIsMasterPageGalleryFile"),
		new StateFlagToStateStringEntry(AuthoringStates.InEditModeTrue, "ViewModeIsEdit"),
		new StateFlagToStateStringEntry(AuthoringStates.IsDocLibListItemTrue, "ItemIsInLibrary"),
		new StateFlagToStateStringEntry(AuthoringStates.IsCheckedOutToCurrentUserTrue, "ItemIsCheckedOutToCurrentUser"),
		new StateFlagToStateStringEntry(AuthoringStates.IsCheckedOutToOtherUserTrue, "ItemIsCheckedOutToOtherUser"),
		new StateFlagToStateStringEntry(AuthoringStates.IsPublishingSiteTrue, "WebIsPublishingSite"),
		new StateFlagToStateStringEntry(AuthoringStates.InSharedView, "ItemIsInSharedView"),
		new StateFlagToStateStringEntry(AuthoringStates.InPersonalView, "ItemIsInPersonalView"),
		new StateFlagToStateStringEntry(AuthoringStates.IsMajorVersionTrue, "ItemIsMajorVersion"),
		new StateFlagToStateStringEntry(AuthoringStates.IsMinorVersionTrue, "ItemIsMinorVersion"),
		new StateFlagToStateStringEntry(AuthoringStates.IsScheduledStatusTrue, "ItemIsScheduled"),
		new StateFlagToStateStringEntry(AuthoringStates.IsPendingApprovalTrue, "ItemIsPendingApproval"),
		new StateFlagToStateStringEntry(AuthoringStates.PageHasCustomizableZonesTrue, "ItemHasCustomizableZones"),
		new StateFlagToStateStringEntry(AuthoringStates.PageHasPersonalizableZonesTrue, "ItemHasPersonalizableZones"),
		new StateFlagToStateStringEntry(AuthoringStates.IsApprovalWorkflowCancelEnabledTrue, "ItemCancelWorkflowEnabled"),
		new StateFlagToStateStringEntry(AuthoringStates.IsItemWaitingForApprovalTrue, "ItemIsPendingApproval"),
		new StateFlagToStateStringEntry(AuthoringStates.IsDefaultPageTrue, "ItemIsDefaultPage"),
		new StateFlagToStateStringEntry(AuthoringStates.SaveConflictExistsTrue, "ViewModeHasSaveConflict"),
		new StateFlagToStateStringEntry(AuthoringStates.InWebPartDesignModeTrue, "ViewModeIsWebPartDesign"),
		new StateFlagToStateStringEntry(AuthoringStates.MinorVersionsEnabledTrue, "DocLibMinorVersionsEnabled"),
		new StateFlagToStateStringEntry(AuthoringStates.CheckOutRequiredTrue, "DocLibCheckoutRequired"),
		new StateFlagToStateStringEntry(AuthoringStates.ContentApprovalEnabledTrue, "DocLibApprovalEnabled"),
		new StateFlagToStateStringEntry(AuthoringStates.IsFormPageTrue, "ItemIsFormsPage"),
		new StateFlagToStateStringEntry(AuthoringStates.PageHasFieldControlsTrue, "ItemHasFieldControls"),
		new StateFlagToStateStringEntry(AuthoringStates.IsApprovalWorkflowTaskActiveForUserTrue, "ItemIsAwaitingApprovalFromCurrentUser"),
		new StateFlagToStateStringEntry(AuthoringStates.IsApprovalWorkflowConfiguredTrue, "DocLibWorkflowEnabled")
	};

	public override string CurrentItemVersion => ConsoleContext.CurrentItemVersion;

	public override string CurrentItemCheckoutOwner => ConsoleContext.CurrentItemCheckoutOwnerId;

	internal bool CheckMissingRequiredFields()
	{
		bool result = false;
		string editPropertiesURLIfAnyMissingRequiredFields = SPPageStateControl.GetEditPropertiesURLIfAnyMissingRequiredFields(false);
		if (editPropertiesURLIfAnyMissingRequiredFields != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SP.Utilities.HttpUtility.navigateTo('");
			stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(editPropertiesURLIfAnyMissingRequiredFields));
			stringBuilder.Append("');");
			((SPPageStateControl)this).SetErrorCondition(Resources.GetString("MissingRequiredFieldsErrorMessage"), 2u, new string[2]
			{
				SPResource.GetString(CultureInfo.CurrentCulture, "PageStateOkButton", new object[0]),
				SPResource.GetString(CultureInfo.CurrentCulture, "ButtonTextCancel", new object[0])
			}, new string[2]
			{
				stringBuilder.ToString(),
				"SP.Ribbon.PageState.PageStateHandler.dismissErrorDialog();"
			});
			result = true;
		}
		return result;
	}

	internal bool SaveAndRouteIfNecessary(string eventArgument, ref PublishingPage currentPage, bool saveOnly, out bool wasRouted)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		wasRouted = false;
		bool flag = currentPage.RequiresRouting && (!saveOnly || (!SPContext.Current.List.ForceCheckout && (int)currentPage.ListItem.File.CheckOutType == 2));
		if (!((SPPageStateControl)this).EnsureItemSavedIfEditMode(eventArgument))
		{
			return false;
		}
		if ((!saveOnly || flag) && CheckMissingRequiredFields())
		{
			return false;
		}
		if (!saveOnly && !EnsureSchedulingStateIsValid())
		{
			return false;
		}
		if (flag)
		{
			string url = currentPage.Url;
			string directoryName = Path.GetDirectoryName(url);
			string value = directoryName;
			string checkinComments = GetCheckinComments();
			if (currentPage.RequiresRouting)
			{
				currentPage = PublishingPage.Route(currentPage, checkinComments);
				string url2 = currentPage.Url;
				FriendlyUrlEventReceiver.UpdateTargetUrls(currentPage.PublishingWeb.Web, url, url2);
				value = Path.GetDirectoryName(url2);
			}
			if (!directoryName.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				wasRouted = true;
			}
		}
		return true;
	}

	internal static string GetRedirectUrlForCurrentPage(PublishingPage currentPage, bool wasRouted)
	{
		string text = string.Empty;
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if (current != null && current.HasNavigationContext)
		{
			text = SPContext.Current.Site.MakeFullUrl(current.ResolvedDisplayUrl);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = currentPage.Uri.ToString();
		}
		if (wasRouted)
		{
			text = ConsoleUtilities.AddQueryStringParameterToUrl(text, "route", "1");
		}
		return text;
	}

	internal string GetCheckinComments()
	{
		return ((Control)(object)this).Page.Request.Form[SPPageStateControl.InputCommentsClientId];
	}

	internal void CheckinPage(PublishingPage currentPage)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)currentPage.ListItem.File.CheckOutType != 2)
		{
			currentPage.CheckIn(GetCheckinComments());
			((SPPageStateControl)this).OnPageStateChanged();
			ULS.SendTraceTag(942961764u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Checked in current page: {0}", currentPage.Uri.ToString());
		}
	}

	public override void PopulateStates()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I8
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I8
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I8
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I8
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Invalid comparison between Unknown and I8
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I8
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I8
		AuthoringStates authoringStates = ConsoleNode.CurrentState(((Control)(object)this).Page);
		for (int i = 0; i < statesToStringArray.Length; i = checked(i + 1))
		{
			StateFlagToStateStringEntry stateFlagToStateStringEntry = statesToStringArray[i];
			if ((authoringStates & stateFlagToStateStringEntry.stateFlag) != 0)
			{
				base.currentState[stateFlagToStateStringEntry.stateString] = "1";
			}
		}
		CombinedBasePermissions combinedBasePermissions = ConsoleNode.CurrentPermissions();
		if ((long)(combinedBasePermissions.ListItemPermissions & 4) != 0)
		{
			base.currentState["UserHasContributorRights"] = "1";
		}
		if ((long)(combinedBasePermissions.ListItemPermissions & 0x100) != 0)
		{
			base.currentState["UserHasOverrideCheckoutRights"] = "1";
		}
		if ((long)(combinedBasePermissions.ListItemPermissions & 0x10) != 0)
		{
			base.currentState["UserHasApproverRights"] = "1";
		}
		if ((long)(combinedBasePermissions.ListItemPermissions & 8) != 0)
		{
			base.currentState["UserHasDeleteRights"] = "1";
		}
		if ((long)(combinedBasePermissions.SitePermissions & 0x40000000) != 0)
		{
			base.currentState["UserHasManageWebRights"] = "1";
		}
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualList != null && contextualList.EnableVersioning)
		{
			base.currentState["DocLibVersioningEnabled"] = "1";
		}
		if ((long)(combinedBasePermissions.ListItemPermissions & 0x40) != 0)
		{
			base.currentState["UserHasViewVersionsRights"] = "1";
		}
		if ((combinedBasePermissions.ListItemPermissions & 0x4000000000000000L) != 0)
		{
			base.currentState["UserHasEnumeratePermissionsRights"] = "1";
		}
		if (ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			ICachedPage cachedPage = ConsoleUtilities.ContextualListItemCached as ICachedPage;
			if (cachedPage != null && cachedPage.CheckedOutByUserId == 1073741823)
			{
				base.currentState["ItemIsCheckedOutToSystemUser"] = "1";
			}
			if (cachedPage != null && cachedPage.IsLocked)
			{
				base.currentState["ItemIsLocked"] = "1";
			}
		}
	}

	public override void OnPageStateChanged()
	{
		ConsoleNode.ClearCachedState();
		CachedObjectFactoryUtils.FlushCurrentItemCachedState();
	}

	public override void PopulateStatusMessages()
	{
		if (base.currentState["ItemIsFormsPage"] != null)
		{
			return;
		}
		DictionaryEntry dictionaryEntry = default(DictionaryEntry);
		string customStatusKey = null;
		dictionaryEntry.Value = PublishingPageStatusIndicator.RenderStatusString(((Control)(object)this).Page, string.Empty, ((Control)(object)this).ID, out customStatusKey);
		if (!string.IsNullOrEmpty(customStatusKey) && SPUtility.ContextCompatibilityLevel >= 15)
		{
			dictionaryEntry.Key = customStatusKey;
		}
		else if (SPUtility.ContextCompatibilityLevel < 15)
		{
			dictionaryEntry.Key = HttpContext.GetGlobalResourceObject("cms", "statusindicator_status_label", CultureInfo.CurrentUICulture).ToString() + ":";
		}
		else
		{
			dictionaryEntry.Key = HttpContext.GetGlobalResourceObject("cms", "statusindicator_status_label15", CultureInfo.CurrentUICulture).ToString();
		}
		base.statusMessages.Add(dictionaryEntry);
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualList == null)
		{
			return;
		}
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached == null)
		{
			return;
		}
		ICachedPage cachedPage = contextualListItemCached as ICachedPage;
		if (ScheduledItem.GetIsSchedulingEnabledOnList(contextualList) && !PublishingPageStatusIndicator.IsLockedAsSystem(contextualListItemCached))
		{
			DictionaryEntry dictionaryEntry2 = new DictionaryEntry
			{
				Key = HttpContext.GetGlobalResourceObject("cms", "statusindicator_publicationstartdate_label", CultureInfo.CurrentUICulture).ToString() + ":"
			};
			StringBuilder stringBuilder = new StringBuilder();
			string text = EditPropertiesAction.EditPageUrl(((Control)(object)this).Page, contextualListItemCached);
			bool flag = ConsoleUtilities.ContextualPersonalizationScope(((Control)(object)this).Page) == PersonalizationScope.Shared;
			bool flag2 = ConsoleUtilities.IsCheckedOutByOtherUser(contextualListItemCached);
			bool flag3 = flag && flag2;
			if (flag3)
			{
				stringBuilder.Append("<a id=\"" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ID + "_anchor") + "\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text)) + "\" title=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ConsoleEditPublicationScheduleTooltip")));
				stringBuilder.Append("\">");
			}
			if (cachedPage != null)
			{
				stringBuilder.Append(ConsoleUtilities.GetPageStartPublishDateText(cachedPage));
			}
			else
			{
				stringBuilder.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate")));
			}
			if (flag3)
			{
				stringBuilder.Append("</a>");
			}
			dictionaryEntry2.Value = stringBuilder.ToString();
			base.statusMessages.Add(dictionaryEntry2);
		}
		if (cachedPage == null)
		{
			return;
		}
		if (HttpContext.Current != null)
		{
			string text2 = HttpContext.Current.Request.QueryString.Get("route");
			if (text2 == "1")
			{
				DictionaryEntry dictionaryEntry3 = new DictionaryEntry
				{
					Key = Resources.GetString("PageRoutedInformationTitle"),
					Value = Resources.GetString("PageRoutedInformationValue")
				};
				base.statusMessages.Add(dictionaryEntry3);
			}
		}
		if (!cachedPage.IsOnHold && !cachedPage.IsRecord && base.currentState["ItemIsCheckedOutToOtherUser"] != null)
		{
			DictionaryEntry dictionaryEntry4 = new DictionaryEntry
			{
				Value = ConsoleUtilities.GetPageCheckedOutMessage(ConsoleUtilities.ContextualFile),
				Key = Resources.GetString("PageCheckoutInformationTitle")
			};
			base.statusMessages.Add(dictionaryEntry4);
		}
		if (ConsoleUtilities.IsNewVariationSourceAvailable(cachedPage))
		{
			base.currentState["ForceShowStatus"] = "1";
			DictionaryEntry dictionaryEntry5 = new DictionaryEntry
			{
				Key = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetString("VariationUpdateInformationTitle"))
			};
			string empty = string.Empty;
			empty = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(Resources.GetString("VariationUpdateInformationValue")), new object[2] { "<a href=\"javascript:Pub.Ribbon.PubCommands.variationsViewChanges();\" style=\"text-decoration: underline\">", "</a>" });
			dictionaryEntry5.Value = empty;
			base.statusMessages.Add(dictionaryEntry5);
		}
		if (ConsoleUtilities.IsVariationTargetPageAvailableToBeCreated(cachedPage))
		{
			DictionaryEntry dictionaryEntry6 = new DictionaryEntry
			{
				Key = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetString("VariationsTargetsNotCreatedTitle"))
			};
			string empty2 = string.Empty;
			empty2 = ((!ConsoleUtilities.IsCheckedOutToCurrentUser() && !ConsoleUtilities.IsCheckedOutByOtherUser()) ? string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(Resources.GetString("VariationsTargetsNotCreatedPageCheckedIn")), new object[2] { "<a href=\"javascript:Pub.Ribbon.PubCommands.variationsCreate();\" style=\"text-decoration: underline\">", "</a>" }) : string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(Resources.GetString("VariationsTargetsNotCreatedPageCheckedOut"))));
			dictionaryEntry6.Value = empty2;
			base.statusMessages.Add(dictionaryEntry6);
		}
	}

	internal bool EnsureSchedulingStateIsValid()
	{
		string isSchedulingStateValidMessage = ConsoleUtilities.GetIsSchedulingStateValidMessage();
		bool result = true;
		if (!string.IsNullOrEmpty(isSchedulingStateValidMessage))
		{
			((SPPageStateControl)this).SetErrorCondition(isSchedulingStateValidMessage, 1u, new string[1] { SPResource.GetString(CultureInfo.CurrentCulture, "PageStateOkButton", new object[0]) }, new string[1] { "SP.Ribbon.PageState.PageStateHandler.dismissErrorDialog();" });
			result = false;
		}
		return result;
	}

	protected override void PopulateCommandHandlers()
	{
		((SPPageStateControl)this).PopulateCommandHandlers();
		base.commandHandlers[3] = (SPRibbonCommandHandler)(object)new PublishingPageEditHandler((SPPageStateControl)(object)this);
		base.commandHandlers[5] = (SPRibbonCommandHandler)(object)new PublishingPageCheckinHandler((SPPageStateControl)(object)this);
		base.commandHandlers[9] = (SPRibbonCommandHandler)(object)new PublishingPageSubmitForApprovalHandler((SPPageStateControl)(object)this);
		base.commandHandlers[11] = (SPRibbonCommandHandler)(object)new PublishingPagePublishHandler((SPPageStateControl)(object)this);
		base.commandHandlers[2] = (SPRibbonCommandHandler)(object)new PublishingPageSaveAndStopEditHandler((SPPageStateControl)(object)this);
		base.commandHandlers[4] = (SPRibbonCommandHandler)(object)new PublishingPageDontSaveAndStopEditHandler((SPPageStateControl)(object)this);
		base.commandHandlers[0] = (SPRibbonCommandHandler)(object)new PublishingPageSaveHandler((SPPageStateControl)(object)this);
		base.commandHandlers[13] = (SPRibbonCommandHandler)(object)new PublishingPageApproveHandler((SPPageStateControl)(object)this);
		base.commandHandlers[16] = (SPRibbonCommandHandler)(object)new PublishingPageUpdatePageStateHandler((SPPageStateControl)(object)this);
		base.commandHandlers[12] = (SPRibbonCommandHandler)(object)new PublishingPageUnpublishHandler((SPPageStateControl)(object)this);
		base.commandHandlers[6] = (SPRibbonCommandHandler)(object)new PublishingPageCheckoutHandler((SPPageStateControl)(object)this);
		base.commandHandlers[7] = (SPRibbonCommandHandler)(object)new PublishingPageOverrideCheckoutHandler((SPPageStateControl)(object)this);
	}

	internal SPRibbonCommandHandler GetCommandHandler(TransitionCommandHandler handlerType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return base.commandHandlers[handlerType];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static PublishingPageStateControl GetCurrentPublishingPageStateControl(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(PublishingPageStateControl)] as PublishingPageStateControl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((SPPageStateControl)this).OnInit(e);
		((Control)(object)this).Page.Items[typeof(PublishingPageStateControl)] = this;
		((SPPageStateControl)this).RibbonTrimmer = (RibbonTrimmer)(object)new PublishingRibbonTrimmer(((Control)(object)this).Page, SPRibbon.GetCurrent(((Control)(object)this).Page));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!((Control)(object)this).Visible)
		{
			return;
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text = HttpContext.Current.Request.QueryString.Get("AuthoringError");
			if (!string.IsNullOrEmpty(text) && string.CompareOrdinal(text, "EditModeLockedByWorkflow") == 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(ConsoleUtilities.SetFormFieldInJavascript(((Control)(object)this).Page.Form.Name, "MSOAC_EditDuringWorkflow", "1"));
				stringBuilder.Append(base.commandHandlers[3].HandlerCommand);
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("SP.Utilities.HttpUtility.navigateTo('");
				string value = SPHttpUtility.EcmaScriptStringLiteralEncode(ConsoleUtilities.RemoveAuthoringErrors(((SPPageStateControl)this).ContextUri));
				stringBuilder2.Append(value);
				stringBuilder2.Append("');");
				((SPPageStateControl)this).SetErrorCondition(Resources.GetString("PageStateLockedByWorkflowErrorMessage"), 2u, new string[2]
				{
					SPResource.GetString(CultureInfo.CurrentCulture, "PageStateOkButton", new object[0]),
					SPResource.GetString(CultureInfo.CurrentCulture, "ButtonTextCancel", new object[0])
				}, new string[2]
				{
					stringBuilder.ToString(),
					stringBuilder2.ToString()
				});
			}
		}
		((SPPageStateControl)this).OnPreRender(e);
		if (SPContext.Current != null && SPContext.Current.Site != null && !SPContext.Current.Site.IsSmallBusinessWebsite())
		{
			AuthoringStatesEx authoringStatesEx = ConsoleNode.CurrentStateEx();
			if ((authoringStatesEx & AuthoringStatesEx.ManagedNavigationEnabledTrue) != 0)
			{
				FriendlyUrlUtilities.AddFriendlyUrlPageContextInfo(((Control)(object)this).Page);
				FriendlyUrlUtilities.AddFriendlyUrlPageStatusScript(((Control)(object)this).Page);
			}
		}
		DetermineInitialTab();
	}

	private void DetermineInitialTab()
	{
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null && ((Ribbon)(object)current).InitialTabId == "Ribbon.WebPartPage")
		{
			((Ribbon)(object)current).SetInitialTabId("Ribbon.WikiPageTab", "WSSPageStateVisibilityContext");
			((Ribbon)(object)current).Minimized = false;
			((Ribbon)(object)current).ServerRendered = false;
		}
	}

	protected override void RefreshAuthoredItemVersion()
	{
		((SPPageStateControl)this).RefreshAuthoredItemVersion();
		if (ConsoleUtilities.ContextualListItemCached != null)
		{
			ConsoleContext.AuthoringItemVersion = ConsoleUtilities.GetListItemVersion(ConsoleUtilities.ContextualListItemCached);
		}
	}

	public static string PrependNotificationCode(string strJSCode, string notificationResource)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SP.SOD.executeFunc('sp.ui.pub.ribbon.js', 'Pub.Ribbon.PubCommands', function() {");
		stringBuilder.Append("Pub.Ribbon.PubCommands.notifyProgress(");
		stringBuilder.Append(notificationResource);
		stringBuilder.Append(");");
		stringBuilder.Append(strJSCode);
		stringBuilder.Append("});");
		return stringBuilder.ToString();
	}
}
