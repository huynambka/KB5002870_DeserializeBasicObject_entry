using System;
using System.Diagnostics;
using System.DirectoryServices;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Utilities;
using Microsoft.Office.Server.Search.ContentProcessing.AclMapper;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.Administration;

internal static class GroupIdMapper
{
	internal const int DefaultCacheSize = 50000;

	internal const int DefaultCacheLifetime = 900000;

	internal const string ObjectSidPropertyName = "objectSid";

	internal const string MsoDsObjectIdPropertyName = "msOnline-ObjectId";

	private static TimedMemoryCache<string, string> spodsToMsodsMap;

	private static TimedMemoryCache<string, string> msodsToSpodsMap;

	private static Stopwatch cacheTimer;

	private static ISidEncoder sidEncoder;

	private static ISidEncoder guidEncoder;

	internal static string test_adOU;

	static GroupIdMapper()
	{
		spodsToMsodsMap = null;
		msodsToSpodsMap = null;
		sidEncoder = new ByteArraySidEncoder();
		guidEncoder = new ByteArrayGuidEncoder();
		test_adOU = null;
		cacheTimer = new Stopwatch();
		cacheTimer.Start();
	}

	internal static string MapClaim(TimedMemoryCache<string, string> cache, SPServiceContext serviceContext, string claimValue, ISidEncoder filterEncoder, string filterProperty, string getProperty, Func<object, string> resultConverter)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CacheEntry<string, string> cacheEntry = cache.Get(claimValue, cacheTimer.ElapsedMilliseconds);
		if (cacheEntry != null)
		{
			return cacheEntry.Value;
		}
		string text = null;
		if (serviceContext == (SPServiceContext)null)
		{
			text = test_adOU;
		}
		else
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			settings.TryGetAdminProperty("UserAccountDirectoryPath", ref text);
		}
		if (string.IsNullOrEmpty(text))
		{
			Guid guid = Guid.Empty;
			if (serviceContext != (SPServiceContext)null && serviceContext.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null)
			{
				guid = serviceContext.SiteSubscriptionId.Id;
			}
			ULS.SendTraceTag(20727634u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.High, "GroupIdMapper - Can't map groups, unable to determine SPODS context (adOU) for site subscription {0}", guid.ToString());
			cache.Update(claimValue, null, cacheTimer.ElapsedMilliseconds);
			return null;
		}
		if (text.IndexOf('/') < 0)
		{
			text = AbstractAclMapper.PrefixFqdn(text);
		}
		string ldapRoot = "LDAP://" + text;
		string filter;
		try
		{
			filter = "(" + filterProperty + "=" + filterEncoder.EncodeSid(claimValue) + ")";
		}
		catch (FormatException)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(20727635u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium, "GroupIdMapper - invalid claim value format <name>{0}</name>", claimValue);
			}
			cache.Update(claimValue, null, cacheTimer.ElapsedMilliseconds);
			return null;
		}
		string mappedClaimValue = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					DirectorySearcher directorySearcher = new DirectorySearcher
					{
						Filter = filter,
						SearchRoot = new DirectoryEntry(ldapRoot)
					};
					directorySearcher.PropertiesToLoad.Clear();
					directorySearcher.PropertiesToLoad.Add(getProperty);
					SearchResultCollection searchResultCollection = directorySearcher.FindAll();
					if (searchResultCollection.Count == 1)
					{
						ResultPropertyCollection properties = searchResultCollection[0].Properties;
						if (properties.Contains(getProperty))
						{
							ResultPropertyValueCollection resultPropertyValueCollection = properties[getProperty];
							if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count == 1)
							{
								mappedClaimValue = resultConverter(resultPropertyValueCollection[0]);
							}
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20795395u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Monitorable, "GroupIdMapper - unable to perform SPODS lookup for {0}: {1}", ldapRoot, ex4);
		}
		cache.Update(claimValue, mappedClaimValue, cacheTimer.ElapsedMilliseconds);
		return mappedClaimValue;
	}

	internal static string SidAsString(object value)
	{
		if (value is string result)
		{
			return result;
		}
		SecurityIdentifier securityIdentifier = value as SecurityIdentifier;
		if (securityIdentifier != null)
		{
			return securityIdentifier.Value;
		}
		if (value is byte[] binaryForm)
		{
			securityIdentifier = new SecurityIdentifier(binaryForm, 0);
			return securityIdentifier.Value;
		}
		return null;
	}

	internal static string GuidAsString(object value)
	{
		if (value is string result)
		{
			return result;
		}
		if (value is byte[] b)
		{
			return new Guid(b).ToString();
		}
		return null;
	}

	internal static SPClaim TryGetAlternateGroupClaim(SPClaim groupClaim, SPServiceContext serviceContext)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		if ("http://schemas.microsoft.com/ws/2008/06/identity/claims/role".Equals(groupClaim.ClaimType, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(groupClaim.Value) && groupClaim.Value.StartsWith("s-", StringComparison.OrdinalIgnoreCase))
		{
			if (spodsToMsodsMap == null)
			{
				spodsToMsodsMap = new TimedMemoryCache<string, string>(50000, 900000L, StringComparer.OrdinalIgnoreCase);
			}
			string text = MapClaim(spodsToMsodsMap, serviceContext, groupClaim.Value, sidEncoder, "objectSid", "msOnline-ObjectId", GuidAsString);
			if (text == null)
			{
				return null;
			}
			return new SPClaim(SPClaimTypes.GroupObjectId, text, "http://www.w3.org/2001/XMLSchema#string", "ClaimProvider:Tenant");
		}
		if (SPClaimTypes.GroupObjectId.Equals(groupClaim.ClaimType, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(groupClaim.Value))
		{
			if (msodsToSpodsMap == null)
			{
				msodsToSpodsMap = new TimedMemoryCache<string, string>(50000, 900000L, StringComparer.OrdinalIgnoreCase);
			}
			string text2 = MapClaim(msodsToSpodsMap, serviceContext, groupClaim.Value, guidEncoder, "msOnline-ObjectId", "objectSid", SidAsString);
			if (text2 == null)
			{
				return null;
			}
			return new SPClaim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", text2, "http://www.w3.org/2001/XMLSchema#string", "Forms:rolemanager");
		}
		return null;
	}
}
