using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Translation;

internal class AutoCommitTermStore
{
	private const int AutoCommitThreshold = 50;

	internal TermStore TaxonomyTermStore { get; private set; }

	private HashSet<Guid> DirtyTermSets { get; set; }

	private HashSet<Guid> DirtyTerms { get; set; }

	internal AutoCommitTermStore(TermStore termStore)
	{
		CommonUtilities.ConfirmNotNull((object)termStore, "termStore");
		TaxonomyTermStore = termStore;
		DirtyTermSets = new HashSet<Guid>();
		DirtyTerms = new HashSet<Guid>();
	}

	internal void CommitAll()
	{
		if (DirtyTermSets.Count == 0 && DirtyTerms.Count == 0)
		{
			ULS.SendTraceTag(1677401u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "AutoCommitTermStore.CommitAll: No changes to commit to term store. (Id: {0})", TaxonomyTermStore.Id);
			return;
		}
		ULS.SendTraceTag(1677402u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "AutoCommitTermStore.CommitAll: Commiting changes to term store. (Id: {0})", TaxonomyTermStore.Id);
		TaxonomyTermStore.CommitAll();
		DirtyTermSets.Clear();
		DirtyTerms.Clear();
	}

	internal void MarkDirty(TranslatableTerm term)
	{
		DirtyTerms.Add(term.TaxonomyTerm.Id);
		AutoCommit();
	}

	internal void MarkDirty(TranslatableTermSet termSet)
	{
		DirtyTermSets.Add(termSet.TaxonomyTermSet.Id);
		AutoCommit();
	}

	private void AutoCommit()
	{
		if (checked(DirtyTermSets.Count + DirtyTerms.Count) >= 50)
		{
			CommitAll();
		}
	}
}
