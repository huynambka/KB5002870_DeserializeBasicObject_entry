using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

[Serializable]
public class DelegateAuth : IAuthenticator<DelegateAuthResult>, ITokenAuthenticator, IContextAuthenticator
{
	public DelegateAuthProvider AuthProvider { get; set; }

	public Scope ScopeSet { get; set; }

	public ScopeItemMatches ScopeMatchRequirements { get; set; }

	public IEnumerable<string> AllowedAudiences { get; set; }

	public string UserToken { get; set; }

	public string ActorConfig { get; set; }

	public string ActorToken { get; set; }

	public byte[] ActorCertificate { get; set; }

	public DelegateAuthResult AuthResults { get; private set; }

	public DelegateAuth()
		: this(string.Empty, Scope.None, DelegateAuthProvider.Unknown)
	{
	}

	public DelegateAuth(Scope scope, DelegateAuthProvider authProvider, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All)
		: this(string.Empty, scope, authProvider, null, scopeMatchRequirements)
	{
	}

	public DelegateAuth(Scope scope, DelegateAuthProvider authProvider, IEnumerable<string> allowedAudiences, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All)
		: this(string.Empty, scope, authProvider, allowedAudiences, scopeMatchRequirements)
	{
	}

	public DelegateAuth(string userToken, Scope scope, DelegateAuthProvider authProvider, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All)
		: this(userToken, scope, authProvider, null, scopeMatchRequirements)
	{
	}

	public DelegateAuth(string userToken, Scope scope, DelegateAuthProvider authProvider, IEnumerable<string> allowedAudiences, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All)
		: this(userToken, scope, authProvider, string.Empty, string.Empty, null, allowedAudiences, scopeMatchRequirements)
	{
	}

	public DelegateAuth(string userToken, Scope scope, DelegateAuthProvider authProvider, string actorConfig, string actorToken, byte[] actorCertificate, IEnumerable<string> allowedAudiences, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All)
	{
		ScopeSet = scope;
		AuthProvider = authProvider;
		ScopeMatchRequirements = scopeMatchRequirements;
		UserToken = userToken;
		ActorConfig = actorConfig;
		ActorToken = actorToken;
		ActorCertificate = actorCertificate;
		AuthResults = null;
		AllowedAudiences = allowedAudiences;
	}

	public BaseUser GetBaseUser()
	{
		DelegateAuthResult result;
		BaseUser baseUserFromToken = IdentityEnvironment.DelegateTokenAuthAdapter.GetBaseUserFromToken(UserToken, out result, ScopeSet, ActorConfig, ActorToken, ActorCertificate, AuthProvider, ScopeMatchRequirements, AllowedAudiences);
		AuthResults = result;
		return baseUserFromToken;
	}

	public BaseUser GetBaseUserFromContext(HttpContext context)
	{
		DelegateAuthResult result;
		BaseUser baseUserFromContext = IdentityEnvironment.DelegateTokenAuthAdapter.GetBaseUserFromContext(new HttpContextWrapper(context), out result, ScopeSet, AuthProvider, ScopeMatchRequirements, AllowedAudiences);
		AuthResults = result;
		return baseUserFromContext;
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
}
