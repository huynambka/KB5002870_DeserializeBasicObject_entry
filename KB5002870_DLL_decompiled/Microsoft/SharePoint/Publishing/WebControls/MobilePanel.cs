using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DeviceChannelPanelDesigner))]
[Obsolete("The Microsoft.SharePoint.Publishing.WebControls.MobilePanel class has been deprecated and should not be used. The Microsoft.SharePoint.Publishing.WebControls.DeviceChannelPanel class should be used instead.")]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:MobilePanel runat=server></{0}:MobilePanel>")]
public sealed class MobilePanel : DeviceChannelPanel
{
}
