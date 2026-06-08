using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossUserTokenPeer : IUserTokenPeer
{
	private SPUserToken m_userToken;

	public byte[] BinaryToken => m_userToken.BinaryToken;

	public SPUserToken UserToken => m_userToken;

	public MossUserTokenPeer(SPUserToken userToken)
	{
		m_userToken = userToken;
	}

	public static MossUserTokenPeer Cast(IUserTokenPeer userToken)
	{
		return userToken as MossUserTokenPeer;
	}
}
