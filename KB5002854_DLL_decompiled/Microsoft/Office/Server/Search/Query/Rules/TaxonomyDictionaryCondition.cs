using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TaxonomyDictionaryCondition : QueryCondition
{
	internal const string AllTenantsSiteSubscriptionId = "CC456EFE-EAF1-4427-9C80-A83F6CC80971";

	[DataMember]
	private string displayName;

	public static int MaxDisplayNameLength => 256;

	public string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidDisplayName(value);
			if (displayName != value)
			{
				displayName = value;
				OnAfterChange();
			}
		}
	}

	[DataMember]
	public Guid TermStoreId { get; private set; }

	[DataMember]
	public Guid TermSetId { get; private set; }

	[DataMember]
	public Guid TermId { get; private set; }

	[DataMember]
	internal Guid ServiceTermStoreId { get; private set; }

	[DataMember]
	internal Guid SiteSubscriptionId { get; private set; }

	[DataMember]
	internal int DictionaryId { get; private set; }

	[DataMember]
	public int CompiledTermsCount { get; internal set; }

	internal override QueryConditionType Type => QueryConditionType.TaxonomyDictionary;

	public override IEnumerable<BoundVariableDefinition> BoundVariables
	{
		get
		{
			yield return new BoundVariableDefinition
			{
				Name = "subjectTerms",
				Type = ((base.SubjectTermsOrigin == BoundVariableOrigin.MatchedTerms) ? BoundVariableType.TaxonomyTerm : BoundVariableType.String),
				Origin = base.SubjectTermsOrigin
			};
			if (base.SubjectTermsOrigin == BoundVariableOrigin.MatchedTerms)
			{
				yield return new BoundVariableDefinition
				{
					Name = "actionTerms",
					Type = BoundVariableType.String,
					Origin = BoundVariableOrigin.Remainder
				};
			}
			else if (base.SubjectTermsOrigin == BoundVariableOrigin.Remainder)
			{
				yield return new BoundVariableDefinition
				{
					Name = "actionTerms",
					Type = BoundVariableType.TaxonomyTerm,
					Origin = BoundVariableOrigin.MatchedTerms
				};
			}
		}
	}

	internal TaxonomyDictionaryCondition(QueryRule parent, Guid id, string displayName, Guid termStoreId, Guid termSetId, Guid termId, Guid serviceTermStoreId, Guid siteSubscriptionId, bool createdWithSimpleUI)
		: this(parent, id, displayName, termStoreId, termSetId, termId, serviceTermStoreId, siteSubscriptionId, -1, createdWithSimpleUI)
	{
	}

	internal TaxonomyDictionaryCondition(QueryRule parent, Guid id, string displayName, Guid termStoreId, Guid termSetId, Guid termId, Guid serviceTermStoreId, Guid siteSubscriptionId, int dictionaryId, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.MatchedTerms, createdWithSimpleUI)
	{
		DisplayName = displayName;
		TermStoreId = termStoreId;
		TermSetId = termSetId;
		TermId = termId;
		DictionaryId = dictionaryId;
		ServiceTermStoreId = serviceTermStoreId;
		SiteSubscriptionId = siteSubscriptionId;
	}

	internal TaxonomyDictionaryCondition(TaxonomyDictionaryCondition source, QueryRule targetParent)
		: base(source, targetParent)
	{
		DisplayName = source.DisplayName;
		TermStoreId = source.TermStoreId;
		TermSetId = source.TermSetId;
		TermId = source.TermId;
		DictionaryId = source.DictionaryId;
		ServiceTermStoreId = source.ServiceTermStoreId;
		SiteSubscriptionId = source.SiteSubscriptionId;
		CompiledTermsCount = source.CompiledTermsCount;
	}

	internal override QueryCondition Copy(QueryRule targetParent)
	{
		return new TaxonomyDictionaryCondition(this, targetParent);
	}

	public override void Accept(IQueryConditionVisitor visitor)
	{
		visitor.Visit(this);
	}

	protected override void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		if (subjectTermsOrigin != BoundVariableOrigin.FullQuery && subjectTermsOrigin != BoundVariableOrigin.MatchedTerms && subjectTermsOrigin != BoundVariableOrigin.Remainder)
		{
			throw new ArgumentOutOfRangeException("SubjectTermsOrigin");
		}
	}

	protected override void ThrowIfInvalidMatchingOptions(MatchingOptions matchingOptions)
	{
		if ((matchingOptions & ~(MatchingOptions.FullQuery | MatchingOptions.ProperPrefix | MatchingOptions.ProperSuffix)) != 0)
		{
			throw new ArgumentOutOfRangeException("MatchingOptions");
		}
	}

	private static void ThrowIfInvalidDisplayName(string displayName)
	{
		DataVerification.ThrowIfInvalidString(displayName, "DisplayName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, MaxDisplayNameLength);
	}

	internal override void RemapIdsForImport()
	{
		base.RemapIdsForImport();
		DictionaryId = -1;
	}
}
