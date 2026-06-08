using System;
using System.ServiceModel;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B07 RID: 6919
	[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice")]
	internal interface IApplicationSecurityTokenServiceContract
	{
		// Token: 0x0601135F RID: 70495
		[OperationContract]
		RequestApplicationSecurityTokenResponse Issue(RequestApplicationSecurityToken request);

		// Token: 0x06011360 RID: 70496
		[OperationContract]
		byte[] DecryptProofKeyClaimValue(string proofKey);
	}
}
