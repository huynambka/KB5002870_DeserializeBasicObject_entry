using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.OM;

internal class User
{
	private IUserPeer m_userPeer;

	public string LoginName => m_userPeer.LoginName;

	public UserToken UserToken
	{
		get
		{
			if (m_userPeer.UserToken != null)
			{
				return new UserToken(m_userPeer.UserToken);
			}
			return null;
		}
	}

	public byte[] BinaryID => m_userPeer.BinaryID;

	public int ID => m_userPeer.ID;

	public string Email => m_userPeer.Email;

	public string Name => m_userPeer.Name;

	public int GroupsCount => m_userPeer.GroupsCount;

	internal User(IUserPeer userPeer)
	{
		m_userPeer = userPeer;
	}

	public int GroupIdAt(int index)
	{
		return m_userPeer.GroupIdAt(index);
	}

	public string GroupNameAt(int index)
	{
		return m_userPeer.GroupNameAt(index);
	}
}
