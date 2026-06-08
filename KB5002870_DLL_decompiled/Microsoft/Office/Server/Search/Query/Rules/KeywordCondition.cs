using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class KeywordCondition : QueryCondition
{
	internal const int MaxResourceStringName = 64;

	[DataMember]
	private string resourceStringName;

	public static int MaxTermLength => 100;

	[DataMember]
	internal int LCID { get; private set; }

	internal string ResourceStringName
	{
		get
		{
			return resourceStringName;
		}
		set
		{
			resourceStringName = value;
			if (resourceStringName == null)
			{
				return;
			}
			TermsCollection.Clear();
			foreach (CultureInfo installedCulture in InstalledCultures)
			{
				string stringByStringIdWithCultureInfo = StringResourceManager.GetStringByStringIdWithCultureInfo(resourceStringName, installedCulture);
				if (string.IsNullOrEmpty(stringByStringIdWithCultureInfo))
				{
					continue;
				}
				string[] array = stringByStringIdWithCultureInfo.Split(';');
				foreach (string term in array)
				{
					string text = NormalizeTerm(term, installedCulture);
					if (!string.IsNullOrEmpty(text))
					{
						TermsCollection.Add(text);
					}
				}
			}
		}
	}

	[DataMember]
	private SortedSet<string> TermsCollection { get; set; }

	public IEnumerable<string> Terms
	{
		get
		{
			return TermsCollection;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			OnPreChange();
			CultureInfo culture = Culture;
			SortedSet<string> sortedSet = new SortedSet<string>();
			foreach (string item in value)
			{
				string text = NormalizeTerm(item, culture);
				if (!string.IsNullOrEmpty(text))
				{
					sortedSet.Add(text);
				}
			}
			ThrowIfInvalidTerms(sortedSet);
			resourceStringName = null;
			if (value != TermsCollection)
			{
				TermsCollection = sortedSet;
				OnAfterChange();
			}
		}
	}

	public CultureInfo Culture
	{
		get
		{
			return new CultureInfo(LCID);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			OnPreChange();
			if (LCID != value.LCID)
			{
				LCID = value.LCID;
				OnAfterChange();
			}
		}
	}

	internal override QueryConditionType Type => QueryConditionType.Keyword;

	public override IEnumerable<BoundVariableDefinition> BoundVariables
	{
		get
		{
			yield return new BoundVariableDefinition
			{
				Name = "subjectTerms",
				Type = BoundVariableType.String,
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
					Type = BoundVariableType.String,
					Origin = BoundVariableOrigin.MatchedTerms
				};
			}
		}
	}

	private static IEnumerable<CultureInfo> InstalledCultures
	{
		get
		{
			SPLanguageCollection lc = SPLanguageSettings.GetGlobalInstalledLanguages(15);
			foreach (SPLanguage item in (SPBaseCollection)lc)
			{
				SPLanguage lang = item;
				yield return new CultureInfo(lang.LCID);
			}
		}
	}

	internal KeywordCondition(QueryRule parent, Guid id, IEnumerable<string> terms, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.MatchedTerms, createdWithSimpleUI)
	{
		LCID = 127;
		Terms = terms;
	}

	internal KeywordCondition(QueryRule parent, Guid id, int lcid, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.MatchedTerms, createdWithSimpleUI)
	{
		LCID = lcid;
		TermsCollection = new SortedSet<string>();
	}

	internal KeywordCondition(KeywordCondition source, QueryRule targetParent)
		: base(source, targetParent)
	{
		LCID = source.LCID;
		resourceStringName = source.resourceStringName;
		TermsCollection = new SortedSet<string>(source.TermsCollection);
	}

	internal override QueryCondition Copy(QueryRule targetParent)
	{
		return new KeywordCondition(this, targetParent);
	}

	public override void Accept(IQueryConditionVisitor visitor)
	{
		visitor.Visit(this);
	}

	internal void AddTermInternal(string term)
	{
		ThrowIfInvalidTerm(term);
		TermsCollection.Add(term);
	}

	protected override void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		if (subjectTermsOrigin != BoundVariableOrigin.FullQuery && subjectTermsOrigin != BoundVariableOrigin.MatchedTerms && subjectTermsOrigin != BoundVariableOrigin.Remainder)
		{
			throw new ArgumentOutOfRangeException("subjectTermsOrigin");
		}
	}

	protected override void ThrowIfInvalidMatchingOptions(MatchingOptions matchingOptions)
	{
		if ((matchingOptions & ~(MatchingOptions.FullQuery | MatchingOptions.ProperPrefix | MatchingOptions.ProperSuffix)) != 0)
		{
			throw new ArgumentOutOfRangeException("matchingOptions");
		}
	}

	private static void ThrowIfInvalidTerm(string term)
	{
		DataVerification.ThrowIfInvalidString(term, "Term", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, MaxTermLength);
	}

	private static void ThrowIfInvalidTerms(SortedSet<string> terms)
	{
		if (terms == null)
		{
			throw new ArgumentNullException("Terms");
		}
		if (terms.Count == 0)
		{
			throw new ArgumentOutOfRangeException("Terms");
		}
		foreach (string term in terms)
		{
			ThrowIfInvalidTerm(term);
		}
	}

	private static string NormalizeTerm(string term, CultureInfo ci)
	{
		if (string.IsNullOrEmpty(term))
		{
			return term;
		}
		return term.Trim().ToLower(ci);
	}
}
