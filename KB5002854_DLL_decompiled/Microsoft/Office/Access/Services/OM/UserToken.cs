using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.OM;

internal class UserToken
{
	private IUserTokenPeer m_userToken;

	public byte[] BinaryToken => m_userToken.BinaryToken;

	internal UserToken(IUserTokenPeer userToken)
	{
		m_userToken = userToken;
	}
}
