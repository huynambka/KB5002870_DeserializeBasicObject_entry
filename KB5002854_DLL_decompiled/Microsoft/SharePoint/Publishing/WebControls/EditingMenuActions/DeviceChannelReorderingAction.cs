using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeviceChannelReorderingAction : ConsoleAction
{
	[DataContract]
	internal class JsonDeviceChannelReordering
	{
		[DataMember]
		internal string url;
	}

	public override SPBasePermissions UserRights => (SPBasePermissions)1073741824;

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.ListItem" };
	}

	public override void RegisterClientData()
	{
		JsonDeviceChannelReordering jsonDeviceChannelReordering = new JsonDeviceChannelReordering();
		jsonDeviceChannelReordering.url = SiteAdminUrls.GetUrl(SiteAdminPages.DeviceChannelReorderingSettings);
		jsonDeviceChannelReordering.OutputJson(Page, "deviceChannelReordering");
		RegisterDefaultScript();
	}
}
