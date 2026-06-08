using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class EditTermPropertiesAction : ConsoleAction
{
	[DataContract]
	internal class JsonEditTermProperties
	{
		[DataMember]
		internal string url;
	}

	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingPageTrue;

	internal override AuthoringStatesEx RequiredStatesEx => AuthoringStatesEx.PageAccessedUsingFriendlyUrlTrue | AuthoringStatesEx.ManagedNavigationEnabledTrue | AuthoringStatesEx.CanUserEditFriendlyUrlTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)262148;

	public override string NavigateUrl => FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.EditTermProperties, includeSourceUrls: true, preserveExistingUrls: false).ToString(HttpUrlEncoding.Uri);

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonEditTermProperties jsonEditTermProperties = new JsonEditTermProperties();
		jsonEditTermProperties.url = NavigateUrl;
		jsonEditTermProperties.OutputJson(Page, "editTermProperties");
	}
}
