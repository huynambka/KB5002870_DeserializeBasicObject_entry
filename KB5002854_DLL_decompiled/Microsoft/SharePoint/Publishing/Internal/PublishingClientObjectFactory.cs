using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Publishing.Internal;

[ClientCallableObjectFactory(ServerTypeId = "C9A9C738-3BB7-475b-83F4-7EDBC963099E")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class PublishingClientObjectFactory : ClientCallableObjectFactory
{
	private static class ClassTag
	{
		internal const string PublishingWeb = "pw";

		internal const string EditableNavigationTermOrTermSet = "ne";

		internal const string CachedNavigationTermOrTermSet = "nc";

		internal const string NavigationTermSetView = "nv";

		internal const string PublishingPage = "pg";
	}

	private Dictionary<string, PublishingWeb> cachedWebsByObjectId = new Dictionary<string, PublishingWeb>();

	private Dictionary<string, PublishingPage> cachedPagesByObjectId = new Dictionary<string, PublishingPage>();

	private Dictionary<string, NavigationTermSetView> cachedViewsByCanonicalId = new Dictionary<string, NavigationTermSetView>(StringComparer.Ordinal);

	private static string PopUntilDelimiter(char delimiter, string objectIdSubstring, out string remainder)
	{
		int num = objectIdSubstring.IndexOf(delimiter);
		if (num < 0)
		{
			throw new ArgumentException(Resources.GetFormattedString("InvalidClientObjectFactoryID", objectIdSubstring));
		}
		string result = objectIdSubstring.Substring(0, num);
		remainder = objectIdSubstring.Substring(checked(num + 1));
		return result;
	}

	private PublishingWeb GetCachedPublishingWeb(string webObjectId)
	{
		if (!cachedWebsByObjectId.TryGetValue(webObjectId, out var value))
		{
			SPWeb val = null;
			object objectFromObjectIdentity = ClientServiceOperationContext.Current.GetObjectFromObjectIdentity(webObjectId);
			val = (SPWeb)((objectFromObjectIdentity is SPWeb) ? objectFromObjectIdentity : null);
			value = PublishingWeb.GetPublishingWeb(val);
			cachedWebsByObjectId.Add(webObjectId, value);
		}
		return value;
	}

	private PublishingPage GetCachedPublishingPage(string listItemObjectId)
	{
		if (!cachedPagesByObjectId.TryGetValue(listItemObjectId, out var value))
		{
			object objectFromObjectIdentity = ClientServiceOperationContext.Current.GetObjectFromObjectIdentity(listItemObjectId);
			SPListItem sourceListItem = (SPListItem)((objectFromObjectIdentity is SPListItem) ? objectFromObjectIdentity : null);
			value = PublishingPage.GetPublishingPage(sourceListItem);
			cachedPagesByObjectId.Add(listItemObjectId, value);
		}
		return value;
	}

	public override object GetObjectById(string objectId)
	{
		string remainder;
		switch (PopUntilDelimiter(':', objectId, out remainder))
		{
		case "pw":
			return GetCachedPublishingWeb(remainder);
		case "pg":
			return GetCachedPublishingPage(remainder);
		case "ne":
		{
			string remainder3;
			string text = PopUntilDelimiter(';', remainder, out remainder3);
			string identity = "FEC14C62-7C3B-481b-851B-C80D7802B224:" + text;
			TermSetItem termSetItem = (TermSetItem)ClientServiceOperationContext.Current.GetObjectFromObjectIdentity(identity);
			if (!cachedViewsByCanonicalId.TryGetValue(remainder3, out var value2))
			{
				value2 = NavigationTermSetView.DeserializeFromCsomId(remainder3);
				value2.Freeze();
				cachedViewsByCanonicalId.Add(remainder3, value2);
			}
			if (termSetItem is Term term2)
			{
				return NavigationTerm.GetAsResolvedByView(term2, value2);
			}
			return NavigationTermSet.GetAsResolvedByView((TermSet)termSetItem, value2);
		}
		case "nc":
		{
			string remainder2;
			string @base = PopUntilDelimiter(';', remainder, out remainder2);
			if (!cachedViewsByCanonicalId.TryGetValue(remainder2, out var value))
			{
				value = NavigationTermSetView.DeserializeFromCsomId(remainder2);
				value.Freeze();
				cachedViewsByCanonicalId.Add(remainder2, value);
			}
			CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(SPContext.Current.Site, value.WebId);
			NavigationTermSet termSetForWeb = TaxonomyNavigation.GetTermSetForWeb(cachedAreaLookup, value.SiteMapProviderName, includeInheritedSettings: false, errorsAsExceptions: true);
			Guid[] array = TaxonomyClientObjectFactory.DecodeBase64Guids(@base);
			Guid guid = array[0];
			Guid guid2 = array[1];
			if (termSetForWeb.TermStoreId != guid || termSetForWeb.Id != guid2)
			{
				throw new InvalidOperationException(Resources.GetString("TaxonomyNavTermSetNotFoundTerse"));
			}
			termSetForWeb = termSetForWeb.GetWithNewView(value);
			if (array.Length == 2)
			{
				return termSetForWeb;
			}
			if (array.Length == 3)
			{
				Guid id = array[2];
				NavigationTerm term = termSetForWeb.GetTerm(id);
				if (term == null)
				{
					throw new InvalidOperationException(Resources.GetString("TaxonomyNavTermNotFoundTerse"));
				}
				return term;
			}
			throw new ArgumentException(Resources.GetFormattedString("InvalidClientObjectFactoryID", objectId));
		}
		case "nv":
			return NavigationTermSetView.DeserializeFromCsomId(remainder);
		default:
			throw new ArgumentException(Resources.GetFormattedString("InvalidClientObjectFactoryID", objectId));
		}
	}

	internal static string GetCanonicalId(PublishingWeb web)
	{
		return "pw" + ':' + ClientServiceOperationContext.Current.GetObjectIdentity(web.Web);
	}

	internal static string GetCanonicalId(PublishingPage page)
	{
		return "pg" + ':' + ClientServiceOperationContext.Current.GetObjectIdentity(page.ListItem);
	}

	internal static string GetCanonicalId(NavigationTerm term)
	{
		NavigationTermSet termSet = term.TermSet;
		string text = term.View.SerializeToCsomId();
		if (!term.IsReadOnly)
		{
			string canoncialIdForTerm = TaxonomyClientObjectFactory.GetCanoncialIdForTerm(termSet.TermStoreId, termSet.TermGroupId, termSet.Id, term.Id);
			return "ne:" + canoncialIdForTerm + ";" + text;
		}
		string text2 = TaxonomyClientObjectFactory.EncodeBase64Guids(termSet.TermStoreId, termSet.Id, term.Id);
		return "nc:" + text2 + ";" + text;
	}

	internal static string GetCanonicalId(NavigationTermSet termSet)
	{
		string text = termSet.View.SerializeToCsomId();
		if (!termSet.IsReadOnly)
		{
			string canonicalIdForTermSet = TaxonomyClientObjectFactory.GetCanonicalIdForTermSet(termSet.TermStoreId, termSet.TermGroupId, termSet.Id);
			return "ne:" + canonicalIdForTermSet + ";" + text;
		}
		string text2 = TaxonomyClientObjectFactory.EncodeBase64Guids(termSet.TermStoreId, termSet.Id);
		return "nc:" + text2 + ";" + text;
	}

	internal static string GetCanonicalId(NavigationTermSetView view)
	{
		return "nv:" + view.SerializeToCsomId();
	}
}
