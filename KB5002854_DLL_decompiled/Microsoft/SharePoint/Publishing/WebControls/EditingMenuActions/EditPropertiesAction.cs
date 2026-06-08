using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EditPropertiesAction : ConsoleAction
{
	[DataContract]
	internal class JsonEditProperties
	{
		[DataMember]
		internal string editPropertiesFn;
	}

	private const string EditPagePropertiesPostBackEventArgument = "editPageProperties";

	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingPageTrue | AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.InSharedView | AuthoringStates.SaveConflictExistsFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			if ((int)ConsoleUtilities.FormContextMode == 2 && !ConsoleUtilities.IsCheckedOutToCurrentUser(ConsoleUtilities.ContextualFile))
			{
				return GetConfirmJSWithPageHead("EditPropertiesPageNotCheckedOutSaveWarning", "editPageProperties");
			}
			return "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "editPageProperties");
		}
	}

	public override string DisplayText
	{
		get
		{
			SPList contextualList = ConsoleUtilities.ContextualList;
			if (contextualList == null || !ScheduledItem.GetIsSchedulingEnabledOnList(contextualList))
			{
				return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePageSettingsSchedulingDisabled"));
			}
			return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePageSettingsSchedulingEnabled"));
		}
	}

	public EditPropertiesAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("EditProperties"));
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.EditingTools.CPEditTab" };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0095: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false, eventArgument, "editPageProperties"))
			{
				ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
				if (contextualListItemCached == null)
				{
					ULS.SendTraceTag(929459304u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Couldn't edit properties of current page: {0}, because list item was null", CommonUtilities.CurrentUri.AbsoluteUri);
					throw new SPException();
				}
				string url = EditPageUrl(Page, contextualListItemCached);
				ULS.SendTraceTag(929459305u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current page whose properties are being edited: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleUtilities.CleanRedirect(url);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459306u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to edit properties for page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "editPagePropertiesErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonEditProperties jsonEditProperties = new JsonEditProperties();
		jsonEditProperties.editPropertiesFn = Page.ClientScript.GetPostBackEventReference(this, "editPageProperties");
		jsonEditProperties.OutputJson(Page, "editProperties");
	}

	protected override bool ShouldRenderWithoutTabs()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		bool result = false;
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			result = base.ShouldRenderWithoutTabs();
		}
		else if (ConsoleUtilities.CheckPermissions(UserRights) && ConsoleUtilities.ContextualListItemCached != null && ConsoleUtilities.ContextualListItemCached.ModerationStatusHasValue)
		{
			result = (int)ConsoleUtilities.ContextualListItemCached.ModerationStatus == 4;
		}
		return result;
	}

	internal static string EditPageUrl(Page page, ICachedListItem myListItem)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		string text = CommonUtilities.CurrentUri.PathAndQuery;
		if ((int)ConsoleUtilities.GetContextualControlMode(page) == 2)
		{
			text = ConsoleUtilities.AddQueryStringParameterToUrl(text, "DisplayMode", "Design");
		}
		if ((int)ConsoleUtilities.FormContextMode == 2)
		{
			text = ConsoleUtilities.AddQueryStringParameterToUrl(text, "ControlMode", "Edit");
		}
		return SiteAdminUrls.GetUrl(SiteAdminPages.PageSettings) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(text) + "&CancelSource=" + SPHttpUtility.UrlKeyValueEncode(text) + "&Page=" + SPHttpUtility.UrlKeyValueEncode(myListItem.ListItemId.ToString(CultureInfo.InvariantCulture));
	}
}
