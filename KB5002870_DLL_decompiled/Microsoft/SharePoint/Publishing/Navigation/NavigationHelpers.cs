using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class NavigationHelpers
{
	public delegate IEnumerable<T> EnumerateChildren<T>(T parent);

	private const string PermissionCacheKey = "PermissionCache";

	private static Regex badCharactersRegex = new Regex("(?:[%:/.?&#=~<>\"[\\]{}`',^*!\\\\\\u201C\\u201D\\uFF06\\p{Cc}\\p{Cf}\\p{Co}\\p{Cn}]|[\\uDB80-\\uDBFF][\\uDC00-\\uDFFF]?)+", RegexOptions.Compiled);

	public static StringComparer SiteMapProviderNameComparer => StringComparer.OrdinalIgnoreCase;

	public static bool IsWebApplication
	{
		get
		{
			if (HostingEnvironment.IsHosted)
			{
				return HttpRuntime.AppDomainAppId != null;
			}
			return false;
		}
	}

	internal static HttpUrlBuilder GetNormalizedUrlBuilder(HttpUrlBuilder sourceBuilder)
	{
		HttpUrlBuilder httpUrlBuilder = sourceBuilder;
		IList<string> segments = sourceBuilder.Path.Segments;
		int count = segments.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (segments[i].Length == 0)
			{
				httpUrlBuilder = new HttpUrlBuilder(sourceBuilder);
				httpUrlBuilder.RemoveExtraSlashes();
				break;
			}
		}
		return httpUrlBuilder;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static bool TryParseUrlUntilWeb(HttpUrlBuilder sourceUrl, SPSite site, out ICachedArea cachedArea, out int segmentIndexAfterWeb)
	{
		cachedArea = null;
		segmentIndexAfterWeb = -1;
		sourceUrl.RequireRelativity(HttpUrlRelativity.Absolute | HttpUrlRelativity.ServerRelative);
		if (sourceUrl.Relativity == HttpUrlRelativity.Absolute && (!StringComparer.OrdinalIgnoreCase.Equals(site.Protocol, sourceUrl.Scheme + ":") || !StringComparer.OrdinalIgnoreCase.Equals(site.HostName, sourceUrl.Host) || site.Port != sourceUrl.Port))
		{
			ULS.SendTraceTag(2127565u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "NavigationHelpers.TryParseUrlUntilWeb(): Ignoring URL because it belongs to a differnet site collection");
			return false;
		}
		sourceUrl = GetNormalizedUrlBuilder(sourceUrl);
		IList<string> segments = sourceUrl.Path.Segments;
		IList<string> segments2 = new HttpUrlBuilder(site.Url).Path.Segments;
		int num = 0;
		checked
		{
			for (num = 0; num < segments2.Count; num++)
			{
				if (!segments[num].Equals(segments2[num], StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			ICacheManager manager = CacheManagerFactory.GetManager(site, useContextSite: false, allowContextSiteOptimization: false);
			ICachedObjectFactory objectFactory = manager.ObjectFactory;
			ICachedArea cachedArea2 = objectFactory.RootArea;
			if (cachedArea2 == null)
			{
				ULS.SendTraceTag(98438u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationHelpers.TryParseUrlUntilWeb(): ICachedObjectFactory.RootArea returned null");
				return false;
			}
			if (!cachedArea2.Url.Equals(site.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(98439u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationHelpers.TryParseUrlUntilWeb(): ICachedObjectFactory.RootArea does not match the currently active site");
				return false;
			}
			for (; num < segments.Count; num++)
			{
				string sourceUrlSegment = segments[num];
				string text = cachedArea2.ChildWebNames.FirstOrDefault((string name) => name.Equals(sourceUrlSegment, StringComparison.OrdinalIgnoreCase));
				if (text == null)
				{
					break;
				}
				string url = SPUtility.ConcatUrls(cachedArea2.Url, text);
				cachedArea2 = objectFactory.CreateWebFromUrl(url);
				if (cachedArea2 == null)
				{
					ULS.SendTraceTag(98440u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "NavigationHelpers.TryParseUrlUntilWeb(): ICachedObjectFactory.CreateWebFromUrl() returned null for the child web");
					return false;
				}
			}
			cachedArea = cachedArea2;
			segmentIndexAfterWeb = num;
			return true;
		}
	}

	public static NavigationTerm TryParseUrlUntilNavigationTerm(HttpUrlBuilder sourceUrl, int segmentIndexAfterWeb, NavigationTermSet termSet, out int segmentIndexAfterNavNode)
	{
		segmentIndexAfterNavNode = -1;
		sourceUrl = GetNormalizedUrlBuilder(sourceUrl);
		NavigationTerm result = null;
		NavigationTermSetItem navigationTermSetItem = termSet;
		IList<string> segments = sourceUrl.Path.Segments;
		int i;
		for (i = segmentIndexAfterWeb; i < segments.Count; i = checked(i + 1))
		{
			string urlSegment = segments[i];
			NavigationTerm navigationTerm = navigationTermSetItem.FindChildMatchingFriendlyUrlSegment(urlSegment);
			if (navigationTerm == null)
			{
				break;
			}
			navigationTermSetItem = navigationTerm;
			result = navigationTerm;
		}
		segmentIndexAfterNavNode = i;
		return result;
	}

	internal static string GenerateFriendlyUrlSegment(string title, int lcid)
	{
		CommonUtilities.ConfirmNotNull(title, "title");
		string text = title.Trim().ToLower(CultureInfo.GetCultureInfo(lcid));
		text = text.Replace(' ', '-');
		text = text.Replace("'", "");
		text = TrimRiskyCharactersFromUrlSegment(text);
		text = Regex.Replace(text, "\\-\\-+", "-");
		text = text.TrimStart('-');
		text = text.TrimEnd('-');
		if (text.Length == 0)
		{
			CultureInfo culture = new CultureInfo(lcid);
			text = Resources.GetStringEx("TaxonomyNavigationEmptyUrlSegment", culture);
		}
		return text;
	}

	internal static string TrimRiskyCharactersFromUrlSegment(string urlSegment)
	{
		return badCharactersRegex.Replace(urlSegment, "-");
	}

	public static SiteMapProvider GetSiteMapProviderByName(string siteMapProviderName)
	{
		if (!IsWebApplication)
		{
			return null;
		}
		return SiteMap.Providers[siteMapProviderName];
	}

	public static string EncodeJsonArray(string[] values, bool withBrackets = false)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		Encoding uTF = Encoding.UTF8;
		using MemoryStream memoryStream = new MemoryStream();
		using (XmlDictionaryWriter writer = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, uTF))
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(string[]));
			dataContractJsonSerializer.WriteObject(writer, values);
		}
		memoryStream.Flush();
		string text = uTF.GetString(memoryStream.ToArray());
		return withBrackets ? text : text.TrimStart('[').TrimEnd(']');
	}

	public static string[] DecodeJsonArray(string encodedArray, bool withBrackets = false)
	{
		CommonUtilities.ConfirmNotNull(encodedArray, "encodedArray");
		if (!withBrackets)
		{
			encodedArray = "[" + encodedArray + "]";
		}
		Encoding uTF = Encoding.UTF8;
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(encodedArray));
		using XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(stream, uTF, XmlDictionaryReaderQuotas.Max, null);
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(string[]));
		return (string[])dataContractJsonSerializer.ReadObject(reader);
	}

	public static void AddRange<T>(this IList<T> list, IEnumerable<T> source)
	{
		foreach (T item in source)
		{
			list.Add(item);
		}
	}

	public static IEnumerable<T> EnumerateTreeBreadthFirst<T>(T root, EnumerateChildren<T> enumerateChildren)
	{
		Queue<T> queue = new Queue<T>();
		queue.Enqueue(root);
		while (queue.Count > 0)
		{
			T node = queue.Dequeue();
			yield return node;
			foreach (T item in enumerateChildren(node))
			{
				queue.Enqueue(item);
			}
		}
	}

	public static IEnumerable<T> EnumerateTreeDepthFirst<T>(T root, EnumerateChildren<T> enumerateChildren)
	{
		Stack<IEnumerator<T>> stack = null;
		yield return root;
		IEnumerator<T> enumerator = enumerateChildren(root).GetEnumerator();
		while (true)
		{
			if (enumerator.MoveNext())
			{
				T node = enumerator.Current;
				yield return node;
				if (stack == null)
				{
					stack = new Stack<IEnumerator<T>>(16);
				}
				stack.Push(enumerator);
				enumerator = enumerateChildren(node).GetEnumerator();
			}
			else
			{
				if (stack == null || stack.Count == 0)
				{
					break;
				}
				enumerator = stack.Pop();
			}
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static TermStore GetTermStoreFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, out Exception exception)
	{
		exception = null;
		if (taxonomySession.TermStores.Count == 0 && taxonomySession.OfflineTermStoreNames.Count > 0)
		{
			ULS.SendTraceTag(1340875u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavManager: No term stores found -- Managed Metadata Service may be offline");
			exception = new InvalidOperationException(Resources.GetString("TaxonomyNavMetadataServiceOfflineTerse"));
			return null;
		}
		TermStore termStore = taxonomySession.TermStores.FirstOrDefault((TermStore ts) => ts.Id == termStoreId);
		if (termStore == null)
		{
			ULS.SendTraceTag(1340876u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavManager: Unable to find the TermStore with ID " + termStoreId.ToString());
			exception = new InvalidOperationException(Resources.GetString("TaxonomyNavTermStoreNotFoundTerse"));
			return null;
		}
		return termStore;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static TermStore GetTermStoreFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId)
	{
		return GetTermStoreFromTaxonomy(taxonomySession, termStoreId, exceptionIfNotFound: true);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static TermStore GetTermStoreFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, bool exceptionIfNotFound)
	{
		Exception exception;
		TermStore termStoreFromTaxonomy = GetTermStoreFromTaxonomy(taxonomySession, termStoreId, out exception);
		if (termStoreFromTaxonomy == null && exceptionIfNotFound)
		{
			throw exception;
		}
		return termStoreFromTaxonomy;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static TermSet GetTermSetFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, out Exception exception)
	{
		TermStore termStoreFromTaxonomy = GetTermStoreFromTaxonomy(taxonomySession, termStoreId, out exception);
		if (termStoreFromTaxonomy == null)
		{
			return null;
		}
		TermSet termSet = termStoreFromTaxonomy.GetTermSet(termSetId);
		if (termSet == null)
		{
			ULS.SendTraceTag(1340877u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavManager: Unable to find the TermSet with ID " + termSetId.ToString());
			exception = new InvalidOperationException(Resources.GetString("TaxonomyNavTermSetNotFoundTerse"));
			return null;
		}
		return termSet;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static TermSet GetTermSetFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId)
	{
		return GetTermSetFromTaxonomy(taxonomySession, termStoreId, termSetId, exceptionIfNotFound: true);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static TermSet GetTermSetFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, bool exceptionIfNotFound)
	{
		Exception exception;
		TermSet termSetFromTaxonomy = GetTermSetFromTaxonomy(taxonomySession, termStoreId, termSetId, out exception);
		if (termSetFromTaxonomy == null && exceptionIfNotFound)
		{
			throw exception;
		}
		return termSetFromTaxonomy;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static Term GetTermFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, Guid termId, out Exception exception)
	{
		TermStore termStoreFromTaxonomy = GetTermStoreFromTaxonomy(taxonomySession, termStoreId, out exception);
		if (termStoreFromTaxonomy == null)
		{
			return null;
		}
		Term term = termStoreFromTaxonomy.GetTerm(termSetId, termId);
		if (term == null)
		{
			ULS.SendTraceTag(1340878u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavManager: Unable to find the Term with ID " + termId.ToString());
			exception = new InvalidOperationException(Resources.GetString("TaxonomyNavTermNotFoundTerse"));
			return null;
		}
		return term;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static Term GetTermFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, Guid termId)
	{
		return GetTermFromTaxonomy(taxonomySession, termStoreId, termSetId, termId, exceptionIfNotFound: true);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static Term GetTermFromTaxonomy(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, Guid termId, bool exceptionIfNotFound)
	{
		Exception exception;
		Term termFromTaxonomy = GetTermFromTaxonomy(taxonomySession, termStoreId, termSetId, termId, out exception);
		if (termFromTaxonomy == null && exceptionIfNotFound)
		{
			throw exception;
		}
		return termFromTaxonomy;
	}

	internal static Dictionary<Guid, bool> GetPermissionCache(SPWeb contextWeb)
	{
		Dictionary<Guid, bool> dictionary = null;
		if (HttpContext.Current != null)
		{
			string text = "anon";
			if (contextWeb != null && contextWeb.CurrentUser != null)
			{
				text = ((SPMember)contextWeb.CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
			}
			string key = "PermissionCache" + text;
			dictionary = HttpContext.Current.Items[key] as Dictionary<Guid, bool>;
			if (dictionary == null)
			{
				dictionary = new Dictionary<Guid, bool>();
				HttpContext.Current.Items.Add(key, dictionary);
			}
		}
		return dictionary;
	}

	internal static bool UserHasRightsToCachedObject(ICachedObject cachedObject, SPWeb currentContext)
	{
		if (cachedObject == null)
		{
			return true;
		}
		Guid guid = Guid.Empty;
		bool? flag = null;
		Dictionary<Guid, bool> permissionCache = GetPermissionCache(currentContext);
		ICachedListItem cachedListItem = cachedObject as ICachedListItem;
		if ((cachedListItem == null || cachedListItem.IsMajorVersion) && permissionCache != null && permissionCache.TryGetValue(cachedObject.ScopeId, out var value))
		{
			flag = value;
		}
		if (!flag.HasValue)
		{
			flag = (((cachedObject.Type != NodeTypes.Page && cachedObject.Type != NodeTypes.Area) || (cachedListItem != null && !cachedListItem.HasMajorVersion)) ? new bool?(cachedObject.UserHasRights(currentContext, (SPBasePermissions)1)) : new bool?(cachedObject.UserHasRights(currentContext, (SPBasePermissions)131072)));
			if (cachedListItem == null || cachedListItem.IsMajorVersion)
			{
				guid = cachedObject.ScopeId;
			}
		}
		if (permissionCache != null && guid != Guid.Empty)
		{
			permissionCache[guid] = flag.Value;
		}
		if (flag.Value && cachedObject is ICachedArea { IsArea: not false } cachedArea && !string.IsNullOrEmpty(cachedArea.DefaultPageUrl))
		{
			string text = CommonUtilities.ConcatUrls(cachedArea.Url, cachedArea.DefaultPageUrl);
			ICachedPage cachedPage = cachedArea.ObjectFactory.TryGetObject<ICachedPage>(text, currentContext);
			if (cachedPage == null)
			{
				cachedPage = cachedArea.ObjectFactory.CreatePageFromUrl(text, currentContext, cachedArea.WebId);
			}
			if (cachedPage != null)
			{
				flag = UserHasRightsToCachedObject(cachedPage, currentContext);
			}
		}
		return flag.Value;
	}

	public static XElement RequiredElement(this XContainer container, XName name)
	{
		XElement xElement = container.Element(name);
		if (xElement == null)
		{
			throw new FormatException(Resources.GetFormattedString("TaxonomyNavMissingXElement", name, GetNodePath(container)) + FormatLineInfo(container));
		}
		return xElement;
	}

	public static XAttribute RequiredAttribute(this XElement element, XName name)
	{
		XAttribute xAttribute = element.Attribute(name);
		if (xAttribute == null)
		{
			throw new FormatException(Resources.GetFormattedString("TaxonomyNavMissingXAttribute", name, GetNodePath(element)) + FormatLineInfo(element));
		}
		return xAttribute;
	}

	public static string GetNodePath(XNode node)
	{
		string text = string.Empty;
		for (XNode xNode = node; xNode != null; xNode = xNode.Parent)
		{
			if (xNode is XElement xElement)
			{
				if (text.Length > 0)
				{
					text = "/" + text;
				}
				text = string.Concat(xElement.Name, text);
			}
		}
		return "/" + text;
	}

	public static string FormatLineInfo(IXmlLineInfo lineInfo)
	{
		if (lineInfo == null)
		{
			return string.Empty;
		}
		if (lineInfo.LineNumber == 0 && lineInfo.LinePosition == 0)
		{
			return string.Empty;
		}
		return Resources.GetFormattedString("TaxonomyNavLineAndPosition", lineInfo.LinePosition, lineInfo.LinePosition);
	}
}
