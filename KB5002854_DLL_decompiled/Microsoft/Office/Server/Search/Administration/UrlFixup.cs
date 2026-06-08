using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class UrlFixup
{
	private static string s_UrlFixUpPropertyName = "Microsoft.SharePoint.Administration.UrlFixupArray";

	private static string s_UrlFixUpCompletedPropertyName = "Microsoft.Search.Administration.UrlFixupCompletedArray";

	public static void FixUp(SPFarm farm, SearchServiceApplication searchApp)
	{
		object obj = ((SPPersistedObject)farm).Properties[s_UrlFixUpPropertyName];
		if (obj == null)
		{
			return;
		}
		if (!(obj is ArrayList arrayList))
		{
			ULS.SendTraceTag(1684763184u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "urlFixArray is not of type ArrayList");
			return;
		}
		ULS.SendTraceTag(1684763185u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.Verbose, "Perform URL fixup for application {0}.", ((SPPersistedObject)searchApp).Name);
		ArrayList arrayList2 = ((SPPersistedObject)searchApp).Properties[s_UrlFixUpCompletedPropertyName] as ArrayList;
		ArrayList arrayList3 = new ArrayList();
		foreach (string item in arrayList)
		{
			string text2 = "\t";
			string[] array = item.Split(text2.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 3)
			{
				ULS.SendTraceTag(1684763186u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.Verbose, "Bad URL fixup property: {0}", item.ToString());
				continue;
			}
			string text3 = array[0];
			string text4 = array[1];
			try
			{
				Guid guid = new Guid(array[2]);
				if (arrayList2 == null || !arrayList2.Contains(guid))
				{
					ULS.SendTraceTag(1684763187u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "URL fixup (Old URL: '{0}' New URL: '{1}')", text3, text4);
					FixUp(searchApp, text3, text4);
					arrayList3.Add(guid);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684763188u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.Verbose, "Exception occurred while executing Search Center URL fixup: {0}", ex.ToString());
			}
		}
		if (arrayList3.Count != 0)
		{
			ULS.SendTraceTag(1684763189u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixed {0} URLs; persist completion status in SSP properties", arrayList3.Count);
			if (arrayList2 == null)
			{
				arrayList2 = new ArrayList();
				((SPPersistedObject)searchApp).Properties[s_UrlFixUpCompletedPropertyName] = arrayList2;
			}
			foreach (Guid item2 in arrayList3)
			{
				arrayList2.Add(item2);
			}
			((SPPersistedObject)searchApp).Update();
		}
		ULS.SendTraceTag(1684763190u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.Verbose, "URL fixup completed");
	}

	private static bool FixUp(SearchServiceApplication searchApp, string siteOld, string siteNew)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		try
		{
			flag = FixMySiteUrls(searchApp, siteOld, siteNew);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684763191u, ULSCat.msoulscat_SEARCH_Backup, ex, "Exception occurred while executing Search Center URL fixup");
		}
		try
		{
			flag2 = FixScopes(searchApp, siteOld, siteNew);
		}
		catch (RuntimeWrappedException)
		{
			ULS.SendTraceTag(1684763192u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "An unknown exception occurred while executing Scopes URL fixup.");
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1684763193u, ULSCat.msoulscat_SEARCH_Backup, ex3, "Exception occurred while executing Scopes URL fixup");
		}
		if (flag2)
		{
			ULS.SendTraceTag(1684763440u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Scopes URL fixup succeded");
		}
		else
		{
			ULS.SendTraceTag(1684763441u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Scopes URL fixup finished with errors");
		}
		try
		{
			flag3 = FixBestBets(searchApp, siteOld, siteNew);
		}
		catch (RuntimeWrappedException)
		{
			ULS.SendTraceTag(1684763442u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "An unknown exception occurred while executing Best Bets URL fixup.");
		}
		catch (Exception ex5)
		{
			ULS.SendExceptionTag(1684763443u, ULSCat.msoulscat_SEARCH_Backup, ex5, "Exception occurred while executing Best Bets URL fixup");
		}
		if (flag3)
		{
			ULS.SendTraceTag(1684763444u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Best Bets URL fixup succeded");
		}
		else
		{
			ULS.SendTraceTag(1684763445u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Best Bets URL fixup finished with errors");
		}
		try
		{
			flag4 = FixContentSources(searchApp, siteOld, siteNew);
		}
		catch (RuntimeWrappedException)
		{
			ULS.SendTraceTag(1684763446u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "An unknown exception occurred while executing Content Sources URL fixup.");
		}
		catch (Exception ex7)
		{
			ULS.SendExceptionTag(1684763447u, ULSCat.msoulscat_SEARCH_Backup, ex7, "Exception occurred while executing Content Sources URL fixup");
		}
		if (flag4)
		{
			ULS.SendTraceTag(1684763448u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Content Sources URL fixup succeded");
		}
		else
		{
			ULS.SendTraceTag(1684763449u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Content Sources URL fixup finished with errors");
		}
		try
		{
			flag5 = FixSiteRules(searchApp, siteOld, siteNew);
		}
		catch (RuntimeWrappedException)
		{
			ULS.SendTraceTag(1684763696u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "An unknown exception occurred while executing Site Rules URL fixup.");
		}
		catch (Exception ex9)
		{
			ULS.SendExceptionTag(1684763697u, ULSCat.msoulscat_SEARCH_Backup, ex9, "Exception occurred while executing Site Rules URL fixup");
		}
		if (flag5)
		{
			ULS.SendTraceTag(1684763698u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Site Rules URL fixup succeded");
		}
		else
		{
			ULS.SendTraceTag(1684763699u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Site Rules URL fixup finished with errors");
		}
		try
		{
			flag6 = FixRelevanceSettings(searchApp, siteOld, siteNew);
		}
		catch (Exception ex10)
		{
			ULS.SendExceptionTag(1684763700u, ULSCat.msoulscat_SEARCH_Backup, ex10, "Exception occurred while executing Relevance Settings URL fixup");
		}
		if (flag6)
		{
			ULS.SendTraceTag(1684763701u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Relevance Settings URL fixup succeded");
		}
		else
		{
			ULS.SendTraceTag(1684763702u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Relevance Settings URL fixup finished with errors");
		}
		if (flag2 && flag3 && flag4 && flag5 && flag)
		{
			return flag6;
		}
		return false;
	}

	private static bool FixMySiteUrls(SearchServiceApplication searchApp, string oldSite, string newSite)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1684763703u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Search Center URL. Search application: '{0}' Old Site: '{1}' New Site: '{2}'", ((SPPersistedObject)searchApp).Name, oldSite, newSite);
		UserProfileServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)((SPPersistedObject)searchApp).Farm.ServiceProxies).GetValue<UserProfileServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return false;
		}
		bool flag = false;
		foreach (UserProfileApplicationProxy item in (SPPersistedObjectCollection<UserProfileApplicationProxy>)(object)value.ApplicationProxies)
		{
			UserProfileApplication userProfileApplication = item.UserProfileApplication;
			if (!((SPPersistedObject)(object)userProfileApplication == (SPPersistedObject)null))
			{
				string searchCenterUrl = userProfileApplication.GetSearchCenterUrl(ServerApplication.CurrentUrlZone);
				if (searchCenterUrl != null && IsUrlNeedFix(searchCenterUrl, oldSite))
				{
					string text = FixMatchingString(searchCenterUrl, oldSite, newSite);
					userProfileApplication.SetSearchCenterUrl(text, SPServiceContext.Current);
					ULS.SendTraceTag(1684763704u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Search Center URL has been fixed. New URL: '{0}'", text);
					flag = true;
				}
				string mySitePortalUrl = userProfileApplication.GetMySitePortalUrl(ServerApplication.CurrentUrlZone);
				if (mySitePortalUrl != null && IsUrlNeedFix(mySitePortalUrl, oldSite))
				{
					string text2 = FixMatchingString(mySitePortalUrl, oldSite, newSite);
					userProfileApplication.SetMySitePortalUrl(text2, SPServiceContext.Current);
					ULS.SendTraceTag(1684763705u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "My Site URL has been fixed. New URL: '{0}'", text2);
					flag = true;
				}
				if (flag)
				{
					((SPPersistedObject)userProfileApplication).Update();
				}
			}
		}
		return flag;
	}

	private static bool FixScopes(SearchServiceApplication searchApp, string oldSite, string newSite)
	{
		ULS.SendTraceTag(1684763952u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Scopes. Search application: '{0}' Old Site: '{1}' New Site: '{2}'", ((SPPersistedObject)searchApp).Name, oldSite, newSite);
		bool flag = false;
		Scopes scopes = new Scopes(searchApp);
		foreach (Scope allScope in scopes.AllScopes)
		{
			string name = allScope.Name;
			try
			{
				ULS.SendTraceTag(1684763953u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Scope '{0}'", name);
				flag = false;
				foreach (ScopeRule rule in allScope.Rules)
				{
					switch (rule.RuleType)
					{
					case ScopeRuleType.Url:
					{
						UrlScopeRule urlScopeRule = rule as UrlScopeRule;
						ULS.SendTraceTag(1684763954u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Scope: '{0}' URL rule: '{1}'", name, urlScopeRule.MatchingString);
						if (IsUrlNeedFix(urlScopeRule.MatchingString, oldSite))
						{
							try
							{
								string text = FixMatchingString(urlScopeRule.MatchingString, oldSite, newSite);
								ULS.SendTraceTag(1684763955u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fix scope: '{0}' Old rule: '{1}' Fixed rule: '{2}'", name, urlScopeRule.MatchingString, text);
								urlScopeRule.MatchingString = text;
								urlScopeRule.Update();
								flag = true;
							}
							catch (Exception ex)
							{
								ULS.SendExceptionTag(1684763956u, ULSCat.msoulscat_SEARCH_Backup, ex, "An exception occurred while trying Scopes Fixup");
							}
						}
						break;
					}
					}
				}
				if (flag)
				{
					allScope.Update();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(1684763957u, ULSCat.msoulscat_SEARCH_Backup, ex2, "An exception occurred while trying Scope Fixup");
			}
		}
		return true;
	}

	private static bool FixContentSources(SearchServiceApplication searchApp, string oldSite, string newSite)
	{
		ULS.SendTraceTag(1684763958u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Content Sources. Search application: '{0}' Old Site: '{1}' New Site: '{2}'", ((SPPersistedObject)searchApp).Name, oldSite, newSite);
		_ = ((SPPersistedObject)searchApp).Name;
		SearchApi searchApi = searchApp.SearchApi;
		ContentSourceInternal[] contentSourcesInternal = searchApi.GetContentSources().contentSourcesInternal;
		foreach (ContentSourceInternal contentSourceInternal in contentSourcesInternal)
		{
			ULS.SendTraceTag(1684763959u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Start Addresses for Content source: '{0}'", contentSourceInternal.name);
			bool flag = false;
			Dictionary<Uri, StartAddressInternal> dictionary = new Dictionary<Uri, StartAddressInternal>();
			StartAddressInternal[] startAddresses = contentSourceInternal.startAddresses;
			foreach (StartAddressInternal startAddressInternal in startAddresses)
			{
				ULS.SendTraceTag(1684763960u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Content source: '{0}' Start Address: '{1}'", contentSourceInternal.name, startAddressInternal);
				try
				{
					if (IsUrlNeedFix(startAddressInternal.uri, oldSite))
					{
						string text = FixMatchingString(startAddressInternal.uri, oldSite, newSite);
						Uri key = new Uri(text);
						if (!dictionary.ContainsKey(key))
						{
							StartAddressInternal startAddressInternal2 = new StartAddressInternal();
							startAddressInternal2.uri = text;
							startAddressInternal2.crawlTarget = startAddressInternal.crawlTarget;
							startAddressInternal2.useSSLWithCT = startAddressInternal.useSSLWithCT;
							startAddressInternal2.useCTForIntranet = startAddressInternal.useCTForIntranet;
							StartAddressInternal value = startAddressInternal2;
							dictionary.Add(key, value);
						}
						flag = true;
						ULS.SendTraceTag(1684763961u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixed content source: '{0}' Old start address: '{1}' Fixed start address : '{2}'", contentSourceInternal.name, startAddressInternal, text);
					}
					else
					{
						Uri key2 = new Uri(startAddressInternal.uri);
						if (!dictionary.ContainsKey(key2))
						{
							dictionary.Add(key2, startAddressInternal);
							continue;
						}
						ULS.SendTraceTag(1684764208u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixed content source: '{0}' Start address already exists: '{1}' ", contentSourceInternal.name, startAddressInternal);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1684764209u, ULSCat.msoulscat_SEARCH_Backup, ex, "An exception occurred while trying Content Sources Fixup");
				}
			}
			if (flag)
			{
				try
				{
					StartAddressInternal[] array = new StartAddressInternal[dictionary.Values.Count];
					dictionary.Values.CopyTo(array, 0);
					searchApi.EditContentSource(contentSourceInternal.id, contentSourceInternal.name, contentSourceInternal.metadata, contentSourceInternal.siteDepth, contentSourceInternal.pageDepth, contentSourceInternal.followDirectories, array, contentSourceInternal.fullCrawlTrigger, contentSourceInternal.incCrawlTrigger, contentSourceInternal.crawlPriority, contentSourceInternal.refreshCrawls, contentSourceInternal.enableContinuousCrawls, contentSourceInternal.httpProtocol);
				}
				catch (COMException ex2)
				{
					ULS.SendExceptionTag(1684764210u, ULSCat.msoulscat_SEARCH_Backup, ex2, "COM exception occurred while trying Content Sources Fixup");
					throw;
				}
			}
		}
		return true;
	}

	private static bool FixBestBets(SearchServiceApplication searchApp, string oldSite, string newSite)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		ULS.SendTraceTag(1684764211u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Best Bets. Search application: '{0}' Old Site: '{1}' New Site: '{2}'", ((SPPersistedObject)searchApp).Name, oldSite, newSite);
		new Uri(oldSite);
		SPWebServiceCollection val = new SPWebServiceCollection(((SPPersistedObject)searchApp).Farm);
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				foreach (SPSite item3 in (SPBaseCollection)item2.Sites)
				{
					SPSite val2 = item3;
					SPSite val3 = val2;
					try
					{
						ULS.SendTraceTag(1684764212u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Best Bets fot the portal '{0}'", val2.PortalName);
						try
						{
							Uri url = new Uri(val2.Url);
							Keywords keywords = new Keywords(searchApp, url);
							foreach (BestBet allBestBet in keywords.GetAllBestBets())
							{
								try
								{
									string text = allBestBet.Url.ToString();
									ULS.SendTraceTag(1684764213u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Best Bet '{0}'", text);
									if (IsUrlNeedFix(text, oldSite))
									{
										Uri uri = FixUri(allBestBet.Url, oldSite, newSite);
										ULS.SendTraceTag(1684764214u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Portal: '{0}' Best Bet: '{1}' Fixed Best Bet: '{2}'", val2.PortalName, text, uri.ToString());
										allBestBet.Url = uri;
										allBestBet.Update();
									}
								}
								catch (Exception ex)
								{
									ULS.SendExceptionTag(1684764215u, ULSCat.msoulscat_SEARCH_Backup, ex, "An exception occurred while trying Best Bets Fixup");
								}
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1684764216u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Exception occurred trying Portal '{0}' Best Bet fixup: '{1}'", val2.PortalName, ex2.ToString());
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
			}
		}
		return true;
	}

	private static bool FixSiteRules(SearchServiceApplication searchApp, string oldSite, string newSite)
	{
		ULS.SendTraceTag(1684764217u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Site Rules. Search application: '{0}' Old Site: '{1}' New Site: '{2}'", ((SPPersistedObject)searchApp).Name, oldSite, newSite);
		Content content = new Content(searchApp);
		foreach (CrawlRule crawlRule in content.CrawlRules)
		{
			string path = crawlRule.Path;
			ULS.SendTraceTag(1684764464u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Rule: '{0}' ", path);
			try
			{
				if (IsUrlNeedFix(path, oldSite))
				{
					string text = FixMatchingString(path, oldSite, newSite);
					ULS.SendTraceTag(1684764465u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Rule: '{0}' fixed rule: '{1}' ", path, text);
					crawlRule.Path = text;
					crawlRule.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1684764466u, ULSCat.msoulscat_SEARCH_Backup, ex, "An exception occurred while trying Site Rule Fixup");
			}
		}
		SiteRestrictionCollection hiddenRuleCollection = content.CrawlRules.GetHiddenRuleCollection();
		try
		{
			string text2 = HostAndPort(oldSite);
			SiteRestriction siteRestriction = hiddenRuleCollection[text2];
			string text3 = HostAndPort(newSite);
			SiteRestriction siteRestriction2;
			try
			{
				siteRestriction2 = hiddenRuleCollection[text3];
				ULS.SendTraceTag(1684764467u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Hidden site rule - host already exists - deleting host: '{0}' ", text3);
				siteRestriction2.Delete();
			}
			catch (ArgumentException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(1684764468u, ULSCat.msoulscat_SEARCH_Backup, ex3, "An exception occurred while trying Site Rule Fixup");
			}
			ULS.SendTraceTag(1684764469u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Hidden site rule - add host: '{0}' ", text3);
			siteRestriction2 = hiddenRuleCollection.Create(text3);
			foreach (SitePath item in siteRestriction)
			{
				string path2 = item.Path;
				string contentClass = item.ContentClass;
				ULS.SendTraceTag(1684764470u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Add hidden site rule: '{0}' Content class: '{1}'", path2, contentClass);
				siteRestriction2.Add(path2, contentClass);
			}
			ULS.SendTraceTag(1684764471u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Hidden site rule - deleting host: '{0}' ", text2);
			siteRestriction.Delete();
		}
		catch (Exception ex4)
		{
			ULS.SendExceptionTag(1684764472u, ULSCat.msoulscat_SEARCH_Backup, ex4, "An exception occurred while trying Site Rule Fixup");
		}
		foreach (SiteRestriction item2 in hiddenRuleCollection)
		{
			string name = item2.Name;
			ULS.SendTraceTag(1684764473u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing hidden site rules for the Site '{0}'", name);
			foreach (SitePath item3 in item2)
			{
				string path3 = item3.Path;
				string contentClass2 = item3.ContentClass;
				ULS.SendTraceTag(1684764720u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Site: '{0}' Hidden Site Rule: '{1}' Content class: '{2}'", name, path3, contentClass2);
				try
				{
					if (IsUrlNeedFix(path3, oldSite))
					{
						string text4 = FixMatchingString(path3, oldSite, newSite);
						ULS.SendTraceTag(1684764721u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Site '{0}' Hidden site rule '{1}' Fixed rule: '{2}' Content class: '{3}'", name, path3, text4, contentClass2);
						try
						{
							item2.Add(text4, contentClass2);
							ULS.SendTraceTag(1684764722u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Deleting site rule '{0}'", path3);
							item3.Delete();
						}
						catch (Exception ex5)
						{
							ULS.SendExceptionTag(1684764723u, ULSCat.msoulscat_SEARCH_Backup, ex5, "An exception occurred while adding fixed Site Rule");
						}
					}
				}
				catch (Exception ex6)
				{
					ULS.SendExceptionTag(1684764724u, ULSCat.msoulscat_SEARCH_Backup, ex6, "An exception occurred while retry adding fixed Site Rule");
				}
			}
		}
		return true;
	}

	private static bool FixRelevanceSettings(SearchServiceApplication searchApp, string oldSite, string newSite)
	{
		ULS.SendTraceTag(1684764725u, ULSCat.msoulscat_SEARCH_Backup, ULSTraceLevel.High, "Fixing Relevance Settings. Search application: '{0}' Old Site: '{1}' New Site: '{2}'", ((SPPersistedObject)searchApp).Name, oldSite, newSite);
		try
		{
			Ranking ranking = new Ranking(searchApp, RankingFilter.Administration, new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty));
			bool flag = false;
			IEnumerator enumerator = ranking.AuthorityPages.GetEnumerator();
			while (enumerator.MoveNext())
			{
				AuthorityPage authorityPage = (AuthorityPage)enumerator.Current;
				Uri url = authorityPage.Url;
				if (IsUrlNeedFix(url.AbsoluteUri, oldSite))
				{
					string uriString = FixMatchingString(url.AbsoluteUri, oldSite, newSite);
					Uri newUri = new Uri(uriString);
					flag = ranking.AuthorityPages.UpdateUrl(authorityPage, newUri) || flag;
				}
			}
			if (flag)
			{
				ranking.AuthorityPages.Refresh();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684764726u, ULSCat.msoulscat_SEARCH_Backup, ex, "An exception occurred while trying Relevance Setting Fixup");
		}
		return true;
	}

	private static bool IsUrlNeedFix(string oldUrl, string oldSite)
	{
		bool result = false;
		try
		{
			Uri uri = new Uri(oldUrl);
			Uri uri2 = new Uri(oldSite);
			UriBuilder uriBuilder = new UriBuilder(uri2.Scheme, uri.Host, uri.Port, uri.PathAndQuery);
			UriBuilder uriBuilder2 = new UriBuilder(uri2.Scheme, uri2.Host, uri2.Port, uri2.PathAndQuery);
			if (uriBuilder2.Uri.IsBaseOf(uriBuilder.Uri))
			{
				result = true;
			}
		}
		catch (UriFormatException)
		{
		}
		return result;
	}

	private static Uri FixUri(Uri uri, string oldSite, string newSite)
	{
		if (null == uri)
		{
			return null;
		}
		Uri uri2 = new Uri(oldSite);
		Uri uri3 = new Uri(newSite);
		UriBuilder uriBuilder = new UriBuilder(uri.Scheme, uri2.Host, uri.Port, uri2.PathAndQuery);
		int port = -1;
		if (!uri3.IsDefaultPort)
		{
			port = uri3.Port;
		}
		UriBuilder uriBuilder2 = new UriBuilder(uri.Scheme, uri3.Host, port, uri3.PathAndQuery);
		Uri relativeUri = uriBuilder.Uri.MakeRelativeUri(uri);
		return new Uri(uriBuilder2.Uri, relativeUri);
	}

	private static string FixMatchingString(string mStr, string siteOld, string siteNew)
	{
		Uri uri = new Uri(mStr);
		Uri uri2 = FixUri(uri, siteOld, siteNew);
		return uri2.ToString();
	}

	private static string HostAndPort(string url)
	{
		Uri uri = new Uri(url);
		if (uri.IsDefaultPort)
		{
			return uri.Host;
		}
		return uri.Host + ':' + uri.Port.ToString();
	}
}
