using System;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

[Serializable]
public class CompactAuth : IAuthenticator<AuthResult>, ITokenAuthenticator, IContextAuthenticator
{
	public string ConfigIdentifier { get; set; }

	public string UserToken { get; set; }

	public string ActorConfig { get; set; }

	public string ActorToken { get; set; }

	public byte[] ActorCertificate { get; set; }

	public AuthResult AuthResults { get; private set; }

	public CompactAuth()
		: this(string.Empty, string.Empty)
	{
	}

	public CompactAuth(string configIdentifier)
		: this(configIdentifier, string.Empty)
	{
	}

	public CompactAuth(string configIdentifier, string userToken)
		: this(configIdentifier, userToken, string.Empty, string.Empty, null)
	{
	}

	public CompactAuth(string userConfig, string userToken, string actorConfig, string actorToken, byte[] actorCertificate)
	{
		if (string.IsNullOrWhiteSpace(userToken))
		{
			UserToken = string.Empty;
		}
		else
		{
			UserToken = userToken;
		}
		if (string.IsNullOrWhiteSpace(actorToken))
		{
			ActorToken = string.Empty;
		}
		else
		{
			ActorToken = actorToken;
		}
		if (string.IsNullOrWhiteSpace(userConfig))
		{
			ConfigIdentifier = null;
		}
		else
		{
			ConfigIdentifier = userConfig;
		}
		if (string.IsNullOrWhiteSpace(actorConfig))
		{
			ActorConfig = null;
		}
		else
		{
			ActorConfig = actorConfig;
		}
		ActorCertificate = actorCertificate;
		AuthResults = null;
	}

	public BaseUser GetBaseUserFromToken(string userToken)
	{
		UserToken = userToken;
		return GetBaseUser();
	}

	public BaseUser GetBaseUserFromToken(string userToken, string actorToken, byte[] actorCertificate)
	{
		UserToken = userToken;
		ActorToken = actorToken;
		ActorCertificate = actorCertificate;
		return GetBaseUser();
	}

	public BaseUser GetBaseUser()
	{
		AuthResult result;
		BaseUser baseUserFromToken = IdentityEnvironment.CompactTokenAuthAdapter.GetBaseUserFromToken(ConfigIdentifier, UserToken, ActorConfig, ActorToken, ActorCertificate, out result);
		AuthResults = result;
		return baseUserFromToken;
	}

	public BaseUser GetBaseUserFromContext(HttpContext context)
	{
		AuthResult result;
		BaseUser baseUserFromContext = IdentityEnvironment.CompactTokenAuthAdapter.GetBaseUserFromContext(context, out result, ConfigIdentifier);
		AuthResults = result;
		return baseUserFromContext;
	}
}
