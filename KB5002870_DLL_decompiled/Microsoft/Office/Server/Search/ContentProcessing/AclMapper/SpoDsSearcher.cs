using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Threading;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class SpoDsSearcher : IDirectorySearcher
{
	private sealed class SearcherLock
	{
	}

	internal const int DefaultMaxConcurrentLdapRequests = 3;

	internal const int DefaultLdapRequestTimeoutSeconds = 30;

	private static readonly Guid TwsUnsharedDirectorySearcherKillSwitch = new Guid("AADC83D0-45D2-40FA-87DA-AA38FC5C1A60");

	private static readonly Guid TwsAclMapperLimitLdapRequestRateGuidKillSwitch = new Guid("1EA097AE-2E68-473A-8A69-9B7866D519A3");

	private readonly SearcherLock searcherLock = new SearcherLock();

	private readonly DirectorySearcher searcher = new DirectorySearcher();

	private static SemaphoreSlim ldapRequestsSemaphore = new SemaphoreSlim(3, 3);

	public IEnumerable<IDirectorySearchResult> Execute(string ldapLocation, string filter, IDictionary<string, SpoDsSearchResult.PropertyType> propertiesToGet)
	{
		if (SPKillSwitch.IsActivated(TwsUnsharedDirectorySearcherKillSwitch, "2018-02-20", "TwsUnsharedDirectorySearcherKillSwitch"))
		{
			return Execute_old(ldapLocation, filter, propertiesToGet);
		}
		return Execute_new(ldapLocation, filter, propertiesToGet);
	}

	public IEnumerable<IDirectorySearchResult> Execute_new(string ldapLocation, string filter, IDictionary<string, SpoDsSearchResult.PropertyType> propertiesToGet)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<SpoDsSearchResult> list = new List<SpoDsSearchResult>(AclMapperFactory.DefaultMaxSidsPerQuery);
		bool flag = !SPKillSwitch.IsActivated(TwsAclMapperLimitLdapRequestRateGuidKillSwitch, "2018-02-20", "TwsAclMapperLimitLdapRequestRateGuidKillSwitch");
		bool flag2 = false;
		try
		{
			if (flag)
			{
				flag2 = ldapRequestsSemaphore.Wait(TimeSpan.FromSeconds(90.0));
				if (!flag2)
				{
					throw new EvaluationException("ACL mapper: Timeout waiting for previous LDAP request(s) to SPODS to finish.");
				}
			}
			using DirectoryEntry searchRoot = new DirectoryEntry(ldapLocation);
			using DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot, filter);
			TimeSpan serverPageTimeLimit = (directorySearcher.ClientTimeout = TimeSpan.FromSeconds(30.0));
			directorySearcher.ServerPageTimeLimit = serverPageTimeLimit;
			directorySearcher.PropertiesToLoad.Clear();
			foreach (KeyValuePair<string, SpoDsSearchResult.PropertyType> item in propertiesToGet)
			{
				directorySearcher.PropertiesToLoad.Add(item.Key);
			}
			using SearchResultCollection searchResultCollection = directorySearcher.FindAll();
			foreach (SearchResult item2 in searchResultCollection)
			{
				list.Add(new SpoDsSearchResult(item2.Properties, propertiesToGet));
			}
			return list;
		}
		finally
		{
			if (flag && flag2)
			{
				ldapRequestsSemaphore.Release();
			}
		}
	}

	public IEnumerable<IDirectorySearchResult> Execute_old(string ldapLocation, string filter, IDictionary<string, SpoDsSearchResult.PropertyType> propertiesToGet)
	{
		List<SpoDsSearchResult> list = new List<SpoDsSearchResult>(AclMapperFactory.DefaultMaxSidsPerQuery);
		lock (searcherLock)
		{
			searcher.ClientTimeout = TimeSpan.FromSeconds(60.0);
			searcher.Filter = filter;
			searcher.SearchRoot = new DirectoryEntry(ldapLocation);
			searcher.PropertiesToLoad.Clear();
			foreach (KeyValuePair<string, SpoDsSearchResult.PropertyType> item in propertiesToGet)
			{
				searcher.PropertiesToLoad.Add(item.Key);
			}
			SearchResultCollection searchResultCollection = searcher.FindAll();
			try
			{
				foreach (SearchResult item2 in searchResultCollection)
				{
					list.Add(new SpoDsSearchResult(item2.Properties, propertiesToGet));
				}
				return list;
			}
			finally
			{
				searchResultCollection.Dispose();
			}
		}
	}
}
