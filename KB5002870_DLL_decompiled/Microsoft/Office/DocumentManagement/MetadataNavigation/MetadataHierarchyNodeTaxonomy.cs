using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class MetadataHierarchyNodeTaxonomy : MetadataHierarchyNode, IHierarchyData, ISPHierarchyData
{
	private const int MaxLookupIDsForInClause = 300;

	private Guid termId;

	private Guid sspId;

	private TaxonomySession taxSession;

	private TermStore termStore;

	private Term term;

	public override object UniqueNodeId => termId;

	public override string Name
	{
		get
		{
			if (string.IsNullOrEmpty(mylocalname))
			{
				mylocalname = TermObject.Name;
			}
			return mylocalname;
		}
	}

	private TaxonomySession TaxSession
	{
		get
		{
			if (taxSession == null)
			{
				taxSession = new TaxonomySession(SPContext.Current.Site);
			}
			return taxSession;
		}
	}

	private TermStore TermStore
	{
		get
		{
			if (termStore == null)
			{
				termStore = TaxSession.TermStores[sspId];
			}
			return termStore;
		}
	}

	private Term TermObject
	{
		get
		{
			if (term == null)
			{
				term = TermStore.GetTerm(termId);
			}
			return term;
		}
	}

	public override bool HasChildren => TermObject.TermsCount != 0;

	protected override string AdditionalQueryString => AppendChildQueryStringSegment(string.Format(CultureInfo.InvariantCulture, "TreeField={0}&TreeValue={1}", new object[2]
	{
		SPHttpUtility.UrlKeyValueEncode(myhierarchy.FieldTitle),
		SPHttpUtility.UrlKeyValueEncode(TermObject.Id.ToString())
	}));

	internal MetadataHierarchyNodeTaxonomy(Guid webId, Guid sspId, Term term, Guid listId, Guid fieldId, MetadataNavigationHierarchy hierarchy, Guid parentSettingsNodeId)
	{
		myhierarchy = hierarchy;
		mylocaltype = "TaxTermNode";
		mylocalwebId = webId;
		mylocallistId = listId;
		this.term = term;
		termId = term.Id;
		this.sspId = sspId;
		parentNode = null;
		mylocalfieldId = fieldId;
		mylocalsettingsnodeId = (base.IsBreakawayNode ? ((Guid)UniqueNodeId) : parentSettingsNodeId);
		mylocalpath = string.Concat("30:", mylocaltype, ":", mylocalwebId, ":", mylocallistId, ":", mylocalfieldId.ToString(), ":", termId.ToString(), ":", mylocalsettingsnodeId.ToString());
	}

	public override IHierarchyData GetParent()
	{
		throw new NotImplementedException();
	}

	private static string GetRecursiveTermIds(Guid termStoreId, Guid termSetId, Guid termId, bool fRecursive)
	{
		int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, termStoreId, termSetId, termId, fRecursive, 301);
		if (fRecursive && wssIdsOfTerm.Length > 300)
		{
			int[] array = wssIdsOfTerm;
			ULS.SendTraceTag(1714845542u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Disable recursive term clause: Too many descendent IDs for term. Termset[{0}]Term[{1}] Descendent ID count[{2}]", termSetId.ToString(), termId.ToString(), array.Length.ToString(CultureInfo.InvariantCulture));
			wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, termStoreId, termSetId, termId, includeDescendants: false, 500);
			MetadataNavigationContext.Current?.ForceTreeDescendentsOff();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < wssIdsOfTerm.Length; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(wssIdsOfTerm[i]);
		}
		return stringBuilder.ToString();
	}

	internal static string GetFilterValue(SPList list, Guid fieldId, Guid termId, bool fIncludeDescendants)
	{
		if (!(list.Fields[fieldId] is TaxonomyField taxonomyField))
		{
			return int.MaxValue.ToString(CultureInfo.InvariantCulture);
		}
		return GetRecursiveTermIds(taxonomyField.SspId, taxonomyField.TermSetId, termId, fIncludeDescendants);
	}

	internal static bool ResolveTreePathFromFilterValue(MetadataNavigationHierarchy hierarchy, string termId, SPList list, out string path, out bool fShowDescendantUi, out Guid termGuid)
	{
		fShowDescendantUi = false;
		path = "";
		termGuid = Guid.Empty;
		try
		{
			if (int.TryParse(termId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && !TaxonomyField.GetGuidOfWssId(list.ParentWeb.Site, Guid.Empty, result, out termId))
			{
				return false;
			}
			termGuid = new Guid(termId);
			if (!(hierarchy.TryGetFieldObject(list.ParentWeb, list.ID) is TaxonomyField taxonomyField))
			{
				return false;
			}
			TaxonomySession taxonomySession = new TaxonomySession(list.ParentWeb.Site);
			TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
			TermSet termSet = termStore.GetTermSet(taxonomyField.TermSetId);
			Term term = termSet.GetTerm(termGuid);
			TermCollection terms = term.Terms;
			fShowDescendantUi = terms != null && terms.Count != 0;
			path = taxonomyField.GetPathForTerm(term).Replace(';', '\b');
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943023412u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "UnexpectedError: TaxFilter[{0}][{1}] Found:[{2}][{3}][{4}] Error:[{5}]", hierarchy.FieldTitle, termId, path, termGuid, fShowDescendantUi ? "WithDesc" : "NoDesc", ex.ToString());
			return false;
		}
	}
}
