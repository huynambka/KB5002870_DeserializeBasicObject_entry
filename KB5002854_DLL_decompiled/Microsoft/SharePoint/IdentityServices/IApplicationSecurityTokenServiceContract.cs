using System.ServiceModel;

namespace Microsoft.SharePoint.IdentityServices;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice")]
internal interface IApplicationSecurityTokenServiceContract
{
	[OperationContract]
	RequestApplicationSecurityTokenResponse Issue(RequestApplicationSecurityToken request);

	[OperationContract]
	byte[] DecryptProofKeyClaimValue(string proofKey);
}
