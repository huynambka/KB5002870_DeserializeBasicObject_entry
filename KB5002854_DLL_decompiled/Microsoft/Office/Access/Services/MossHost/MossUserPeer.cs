using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossUserPeer : IUserPeer
{
	private SPUser m_user;

	public string LoginName => ((SPPrincipal)m_user).LoginName;

	public IUserTokenPeer UserToken
	{
		get
		{
			if (m_user.UserToken != null)
			{
				return new MossUserTokenPeer(m_user.UserToken);
			}
			return null;
		}
	}

	public byte[] BinaryID => m_user.RawSid;

	public int ID => ((SPMember)m_user).ID;

	public string Email => m_user.Email;

	public string Name => ((SPPrincipal)m_user).Name;

	public int GroupsCount => ((SPBaseCollection)m_user.Groups).Count;

	internal MossUserPeer(SPUser user)
	{
		m_user = user;
	}

	public int GroupIdAt(int index)
	{
		return ((SPMember)m_user.Groups[index]).ID;
	}

	public string GroupNameAt(int index)
	{
		return ((SPPrincipal)m_user.Groups[index]).Name;
	}
}
