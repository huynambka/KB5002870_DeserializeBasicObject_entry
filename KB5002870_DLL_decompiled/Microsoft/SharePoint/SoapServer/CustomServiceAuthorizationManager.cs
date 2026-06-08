using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IdentityModel.Policy;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.SoapServer;

internal class CustomServiceAuthorizationManager : ServiceAuthorizationManager
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override ReadOnlyCollection<IAuthorizationPolicy> GetAuthorizationPolicies(OperationContext operationContext)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (HttpContext.Current != null)
		{
			SecurityMessageProperty securityMessageProperty = new SecurityMessageProperty();
			List<IAuthorizationPolicy> list = new List<IAuthorizationPolicy>();
			list.Add((IAuthorizationPolicy)new AuthorizationPolicy(((IClaimsPrincipal)HttpContext.Current.User).Identities));
			securityMessageProperty.ServiceSecurityContext = new ServiceSecurityContext(list.AsReadOnly());
			OperationContext.Current.IncomingMessageProperties.Security = securityMessageProperty;
		}
		return base.GetAuthorizationPolicies(operationContext);
	}
}
