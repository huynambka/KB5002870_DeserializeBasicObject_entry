using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishWithCommentAction : ConsoleAction
{
	private const string PublishWithCommentPostBackEventArgument = "publishPageWithComment";

	public override AuthoringStates RequiredStates => PublishAction.PublishActionRequiredStates;

	public override SPBasePermissions UserRights => PublishAction.PublishActionUserRights;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "publishPageWithComment");

	public override string ImageUrl => PublishAction.PublishActionImageUrl;

	public override string DisplayText
	{
		get
		{
			SPList contextualList = ConsoleUtilities.ContextualList;
			if (contextualList != null && contextualList.EnableModeration)
			{
				return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePublishWithCommentContentApprovalEnabled"));
			}
			return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePublishWithCommentContentApprovalDisabled"));
		}
	}

	public PublishWithCommentAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PublishPage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0134: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (!(eventArgument == "publishPageWithComment"))
		{
			return;
		}
		try
		{
			SPFile contextualFile = ConsoleUtilities.ContextualFile;
			CmsSecurityUtilities.EnsureEvaluationNotExpired();
			if (!EnsureItemSavedIfEditMode(forceSave: false) || !ConsoleUtilities.GetIsSchedulingInformationValid())
			{
				return;
			}
			if ((int)contextualFile.CheckOutType != 2)
			{
				if (!EnsureAllRequiredFieldsPopulated())
				{
					return;
				}
				contextualFile.CheckIn(string.Empty);
				ULS.SendTraceTag(929459512u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Checked in current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			string url = SiteAdminUrls.GetUrl(SiteAdminPages.CheckIn) + "?FileName=" + SPHttpUtility.UrlKeyValueEncode(contextualFile.ServerRelativeUrl) + "&Publish=true&List=" + ConsoleUtilities.ContextualList.ID.ToString() + "&Source=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.PathAndQuery));
			ULS.SendTraceTag(930035827u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Current page being published: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			ConsoleUtilities.CleanRedirect(url);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459553u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to publish page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "publishPageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return PublishAction.PublishActionIsCurrentlyEnabled(Page);
	}
}
