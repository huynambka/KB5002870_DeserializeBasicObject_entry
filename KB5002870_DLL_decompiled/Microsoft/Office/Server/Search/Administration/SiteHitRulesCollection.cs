using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("DCFB3063-5787-47B7-AE6D-837EF0FE93A5")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SiteHitRulesCollection : IEnumerable<SiteHitRule>, IEnumerable
{
	private static char[] invalidSiteNameChars = new char[6] { '/', '@', '\\', '#', ' ', '|' };

	private List<SiteHitRule> hitRules;

	private SearchService proxy;

	public int Count => hitRules.Count;

	public SiteHitRule this[string site]
	{
		get
		{
			DataVerification.ThrowIfNull(site, "site");
			foreach (SiteHitRule hitRule in hitRules)
			{
				if (string.Compare(hitRule.Site, site, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return hitRule;
				}
			}
			ULS.SendTraceTag(1684761140u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site hit rule {0} not found.", site);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { site }));
		}
	}

	public SiteHitRule this[int priority] => hitRules[priority];

	internal SiteHitRulesCollection(SearchService proxy)
	{
		hitRules = new List<SiteHitRule>();
		this.proxy = proxy;
		for (int i = 0; i < proxy.ruleSites.Length; i++)
		{
			SiteHitRule item = ((this.proxy.ruleHitRates[i] >= 0) ? new SiteHitRule(this.proxy.ruleSites[i], this.proxy.ruleHitRates[i], SiteHitRuleBehavior.DelayBetweenRequests, this) : new SiteHitRule(this.proxy.ruleSites[i], -this.proxy.ruleHitRates[i], SiteHitRuleBehavior.SimultaneousRequests, this));
			hitRules.Add(item);
		}
	}

	internal void Remove(SiteHitRule rule)
	{
		hitRules.Remove(rule);
		try
		{
			UpdateConfigDb();
		}
		catch
		{
			hitRules.Add(rule);
			throw;
		}
		ULS.SendMappedEventTag(1718052146u, ULSEvent.eventAdminAudit_SiteHitRuleRemoved, rule.Site, SearchApi.GetCurrentUserForAudit());
	}

	internal void UpdateConfigDb()
	{
		string[] ruleSites = proxy.ruleSites;
		int[] ruleHitRates = proxy.ruleHitRates;
		try
		{
			string[] array = new string[hitRules.Count];
			int[] array2 = new int[hitRules.Count];
			int num = 0;
			foreach (SiteHitRule hitRule in hitRules)
			{
				array[num] = hitRule.Site;
				array2[num] = ((hitRule.Behavior == SiteHitRuleBehavior.SimultaneousRequests) ? (-hitRule.HitRate) : hitRule.HitRate);
				num++;
			}
			proxy.ruleSites = array;
			proxy.ruleHitRates = array2;
			((SPPersistedObject)proxy).Update();
		}
		catch
		{
			proxy.ruleSites = ruleSites;
			proxy.ruleHitRates = ruleHitRates;
			throw;
		}
	}

	IEnumerator<SiteHitRule> IEnumerable<SiteHitRule>.GetEnumerator()
	{
		return hitRules.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return hitRules.GetEnumerator();
	}

	public SiteHitRule Create(string site, int hitRate, SiteHitRuleBehavior behavior)
	{
		DataVerification.ThrowIfOutOfRange(site, "site", StringResourceManager.GetString(LocStringId.SiteHitRuleInvalid), invalidSiteNameChars, 1, 254);
		DataVerification.ThrowIfOutOfRange(hitRate, "hitRate", 1, int.MaxValue);
		DataVerification.ThrowIfOutOfRange((int)behavior, "behavior", 0, 1);
		if (Exists(site))
		{
			ULS.SendTraceTag(1684760889u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site hit rule {0} already exists.", site);
			throw new ArgumentException("site", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectAlreadyExistsExceptionMessage), new object[1] { site }));
		}
		SiteHitRule siteHitRule = new SiteHitRule(site, hitRate, behavior, this);
		hitRules.Add(siteHitRule);
		try
		{
			UpdateConfigDb();
		}
		catch
		{
			hitRules.Remove(siteHitRule);
			throw;
		}
		ULS.SendMappedEventTag(1718052147u, ULSEvent.eventAdminAudit_SiteHitRuleAdded, site, SearchApi.GetCurrentUserForAudit());
		return siteHitRule;
	}

	public void RaisePriority(SiteHitRule rule)
	{
		DataVerification.ThrowIfNull(rule, "rule");
		int num = 0;
		foreach (SiteHitRule hitRule in hitRules)
		{
			if (string.Compare(hitRule.Site, rule.Site, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				num++;
				continue;
			}
			break;
		}
		if (num == hitRules.Count)
		{
			ULS.SendTraceTag(1684761136u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site hit rule {0} not found when RaisePriority called.", rule.Site);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { rule.Site }));
		}
		if (num == 0)
		{
			ULS.SendTraceTag(1684761137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Tried to raise site rule {0} above maximum priority.", rule.Site);
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SiteHitRulePriorityError));
		}
		SiteHitRule item = hitRules[num - 1];
		SiteHitRule item2 = hitRules[num];
		List<SiteHitRule> list = new List<SiteHitRule>(hitRules.Count);
		list.AddRange(hitRules);
		hitRules.RemoveAt(num - 1);
		hitRules.RemoveAt(num - 1);
		hitRules.Insert(num - 1, item2);
		hitRules.Insert(num, item);
		try
		{
			UpdateConfigDb();
		}
		catch
		{
			hitRules = list;
			throw;
		}
		int num2 = num - 1;
		int num3 = num;
		ULS.SendMappedEventTag(1718052148u, ULSEvent.eventAdminAudit_SiteHitRulePriorityModified, rule.Site, num3 + 1, num2 + 1, SearchApi.GetCurrentUserForAudit());
	}

	public void LowerPriority(SiteHitRule rule)
	{
		DataVerification.ThrowIfNull(rule, "rule");
		int num = 0;
		foreach (SiteHitRule hitRule in hitRules)
		{
			if (string.Compare(hitRule.Site, rule.Site, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				num++;
				continue;
			}
			break;
		}
		if (num == hitRules.Count)
		{
			ULS.SendTraceTag(1684761138u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site hit rule {0} not found when LowerPriority called.", rule.Site);
			throw new ArgumentException("rule", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { rule.Site }));
		}
		if (num == hitRules.Count - 1)
		{
			ULS.SendTraceTag(1684761139u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Tried to lower site rule {0} below mimimum priority.", rule.Site);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { rule.Site }));
		}
		SiteHitRule item = hitRules[num];
		SiteHitRule item2 = hitRules[num + 1];
		List<SiteHitRule> list = new List<SiteHitRule>(hitRules.Count);
		list.AddRange(hitRules);
		hitRules.RemoveAt(num);
		hitRules.RemoveAt(num);
		hitRules.Insert(num, item2);
		hitRules.Insert(num + 1, item);
		try
		{
			UpdateConfigDb();
		}
		catch
		{
			hitRules = list;
			throw;
		}
		int num2 = num + 1;
		int num3 = num;
		ULS.SendMappedEventTag(1718052149u, ULSEvent.eventAdminAudit_SiteHitRulePriorityModified, rule.Site, num3 + 1, num2 + 1, SearchApi.GetCurrentUserForAudit());
	}

	public bool Exists(string site)
	{
		return hitRules.Exists((SiteHitRule current) => 0 == string.Compare(current.Site, site, ignoreCase: true, CultureInfo.InvariantCulture));
	}
}
