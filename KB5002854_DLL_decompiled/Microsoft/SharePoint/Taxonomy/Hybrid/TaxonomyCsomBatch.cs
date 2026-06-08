using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class TaxonomyCsomBatch
{
	private readonly HashSet<Group> groups;

	private readonly HashSet<TermSet> termSets;

	private readonly HashSet<Term> termMemberships;

	private readonly HashSet<Term> sourceTerms;

	private readonly HashSet<Term> pinnedRootTerms;

	private readonly HashSet<Term> pinnedTerms;

	private readonly HashSet<Tuple<Guid, Guid>> deprecatedTerms;

	private readonly HashSet<Tuple<Guid, Guid>> sourceTermMemberships;

	internal IEnumerable<Group> Groups => groups.AsEnumerable();

	internal IEnumerable<TermSet> TermSets => termSets.AsEnumerable();

	internal IEnumerable<Term> TermMemberships => termMemberships.AsEnumerable();

	internal IEnumerable<Term> SourceTerms => sourceTerms.AsEnumerable();

	internal IEnumerable<Term> PinnedRootTerms => pinnedRootTerms.AsEnumerable();

	internal IEnumerable<Term> PinnedTerms => pinnedTerms.AsEnumerable();

	internal IEnumerable<Tuple<Guid, Guid>> DeprecatedTerms => deprecatedTerms.AsEnumerable();

	internal IEnumerable<Tuple<Guid, Guid>> SourceTermMemberships => sourceTermMemberships.AsEnumerable();

	internal TaxonomyCsomBatch()
	{
		groups = new HashSet<Group>();
		termSets = new HashSet<TermSet>();
		termMemberships = new HashSet<Term>();
		sourceTerms = new HashSet<Term>();
		pinnedRootTerms = new HashSet<Term>();
		pinnedTerms = new HashSet<Term>();
		deprecatedTerms = new HashSet<Tuple<Guid, Guid>>();
		sourceTermMemberships = new HashSet<Tuple<Guid, Guid>>();
	}

	internal void AddGroup(Group group)
	{
		groups.Add(group);
	}

	internal void AddTermSet(TermSet termSet)
	{
		termSets.Add(termSet);
	}

	internal void AddTermMembership(Term membership)
	{
		termMemberships.Add(membership);
	}

	internal void AddSourceTerm(Term term)
	{
		sourceTerms.Add(term);
	}

	internal void AddPinnedRootTerm(Term term)
	{
		pinnedRootTerms.Add(term);
	}

	internal void AddPinnedTerm(Term term)
	{
		pinnedTerms.Add(term);
	}

	internal void AddDeprecatedTerm(Tuple<Guid, Guid> uniqueKey)
	{
		deprecatedTerms.Add(uniqueKey);
	}

	internal void AddSourceTermMembership(Tuple<Guid, Guid> uniqueKey)
	{
		sourceTermMemberships.Add(uniqueKey);
	}

	internal void CleanUp()
	{
		groups.Clear();
		termSets.Clear();
		sourceTerms.Clear();
		pinnedRootTerms.Clear();
		pinnedTerms.Clear();
		deprecatedTerms.Clear();
		termMemberships.Clear();
		sourceTermMemberships.Clear();
	}
}
