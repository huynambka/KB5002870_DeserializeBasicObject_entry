using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class AclCacheByRequest : IAclCache
{
	private IDictionary<Guid, SPReusableAcl> aclForScope = new Dictionary<Guid, SPReusableAcl>();

	private bool containsAllAcls;

	private bool tooManyAcls;

	private ICacheManager CacheManager { get; set; }

	public SPReusableAcl this[Guid key]
	{
		get
		{
			aclForScope.TryGetValue(key, out var value);
			return value;
		}
		set
		{
			aclForScope[key] = value;
		}
	}

	public bool ContainsAllAcls => containsAllAcls;

	public bool TooManyAcls => tooManyAcls;

	public AclCacheByRequest(ICacheManager cacheManager)
	{
		CacheManager = cacheManager;
	}

	public SPBasePermissions GetEffectivePermissions(Guid scopeId, SPWeb contextWeb)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<Guid, SPBasePermissions> dictionary = CacheManagerUtils.EffectivePermissionsCacheForCurrentUser(contextWeb);
		if (!dictionary.TryGetValue(scopeId, out var value))
		{
			SPReusableAcl val = GetAclForScope(scopeId);
			if (val != null)
			{
				value = (dictionary[scopeId] = contextWeb.Site.GetEffectiveRightsForAcl(val, contextWeb));
			}
		}
		return value;
	}

	public SPReusableAcl GetAclForScope(Guid scopeId, bool disposeOfSite = false)
	{
		//IL_00a9: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingAclCacheByRequest_GetAclForScope", TaggingUtilities.ReserveTag(7615317u), TaggingUtilities.ReserveTag(7615318u), TaggingUtilities.ReserveTag(7615319u), (SPLogType)0);
		SPReusableAcl val = this[scopeId];
		if (val == null)
		{
			try
			{
				SPSite elevatedSite = CacheManager.ObjectFactory.ElevatedSite;
				val = elevatedSite.GetReusableAclForScope(scopeId);
				if (val != null)
				{
					this[scopeId] = val;
				}
				else
				{
					ULS.SendTraceTag(6369484u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to find ACL for ScopeId: {0}", scopeId.ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7615324u), "Object doesn't have an ACL in the WSS store");
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(6369485u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to find ACL for ScopeId: {0}", scopeId.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7615325u), (Exception)(object)ex2);
			}
			catch (UnauthorizedAccessException ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7615326u), ex3);
				throw;
			}
		}
		if (val != null)
		{
			sPReliabilityMonitor.Success();
		}
		return val;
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

	public void LoadAllAcls(SPSite site)
	{
		if (containsAllAcls || tooManyAcls)
		{
			return;
		}
		try
		{
			IDictionary<Guid, SPReusableAcl> allReusableAcls = site.GetAllReusableAcls();
			aclForScope.Clear();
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

	public Dictionary<Guid, SPBasePermissions> GetEffectiveRightsForAllAcls(SPSite site, SPWeb web)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, SPBasePermissions> dictionary = new Dictionary<Guid, SPBasePermissions>();
		foreach (KeyValuePair<Guid, SPReusableAcl> item in aclForScope)
		{
			dictionary.Add(item.Key, site.GetEffectiveRightsForAcl(item.Value, web));
		}
		return dictionary;
	}
}
