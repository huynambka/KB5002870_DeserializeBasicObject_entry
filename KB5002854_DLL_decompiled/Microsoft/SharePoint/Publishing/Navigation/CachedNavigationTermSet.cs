using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

internal sealed class CachedNavigationTermSet : NavigationTermSet
{
	private readonly CachedNavigationTermSetData termSetData;

	public override Guid Id => termSetData.TermSetId;

	public override string TaxonomyName => termSetData.TaxonomyName;

	public override bool IsReadOnly => true;

	public override ReadOnlyCollection<NavigationTerm> Terms => base.View.GetTrimmedChildTerms(termSetData.TermDatas);

	internal override bool HasChildTerms => base.View.HasTrimmedChildTerms(termSetData.TermDatas);

	public override Guid TermStoreId => termSetData.TermStoreId;

	public override Guid TermGroupId => termSetData.TermGroupId;

	public override int Lcid => termSetData.Lcid;

	public override bool LoadedFromPersistedData => termSetData.LoadedFromPersistedData;

	public override bool IsNavigationTermSet
	{
		get
		{
			return termSetData.IsNavigationTermSet;
		}
		set
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	internal CachedNavigationTermSet(CachedNavigationTermSetData termSetData, NavigationTermSetView view)
		: base(HttpContextTermSet.GetFrozenViewWithCache(view, termSetData))
	{
		this.termSetData = termSetData;
	}

	public override NavigationTermSet GetWithNewView(NavigationTermSetView newView)
	{
		return new CachedNavigationTermSet(termSetData, newView);
	}

	protected override string GetCustomizableStringCustomValue(Enum propertyId)
	{
		return (CustomizablePropertyId)(object)propertyId switch
		{
			CustomizablePropertyId.CatalogTargetUrlForChildTerms => termSetData.CustomCatalogTargetUrlForChildTerms, 
			CustomizablePropertyId.TargetUrlForChildTerms => termSetData.CustomTargetUrlForChildTerms, 
			CustomizablePropertyId.Title => termSetData.CustomTitle, 
			_ => throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState")), 
		};
	}

	protected override void SetCustomizableStringCustomValue(Enum propertyId, string customValue)
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	internal override NavigationTermSetAttachedWeb GetAttachedWeb()
	{
		return termSetData.AttachedWeb;
	}

	internal override void SetAttachedWeb(NavigationTermSetAttachedWeb attachedWeb)
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	internal override ReadOnlyCollection<NavigationTermSetAttachedWeb> GetAttachedWebHistory()
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	public override TermSet GetTaxonomyTermSet()
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	internal override IEnumerable<NavigationTerm> EnumerateAllTerms()
	{
		NavigationTermSetView view = base.View;
		CachedNavigationTermData[] array = termSetData.TermDatasRecursive;
		int count = array.Length;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			CachedNavigationTermData termData = array[i];
			CachedNavigationTerm term = new CachedNavigationTerm(termData, view);
			if (view.IsVisibleInView(term))
			{
				yield return term;
			}
		}
	}

	internal override NavigationTerm GetTerm(Guid id)
	{
		if (termSetData.TermDatasDictionary.TryGetValue(id, out var value))
		{
			CachedNavigationTerm cachedNavigationTerm = new CachedNavigationTerm(value, base.View);
			if (base.View.IsVisibleInView(cachedNavigationTerm))
			{
				return cachedNavigationTerm;
			}
		}
		return null;
	}

	internal override int CalculateEstimatedSize()
	{
		return termSetData.CalculateEstimatedSize();
	}
}
