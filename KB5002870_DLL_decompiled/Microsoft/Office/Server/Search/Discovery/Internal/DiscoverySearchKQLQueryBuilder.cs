using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal class DiscoverySearchKQLQueryBuilder
{
	private const string ExcludePathFormat = "NOT Path:\"{0}\"";

	private string KeywordQuery;

	private List<string> Properties;

	private List<string> Refinements;

	private string SourcesXmlString;

	private Dictionary<string, Dictionary<string, List<string>>> ConnectionEndPointToSourceGroupMap;

	public DiscoverySearchKQLQueryBuilder(string KeywordQuery, List<string> Properties, List<string> Refinements, string SourcesXmlString)
	{
		this.KeywordQuery = KeywordQuery;
		this.Properties = Properties;
		this.Refinements = Refinements;
		this.SourcesXmlString = SourcesXmlString;
		ConnectionEndPointToSourceGroupMap = new Dictionary<string, Dictionary<string, List<string>>>();
	}

	public string GetDiscoverySearchKQLQuery()
	{
		return GetDiscoverySearchKQLQuery(excludePathRestriction: false);
	}

	public string GetDiscoverySearchKQLQuery(bool excludePathRestriction)
	{
		Dictionary<string, string> discoverySearchKQLQueryPerConnection = GetDiscoverySearchKQLQueryPerConnection(excludePathRestriction);
		string empty = string.Empty;
		using DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter = new DiscoverySearchKQLQueryWriter();
		bool isParnNeeded = false;
		if (discoverySearchKQLQueryPerConnection.Keys.Count > 1)
		{
			isParnNeeded = true;
		}
		discoverySearchKQLQueryWriter.WriteStartOrScope(isParnNeeded);
		foreach (string key in discoverySearchKQLQueryPerConnection.Keys)
		{
			string value = "";
			if (!discoverySearchKQLQueryPerConnection.TryGetValue(key, out value))
			{
				throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3359), new object[1] { key }));
			}
			discoverySearchKQLQueryWriter.WriteQueryElement(value);
		}
		discoverySearchKQLQueryWriter.WriteEndOrScope(isParnNeeded);
		return discoverySearchKQLQueryWriter.ToString();
	}

	public static string ConcatenateQueries(List<string> queries)
	{
		return ConcatenateQueries(queries, useOr: true);
	}

	public static string ConcatenateQueries(List<string> queries, bool useOr)
	{
		string empty = string.Empty;
		using DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter = new DiscoverySearchKQLQueryWriter();
		bool isParnNeeded = false;
		if (useOr)
		{
			discoverySearchKQLQueryWriter.WriteStartOrScope(isParnNeeded);
		}
		else
		{
			discoverySearchKQLQueryWriter.WriteStartAndScope(isParnNeeded);
		}
		foreach (string query in queries)
		{
			discoverySearchKQLQueryWriter.WriteQueryElement(EncloseWithParanthesis(query));
		}
		return discoverySearchKQLQueryWriter.ToString();
	}

	internal Dictionary<string, string> GetDiscoverySearchKQLQueryPerConnection(bool excludePathRestriction)
	{
		string propertyQuery = GetPropertyQuery();
		bool searchEverything = false;
		CreateConnectionEndPointToSourceGroupMap(includeSearchAllOnEmptyQuery: false, out searchEverything);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in ConnectionEndPointToSourceGroupMap.Keys)
		{
			DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter = new DiscoverySearchKQLQueryWriter();
			discoverySearchKQLQueryWriter.WriteStartOrScope();
			Dictionary<string, List<string>> value = new Dictionary<string, List<string>>();
			if (!ConnectionEndPointToSourceGroupMap.TryGetValue(key, out value))
			{
				throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3359), new object[1] { key }));
			}
			bool isParnNeeded = false;
			if (value.Keys.Count > 1)
			{
				isParnNeeded = true;
			}
			foreach (string key2 in value.Keys)
			{
				List<string> value2 = new List<string>();
				DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter2 = new DiscoverySearchKQLQueryWriter();
				if (value.ContainsKey(key2) && !value.TryGetValue(key2, out value2))
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3358), new object[2] { key2, key }));
				}
				discoverySearchKQLQueryWriter2.WriteStartAndScope(isParnNeeded);
				discoverySearchKQLQueryWriter2.WriteQueryElement(EncloseWithParanthesis(KeywordQuery));
				discoverySearchKQLQueryWriter2.WriteQueryElement(EncloseWithParanthesis(key2));
				discoverySearchKQLQueryWriter2.WriteQueryElement(EncloseWithParanthesis(propertyQuery));
				if (!excludePathRestriction)
				{
					discoverySearchKQLQueryWriter2.WritePathRestriction(value2);
				}
				discoverySearchKQLQueryWriter2.WriteEndAndScope(isParnNeeded);
				discoverySearchKQLQueryWriter.WriteQueryElement(discoverySearchKQLQueryWriter2.ToString());
			}
			discoverySearchKQLQueryWriter.WriteEndOrScope();
			dictionary[key] = discoverySearchKQLQueryWriter.ToString();
		}
		return dictionary;
	}

	internal Dictionary<string, List<DiscoverySearchExchangeQuery>> GetDiscoverySearchExchangeKQLQuery(bool includeSearchAllOnEmptyQuery)
	{
		string propertyQuery = GetPropertyQuery();
		bool searchEverything = false;
		CreateConnectionEndPointToSourceGroupMap(includeSearchAllOnEmptyQuery, out searchEverything);
		Dictionary<string, List<DiscoverySearchExchangeQuery>> dictionary = new Dictionary<string, List<DiscoverySearchExchangeQuery>>();
		foreach (string key in ConnectionEndPointToSourceGroupMap.Keys)
		{
			List<DiscoverySearchExchangeQuery> list = new List<DiscoverySearchExchangeQuery>();
			Dictionary<string, List<string>> value = new Dictionary<string, List<string>>();
			if (!ConnectionEndPointToSourceGroupMap.TryGetValue(key, out value))
			{
				throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3359), new object[1] { key }));
			}
			foreach (string key2 in value.Keys)
			{
				List<string> value2 = new List<string>();
				DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter = new DiscoverySearchKQLQueryWriter();
				if (value.ContainsKey(key2) && !value.TryGetValue(key2, out value2))
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3358), new object[2] { key2, key }));
				}
				discoverySearchKQLQueryWriter.WriteStartAndScope();
				discoverySearchKQLQueryWriter.WriteQueryElement(EncloseWithParanthesis(KeywordQuery));
				discoverySearchKQLQueryWriter.WriteQueryElement(EncloseWithParanthesis(key2));
				discoverySearchKQLQueryWriter.WriteQueryElement(EncloseWithParanthesis(propertyQuery));
				discoverySearchKQLQueryWriter.WriteEndAndScope();
				list.Add(new DiscoverySearchExchangeQuery
				{
					ConnectionEndPoint = key,
					Query = discoverySearchKQLQueryWriter.ToString(),
					MailboxIds = value2,
					SearchAllMailboxes = searchEverything
				});
			}
			dictionary[key] = list;
		}
		return dictionary;
	}

	private string GetPropertyQuery()
	{
		DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter = new DiscoverySearchKQLQueryWriter();
		discoverySearchKQLQueryWriter.WriteStartAndScope();
		discoverySearchKQLQueryWriter.WritePropertyRestriction(Properties);
		discoverySearchKQLQueryWriter.WritePropertyRestriction(Refinements);
		discoverySearchKQLQueryWriter.WriteEndAndScope();
		return discoverySearchKQLQueryWriter.ToString();
	}

	private void CreateConnectionEndPointToSourceGroupMap(bool includeSearchAllOnEmptyQuery, out bool searchEverything)
	{
		Sources sources = new Sources(SourcesXmlString);
		searchEverything = sources.SearchEverything;
		if (searchEverything)
		{
			DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter = new DiscoverySearchKQLQueryWriter();
			discoverySearchKQLQueryWriter.WriteStartAndScope(isParnNeeded: true);
			if (sources.SourceType == SourceTypes.SharePoint && SPContext.Current != null)
			{
				string url = SPContext.Current.Site.RootWeb.Url;
				discoverySearchKQLQueryWriter.WriteQueryElement(string.Format(CultureInfo.InvariantCulture, "NOT Path:\"{0}\"", new object[1] { url }));
			}
			else
			{
				discoverySearchKQLQueryWriter.WriteQueryElement("Size>=0");
			}
			discoverySearchKQLQueryWriter.WriteEndAndScope(isParnNeeded: true);
			string key = discoverySearchKQLQueryWriter.ToString();
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			dictionary[key] = new List<string>();
			ConnectionEndPointToSourceGroupMap[sources.SourceFederationId] = dictionary;
			return;
		}
		foreach (SourceInfo source in sources.SourceList)
		{
			DiscoverySearchKQLQueryWriter discoverySearchKQLQueryWriter2 = new DiscoverySearchKQLQueryWriter();
			Dictionary<string, List<string>> value = new Dictionary<string, List<string>>();
			List<string> value2 = new List<string>();
			discoverySearchKQLQueryWriter2.WriteStartAndScope(isParnNeeded: true);
			discoverySearchKQLQueryWriter2.WriteQueryElement(EncloseWithParanthesis(source.SourceGroupKeywordQuery));
			discoverySearchKQLQueryWriter2.WriteQueryElement(EncloseWithParanthesis(source.SourceGroupProperties));
			if (sources.SourceType == SourceTypes.Exchange && includeSearchAllOnEmptyQuery && string.IsNullOrEmpty(source.SourceGroupKeywordQuery) && string.IsNullOrEmpty(source.SourceGroupProperties))
			{
				discoverySearchKQLQueryWriter2.WriteQueryElement("Size>=0");
			}
			discoverySearchKQLQueryWriter2.WriteEndAndScope(isParnNeeded: true);
			string text = discoverySearchKQLQueryWriter2.ToString();
			if (ConnectionEndPointToSourceGroupMap.ContainsKey(source.SourceFederationId))
			{
				if (!ConnectionEndPointToSourceGroupMap.TryGetValue(source.SourceFederationId, out value))
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3359), new object[1] { source.SourceFederationId }));
				}
				if (value.ContainsKey(text) && !value.TryGetValue(text, out value2))
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3358), new object[2] { text, source.SourceFederationId }));
				}
			}
			value2.Add(source.SourceId);
			value[text] = value2;
			ConnectionEndPointToSourceGroupMap[source.SourceFederationId] = value;
		}
	}

	private static string EncloseWithParanthesis(string query)
	{
		if (string.IsNullOrEmpty(query))
		{
			return string.Empty;
		}
		string text = query.Trim();
		return "(" + text + ")";
	}
}
