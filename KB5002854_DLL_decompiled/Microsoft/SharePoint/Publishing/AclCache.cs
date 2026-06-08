using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class AclCache : ObjectCache<Guid, SPReusableAcl>, IAclCache
{
	private const int MaxAclEntries = 10000;

	private CacheManager cacheManager;

	private bool containsAllAcls;

	private bool tooManyAcls;

	public bool ContainsAllAcls => containsAllAcls;

	public bool TooManyAcls => tooManyAcls;

	public AclCache(string cacheName, CacheManager cacheManager)
		: base(cacheName)
	{
		base.MaximumCacheSize = 10000;
		this.cacheManager = cacheManager;
	}

	public void AddAclIfNecessary(Guid scopeId, SPSecurableObject o)
	{
		if (scopeId == Guid.Empty)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidScopeId"));
		}
		if (!ContainsKey(scopeId))
		{
			this[scopeId] = o.ReusableAcl;
		}
	}

	public SPReusableAcl GetAclForScope(Guid scopeId, bool disposeOfSite = false)
	{
		//IL_00a9: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingAclCache_GetAclForScope", TaggingUtilities.ReserveTag(7615327u), TaggingUtilities.ReserveTag(7615328u), TaggingUtilities.ReserveTag(7615329u), (SPLogType)0);
		SPReusableAcl val = this[scopeId];
		if (val == null)
		{
			SPSite superReaderSite = cacheManager.ObjectFactory.SuperReaderSite;
			try
			{
				val = superReaderSite.GetReusableAclForScope(scopeId);
				if (val != null)
				{
					this[scopeId] = val;
				}
				else
				{
					ULS.SendTraceTag(6369551u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to find ACL for ScopeId: {0}", scopeId.ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7615330u), "Object doesn't have an ACL in the WSS store");
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(6369552u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to find ACL for ScopeId: {0}", scopeId.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7615331u), (Exception)(object)ex2);
			}
			catch (UnauthorizedAccessException ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7615360u), ex3);
				throw;
			}
			finally
			{
				if (disposeOfSite)
				{
					superReaderSite.Close();
				}
				else
				{
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite);
				}
			}
		}
		if (val != null)
		{
			sPReliabilityMonitor.Success();
		}
		return val;
	}

	public override void UpdateGlobalVersion(long value)
	{
		if (globalVersionNumber < value)
		{
			containsAllAcls = false;
		}
		base.UpdateGlobalVersion(value);
	}

	public void LoadAllAcls(SPSite site)
	{
		if (containsAllAcls || tooManyAcls)
		{
			return;
		}
		using (AcquireWriterLock())
		{
			try
			{
				IDictionary<Guid, SPReusableAcl> allReusableAcls = site.GetAllReusableAcls();
				base.HashTable.Clear();
				foreach (KeyValuePair<Guid, SPReusableAcl> item in allReusableAcls)
				{
					this[item.Key] = item.Value;
				}
				containsAllAcls = true;
			}
			catch (SPException)
			{
				tooManyAcls = true;
			}
		}
	}

	public Dictionary<Guid, SPBasePermissions> GetEffectiveRightsForAllAcls(SPSite site, SPWeb web)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, SPBasePermissions> dictionary = new Dictionary<Guid, SPBasePermissions>();
		using (AcquireReaderLock())
		{
			foreach (DictionaryEntry item in base.HashTable)
			{
				CacheEntry<Guid, SPReusableAcl> cacheEntry = item.Value as CacheEntry<Guid, SPReusableAcl>;
				dictionary.Add((Guid)item.Key, site.GetEffectiveRightsForAcl(cacheEntry.Value, web));
			}
			return dictionary;
		}
	}

	public SPBasePermissions GetEffectivePermissions(Guid scopeId, SPWeb contextWeb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions value = (SPBasePermissions)0;
		Dictionary<Guid, SPBasePermissions> dictionary = CacheManagerUtils.EffectivePermissionsCacheForCurrentUser(contextWeb);
		if (!dictionary.TryGetValue(scopeId, out value))
		{
			SPReusableAcl aclForScope = GetAclForScope(scopeId);
			if (aclForScope != null)
			{
				value = (dictionary[scopeId] = contextWeb.Site.GetEffectiveRightsForAcl(aclForScope, contextWeb));
			}
		}
		return value;
	}

	public bool UserHasRights(Guid scopeId, SPBasePermissions requiredPermissions, SPWeb contextWeb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions effectivePermissions = GetEffectivePermissions(scopeId, contextWeb);
		return (SPBasePermissions)(effectivePermissions & requiredPermissions) == requiredPermissions;
	}
}
