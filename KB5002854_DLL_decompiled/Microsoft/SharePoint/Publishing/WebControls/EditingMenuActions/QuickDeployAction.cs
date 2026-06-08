using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QuickDeployAction : ConsoleAction
{
	[DataContract]
	internal class JsonQuickDeploy
	{
		[DataMember]
		internal string quickDeployFn;
	}

	private const string QuickDeployPostBackEventArgument = "quickDeploy";

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public override string NavigateUrl => "javascript:" + QuickDeployPostBack();

	public QuickDeployAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("QuickDeployPage"));
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "17354053-2D88-4234-BADC-7D5BCC34FB07" })]
	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		bool flag = false;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedArea cachedArea = managerForContextSite.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(SPContext.Current.Web));
		ICachedArea cachedArea2 = cachedArea;
		while (cachedArea2.ParentID != null)
		{
			cachedArea2 = managerForContextSite.ObjectFactory.CreateObjectFromID(cachedArea2.ParentID, NodeTypes.Area, SPContext.Current.Web) as ICachedArea;
		}
		ICachedList childListByUrl = cachedArea2.GetChildListByUrl("Quick Deploy Items");
		if (childListByUrl != null)
		{
			flag = childListByUrl.UserHasRights(SPContext.Current.Web, (SPBasePermissions)2);
		}
		if (flag && (ConsoleNode.IsValidStateForNode(AuthoringStates.IsMajorVersionTrue | AuthoringStates.SaveConflictExistsFalse, currentState2) || ConsoleNode.IsValidStateForNode(AuthoringStates.IsScheduledStatusTrue | AuthoringStates.SaveConflictExistsFalse, currentState2)))
		{
			Collection<Guid> enabledQuickDeployJobsForSite = ContentDeploymentJob.GetEnabledQuickDeployJobsForSite(SPContext.Current.Site);
			if (enabledQuickDeployJobsForSite != null && enabledQuickDeployJobsForSite.Count >= 1)
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_007f: Expected O, but got Unknown
		if (!(eventArgument == "quickDeploy"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(ConsoleUtilities.ContextualListItem);
				publishingPage.QuickDeploy();
				ConsoleUtilities.SetCurrentMessage(new ConsoleMessage(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("MessagePageQuickDeploySuccess"))));
				ULS.SendTraceTag(929459814u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Quick Deployed: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459815u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to quick deploy: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "quickDeployPageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	internal string QuickDeployPostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, "quickDeploy");
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonQuickDeploy jsonQuickDeploy = new JsonQuickDeploy();
		jsonQuickDeploy.quickDeployFn = QuickDeployPostBack();
		jsonQuickDeploy.OutputJson(Page, "quickDeploy");
	}
}
