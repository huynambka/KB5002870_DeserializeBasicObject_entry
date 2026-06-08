using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security;

internal class AuthenticationManager : IAuthenticationManager
{
	private readonly IOwinContext _context;

	private readonly IOwinRequest _request;

	public ClaimsPrincipal User
	{
		get
		{
			IPrincipal user = _request.User;
			if (user == null)
			{
				return null;
			}
			return (user as ClaimsPrincipal) ?? new ClaimsPrincipal(user);
		}
		set
		{
			_request.User = value;
		}
	}

	internal Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task> AuthenticateDelegate => _context.Get<Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task>>("security.Authenticate");

	public AuthenticationResponseChallenge AuthenticationResponseChallenge
	{
		get
		{
			Tuple<string[], IDictionary<string, string>> challengeEntry = ChallengeEntry;
			if (challengeEntry == null)
			{
				return null;
			}
			return new AuthenticationResponseChallenge(challengeEntry.Item1, new AuthenticationProperties(challengeEntry.Item2));
		}
		set
		{
			if (value == null)
			{
				ChallengeEntry = null;
			}
			else
			{
				ChallengeEntry = Tuple.Create(value.AuthenticationTypes, value.Properties.Dictionary);
			}
		}
	}

	public AuthenticationResponseGrant AuthenticationResponseGrant
	{
		get
		{
			Tuple<IPrincipal, IDictionary<string, string>> signInEntry = SignInEntry;
			if (signInEntry == null)
			{
				return null;
			}
			return new AuthenticationResponseGrant((signInEntry.Item1 as ClaimsPrincipal) ?? new ClaimsPrincipal(signInEntry.Item1), new AuthenticationProperties(signInEntry.Item2));
		}
		set
		{
			if (value == null)
			{
				SignInEntry = null;
			}
			else
			{
				SignInEntry = Tuple.Create((IPrincipal)value.Principal, value.Properties.Dictionary);
			}
		}
	}

	public AuthenticationResponseRevoke AuthenticationResponseRevoke
	{
		get
		{
			string[] signOutEntry = SignOutEntry;
			if (signOutEntry == null)
			{
				return null;
			}
			return new AuthenticationResponseRevoke(signOutEntry, new AuthenticationProperties(SignOutPropertiesEntry));
		}
		set
		{
			if (value == null)
			{
				SignOutEntry = null;
				SignOutPropertiesEntry = null;
			}
			else
			{
				SignOutEntry = value.AuthenticationTypes;
				SignOutPropertiesEntry = value.Properties.Dictionary;
			}
		}
	}

	public Tuple<IPrincipal, IDictionary<string, string>> SignInEntry
	{
		get
		{
			return _context.Get<Tuple<IPrincipal, IDictionary<string, string>>>("security.SignIn");
		}
		set
		{
			_context.Set("security.SignIn", value);
		}
	}

	public string[] SignOutEntry
	{
		get
		{
			return _context.Get<string[]>("security.SignOut");
		}
		set
		{
			_context.Set("security.SignOut", value);
		}
	}

	public IDictionary<string, string> SignOutPropertiesEntry
	{
		get
		{
			return _context.Get<IDictionary<string, string>>("security.SignOutProperties");
		}
		set
		{
			_context.Set("security.SignOutProperties", value);
		}
	}

	public Tuple<string[], IDictionary<string, string>> ChallengeEntry
	{
		get
		{
			return _context.Get<Tuple<string[], IDictionary<string, string>>>("security.Challenge");
		}
		set
		{
			_context.Set("security.Challenge", value);
		}
	}

	public AuthenticationManager(IOwinContext context)
	{
		_context = context;
		_request = _context.Request;
	}

	public IEnumerable<AuthenticationDescription> GetAuthenticationTypes()
	{
		return GetAuthenticationTypes((AuthenticationDescription _) => true);
	}

	public IEnumerable<AuthenticationDescription> GetAuthenticationTypes(Func<AuthenticationDescription, bool> predicate)
	{
		List<AuthenticationDescription> descriptions = new List<AuthenticationDescription>();
		GetAuthenticationTypes(delegate(IDictionary<string, object> rawDescription)
		{
			AuthenticationDescription authenticationDescription = new AuthenticationDescription(rawDescription);
			if (predicate(authenticationDescription))
			{
				descriptions.Add(authenticationDescription);
			}
		}).Wait();
		return descriptions;
	}

	private Task GetAuthenticationTypes(Action<IDictionary<string, object>> callback)
	{
		return Authenticate(null, delegate(IIdentity _, IDictionary<string, string> __, IDictionary<string, object> description, object ___)
		{
			callback(description);
		}, null);
	}

	public async Task<AuthenticateResult> AuthenticateAsync(string authenticationType)
	{
		return (await AuthenticateAsync(new string[1] { authenticationType })).SingleOrDefault();
	}

	public async Task<IEnumerable<AuthenticateResult>> AuthenticateAsync(string[] authenticationTypes)
	{
		List<AuthenticateResult> results = new List<AuthenticateResult>();
		await Authenticate(authenticationTypes, AuthenticateAsyncCallback, results);
		return results;
	}

	private static void AuthenticateAsyncCallback(IIdentity identity, IDictionary<string, string> properties, IDictionary<string, object> description, object state)
	{
		List<AuthenticateResult> list = (List<AuthenticateResult>)state;
		list.Add(new AuthenticateResult(identity, new AuthenticationProperties(properties), new AuthenticationDescription(description)));
	}

	public void Challenge(AuthenticationProperties properties, params string[] authenticationTypes)
	{
		_context.Response.StatusCode = 401;
		AuthenticationResponseChallenge authenticationResponseChallenge = AuthenticationResponseChallenge;
		if (authenticationResponseChallenge == null)
		{
			AuthenticationResponseChallenge = new AuthenticationResponseChallenge(authenticationTypes, properties);
			return;
		}
		string[] authenticationTypes2 = authenticationResponseChallenge.AuthenticationTypes.Concat(authenticationTypes).ToArray();
		if (properties != null && !object.ReferenceEquals(properties.Dictionary, authenticationResponseChallenge.Properties.Dictionary))
		{
			foreach (KeyValuePair<string, string> item in properties.Dictionary)
			{
				authenticationResponseChallenge.Properties.Dictionary[item.Key] = item.Value;
			}
		}
		AuthenticationResponseChallenge = new AuthenticationResponseChallenge(authenticationTypes2, authenticationResponseChallenge.Properties);
	}

	public void Challenge(params string[] authenticationTypes)
	{
		Challenge(new AuthenticationProperties(), authenticationTypes);
	}

	public void SignIn(AuthenticationProperties properties, params ClaimsIdentity[] identities)
	{
		AuthenticationResponseRevoke authenticationResponseRevoke = AuthenticationResponseRevoke;
		if (authenticationResponseRevoke != null)
		{
			string[] array = authenticationResponseRevoke.AuthenticationTypes.Where((string authType) => !identities.Any((ClaimsIdentity identity) => identity.AuthenticationType.Equals(authType, StringComparison.Ordinal))).ToArray();
			if (array.Length < authenticationResponseRevoke.AuthenticationTypes.Length)
			{
				if (array.Length == 0)
				{
					AuthenticationResponseRevoke = null;
				}
				else
				{
					AuthenticationResponseRevoke = new AuthenticationResponseRevoke(array);
				}
			}
		}
		AuthenticationResponseGrant authenticationResponseGrant = AuthenticationResponseGrant;
		if (authenticationResponseGrant == null)
		{
			AuthenticationResponseGrant = new AuthenticationResponseGrant(new ClaimsPrincipal(identities), properties);
			return;
		}
		ClaimsIdentity[] identities2 = authenticationResponseGrant.Principal.Identities.Concat(identities).ToArray();
		if (properties != null && !object.ReferenceEquals(properties.Dictionary, authenticationResponseGrant.Properties.Dictionary))
		{
			foreach (KeyValuePair<string, string> item in properties.Dictionary)
			{
				authenticationResponseGrant.Properties.Dictionary[item.Key] = item.Value;
			}
		}
		AuthenticationResponseGrant = new AuthenticationResponseGrant(new ClaimsPrincipal(identities2), authenticationResponseGrant.Properties);
	}

	public void SignIn(params ClaimsIdentity[] identities)
	{
		SignIn(new AuthenticationProperties(), identities);
	}

	public void SignOut(AuthenticationProperties properties, string[] authenticationTypes)
	{
		AuthenticationResponseGrant authenticationResponseGrant = AuthenticationResponseGrant;
		if (authenticationResponseGrant != null)
		{
			ClaimsIdentity[] array = authenticationResponseGrant.Principal.Identities.Where((ClaimsIdentity identity) => !authenticationTypes.Contains(identity.AuthenticationType, StringComparer.Ordinal)).ToArray();
			if (array.Length < authenticationResponseGrant.Principal.Identities.Count())
			{
				if (array.Length == 0)
				{
					AuthenticationResponseGrant = null;
				}
				else
				{
					AuthenticationResponseGrant = new AuthenticationResponseGrant(new ClaimsPrincipal(array), authenticationResponseGrant.Properties);
				}
			}
		}
		AuthenticationResponseRevoke authenticationResponseRevoke = AuthenticationResponseRevoke;
		if (authenticationResponseRevoke == null)
		{
			AuthenticationResponseRevoke = new AuthenticationResponseRevoke(authenticationTypes, properties);
			return;
		}
		if (properties != null && !object.ReferenceEquals(properties.Dictionary, authenticationResponseRevoke.Properties.Dictionary))
		{
			foreach (KeyValuePair<string, string> item in properties.Dictionary)
			{
				authenticationResponseRevoke.Properties.Dictionary[item.Key] = item.Value;
			}
		}
		string[] authenticationTypes2 = authenticationResponseRevoke.AuthenticationTypes.Concat(authenticationTypes).ToArray();
		AuthenticationResponseRevoke = new AuthenticationResponseRevoke(authenticationTypes2, authenticationResponseRevoke.Properties);
	}

	public void SignOut(string[] authenticationTypes)
	{
		SignOut(new AuthenticationProperties(), authenticationTypes);
	}

	public async Task Authenticate(string[] authenticationTypes, Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object> callback, object state)
	{
		Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task> authenticateDelegate = AuthenticateDelegate;
		if (authenticateDelegate != null)
		{
			await authenticateDelegate(authenticationTypes, callback, state);
		}
	}
}
