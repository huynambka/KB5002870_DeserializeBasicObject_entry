using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class NavigationTermSetLookup
{
	private NavigationTermSet termSet;

	private SortedDictionary<string, NavigationTerm> termsByUrl;

	private SortedDictionary<string, NavigationTerm> termsByUrlPrefix;

	private Dictionary<Guid, NavigationTerm> termsById;

	private Dictionary<string, List<NavigationTerm>> termListsByPhysicalUrl;

	private Dictionary<string, List<NavigationTerm>> termListsByPropertyUrl;

	private static readonly StringComparer UrlComparer = StringComparer.OrdinalIgnoreCase;

	private SortedDictionary<string, NavigationTerm> TermsByUrl
	{
		get
		{
			EnsureTermsByUrl();
			return termsByUrl;
		}
	}

	private SortedDictionary<string, NavigationTerm> TermsByUrlPrefix
	{
		get
		{
			EnsureTermsByUrl();
			return termsByUrlPrefix;
		}
	}

	private Dictionary<Guid, NavigationTerm> TermsById
	{
		get
		{
			EnsureTermsById();
			return termsById;
		}
	}

	private Dictionary<string, List<NavigationTerm>> TermListsByPhysicalUrl
	{
		get
		{
			EnsureTermListsByPhysicalUrl();
			return termListsByPhysicalUrl;
		}
	}

	private Dictionary<string, List<NavigationTerm>> TermListsByPropertyUrl
	{
		get
		{
			EnsureTermListsByPropertyUrl();
			return termListsByPropertyUrl;
		}
	}

	internal NavigationTermSetLookup(NavigationTermSet termSet)
	{
		this.termSet = termSet.GetWithNewView(delegate(NavigationTermSetView view)
		{
			view.SetAllExclusions(enabled: false);
		});
	}

	internal NavigationTerm FindTermForUrl(HttpUrlBuilder urlBuilder)
	{
		HttpUrlBuilder normalizedUrlBuilder = GetNormalizedUrlBuilder(urlBuilder);
		if (normalizedUrlBuilder == null)
		{
			return null;
		}
		if (TermsByUrl.TryGetValue(normalizedUrlBuilder.ToString(), out var value))
		{
			return value;
		}
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(normalizedUrlBuilder);
		httpUrlBuilder.Query.AsString = string.Empty;
		if (TermsByUrl.TryGetValue(httpUrlBuilder.ToString(), out value))
		{
			return value;
		}
		while (httpUrlBuilder.Path.Segments.Count > 0)
		{
			if (TermsByUrlPrefix.TryGetValue(httpUrlBuilder.ToString(), out value))
			{
				return value;
			}
			httpUrlBuilder.Path.Segments.RemoveAt(checked(httpUrlBuilder.Path.Segments.Count - 1));
		}
		return null;
	}

	public NavigationTerm FindTermForUrl(string url)
	{
		return FindTermForUrl(GetUrlBuilderOrNull(url));
	}

	internal NavigationTerm FindTermForId(Guid id)
	{
		NavigationTerm value = null;
		TermsById.TryGetValue(id, out value);
		return value;
	}

	internal List<NavigationTerm> FindTermsForPhysicalUrl(HttpUrlBuilder urlBuilder)
	{
		HttpUrlBuilder normalizedUrlBuilder = GetNormalizedUrlBuilder(urlBuilder);
		if (normalizedUrlBuilder == null)
		{
			return null;
		}
		normalizedUrlBuilder.Query.AsString = string.Empty;
		List<NavigationTerm> value = null;
		if (TermListsByPhysicalUrl.TryGetValue(normalizedUrlBuilder.ToString(), out value) && value != null)
		{
			return new List<NavigationTerm>(value);
		}
		return value;
	}

	internal List<NavigationTerm> FindTermsForPhysicalUrl(string url)
	{
		return FindTermsForPhysicalUrl(GetUrlBuilderOrNull(url));
	}

	internal List<NavigationTerm> FindTermsForListItem(SPListItem item)
	{
		if (item == null)
		{
			return null;
		}
		return FindTermsForPhysicalUrl(SPUtility.ConcatUrls(item.Web.ServerRelativeUrl, item.Url));
	}

	internal List<NavigationTerm> FindTermsForPropertyUrl(HttpUrlBuilder urlBuilder)
	{
		HttpUrlBuilder normalizedUrlBuilder = GetNormalizedUrlBuilder(urlBuilder);
		if (normalizedUrlBuilder == null)
		{
			return null;
		}
		normalizedUrlBuilder.Query.AsString = string.Empty;
		List<NavigationTerm> value = null;
		if (TermListsByPropertyUrl.TryGetValue(normalizedUrlBuilder.ToString(), out value) && value != null)
		{
			return new List<NavigationTerm>(value);
		}
		return value;
	}

	internal List<NavigationTerm> FindTermsForPropertyUrl(string url)
	{
		return FindTermsForPropertyUrl(GetUrlBuilderOrNull(url));
	}

	internal List<NavigationTerm> FindTermsForPropertyItem(SPListItem item)
	{
		if (item == null)
		{
			return null;
		}
		return FindTermsForPropertyUrl(SPUtility.ConcatUrls(item.Web.ServerRelativeUrl, item.Url));
	}

	private static HttpUrlBuilder GetUrlBuilderOrNull(string url)
	{
		if (HttpUrlBuilder.TryCreate(url, out var builder))
		{
			return builder;
		}
		return null;
	}

	private static HttpUrlBuilder GetNormalizedUrlBuilder(HttpUrlBuilder urlBuilder)
	{
		if (urlBuilder == null)
		{
			return null;
		}
		urlBuilder.RemoveExtraSlashes();
		switch (urlBuilder.Relativity)
		{
		case HttpUrlRelativity.Absolute:
		{
			HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(urlBuilder);
			httpUrlBuilder.TryChangeRelativityTo(HttpUrlRelativity.ServerRelative, CommonUtility.TryGetCurrentContextSite());
			return httpUrlBuilder;
		}
		default:
			return null;
		case HttpUrlRelativity.ServerRelative:
			return urlBuilder;
		}
	}

	private void EnsureTermsByUrl()
	{
		if (termsByUrl != null && termsByUrlPrefix != null)
		{
			return;
		}
		termsByUrl = new SortedDictionary<string, NavigationTerm>(UrlComparer);
		termsByUrlPrefix = new SortedDictionary<string, NavigationTerm>(UrlComparer);
		foreach (NavigationTerm item in termSet.EnumerateAllTerms())
		{
			switch (item.LinkType)
			{
			case NavigationLinkType.SimpleLink:
			{
				HttpUrlBuilder resolvedDisplayUrlBuilder2 = item.GetResolvedDisplayUrlBuilder(null);
				AddUrl(resolvedDisplayUrlBuilder2, item);
				break;
			}
			case NavigationLinkType.FriendlyUrl:
			{
				HttpUrlBuilder resolvedDisplayUrlBuilder = item.GetResolvedDisplayUrlBuilder(null);
				AddUrl(resolvedDisplayUrlBuilder, item);
				if (!string.IsNullOrWhiteSpace(item.CatalogTargetUrl.Value))
				{
					AddUrlPrefix(resolvedDisplayUrlBuilder, item);
				}
				break;
			}
			}
			AddUrlPrefix(item.GetResolvedAssociatedFolderUrlBuilder(), item);
		}
	}

	private void EnsureTermsById()
	{
		if (termsById != null)
		{
			return;
		}
		termsById = new Dictionary<Guid, NavigationTerm>();
		foreach (NavigationTerm item in termSet.EnumerateAllTerms())
		{
			AddId(item.Id, item);
		}
	}

	private void EnsureTermListsByPhysicalUrl()
	{
		if (termListsByPhysicalUrl != null)
		{
			return;
		}
		termListsByPhysicalUrl = new Dictionary<string, List<NavigationTerm>>(UrlComparer);
		foreach (NavigationTerm item in termSet.EnumerateAllTerms())
		{
			switch (item.LinkType)
			{
			case NavigationLinkType.SimpleLink:
			{
				HttpUrlBuilder resolvedDisplayUrlBuilder = item.GetResolvedDisplayUrlBuilder(null);
				AddUrlToTermList(termListsByPhysicalUrl, resolvedDisplayUrlBuilder, item);
				break;
			}
			case NavigationLinkType.FriendlyUrl:
			{
				HttpUrlBuilder resolvedTargetUrlBuilder = item.GetResolvedTargetUrlBuilder(null, null);
				AddUrlToTermList(termListsByPhysicalUrl, resolvedTargetUrlBuilder, item);
				break;
			}
			}
		}
	}

	private void EnsureTermListsByPropertyUrl()
	{
		if (termListsByPropertyUrl != null)
		{
			return;
		}
		termListsByPropertyUrl = new Dictionary<string, List<NavigationTerm>>(UrlComparer);
		foreach (NavigationTerm item in termSet.EnumerateAllTerms())
		{
			AddPropertyUrls(item);
		}
	}

	private void AddUrl(HttpUrlBuilder urlBuilder, NavigationTerm term)
	{
		HttpUrlBuilder normalizedUrlBuilder = GetNormalizedUrlBuilder(urlBuilder);
		if (normalizedUrlBuilder != null && !termsByUrl.ContainsKey(normalizedUrlBuilder.ToString()))
		{
			termsByUrl.Add(normalizedUrlBuilder.ToString(), term);
		}
	}

	private void AddUrlPrefix(HttpUrlBuilder urlBuilder, NavigationTerm term)
	{
		HttpUrlBuilder normalizedUrlBuilder = GetNormalizedUrlBuilder(urlBuilder);
		if (normalizedUrlBuilder != null && !termsByUrlPrefix.ContainsKey(normalizedUrlBuilder.ToString()))
		{
			termsByUrlPrefix.Add(normalizedUrlBuilder.ToString(), term);
		}
	}

	private void AddId(Guid id, NavigationTerm term)
	{
		if (!termsById.ContainsKey(id))
		{
			termsById.Add(id, term);
		}
	}

	private static void AddUrlToTermList(Dictionary<string, List<NavigationTerm>> termListsByUrl, HttpUrlBuilder urlBuilder, NavigationTerm term)
	{
		HttpUrlBuilder normalizedUrlBuilder = GetNormalizedUrlBuilder(urlBuilder);
		if (normalizedUrlBuilder != null)
		{
			normalizedUrlBuilder.Query.AsString = string.Empty;
			string key = normalizedUrlBuilder.ToString();
			List<NavigationTerm> value;
			bool flag = termListsByUrl.TryGetValue(key, out value);
			if (!flag)
			{
				value = new List<NavigationTerm>();
			}
			if (!value.Contains(term))
			{
				value.Add(term);
			}
			if (!flag)
			{
				termListsByUrl.Add(key, value);
			}
		}
	}

	private void AddPropertyUrls(NavigationTerm term)
	{
		if (term != null)
		{
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.AssociatedFolderUrl, null, null), term);
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.CatalogTargetUrl.Value, null, null), term);
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.CatalogTargetUrlForChildTerms.Value, null, null), term);
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.SimpleLinkUrl, null, null), term);
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.TargetUrl.Value, null, null), term);
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.TargetUrlForChildTerms.Value, null, null), term);
			AddUrlToTermList(termListsByPropertyUrl, term.View.GetResolvedUrl(term.CategoryImageUrl, null, null), term);
		}
	}
}
