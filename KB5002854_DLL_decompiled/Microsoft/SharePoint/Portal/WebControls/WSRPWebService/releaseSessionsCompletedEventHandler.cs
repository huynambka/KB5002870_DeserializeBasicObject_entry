using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public delegate void releaseSessionsCompletedEventHandler(object sender, releaseSessionsCompletedEventArgs e);
