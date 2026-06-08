namespace Microsoft.Office.Access.Services.WebService;

public class WorkOnBehalf
{
	private string m_userName;

	private string m_userSid;

	private byte[] m_userToken;

	private int m_userTokenTtl;

	public string UserName
	{
		get
		{
			return m_userName;
		}
		set
		{
			m_userName = value;
		}
	}

	public string UserSid
	{
		get
		{
			return m_userSid;
		}
		set
		{
			m_userSid = value;
		}
	}

	public byte[] UserToken
	{
		get
		{
			return m_userToken;
		}
		set
		{
			m_userToken = value;
		}
	}

	public int UserTokenTtl
	{
		get
		{
			return m_userTokenTtl;
		}
		set
		{
			m_userTokenTtl = value;
		}
	}

	internal bool IsValid()
	{
		if (!string.IsNullOrEmpty(UserSid))
		{
			return !string.IsNullOrEmpty(UserName);
		}
		return false;
	}
}
