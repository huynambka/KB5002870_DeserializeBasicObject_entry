using System;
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

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001EFC RID: 7932
	internal class CustomServiceAuthorizationManager : ServiceAuthorizationManager
	{
		// Token: 0x06013A9C RID: 80540 RVA: 0x007A02A8 File Offset: 0x0079E4A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override ReadOnlyCollection<IAuthorizationPolicy> GetAuthorizationPolicies(OperationContext operationContext)
		{
			if (HttpContext.Current != null)
			{
				SecurityMessageProperty securityMessageProperty = new SecurityMessageProperty();
				securityMessageProperty.ServiceSecurityContext = new ServiceSecurityContext(new List<IAuthorizationPolicy>
				{
					new AuthorizationPolicy(((IClaimsPrincipal)HttpContext.Current.User).Identities)
				}.AsReadOnly());
				OperationContext.Current.IncomingMessageProperties.Security = securityMessageProperty;
			}
			return base.GetAuthorizationPolicies(operationContext);
		}
	}
}
