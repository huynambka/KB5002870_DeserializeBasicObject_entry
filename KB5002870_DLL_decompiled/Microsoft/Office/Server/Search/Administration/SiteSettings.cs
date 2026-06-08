using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteSettings
{
	private SPSite _siteCollection;

	private Guid _siteId;

	private Guid _siteSubscriptionId;

	private ISearchServiceApplication _searchAppInterface;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchServiceApplication _searchApp;

	private string _logPrefix;

	private bool _queryOnly;

	public Guid SiteSubscriptionId => _siteSubscriptionId;

	public SPSite SiteCollection => _siteCollection;

	public Guid SiteId => _siteId;

	public SiteSettings(SPSite siteCollection)
	{
		_siteCollection = siteCollection;
		_siteSubscriptionId = SearchObjectOwner.DefaultTenantId;
		if (_siteCollection.SiteSubscription != null)
		{
			_siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(_siteCollection.SiteSubscription.Id);
		}
		_siteId = siteCollection.ID;
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.GetContext(_siteCollection));
		_searchAppInterface = _searchAppProxy;
		_searchApp = null;
		_logPrefix = "SearchSiteSettings (" + _siteCollection.Url + "): ";
		if (!UserVerification.IsSiteAdmin(_siteCollection))
		{
			_queryOnly = true;
		}
		else
		{
			_queryOnly = false;
		}
	}

	public SiteSettings(Guid siteSubscriptionId, Guid siteId, SearchServiceApplication searchApp)
	{
		_siteCollection = null;
		_siteId = siteId;
		_siteSubscriptionId = siteSubscriptionId;
		_searchApp = searchApp;
		_searchAppInterface = searchApp;
		_searchAppProxy = null;
		if (!UserVerification.IsSearchAdmin(searchApp))
		{
			_queryOnly = true;
		}
		else
		{
			_queryOnly = false;
		}
	}

	internal static void ThrowIfUpgraded(Uri siteUri, string message)
	{
		ThrowIfUpgraded(siteUri.ToString(), message);
	}

	internal static void ThrowIfUpgraded(string siteUrl, string message)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		if (siteUrl != null)
		{
			SPSite val = new SPSite(siteUrl);
			try
			{
				ThrowIfUpgraded(val, message);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal static void ThrowIfUpgraded(SPSite site, string message)
	{
		SiteSettings siteSettings = new SiteSettings(site);
		if (siteSettings.GetUpgradeStatus() != SiteSettingsUpgradeStatus.NotUpgraded)
		{
			throw new InvalidOperationException(message);
		}
	}

	public SiteSettingsUpgradeStatus GetUpgradeStatus()
	{
		if (_siteCollection.WebApplication.IsAdministrationWebApplication)
		{
			return SiteSettingsUpgradeStatus.UpgradeComplete;
		}
		_searchAppInterface.GetSiteCollectionUpgradeStatus(_siteSubscriptionId, _siteId, out var status);
		return status;
	}

	public SiteSettingsUpgradeStatus Upgrade(SPLog log = null)
	{
		ULS.SendTraceTag(1679443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "starting upgrade of site settings");
		if (_siteCollection.WebApplication.IsAdministrationWebApplication)
		{
			ULS.SendTraceTag(1679444u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "not upgrading central admin site");
			return SiteSettingsUpgradeStatus.UpgradeComplete;
		}
		SiteSettingsUpgradeStatus originalStatus = GetUpgradeStatus();
		if (originalStatus != SiteSettingsUpgradeStatus.NotUpgraded)
		{
			ULS.SendTraceTag(1679445u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "upgrade already in progress");
			return originalStatus;
		}
		Guid siteSubscriptionId = _siteSubscriptionId;
		if (_searchAppInterface.SetSiteCollectionUpgradeStatus(siteSubscriptionId, _siteId, SiteSettingsUpgradeStatus.UpgradeInProgress, 0, out originalStatus, out var newStatusChangeSequence) < 0)
		{
			ULS.SendTraceTag(1679446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "could not set upgrade status to UpgradeInProgress");
			return originalStatus;
		}
		QueryRuleManager queryRuleManager = (((SPPersistedObject)(object)_searchApp != (SPPersistedObject)null) ? new QueryRuleManager(_searchApp) : new QueryRuleManager(_searchAppProxy));
		Dictionary<string, Keyword> specialTermsInfo = _searchAppInterface.GetSpecialTermsInfo(KeywordView.AllKeywords, KeywordFilter.None, null, _siteId.ToString());
		int newStatusChangeSequence2;
		if (specialTermsInfo.Count > 0)
		{
			if (_queryOnly)
			{
				ULS.SendTraceTag(1872214u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "current user is not a site administrator");
				throw new UnauthorizedAccessException();
			}
			SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.SPSite, _siteCollection.RootWeb);
			SearchObjectFilter filter = new SearchObjectFilter(owner);
			QueryRuleCollection queryRules = queryRuleManager.GetQueryRules(filter);
			FederationManager federationManager = (((SPPersistedObject)(object)_searchApp != (SPPersistedObject)null) ? new FederationManager(_searchApp) : new FederationManager(_searchAppProxy));
			Source source = federationManager.GetSource(Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89"), owner);
			Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets = queryRuleManager.GetBestBets(filter);
			int num = 0;
			foreach (Keyword value in specialTermsInfo.Values)
			{
				if (_searchAppInterface.SetSiteCollectionUpgradeStatus(siteSubscriptionId, _siteId, SiteSettingsUpgradeStatus.UpgradeInProgress, newStatusChangeSequence, out originalStatus, out newStatusChangeSequence2) < 0)
				{
					ULS.SendTraceTag(1679447u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "could not set upgrade status to UpgradeInProgress");
					return originalStatus;
				}
				ArrayList bestBetIds = new ArrayList();
				Dictionary<Uri, BestBet> bestBetsInfoForSpecialTerm = _searchAppInterface.GetBestBetsInfoForSpecialTerm(value, ref bestBetIds);
				Dictionary<string, Synonym> synonymsInfoSpecialTerm = _searchAppInterface.GetSynonymsInfoSpecialTerm(value);
				if (log != null)
				{
					log.Info(_logPrefix + "upgrading keyword - " + value.Term);
				}
				ULS.SendTraceTag(1679448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "upgrading keyword - " + value.Term);
				BestBet[] array = new BestBet[bestBetsInfoForSpecialTerm.Count];
				foreach (BestBet value2 in bestBetsInfoForSpecialTerm.Values)
				{
					int id = value2.id;
					int num2 = bestBetIds.LastIndexOf(id);
					array[num2] = value2;
				}
				string[] array2 = new string[synonymsInfoSpecialTerm.Count + 1];
				array2[0] = value.Term;
				int num3 = 1;
				foreach (Synonym value3 in synonymsInfoSpecialTerm.Values)
				{
					array2[num3] = value3.Term;
					num3++;
				}
				List<BestBetInfo> list = new List<BestBetInfo>();
				for (num3 = 0; num3 < array.Length; num3++)
				{
					if (log != null)
					{
						log.Verbose(string.Concat(_logPrefix, "adding bestbet - ", array[num3].Url, " - ", array[num3].Title, " - ", array[num3].Description));
					}
					ULS.SendTraceTag(1679449u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Concat(_logPrefix, "adding bestbet - ", array[num3].Url, " - ", array[num3].Title, " - ", array[num3].Description));
					list.Add(new BestBetInfo
					{
						Name = array[num3].Title,
						Url = array[num3].Url.ToString(),
						Description = array[num3].Description
					});
				}
				string definition = value.Definition;
				num++;
				string text = "Upgraded - " + value.Term;
				if (text.Length > 64)
				{
					text = text.Substring(0, 53) + num;
				}
				DateTime? endDate = ((value.EndDate.Year == DateTime.MaxValue.Year) ? ((DateTime?)null) : new DateTime?(value.endDate.ToUniversalTime()));
				bool flag = true;
				if (queryRules.Contains(text))
				{
					IList<QueryRule> list2 = queryRules[text];
					using IEnumerator<QueryRule> enumerator4 = list2.GetEnumerator();
					if (enumerator4.MoveNext())
					{
						QueryRule current4 = enumerator4.Current;
						if (QueryRuleFactory.RuleIdentical(current4, text, array2, value.StartDate.ToUniversalTime(), endDate, list, bestBets, definition))
						{
							flag = false;
						}
						else
						{
							if (log != null)
							{
								log.Verbose(_logPrefix + "removing query rule - " + current4.DisplayName + " because it is not identical to upgrade target");
							}
							ULS.SendTraceTag(1679450u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "removing query rule - " + current4.DisplayName + " because it is not identical to upgrade target");
							queryRules.RemoveQueryRule(current4);
						}
					}
				}
				if (flag)
				{
					QueryRule queryRule = null;
					ULS.SendTraceTag(1679451u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "creating query rule - " + text);
					if (log != null)
					{
						log.Verbose(_logPrefix + "creating query rule - " + text);
					}
					queryRule = QueryRuleFactory.CreateQueryRule(queryRules, text, array2, value.StartDate.ToUniversalTime(), endDate, list);
					ULS.SendTraceTag(1679452u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "creating keyword condition for " + text);
					if (log != null)
					{
						log.Verbose(_logPrefix + "creating keyword condition for " + text);
					}
					QueryRuleFactory.CreateKeywordCondition(queryRule, array2);
					ULS.SendTraceTag(2495303u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "creating source context condition for " + text);
					if (log != null)
					{
						log.Verbose(_logPrefix + "creating source context condition for " + text);
					}
					QueryRuleFactory.CreateSourceContextCondition(queryRule, source);
					ULS.SendTraceTag(1679453u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "creating best bets for " + text);
					if (log != null)
					{
						log.Verbose(_logPrefix + "creating best bets for " + text);
					}
					QueryRuleFactory.CreateBestBets(queryRule, list, bestBets, value.Term, definition);
					queryRule.Update();
				}
				ULS.SendTraceTag(1679454u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "dropping special term " + value.Term);
				if (log != null)
				{
					log.Verbose(_logPrefix + "dropping special term " + value.Term);
				}
				_searchAppInterface.DropSpecialTerm(value);
			}
		}
		if (_searchAppInterface.SetSiteCollectionUpgradeStatus(siteSubscriptionId, _siteId, SiteSettingsUpgradeStatus.UpgradeComplete, newStatusChangeSequence, out originalStatus, out newStatusChangeSequence2) < 0)
		{
			return originalStatus;
		}
		return SiteSettingsUpgradeStatus.UpgradeComplete;
	}

	public void Delete()
	{
		if (_queryOnly)
		{
			ULS.SendTraceTag(1872215u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "current user is not a site administrator");
			throw new UnauthorizedAccessException();
		}
		ULS.SendTraceTag(1679455u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "Deleting site settings");
		Dictionary<string, Keyword> specialTermsInfo = _searchAppInterface.GetSpecialTermsInfo(KeywordView.AllKeywords, KeywordFilter.None, null, _siteId.ToString());
		if (specialTermsInfo.Count > 0)
		{
			foreach (Keyword value in specialTermsInfo.Values)
			{
				ULS.SendTraceTag(1679456u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "dropping special term " + value.Term);
				_searchAppInterface.DropSpecialTerm(value);
			}
		}
		string text = _siteId.ToString("D");
		ScopesManager scopesManager = (((SPPersistedObject)(object)_searchApp != (SPPersistedObject)null) ? ((ScopesManager)new Scopes(_searchApp)) : ((ScopesManager)new RemoteScopes(SPServiceContext.Current)));
		foreach (Scope item in scopesManager.GetScopesForConsumer(text))
		{
			ULS.SendTraceTag(1679457u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "dropping search scope " + item.Name);
			if (item.CanBeDeleted)
			{
				item.Delete();
			}
		}
		foreach (ScopeDisplayGroup item2 in scopesManager.GetDisplayGroupsForConsumer(text))
		{
			ULS.SendTraceTag(1679458u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, _logPrefix + "dropping display group " + item2.Name);
			item2.InternalDelete();
		}
		Consumer consumer = scopesManager.Consumers[text];
		scopesManager.DeleteConsumer(consumer);
	}
}
