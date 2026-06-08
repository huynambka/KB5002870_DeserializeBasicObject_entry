using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPWfeSecurityTokenCache
{
	private SPSecurityTokenCache _tokenCache;

	internal string AdditionalMarker
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			SPUrlZone val = (SPUrlZone)0;
			SPWebApplication val2 = null;
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri, ref val2, ref val);
			if (settingsForContext == null)
			{
				return string.Empty;
			}
			return ((SPPersistedObject)val2).Id.ToString() + "_" + ((object)val).ToString();
		}
	}

	public SPWfeSecurityTokenCache()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		_tokenCache = new SPSecurityTokenCache("Logon", SPSecurityTokenServiceManager.Local.MaxLogonTokenCacheItems, SPSecurityTokenServiceManager.Local.MaxLogonTokenOptimisticCacheItems, SPSecurityTokenServiceManager.Local.LogonTokenCacheExpirationWindow, (SPSecurityTokenCacheOptions)0);
	}

	internal object TryGetValue(string key, out SPTokenCacheEntry result)
	{
		object result2 = null;
		if (SPKillSwitch.IsActivated(SPSecurityTokenCache.UseLookupOptionsKillSwitch, "9/18/2017", "Token cache lookup options kill switch."))
		{
			_tokenCache.TryGetValue(key + AdditionalMarker, ref result);
		}
		else
		{
			_tokenCache.TryGetValue(key + AdditionalMarker, (SPSecurityTokenCacheLookupOptions)1, ref result);
		}
		if (result != null)
		{
			SPTokenCache.RecordCacheEvent((SPClaimsAuthenticationTimeCategory)2);
		}
		else
		{
			SPTokenCache.RecordCacheEvent((SPClaimsAuthenticationTimeCategory)1);
		}
		return result2;
	}

	public void Add(string key, SPTokenCacheEntry token)
	{
		_tokenCache.Add(key + AdditionalMarker, token);
	}
}
