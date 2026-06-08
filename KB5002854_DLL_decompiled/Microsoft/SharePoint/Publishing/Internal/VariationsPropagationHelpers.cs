using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class VariationsPropagationHelpers
{
	internal static void FixupNavigationPropertiesForVariation(NavigationTerm sourceTerm, NavigationTerm targetTerm, PublishingWeb sourceArea, PublishingWeb targetArea, Dictionary<string, string> previousResults)
	{
		CommonUtilities.ConfirmNotNull(sourceTerm, "sourceTerm");
		CommonUtilities.ConfirmNotNull(targetTerm, "targetTerm");
		CommonUtilities.ConfirmNotNull(sourceArea, "sourceArea");
		CommonUtilities.ConfirmNotNull(targetArea, "targetArea");
		CommonUtilities.ConfirmNotNull(previousResults, "previousResults");
		if (!sourceArea.IsInVariationSourceHierarchy || !targetArea.IsInVariationHierarchy || targetArea.IsInVariationSourceHierarchy || targetTerm.IsReadOnly)
		{
			return;
		}
		NavigationTermSet termSet = sourceTerm.TermSet;
		NavigationTermSet termSet2 = targetTerm.TermSet;
		TermSet taxonomyTermSet = termSet2.GetTaxonomyTermSet();
		if (taxonomyTermSet == null)
		{
			return;
		}
		termSet2.CatalogTargetUrlForChildTerms.CustomValue = FixupNavigationUrlForVariation(termSet.View, termSet2.View, sourceArea, targetArea, termSet2.CatalogTargetUrlForChildTerms.CustomValue, previousResults);
		termSet2.TargetUrlForChildTerms.CustomValue = FixupNavigationUrlForVariation(termSet.View, termSet2.View, sourceArea, targetArea, termSet2.TargetUrlForChildTerms.CustomValue, previousResults);
		taxonomyTermSet.TermStore.CommitAll();
		Term taxonomyTerm = targetTerm.GetTaxonomyTerm();
		if (taxonomyTerm != null)
		{
			targetTerm.AssociatedFolderUrl = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.AssociatedFolderUrl, previousResults);
			if (targetTerm.LinkType == NavigationLinkType.SimpleLink)
			{
				targetTerm.SimpleLinkUrl = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.SimpleLinkUrl, previousResults);
			}
			else if (targetTerm.LinkType == NavigationLinkType.FriendlyUrl)
			{
				targetTerm.CatalogTargetUrl.CustomValue = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.CatalogTargetUrl.CustomValue, previousResults);
				targetTerm.CatalogTargetUrlForChildTerms.CustomValue = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.CatalogTargetUrlForChildTerms.CustomValue, previousResults);
				targetTerm.TargetUrl.CustomValue = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.TargetUrl.CustomValue, previousResults);
				targetTerm.TargetUrlForChildTerms.CustomValue = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.TargetUrlForChildTerms.CustomValue, previousResults);
				targetTerm.CategoryImageUrl = FixupNavigationUrlForVariation(sourceTerm.View, targetTerm.View, sourceArea, targetArea, targetTerm.CategoryImageUrl, previousResults);
				targetTerm.DisambiguateFriendlyUrlSegment();
			}
			taxonomyTerm.TermStore.CommitAll();
		}
	}

	internal static string FixupNavigationUrlForVariation(NavigationTermSetView sourceView, NavigationTermSetView targetView, PublishingWeb sourceArea, PublishingWeb targetArea, string url, Dictionary<string, string> previousResults)
	{
		CommonUtilities.ConfirmNotNull(sourceView, "sourceView");
		CommonUtilities.ConfirmNotNull(targetView, "targetView");
		CommonUtilities.ConfirmNotNull(sourceArea, "sourceArea");
		CommonUtilities.ConfirmNotNull(targetArea, "targetArea");
		CommonUtilities.ConfirmNotNull(previousResults, "previousResults");
		if (string.IsNullOrWhiteSpace(url) || !HttpUrlBuilder.TryCreate(url, out var builder))
		{
			return url;
		}
		if (previousResults.TryGetValue(url, out var value))
		{
			return value;
		}
		value = url;
		HttpUrlBuilder resolvedUrl = targetView.GetResolvedUrl(url, null, null);
		SPListItem val = CommonUtilities.TryGetItemFromUrl(targetArea.Web, resolvedUrl.ToString(), null);
		if (val == null)
		{
			HttpUrlBuilder resolvedUrl2 = sourceView.GetResolvedUrl(url, null, null);
			if (TryGetResolvedVariationUrl(sourceArea, resolvedUrl2, targetArea.Label, out var resolvedTargetUrl))
			{
				resolvedTargetUrl.Query.AsString = builder.Query.AsString;
				resolvedTargetUrl.TryChangeRelativityTo(builder.Relativity, targetArea.Web);
				resolvedTargetUrl.RemoveExtraSlashes();
				value = resolvedTargetUrl.ToString();
			}
		}
		previousResults.Add(url, value);
		return value;
	}

	internal static bool TryGetResolvedVariationUrl(PublishingWeb sourceArea, HttpUrlBuilder resolvedSourceUrl, VariationLabel label, out HttpUrlBuilder resolvedTargetUrl)
	{
		resolvedTargetUrl = null;
		if (!resolvedSourceUrl.TryChangeRelativityTo(HttpUrlRelativity.ServerRelative, sourceArea.Web))
		{
			return false;
		}
		string[] fields = new string[1] { "PublishingVariationGroupID" };
		resolvedSourceUrl.Query.AsString = string.Empty;
		SPListItem val = CommonUtilities.TryGetItemFromUrl(sourceArea.Web, resolvedSourceUrl.ToString(), fields);
		if (val == null)
		{
			return false;
		}
		string textFieldValue = CommonUtilities.GetTextFieldValue(val, FieldId.VariationGroupId);
		if (string.IsNullOrEmpty(textFieldValue))
		{
			return false;
		}
		SPListItem relationshipListEntryWithGroupIdAndVariationLabel = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndVariationLabel(RelationshipListUtility.GetRelationshipList(sourceArea.Web.Site.RootWeb), textFieldValue, label);
		if (relationshipListEntryWithGroupIdAndVariationLabel == null || RelationshipListUtility.GetDeletedProperty(relationshipListEntryWithGroupIdAndVariationLabel))
		{
			return false;
		}
		string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(relationshipListEntryWithGroupIdAndVariationLabel);
		if (string.IsNullOrEmpty(objectUrlInServerRelativeForm))
		{
			return false;
		}
		resolvedTargetUrl = new HttpUrlBuilder(objectUrlInServerRelativeForm);
		return true;
	}

	internal static bool TryGetVariationCachedArea(SPSite site, ICachedArea cachedArea, VariationLabel label, out ICachedArea variation)
	{
		variation = null;
		SPListItem relationshipListEntryWithGroupIdAndVariationLabel = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndVariationLabel(RelationshipListUtility.GetRelationshipList(site.RootWeb), cachedArea.VariationGroupId, label);
		if (relationshipListEntryWithGroupIdAndVariationLabel != null)
		{
			string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(relationshipListEntryWithGroupIdAndVariationLabel);
			if (!string.IsNullOrEmpty(objectUrlInServerRelativeForm))
			{
				ICacheManager manager = CacheManagerFactory.GetManager(site);
				variation = manager.ObjectFactory.CreateWebFromUrl(objectUrlInServerRelativeForm);
			}
		}
		return variation != null;
	}

	internal static bool TryGetTargetNavigationTermSetAndWebId(Guid termId, CachedAreaLookupBase sourceLookup, Guid sourceTermSetId, CachedAreaLookupBase targetLookup, out Guid targetTermSetId, out Guid targetWebId)
	{
		targetTermSetId = Guid.Empty;
		targetWebId = Guid.Empty;
		TryGetTaxonomyProviderName(sourceLookup, sourceTermSetId, out var providerName);
		TaxonomySiteMapProviderSettings taxonomySiteMapProviderSettings = null;
		WebNavigationSettings webNavigationSettings = TaxonomyNavigation.GetWebNavigationSettings(targetLookup);
		foreach (TaxonomySiteMapProviderSettings item in EnumerateEnabledTaxonomySettings(webNavigationSettings))
		{
			if (item.Name.Equals(providerName, StringComparison.OrdinalIgnoreCase))
			{
				if (TryGetNavigationTermSetAndWebId(item, termId, targetLookup, ref targetTermSetId, ref targetWebId, requireTermExists: true))
				{
					return true;
				}
				taxonomySiteMapProviderSettings = item;
				break;
			}
		}
		foreach (TaxonomySiteMapProviderSettings item2 in EnumerateEnabledTaxonomySettings(webNavigationSettings))
		{
			if (!item2.Name.Equals(providerName, StringComparison.OrdinalIgnoreCase) && TryGetNavigationTermSetAndWebId(item2, termId, targetLookup, ref targetTermSetId, ref targetWebId, requireTermExists: true))
			{
				return true;
			}
		}
		if (taxonomySiteMapProviderSettings != null)
		{
			return TryGetNavigationTermSetAndWebId(taxonomySiteMapProviderSettings, termId, targetLookup, ref targetTermSetId, ref targetWebId, requireTermExists: false);
		}
		return false;
	}

	private static bool TryGetNavigationTermSetAndWebId(TaxonomySiteMapProviderSettings taxonomySettings, Guid termId, CachedAreaLookupBase lookup, ref Guid termSetId, ref Guid webId, bool requireTermExists)
	{
		TaxonomySiteMapProviderSettings taxonomySiteMapProviderSettings = taxonomySettings;
		CachedAreaLookupBase cachedAreaWithSettings = lookup;
		if (taxonomySettings.UseParentSiteMap)
		{
			taxonomySiteMapProviderSettings = TaxonomyNavigation.GetEffectiveProviderSettings<TaxonomySiteMapProviderSettings>(lookup, taxonomySettings.Name, includeInheritedSettings: true, out cachedAreaWithSettings);
			if (taxonomySiteMapProviderSettings == null || cachedAreaWithSettings == null)
			{
				return false;
			}
		}
		NavigationTermSet termSetForWeb = TaxonomyNavigation.GetTermSetForWeb(cachedAreaWithSettings, taxonomySiteMapProviderSettings.Name, includeInheritedSettings: false, errorsAsExceptions: false);
		if (termSetForWeb != null && (!requireTermExists || termSetForWeb.GetTerm(termId) != null))
		{
			termSetId = termSetForWeb.Id;
			webId = cachedAreaWithSettings.GetWebId().Value;
			return true;
		}
		return false;
	}

	private static bool TryGetTaxonomyProviderName(CachedAreaLookupBase lookup, Guid termSetId, out string providerName)
	{
		providerName = null;
		WebNavigationSettings webNavigationSettings = TaxonomyNavigation.GetWebNavigationSettings(lookup);
		foreach (TaxonomySiteMapProviderSettings item in EnumerateEnabledTaxonomySettings(webNavigationSettings))
		{
			if (item.TermSetId == termSetId)
			{
				providerName = item.Name;
				return true;
			}
		}
		return false;
	}

	internal static IEnumerable<TaxonomySiteMapProviderSettings> EnumerateEnabledTaxonomySettings(WebNavigationSettings navigationSettings)
	{
		if (navigationSettings == null || navigationSettings.LoadError != null)
		{
			yield break;
		}
		foreach (SiteMapProviderSettingsBase providerSettings in navigationSettings.SiteMapProviderSettingsList)
		{
			if (providerSettings is TaxonomySiteMapProviderSettings { Disabled: false } taxonomySettings)
			{
				yield return taxonomySettings;
			}
		}
	}

	internal static void RemoveCommonTermSets(Dictionary<string, NavigationTermSet> sourceTermSets, Dictionary<string, NavigationTermSet> targetTermSets)
	{
		if (sourceTermSets == null || sourceTermSets.Count == 0 || targetTermSets == null || targetTermSets.Count == 0)
		{
			return;
		}
		Dictionary<Tuple<Guid, Guid>, List<string>> termSetIdProviderTable = GetTermSetIdProviderTable(sourceTermSets);
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (KeyValuePair<string, NavigationTermSet> targetTermSet in targetTermSets)
		{
			Tuple<Guid, Guid> key = Tuple.Create(targetTermSet.Value.TermStoreId, targetTermSet.Value.Id);
			if (!termSetIdProviderTable.TryGetValue(key, out var value))
			{
				continue;
			}
			hashSet2.Add(targetTermSet.Key);
			foreach (string item in value)
			{
				hashSet.Add(item);
			}
		}
		foreach (string item2 in hashSet)
		{
			sourceTermSets.Remove(item2);
		}
		foreach (string item3 in hashSet2)
		{
			targetTermSets.Remove(item3);
		}
	}

	internal static Dictionary<Tuple<Guid, Guid>, List<string>> GetTermSetIdProviderTable(Dictionary<string, NavigationTermSet> providerTermSetTable)
	{
		Dictionary<Tuple<Guid, Guid>, List<string>> dictionary = new Dictionary<Tuple<Guid, Guid>, List<string>>();
		foreach (KeyValuePair<string, NavigationTermSet> item in providerTermSetTable)
		{
			Tuple<Guid, Guid> key = Tuple.Create(item.Value.TermStoreId, item.Value.Id);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<string>();
			}
			value.Add(item.Key);
			dictionary[key] = value;
		}
		return dictionary;
	}

	internal static Term ReuseNavigationTerm(Term sourceTerm, TermSetItem parent, Action<VariationCreateUpdateError.Type> onError = null)
	{
		CommonUtilities.ConfirmNotNull(sourceTerm, "sourceTerm");
		CommonUtilities.ConfirmNotNull(parent, "parent");
		Term term = null;
		ULS.SendTraceTag(2396486u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ReuseNavigationTerm: Propagating term {0} ({1}) under parent {2} ({3}).", sourceTerm.Name, sourceTerm.Id, parent.Name, parent.Id);
		if (AreDefaultLabelsUniqueInParent(parent, sourceTerm))
		{
			if (sourceTerm.IsPinned)
			{
				term = parent.ReuseTermWithPinning(sourceTerm);
			}
			else
			{
				term = parent.ReuseTerm(sourceTerm, reuseBranch: false);
				if (term != null)
				{
					term.CustomSortOrder = sourceTerm.CustomSortOrder;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(2396487u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ReuseNavigationTerm: Term {0} ({1}) could not be propagated to parent {2} ({3}) due to naming conflict.", sourceTerm.Name, sourceTerm.Id, parent.Name, parent.Id);
			onError?.Invoke(VariationCreateUpdateError.Type.PageSpawnTermPropagationNamingConflict);
		}
		return term;
	}

	internal static bool AreDefaultLabelsUniqueInParent(TermSetItem parent, Term term)
	{
		CommonUtilities.ConfirmNotNull(parent, "parent");
		CommonUtilities.ConfirmNotNull(term, "term");
		if (parent.Terms.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<int, string> defaultLabel in term.SharedTerm.DefaultLabels)
		{
			List<string> siblingNames = parent.Terms[0].GetSiblingNames(defaultLabel.Key);
			foreach (string item in siblingNames)
			{
				if (item.Equals(defaultLabel.Value, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
		}
		return true;
	}
}
