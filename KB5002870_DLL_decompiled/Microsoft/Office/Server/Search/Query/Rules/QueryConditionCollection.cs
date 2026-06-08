using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType(typeof(CommonQueryCondition))]
[KnownType(typeof(CommonlyClickedPropertyCondition))]
[KnownType(typeof(KeywordCondition))]
[KnownType(typeof(PeopleNameCondition))]
[KnownType(typeof(RegularExpressionCondition))]
[KnownType(typeof(TaxonomyDictionaryCondition))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryConditionCollection : OrderedCollectionBase<QueryCondition>
{
	private const int MaxQueryConditionsInCollection = 16;

	private QueryRule parent;

	internal QueryRule Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
			using IEnumerator<QueryCondition> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				QueryCondition current = enumerator.Current;
				current.Parent = value;
			}
		}
	}

	public override bool IsReadOnly
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsReadOnly;
			}
			return false;
		}
	}

	internal QueryConditionCollection(QueryRule parent)
		: base(16)
	{
		this.parent = parent;
	}

	internal QueryConditionCollection Copy(QueryRule targetParent)
	{
		QueryConditionCollection queryConditionCollection = new QueryConditionCollection(targetParent);
		using IEnumerator<QueryCondition> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			QueryCondition current = enumerator.Current;
			queryConditionCollection.Add(current.Copy(targetParent));
		}
		return queryConditionCollection;
	}

	public RegularExpressionCondition CreateRegularExpressionCondition(string pattern, bool createdWithSimpleUI)
	{
		OnPreChange();
		RegularExpressionCondition regularExpressionCondition = new RegularExpressionCondition(parent, Guid.NewGuid(), pattern, createdWithSimpleUI);
		Add(regularExpressionCondition);
		return regularExpressionCondition;
	}

	public PeopleNameCondition CreatePeopleNameCondition(bool createdWithSimpleUI)
	{
		OnPreChange();
		PeopleNameCondition peopleNameCondition = new PeopleNameCondition(parent, Guid.NewGuid(), createdWithSimpleUI);
		Add(peopleNameCondition);
		return peopleNameCondition;
	}

	public CommonQueryCondition CreateCommonQueryCondition(Guid sourceId, bool createdWithSimpleUI)
	{
		OnPreChange();
		string sourceName = "";
		CommonQueryCondition commonQueryCondition = new CommonQueryCondition(parent, Guid.NewGuid(), sourceId, sourceName, createdWithSimpleUI);
		Add(commonQueryCondition);
		return commonQueryCondition;
	}

	public CommonlyClickedPropertyCondition CreateCommonlyClickedPropertyCondition(string propertyName, IEnumerable<string> propertyValues, bool createdWithSimpleUI)
	{
		OnPreChange();
		CommonlyClickedPropertyCondition commonlyClickedPropertyCondition = new CommonlyClickedPropertyCondition(parent, Guid.NewGuid(), propertyName, propertyValues, createdWithSimpleUI);
		Add(commonlyClickedPropertyCondition);
		return commonlyClickedPropertyCondition;
	}

	public KeywordCondition CreateKeywordCondition(IEnumerable<string> terms, bool createdWithSimpleUI)
	{
		OnPreChange();
		KeywordCondition keywordCondition = new KeywordCondition(parent, Guid.NewGuid(), terms, createdWithSimpleUI);
		Add(keywordCondition);
		return keywordCondition;
	}

	public TaxonomyDictionaryCondition CreateTaxonomyDictionaryCondition(string displayName, TermSet termSet, bool createdWithSimpleUI)
	{
		return CreateTaxonomyDictionaryConditionInternal(displayName, termSet, Guid.Empty, createdWithSimpleUI);
	}

	public TaxonomyDictionaryCondition CreateTaxonomyDictionaryCondition(string displayName, Term term, bool createdWithSimpleUI)
	{
		return CreateTaxonomyDictionaryConditionInternal(displayName, term.TermSet, term.Id, createdWithSimpleUI);
	}

	private TaxonomyDictionaryCondition CreateTaxonomyDictionaryConditionInternal(string displayName, TermSet termSet, Guid termId, bool createdWithSimpleUI)
	{
		OnPreChange();
		Guid id = termSet.TermStore.Id;
		Guid id2 = termSet.Id;
		Guid id3 = termSet.TermStore.Session.Context.ServiceContext.SiteSubscriptionId.Id;
		PartitionSettings partitionSettings = termSet.TermStore.SharedServiceProxy.ReadServiceApplicationSettings();
		if (partitionSettings == null)
		{
			throw new InvalidOperationException();
		}
		Guid termStoreId = partitionSettings.termStoreId;
		TaxonomyDictionaryCondition taxonomyDictionaryCondition = new TaxonomyDictionaryCondition(parent, Guid.NewGuid(), displayName, id, id2, termId, termStoreId, id3, createdWithSimpleUI);
		Add(taxonomyDictionaryCondition);
		return taxonomyDictionaryCondition;
	}

	protected override void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange(GetType().Name);
		}
	}

	protected override void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}
}
