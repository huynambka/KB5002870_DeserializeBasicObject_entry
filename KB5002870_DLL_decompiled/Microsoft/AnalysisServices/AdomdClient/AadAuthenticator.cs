using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class AadAuthenticator
{
	private const string ResourceId = "https://{0}";

	private static readonly Uri RedirectUri = new Uri("https://login.microsoftonline.com/common/oauth2/nativeclient");

	public AadAuthenticator()
	{
		SecurityProtocolTypeExtensions.EnableStrongSecurityProtocol();
	}

	public string AcquireToken(Uri dataSourceUri, string dataSource, string identityProvider, string userId, string password, bool useAdalCache)
	{
		if (userId == null && password != null)
		{
			return password;
		}
		AadAuthParams aadAuthParams = AadAuthParams.FindMatchingAuthParams(identityProvider, dataSourceUri);
		string text = $"https://{dataSourceUri.Host}";
		using (new AdalRuntimeLibrary.Usage())
		{
			AdalRuntimeLibrary instance = AdalRuntimeLibrary.Instance;
			object obj;
			if (useAdalCache)
			{
				obj = CreateAuthenticationContextWithCache(aadAuthParams, dataSource);
				if (aadAuthParams.IsCommonTenant && TryToUpdateTenant(aadAuthParams, obj, userId, out var authParamsUpdated))
				{
					obj = CreateAuthenticationContextWithCache(authParamsUpdated, dataSource);
				}
			}
			else
			{
				obj = Activator.CreateInstance(instance.AuthenticationContextT, aadAuthParams.Authority);
			}
			object obj3;
			if (userId != null && password != null)
			{
				object obj2 = Activator.CreateInstance(instance.UserCredentialT, userId, password);
				obj3 = instance.AcquireTokenCredentialsM.Invoke(obj, new object[3] { text, aadAuthParams.ApplicationId, obj2 });
			}
			else if (userId != null)
			{
				object obj4 = Activator.CreateInstance(instance.UserIdentifierT, userId, instance.OptionalDisplayableIdV);
				obj3 = instance.AcquireTokenUserIdM.Invoke(obj, new object[5] { text, aadAuthParams.ApplicationId, RedirectUri, instance.PromptBehaviorAutoV, obj4 });
			}
			else
			{
				obj3 = instance.AcquireTokenM.Invoke(obj, new object[4] { text, aadAuthParams.ApplicationId, RedirectUri, instance.PromptBehaviorAutoV });
			}
			return (string)instance.AccessTokenP.GetValue(obj3, null);
		}
	}

	private static object CreateAuthenticationContextWithCache(AadAuthParams authParams, string dataSource)
	{
		AdalRuntimeLibrary instance = AdalRuntimeLibrary.Instance;
		object obj = Activator.CreateInstance(instance.TokenCacheT);
		new AdalRuntimeLibrary.CacheLocalStorage(obj, dataSource);
		return Activator.CreateInstance(instance.AuthenticationContextT, authParams.Authority, obj);
	}

	private static bool TryToUpdateTenant(AadAuthParams authParams, object authContext, string userId, out AadAuthParams authParamsUpdated)
	{
		AdalRuntimeLibrary instance = AdalRuntimeLibrary.Instance;
		object value = instance.TokenCacheP.GetValue(authContext, null);
		foreach (object item in (IEnumerable)instance.ReadItemsM.Invoke(value, null))
		{
			string text = (string)instance.AuthorityP.GetValue(item, null);
			string text2 = (string)instance.ClientIdP.GetValue(item, null);
			string text3 = (string)instance.DisplayableIdP.GetValue(item, null);
			if (authParams.ApplicationId == text2 && AadAuthParams.IsSameInstance(authParams.Authority, text) && (userId == null || userId == text3))
			{
				authParamsUpdated = new AadAuthParams
				{
					Authority = text,
					ApplicationId = authParams.ApplicationId,
					DomainPostfix = authParams.DomainPostfix
				};
				return true;
			}
		}
		authParamsUpdated = null;
		return false;
	}
}
