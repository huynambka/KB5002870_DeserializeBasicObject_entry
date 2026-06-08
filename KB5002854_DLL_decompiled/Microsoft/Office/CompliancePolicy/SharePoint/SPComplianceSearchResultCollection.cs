using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPComplianceSearchResultCollection : IEnumerable<SPComplianceSearchResultItem>, IEnumerable
{
	private ISearchEnumerator searchResultsEnumerator;

	private IDictionary<Guid, IDictionary<Guid, IList<SPComplianceSearchResultItem>>> clusteredSearchResultContainer;

	private bool initialized;

	private bool openSiteAsSystemAccount;

	private int maxReadCount;

	public bool HitsEndOfSearchEnumerator { get; private set; }

	internal SPComplianceSearchResultCollection(ISearchEnumerator searchResults, bool openSiteAsSystemAccount, int maxReadCount)
	{
		if (searchResults == null)
		{
			throw new ArgumentNullException("searchResults");
		}
		if (maxReadCount <= 0)
		{
			throw new ArgumentException(null, "maxReadCount");
		}
		searchResultsEnumerator = searchResults;
		this.openSiteAsSystemAccount = openSiteAsSystemAccount;
		this.maxReadCount = maxReadCount;
	}

	public IEnumerator<SPComplianceSearchResultItem> GetEnumerator()
	{
		Initialize();
		SPSite currentSite = null;
		SPWeb currentWeb = null;
		foreach (Guid siteId in clusteredSearchResultContainer.Keys)
		{
			if (currentSite != null)
			{
				ULS.SendTraceTag(18650076u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Disposing SPSite [ID={0}, URL={1}].", currentSite.ID, currentSite.Url);
				currentSite.Dispose();
				currentSite = null;
			}
			SPSite spSite = null;
			if (clusteredSearchResultContainer[siteId].Count == 0 || !TryOpenSPSite(siteId, openSiteAsSystemAccount, out spSite))
			{
				continue;
			}
			ULS.SendTraceTag(18650077u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start processing SPSite [ID={0}, URL={1}].", siteId, spSite.Url);
			if (spSite.IsReadLocked)
			{
				spSite.Dispose();
				ULS.SendTraceTag(18650078u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPSite {0} is read locked. Skip this site.", siteId);
				continue;
			}
			currentSite = spSite;
			foreach (Guid webId in clusteredSearchResultContainer[siteId].Keys)
			{
				if (currentWeb != null)
				{
					ULS.SendTraceTag(18650079u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Disposing SPWeb [ID={0}, URL={1}].", currentWeb.ID, currentWeb.Url);
					currentWeb.Dispose();
					currentWeb = null;
				}
				SPWeb spWeb = null;
				if (clusteredSearchResultContainer[siteId][webId].Count == 0 || !TryOpenSPWeb(spSite, webId, out spWeb))
				{
					continue;
				}
				ULS.SendTraceTag(18650080u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start processing SPWeb [ID={0}, URL={1}].", webId, spWeb.Url);
				currentWeb = spWeb;
				foreach (SPComplianceSearchResultItem resultItem in clusteredSearchResultContainer[siteId][webId])
				{
					resultItem.Site = spSite;
					resultItem.Web = spWeb;
					yield return resultItem;
				}
			}
			if (currentWeb != null)
			{
				ULS.SendTraceTag(18650081u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Disposing SPWeb [ID={0}, URL={1}].", currentWeb.ID, currentWeb.Url);
				currentWeb.Dispose();
				currentWeb = null;
			}
		}
		if (currentSite != null)
		{
			ULS.SendTraceTag(18650082u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Disposing SPSite [ID={0}, URL={1}].", currentSite.ID, currentSite.Url);
			currentSite.Dispose();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void Initialize()
	{
		if (initialized)
		{
			return;
		}
		clusteredSearchResultContainer = new Dictionary<Guid, IDictionary<Guid, IList<SPComplianceSearchResultItem>>>();
		int num = 0;
		bool flag = false;
		while (num++ < maxReadCount && (flag = searchResultsEnumerator.MoveNext()))
		{
			if (searchResultsEnumerator.IsNull)
			{
				continue;
			}
			IDictionary<string, object> dictionary = searchResultsEnumerator.Current as IDictionary<string, object>;
			try
			{
				SPComplianceSearchResultItem sPComplianceSearchResultItem = new SPComplianceSearchResultItem(dictionary);
				if (!clusteredSearchResultContainer.ContainsKey(sPComplianceSearchResultItem.SiteId))
				{
					clusteredSearchResultContainer[sPComplianceSearchResultItem.SiteId] = new Dictionary<Guid, IList<SPComplianceSearchResultItem>>();
				}
				if (!clusteredSearchResultContainer[sPComplianceSearchResultItem.SiteId].ContainsKey(sPComplianceSearchResultItem.WebId))
				{
					clusteredSearchResultContainer[sPComplianceSearchResultItem.SiteId][sPComplianceSearchResultItem.WebId] = new List<SPComplianceSearchResultItem>();
				}
				clusteredSearchResultContainer[sPComplianceSearchResultItem.SiteId][sPComplianceSearchResultItem.WebId].Add(sPComplianceSearchResultItem);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendExceptionTag(18650083u, ULSCat.msoulscat_DLC_Policy, ex, "Invalid search result. Available properties: [{0}].", (dictionary == null) ? string.Empty : string.Join(", ", dictionary.Keys));
			}
		}
		initialized = true;
		HitsEndOfSearchEnumerator = !flag;
	}

	private static bool TryOpenSPSite(Guid siteId, bool openSiteAsSystemAccount, out SPSite site)
	{
		//IL_00b7: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		bool flag = false;
		site = null;
		try
		{
			if (openSiteAsSystemAccount)
			{
				site = new SPSite(siteId, SPUserToken.SystemAccount);
			}
			else
			{
				site = new SPSite(siteId);
			}
			flag = true;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(18650112u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Invalid site identity: {0}.", siteId);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(18650113u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPSite {0} does not exist. Skip this site.", siteId);
		}
		catch (DirectoryNotFoundException)
		{
			ULS.SendTraceTag(18650114u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPSite {0} does not exist. Skip this site.", siteId);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(18650115u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPSite {0}. Error: {1}", siteId, ((object)ex5).ToString());
		}
		catch (COMException ex6)
		{
			ULS.SendTraceTag(18650116u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPSite {0}. Error: {1}", siteId, ex6.ToString());
		}
		catch (Win32Exception ex7)
		{
			ULS.SendTraceTag(22075339u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPSite {0}. Error: {1}", siteId, ex7.ToString());
		}
		finally
		{
			if (!flag && site != null)
			{
				site.Dispose();
				site = null;
			}
		}
		return flag;
	}

	private static bool TryOpenSPWeb(SPSite site, Guid webId, out SPWeb web)
	{
		//IL_0051: Expected O, but got Unknown
		bool flag = false;
		web = null;
		try
		{
			web = site.OpenWeb(webId);
			flag = true;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(18650117u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPWeb {0} under SPSite {1} does not exist. Skip this web.", webId, site.SiteId);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(18650118u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPWeb {0} under SPSite {1}. Error: {2}.", webId, site.SiteId, ex3);
		}
		catch (COMException ex4)
		{
			ULS.SendTraceTag(18650119u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPWeb {0} under SPSite {1}. Error: {2}.", webId, site.SiteId, ex4);
		}
		finally
		{
			if (!flag && web != null)
			{
				web.Dispose();
				web = null;
			}
		}
		return flag;
	}
}
