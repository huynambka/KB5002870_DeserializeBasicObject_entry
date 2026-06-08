using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public delegate void TabClickEventHandler(object sender, TabClickEventArgs e);
