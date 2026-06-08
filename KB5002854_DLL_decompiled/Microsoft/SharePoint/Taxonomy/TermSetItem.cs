using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "A99E4A8F-010B-4e56-9B29-B7BD6EC51263", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TermSetItem : TaxonomyItem
{
	private static Regex badHashTagCharacters = new Regex("[\\u0000-\\u0022\\u0024-\\u002F\\u003A-\\u0040\\u005B-\\u0060\\u007B-\\u007F]", RegexOptions.Compiled);

	public virtual Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string> CustomProperties
	{
		get
		{
			EnsureValidItem();
			return new Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string>(SharedTermSetItem.CustomProperties);
		}
	}

	[ClientCallable(Name = "CustomProperties", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Dictionary<string, string> CustomPropertiesCsom
	{
		get
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(CustomProperties.Count);
			foreach (KeyValuePair<string, string> customProperty in CustomProperties)
			{
				dictionary[customProperty.Key] = customProperty.Value;
			}
			return dictionary;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract bool IsAvailableForTagging { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string Owner { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract TermCollection Terms { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string CustomSortOrder { get; set; }

	internal override SPAcl<TaxonomyRights> Acl
	{
		get
		{
			SharedGroup sharedGroup = base.TermStore.ObjectManager.GetGroup(SharedTermSet.GroupId);
			return sharedGroup.Acl;
		}
	}

	internal override Group ParentGroup
	{
		get
		{
			SharedGroup sharedGroup = base.TermStore.ObjectManager.GetGroup(SharedTermSet.GroupId);
			return Group.CreateGroup(sharedGroup, base.TermStore);
		}
	}

	internal SharedTermSetItem SharedTermSetItem => base.SharedItem as SharedTermSetItem;

	internal abstract SharedTermSet SharedTermSet { get; }

	internal abstract List<int> ChildTermIdList { get; }

	internal TermSetItem(SharedTermSetItem sharedTermSetItem, TermStore termStore)
		: base(sharedTermSetItem, termStore)
	{
	}

	internal TermSetItem()
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term CreateTerm(string name, int lcid, Guid newTermId)
	{
		ULS.SendTraceTag(845510967u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSetItem.CreateTerm(string, int, string)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		if (this is Term)
		{
			((Term)this).EnsureNotPinned();
		}
		if (!SharedTermSet.IsOpen)
		{
			Guid groupId = Guid.Empty;
			if (this is Term)
			{
				groupId = (this as Term).TermSet.Group.Id;
			}
			else if (this is TermSet)
			{
				groupId = (this as TermSet).Group.Id;
			}
			TaxonomyRights effectiveRights = base.TermStore.GetEffectiveRights(Acl, groupId);
			Security.CheckPermissions(TaxonomyRights.EditTerm, effectiveRights, base.TermStore, ParentGroup, GetAssociatedTermSet());
		}
		if (SharedTermSet.Type == TermSetType.Keyword || SharedTermSet.IsHashTagsTermSet)
		{
			if (this is Term)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorHierarchyNotAllowedInKeywordTermSet"));
			}
			lcid = base.TermStore.DefaultLanguage;
		}
		name = TaxonomyItem.NormalizeName(name);
		ValidateName(name, "name");
		name = name.Trim();
		base.TermStore.ValidateLanguage(lcid);
		SharedTerm parentSharedTerm = null;
		if (this is Term)
		{
			parentSharedTerm = (this as Term).SharedTerm;
		}
		Term term = Term.CreateTermInSandbox(name, lcid, newTermId, SharedTermSet, parentSharedTerm, base.TermStore);
		term.SetOwnerWithoutPermissionCheck(base.TermStore.Session.CurrentUserName, "owner", doValidateOwnerName: false);
		base.TermStore.Sandbox.FlushSandboxItem(term.GetSandboxItem());
		ULS.SendTraceTag(845510968u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSetItem.CreateTerm(string, int, string)");
		return term;
	}

	public Term CreateTerm(string name, int lcid)
	{
		return CreateTerm(name, lcid, Guid.NewGuid());
	}

	public bool DoesUserHavePermissions(TaxonomyRights rights)
	{
		EnsureValidItem();
		return Security.DoesUserHavePermissions(rights, base.TermStore.GetEffectiveRights(Acl, base.TermStore.ObjectManager.GetGroup(SharedTermSet.GroupId).UniqueId), base.TermStore, ParentGroup, GetAssociatedTermSet());
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTerms(int pagingLimit)
	{
		ULS.SendTraceTag(862156130u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSetItem.GetTerms(int)");
		EnsureValidItem();
		if (pagingLimit <= 0)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidPagingLimit"), "pagingLimit");
		}
		TermCollection termCollection = null;
		termCollection = ((ChildTermIdList.Count <= pagingLimit) ? Terms : new TermCollection(new ReadOnlyCollection<Guid>(GetSortedChildUniqueIds(base.TermStore.WorkingLanguage)), pagingLimit, SharedTermSet, base.TermStore));
		ULS.SendTraceTag(862156131u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSetItem.GetTerms(int)");
		return termCollection;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term ReuseTerm(Term sourceTerm, bool reuseBranch)
	{
		return ReuseAndSync(sourceTerm, reuseBranch, withPinning: false);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term ReuseTermWithPinning(Term sourceTerm)
	{
		return ReuseAndSync(sourceTerm, reuseBranch: true, withPinning: true);
	}

	internal Term ReuseTermCore(Term sourceTerm, bool reuseBranch, bool withPinning)
	{
		ULS.SendTraceTag(845510969u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSetItem.ReuseTermCore(Term)");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, GetAssociatedTermSet());
		CommonUtilities.ConfirmNotNull(sourceTerm, "sourceTerm");
		CommonUtilities.ConfirmNotNull(sourceTerm.SharedTerm, "sourceTerm");
		CommonUtilities.ConfirmNotNull(sourceTerm.SharedTerm.Memberships, "sourceTerm");
		if (sourceTerm.IsKeyword)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCantReuseKeywords"));
		}
		sourceTerm.EnsureNotOrphanedTermsOrHashTagsTermSet();
		if (SharedTermSet.Type != TermSetType.Regular)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCantReuseInSystemGroup"));
		}
		ReuseValidation(sourceTerm, reuseBranch);
		Term term = ReuseTermWithoutValidation(sourceTerm, reassignSourceTerm: false, withPinning);
		if (reuseBranch)
		{
			ReuseChildTerms(term, sourceTerm, withPinning);
		}
		ULS.SendTraceTag(845511009u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSetItem.ReuseTermCore(Term)");
		return term;
	}

	private void ReuseChildTerms(Term parentTerm, Term sourceTerm, bool withPinning)
	{
		if (sourceTerm == null || parentTerm == null)
		{
			return;
		}
		foreach (Term term in sourceTerm.Terms)
		{
			Term parentTerm2 = parentTerm.ReuseTermWithoutValidation(term, reassignSourceTerm: false, withPinning);
			if (term.TermsCount != 0)
			{
				ReuseChildTerms(parentTerm2, term, withPinning);
			}
		}
	}

	private void ReuseValidation(Term sourceTerm, bool reuseBranch)
	{
		ReuseValidationHelper(sourceTerm);
		if (!reuseBranch)
		{
			return;
		}
		foreach (Term term in sourceTerm.Terms)
		{
			ReuseValidationHelper(term);
		}
	}

	private void ReuseValidationHelper(Term sourceTerm)
	{
		if (sourceTerm.IsDeprecated)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotReuseDeprecatedTerm"));
		}
		if (sourceTerm.SharedTerm.Memberships.ContainsKey(SharedTermSet.Id))
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCantReuseInSameTermset"));
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract void DeleteCustomProperty(string name);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract void DeleteAllCustomProperties();

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract void SetCustomProperty(string name, string value);

	internal void ValidateName(string label, string parameterName)
	{
		CommonValidator.ValidateName(label, parameterName);
		if (SharedTermSet != null && SharedTermSet.IsHashTagsTermSet)
		{
			bool flag = true;
			if (!label.StartsWith("#", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			else if (label.Contains(" "))
			{
				flag = false;
			}
			else if (badHashTagCharacters.IsMatch(label))
			{
				flag = false;
			}
			if (!flag)
			{
				throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidHashtagName", label), parameterName);
			}
		}
	}

	internal void DeleteCustomPropertyWithoutSecurityCheck(string name)
	{
		DeleteCustomPropertyWithoutSecurityCheck(SharedTermSetItem.CustomProperties, name);
	}

	internal static void DeleteCustomPropertyWithoutSecurityCheck(Dictionary<string, string> customProperties, string name)
	{
		CommonValidator.ValidatePropertyName(name, "name");
		string key = name.Trim();
		if (!customProperties.Remove(key))
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorNonExistingProperty", name));
		}
	}

	internal void SetCustomPropertyWithoutSecurityCheck(string name, string value)
	{
		SetCustomPropertyWithoutSecurityCheck(SharedTermSetItem.CustomProperties, name, value);
	}

	internal static void SetCustomPropertyWithoutSecurityCheck(Dictionary<string, string> customProperties, string name, string value)
	{
		string name2 = name.Trim();
		string value2 = value.Trim();
		name2 = TaxonomyItem.NormalizeName(name2);
		CommonValidator.ValidatePropertyName(name2, "name");
		CommonValidator.ValidatePropertyValue(value2, "value");
		CommonUtilities.ConfirmNotNull(customProperties, "customProperties");
		customProperties[name2] = value2;
	}

	internal TermCollection GetTerms(Guid currentNodeId, int pagingLimit, bool includingCurrentNode, bool pagingforward, out bool hasMoreItemsBefore, out bool hasMoreItemsAfter)
	{
		ULS.SendTraceTag(862156132u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Start: Get Terms with a paging limit.");
		if (pagingLimit <= 0)
		{
			throw new ArgumentOutOfRangeException("pagingLimit");
		}
		TermCollection termCollection = null;
		List<Guid> list = null;
		int workingLanguage = base.TermStore.WorkingLanguage;
		List<Guid> sortedChildUniqueIds = GetSortedChildUniqueIds(workingLanguage);
		ULS.SendTraceTag(862156133u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The current UI culture is {0} for Term paging", workingLanguage);
		int count = sortedChildUniqueIds.Count;
		int num = 0;
		if (currentNodeId != Guid.Empty)
		{
			num = sortedChildUniqueIds.IndexOf(currentNodeId);
		}
		hasMoreItemsAfter = false;
		hasMoreItemsBefore = false;
		if (num >= 0)
		{
			list = GetTermGuids(sortedChildUniqueIds, num, pagingLimit, includingCurrentNode, pagingforward, out hasMoreItemsBefore, out hasMoreItemsAfter);
		}
		else if (count > 0)
		{
			throw new ArgumentOutOfRangeException("currentNodeId");
		}
		if (list == null || list.Count == 0)
		{
			termCollection = new TermCollection(new Collection<Term>());
		}
		else
		{
			List<SharedTerm> terms = base.TermStore.ObjectManager.GetTerms(list);
			termCollection = TermCollection.CreateTermCollection(terms, SharedTermSet, base.TermStore, shouldSort: false);
		}
		ULS.SendTraceTag(862156134u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Get Terms with a paging limit.");
		return termCollection;
	}

	internal Term ReuseTermWithoutValidation(Term sourceTerm, bool reassignSourceTerm)
	{
		return ReuseTermWithoutValidation(sourceTerm, reassignSourceTerm, withPinning: false);
	}

	internal Term ReuseTermWithoutValidation(Term sourceTerm, bool reassignSourceTerm, bool withPinning)
	{
		BeginMembershipUpdate();
		sourceTerm.BeginUpdate(TaxonomyRights.None);
		int parentTermId = 0;
		SharedTerm sharedTerm = null;
		if (this is Term term)
		{
			sharedTerm = term.SharedTerm;
			parentTermId = term.SharedTerm.Id;
		}
		SharedTermMembership value = new SharedTermMembership(SharedTermSet.Id, parentTermId, sourceTerm.SharedTerm.Id, string.Empty, isAvailableForTagging: true, null, reassignSourceTerm, null, null, sourceTerm.Membership.LocalCustomProperties, GetPinSourceTermSetId(sourceTerm, withPinning));
		sourceTerm.SharedTerm.EnsureItemNotInCache();
		sourceTerm.SharedTerm.Memberships.Add(SharedTermSet.Id, value);
		if (sharedTerm != null)
		{
			sharedTerm.Memberships[SharedTermSet.Id].ChildTermIds.Add(sourceTerm.SharedTerm.Id);
		}
		else
		{
			SharedTermSet.RootTermIds.Add(sourceTerm.SharedTerm.Id);
		}
		base.TermStore.Sandbox.FlushSandboxItem(sourceTerm.GetSandboxItem());
		return Term.TryCreateTerm(sourceTerm.SharedTerm, SharedTermSet, base.TermStore);
	}

	internal virtual bool TryGetTermsRecursively(List<Term> descendentTerms, bool includeDeprecated)
	{
		bool flag = false;
		if (TryGetTerms(out var childTerms))
		{
			flag = true;
			if (childTerms != null && childTerms.Count > 0)
			{
				descendentTerms.AddRange(childTerms);
				foreach (Term item in childTerms)
				{
					if (includeDeprecated || !item.IsDeprecated)
					{
						flag = item.TryGetTermsRecursively(descendentTerms, includeDeprecated);
						if (!flag)
						{
							break;
						}
					}
				}
			}
		}
		return flag;
	}

	internal virtual bool TryGetTerms(out List<Term> childTerms)
	{
		childTerms = null;
		List<SharedTerm> terms;
		List<int> missingIdList;
		bool flag = base.TermStore.ObjectManager.TryGetTerms(ChildTermIdList, out terms, out missingIdList);
		if (flag)
		{
			childTerms = new List<Term>();
			if (terms != null)
			{
				foreach (SharedTerm item in terms)
				{
					Term term = Term.TryCreateTerm(item, SharedTermSet, base.TermStore);
					if (term != null)
					{
						childTerms.Add(term);
					}
				}
			}
		}
		return flag;
	}

	internal void PrepareDescendentsForDelete()
	{
		List<Term> list = new List<Term>();
		if (!TryGetTermsRecursively(list, includeDeprecated: true))
		{
			GetDescendentTerms();
			{
				foreach (Term term in Terms)
				{
					term.PrepareForDeleteRecursively();
				}
				return;
			}
		}
		foreach (Term item in list)
		{
			if (item.ReusedPinnedTerms != null && item.ReusedPinnedTerms.Count > 0 && item.GetSandboxItem() != null)
			{
				item.GetSandboxItem().IsXmlGenerated = true;
			}
			item.PrepareForDelete();
		}
	}

	internal abstract List<SharedTerm> GetDescendentTerms();

	internal abstract List<Guid> GetSortedChildUniqueIds(int locale);

	internal void EnsureNotOrphanedTermsTermSet()
	{
		if (SharedTermSet.Type == TermSetType.Orphaned)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidOperationInOrphanedTermsTermSet"));
		}
	}

	internal void EnsureNotOrphanedTermsOrHashTagsTermSet()
	{
		if (SharedTermSet.Type == TermSetType.Orphaned)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidOperationInOrphanedTermsTermSet"));
		}
		if (SharedTermSet.IsHashTagsTermSet)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidOperationInHashTagsTermSet"));
		}
	}

	private static int GetPinSourceTermSetId(Term sourceTerm, bool withPinning)
	{
		int result = 0;
		if (withPinning)
		{
			result = ((sourceTerm.PinSourceTermSetId == 0) ? sourceTerm.TermSet.InternalId : sourceTerm.PinSourceTermSetId);
		}
		return result;
	}

	private static List<Guid> GetTermGuids(List<Guid> sortedIdList, int currentIndex, int pagingLimit, bool includingCurrentNode, bool pagingforward, out bool hasMoreItemsBefore, out bool hasMoreItemsAfter)
	{
		List<Guid> result = null;
		int num = currentIndex;
		int count = sortedIdList.Count;
		int num2 = 0;
		checked
		{
			if (pagingforward)
			{
				if (!includingCurrentNode)
				{
					num++;
				}
				hasMoreItemsBefore = num > 0;
				if (num >= count)
				{
					hasMoreItemsAfter = false;
				}
				else if (num + pagingLimit >= count)
				{
					hasMoreItemsAfter = false;
					num2 = count - num;
				}
				else
				{
					hasMoreItemsAfter = true;
					num2 = pagingLimit;
				}
			}
			else
			{
				int num3;
				if (!includingCurrentNode)
				{
					num -= pagingLimit;
					num3 = currentIndex - 1;
				}
				else
				{
					num -= pagingLimit - 1;
					num3 = currentIndex;
				}
				if (num <= 0)
				{
					num = 0;
					hasMoreItemsBefore = false;
				}
				else
				{
					hasMoreItemsBefore = true;
				}
				num2 = num3 - num + 1;
				hasMoreItemsAfter = num3 < count - 1;
			}
			if (num2 > 0)
			{
				result = sortedIdList.GetRange(num, num2);
			}
			return result;
		}
	}

	private Term ReuseAndSync(Term sourceTerm, bool reuseBranch, bool withPinning)
	{
		List<Term> list = null;
		if (this is Term term)
		{
			term.EnsureNotPinned();
			list = term.ReusedPinnedTerms;
		}
		Term term2 = ReuseTermCore(sourceTerm, reuseBranch, withPinning);
		if (list != null && list.Count > 0)
		{
			foreach (Term item in list)
			{
				item.ReuseTermCore(term2, reuseBranch, withPinning: true);
			}
		}
		return term2;
	}
}
