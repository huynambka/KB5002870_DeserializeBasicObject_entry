using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.SoapServer;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[ServiceBehavior(Namespace = "http://schemas.microsoft.com/sharepoint/claims/")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPClaimProviderWebServiceHttps : SPClaimProviderWebService
{
}
