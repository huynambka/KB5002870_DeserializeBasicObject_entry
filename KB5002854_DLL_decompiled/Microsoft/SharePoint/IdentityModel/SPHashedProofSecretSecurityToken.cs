using System.ServiceModel.Security.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPHashedProofSecretSecurityToken : BinarySecretSecurityToken
{
	public SPHashedProofSecretSecurityToken(byte[] key)
		: base(key)
	{
	}
}
