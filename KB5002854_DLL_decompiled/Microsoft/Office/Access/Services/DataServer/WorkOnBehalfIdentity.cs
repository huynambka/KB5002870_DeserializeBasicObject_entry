using System;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class WorkOnBehalfIdentity : IIdentity
{
	private const string UserNameSerializationFieldName = "UserName";

	private const string SecurityIdentifierSerializationFieldName = "SecurityIdentifier";

	private string m_userName;

	private SecurityIdentifier m_userSid;

	private object m_userToken;

	private TimeSpan m_userTokenTtl;

	private TimeStamp m_userTokenCacheLifeTime = new TimeStamp(stamp: false);

	public bool IsAuthenticated => !IsAnonymousSid(m_userSid);

	public string Name => m_userName;

	public string AuthenticationType => "WorkOnBehalf";

	internal SecurityIdentifier Sid => m_userSid;

	internal object UserToken => m_userToken;

	internal bool RequiresRefresh
	{
		get
		{
			if (!IsAuthenticated)
			{
				return false;
			}
			int timeoutInSeconds = (int)Math.Min(m_userTokenTtl.TotalSeconds, 2147483647.0);
			return m_userTokenCacheLifeTime.HasExpired(timeoutInSeconds);
		}
	}

	internal WorkOnBehalfIdentity(string userName, SecurityIdentifier userSid, byte[] userToken, int userTokenTtl)
	{
		ExceptionHelper.VerifyStringArgumentValid(userName, "userName");
		ExceptionHelper.VerifyArgumentNonNull(userSid, "userSid");
		m_userName = userName;
		m_userSid = userSid;
		m_userToken = AccessServerSettings.Host.GetUserToken(userToken);
		m_userTokenTtl = new TimeSpan(0, userTokenTtl, 0);
		m_userTokenCacheLifeTime.Stamp();
	}

	internal WorkOnBehalfIdentity(WorkOnBehalfIdentity value)
	{
		ExceptionHelper.VerifyArgumentNonNull(value, "value");
		m_userName = value.m_userName;
		m_userSid = value.m_userSid;
		m_userToken = value.m_userToken;
		m_userTokenTtl = value.m_userTokenTtl;
		m_userTokenCacheLifeTime = value.m_userTokenCacheLifeTime;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is WorkOnBehalfIdentity workOnBehalfIdentity))
		{
			return false;
		}
		if (workOnBehalfIdentity.Sid.Equals(m_userSid))
		{
			return 0 == string.CompareOrdinal(workOnBehalfIdentity.Name, m_userName);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_userSid.GetHashCode();
	}

	private static bool IsAnonymousSid(SecurityIdentifier sid)
	{
		return sid.Equals(ExcelConstants.AnonymousUserSecurityIdentifier);
	}
}
