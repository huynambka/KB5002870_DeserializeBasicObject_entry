using System.ServiceModel.Security;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPHashedProofSecretKeyIdentifierClause : BinarySecretKeyIdentifierClause
{
	public SPHashedProofSecretKeyIdentifierClause(byte[] key)
		: base(key)
	{
	}
}
