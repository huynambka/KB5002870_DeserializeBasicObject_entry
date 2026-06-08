using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Security.Principal;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

namespace Microsoft.Office.Server.Search.ContentProcessing.Hybrid;

public class OnPremSidLookupService : ISidLookupService
{
	private class CacheItem<T>
	{
		public T Item;
	}

	private readonly ITenantIdMapper tenantIdMapper;

	private readonly IDirectorySearcher directorySearcher;

	private readonly ISidEncoder sidEncoder;

	private readonly bool useLdapS;

	private readonly CacheItemPolicy cacheItemPolicy;

	private readonly MemoryCache sidCache;

	public string OnPremisesSecurityIdentifierPropertyName { get; set; }

	public string MailPropertyName { get; set; }

	public string UserPrincipalNamePropertyName { get; set; }

	public string DisplayNamePropertyName { get; set; }

	public OnPremSidLookupService(ITenantIdMapper tenantIdMapper, IDirectorySearcher directorySearcher, ISidEncoder sidEncoder, bool useLdapS)
	{
		OnPremisesSecurityIdentifierPropertyName = "msOnline-OnPremiseSecurityIdentifier";
		UserPrincipalNamePropertyName = "msOnline-UserPrincipalName";
		DisplayNamePropertyName = "displayName";
		MailPropertyName = "mail";
		this.tenantIdMapper = tenantIdMapper;
		this.directorySearcher = directorySearcher;
		this.sidEncoder = sidEncoder;
		this.useLdapS = useLdapS;
		sidCache = new MemoryCache(typeof(OnPremSidLookupService).Name);
		cacheItemPolicy = new CacheItemPolicy
		{
			SlidingExpiration = TimeSpan.FromHours(6.0)
		};
	}

	public AdUserInfo Lookup(Guid tenantId, SecurityIdentifier onPremSid)
	{
		if (onPremSid == null)
		{
			throw new ArgumentNullException("onPremSid");
		}
		if (sidCache.Get(onPremSid.Value) is CacheItem<AdUserInfo> cacheItem)
		{
			return cacheItem.Item;
		}
		AdUserInfo adUserInfo = AdLookup(tenantId, onPremSid);
		CacheItem<AdUserInfo> cacheItem2 = new CacheItem<AdUserInfo>();
		cacheItem2.Item = adUserInfo;
		CacheItem<AdUserInfo> value = cacheItem2;
		CacheItemPolicy obj;
		if (adUserInfo != null)
		{
			obj = this.cacheItemPolicy;
		}
		else
		{
			CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
			cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.Now.AddHours(6.0);
			obj = cacheItemPolicy;
		}
		CacheItemPolicy policy = obj;
		sidCache.Set(onPremSid.Value, value, policy);
		return adUserInfo;
	}

	private AdUserInfo AdLookup(Guid tenantId, SecurityIdentifier sid)
	{
		string activeDirectoryLdapLocation = GetActiveDirectoryLdapLocation(tenantId);
		if (activeDirectoryLdapLocation == null)
		{
			ULS.SendTraceTag(17159555u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Hybrid SID Lookup: No directory context available for tenant <name>{0}</name>, unable to construct LDAP path.", new object[1] { tenantId });
			return null;
		}
		string filter = BuildFilter(sid);
		IDictionary<string, SpoDsSearchResult.PropertyType> searchProperties = GetSearchProperties();
		IEnumerable<IDirectorySearchResult> results = directorySearcher.Execute(activeDirectoryLdapLocation, filter, searchProperties);
		List<AdUserInfo> source = MapDsResults(results).ToList();
		return source.FirstOrDefault();
	}

	private IDictionary<string, SpoDsSearchResult.PropertyType> GetSearchProperties()
	{
		Dictionary<string, SpoDsSearchResult.PropertyType> dictionary = new Dictionary<string, SpoDsSearchResult.PropertyType>();
		dictionary.Add(OnPremisesSecurityIdentifierPropertyName, SpoDsSearchResult.PropertyType.SidProperty);
		dictionary.Add(MailPropertyName, SpoDsSearchResult.PropertyType.StringProperty);
		dictionary.Add(UserPrincipalNamePropertyName, SpoDsSearchResult.PropertyType.StringProperty);
		dictionary.Add(DisplayNamePropertyName, SpoDsSearchResult.PropertyType.StringProperty);
		return dictionary;
	}

	private IEnumerable<AdUserInfo> MapDsResults(IEnumerable<IDirectorySearchResult> results)
	{
		if (results == null)
		{
			yield break;
		}
		foreach (AdUserInfo item in from u in results.Select(ParseResult)
			where u != null
			select u)
		{
			yield return item;
		}
	}

	private AdUserInfo ParseResult(IDirectorySearchResult result)
	{
		if (result == null)
		{
			return null;
		}
		string property = result.GetProperty(OnPremisesSecurityIdentifierPropertyName);
		if (property == null)
		{
			return null;
		}
		SecurityIdentifier onPremisesSecurityIdentifier;
		try
		{
			onPremisesSecurityIdentifier = new SecurityIdentifier(result.GetProperty(OnPremisesSecurityIdentifierPropertyName));
		}
		catch (ArgumentException)
		{
			return null;
		}
		AdUserInfo adUserInfo = new AdUserInfo();
		adUserInfo.OnPremisesSecurityIdentifier = onPremisesSecurityIdentifier;
		adUserInfo.Mail = result.GetProperty(MailPropertyName);
		adUserInfo.UserPrincipalName = result.GetProperty(UserPrincipalNamePropertyName);
		adUserInfo.DisplayName = result.GetProperty(DisplayNamePropertyName);
		return adUserInfo;
	}

	private string BuildFilter(SecurityIdentifier onPremSid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(|(");
		stringBuilder.Append(OnPremisesSecurityIdentifierPropertyName);
		stringBuilder.Append("=");
		stringBuilder.Append(sidEncoder.EncodeSid(onPremSid.Value));
		stringBuilder.Append("))");
		return stringBuilder.ToString();
	}

	private string GetActiveDirectoryLdapLocation(Guid tenantId)
	{
		string text = tenantIdMapper.GetActiveDirectoryOrgUnit(tenantId);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (text.IndexOf('/') < 0)
		{
			text = AbstractAclMapper.PrefixFqdn(text);
		}
		return (useLdapS ? "LDAPS://" : "LDAP://") + text;
	}
}
