using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public delegate void modifyRegistrationCompletedEventHandler(object sender, modifyRegistrationCompletedEventArgs e);
