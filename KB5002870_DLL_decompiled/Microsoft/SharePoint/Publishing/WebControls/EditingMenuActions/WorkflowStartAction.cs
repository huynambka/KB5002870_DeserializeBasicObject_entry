using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowStartAction : ConsoleAction
{
	[DataContract]
	internal class JsonStartWorkflow
	{
		[DataMember]
		internal string startWorkflowFn;
	}

	private const string StartWorkflowPostBackEventArgument = "startWorkflow";

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override AuthoringStates RequiredStates => AuthoringStates.IsCheckedOutToOtherUserFalse;

	public override string NavigateUrl
	{
		get
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached == null)
			{
				return ConsoleUtilities.DeadLink;
			}
			ICachedList parentList = contextualListItemCached.ParentList;
			return SiteAdminUrls.GetUrl(SiteAdminPages.WorkflowStartAndStatus) + "?List=" + SPHttpUtility.UrlKeyValueEncode(parentList.UniqueId.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(contextualListItemCached.ListItemId.ToString(CultureInfo.InvariantCulture)) + "&ShowStatus=0&Source=" + SPHttpUtility.UrlKeyValueEncode(CommonUtilities.CurrentUri.PathAndQuery);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		RedirectToNavigateUrl(eventArgument, "startWorkflow");
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonStartWorkflow jsonStartWorkflow = new JsonStartWorkflow();
		jsonStartWorkflow.startWorkflowFn = Page.ClientScript.GetPostBackEventReference(this, "startWorkflow");
		jsonStartWorkflow.OutputJson(Page, "startWorkflow");
	}
}
