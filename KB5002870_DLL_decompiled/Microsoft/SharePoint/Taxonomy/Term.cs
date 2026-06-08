using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "5B8C81B7-7CD2-40dc-8525-5ECA12A4EB73", FactoryType = typeof(TaxonomyClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Term : TermSetItem
{
	private const string assocPropertyName = "_Sys_HashAssoc";

	private string[] assocPropertyDelimiters = new string[1] { "||" };

	[ClientCallable(Name = "Description", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal string DescriptionCsom => GetDescription();

	public override Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string> CustomProperties
	{
		get
		{
			EnsureValidItem();
			return new Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string>(SharedTerm.CustomProperties);
		}
	}

	public Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string> LocalCustomProperties
	{
		get
		{
			EnsureValidItem();
			return new Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string>(Membership.LocalCustomProperties);
		}
	}

	[ClientCallable(Name = "LocalCustomProperties", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Dictionary<string, string> LocalCustomPropertiesCsom => new Dictionary<string, string>(Membership.LocalCustomProperties);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool IsAvailableForTagging
	{
		get
		{
			EnsureValidItem();
			return Membership.IsAvailableForTagging;
		}
		set
		{
			EnsureValidItem();
			ULS.SendTraceTag(845510452u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set Term.IsAvailableForTagging");
			EnsureNotOrphanedTermsTermSet();
			BeginUpdate(TaxonomyRights.EditTerm);
			Membership.IsAvailableForTagging = value;
			ULS.SendTraceTag(845510453u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set Term.IsAvailableForTagging");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string CustomSortOrder
	{
		get
		{
			EnsureValidItem();
			return Membership.CustomSortOrder;
		}
		set
		{
			ULS.SendTraceTag(1647802989u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set Term.CustomSortOrder");
			EnsureValidItem();
			EnsureNotOrphanedTermsOrHashTagsTermSet();
			BeginUpdate(TaxonomyRights.EditTerm);
			Membership.CustomSortOrder = value;
			ULS.SendTraceTag(1647802990u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set Term.CustomSortOrder");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsDeprecated
	{
		get
		{
			EnsureValidItem();
			return SharedTerm.IsDeprecated;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsKeyword
	{
		get
		{
			EnsureValidItem();
			return SharedTermSet.Type == TermSetType.Keyword;
		}
	}

	public bool IsHashTag
	{
		get
		{
			EnsureValidItem();
			return SharedTermSet.IsHashTagsTermSet;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsReused
	{
		get
		{
			EnsureValidItem();
			return SharedTerm.Memberships.Count > 1;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsRoot
	{
		get
		{
			EnsureValidItem();
			bool result = false;
			if (Membership.ParentTermId == 0)
			{
				result = true;
			}
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsSourceTerm
	{
		get
		{
			EnsureValidItem();
			return Membership.IsSource;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public LabelCollection Labels
	{
		get
		{
			EnsureValidItem();
			Collection<Label> collection = new Collection<Label>();
			foreach (KeyValuePair<int, string> defaultLabel in SharedTerm.DefaultLabels)
			{
				if (!TermSet.IsHashTagsTermSet || defaultLabel.Key == base.TermStore.DefaultLanguage)
				{
					collection.Add(new Label(this, defaultLabel.Key, defaultLabel.Value, isDefaultLabel: true));
				}
			}
			foreach (KeyValuePair<int, List<string>> nonDefaultLabel in SharedTerm.NonDefaultLabels)
			{
				foreach (string item in nonDefaultLabel.Value)
				{
					if (!TermSet.IsHashTagsTermSet || nonDefaultLabel.Key == base.TermStore.DefaultLanguage)
					{
						collection.Add(new Label(this, nonDefaultLabel.Key, item, isDefaultLabel: false));
					}
				}
			}
			return new LabelCollection(collection);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<Guid> MergedTermIds
	{
		get
		{
			EnsureValidItem();
			return new ReadOnlyCollection<Guid>(SharedTerm.MergedUniqueIds);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string Name
	{
		get
		{
			EnsureValidItem();
			return SharedTerm.DefaultLabels[GetEffectiveLcid()];
		}
		set
		{
			EnsureValidItem();
			EnsureNotOrphanedTermsTermSet();
			EnsureNotPinned();
			BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
			value = TaxonomyItem.NormalizeName(value);
			ValidateName(value, "Name");
			if (SharedTermSet.Type == TermSetType.Keyword || SharedTermSet.IsHashTagsTermSet)
			{
				SharedTerm.DefaultLabels[base.TermStore.DefaultLanguage] = value.Trim();
				ClearCachedSortOrder(base.TermStore.DefaultLanguage);
			}
			else
			{
				SharedTerm.DefaultLabels[base.TermStore.WorkingLanguage] = value.Trim();
				ClearCachedSortOrder(base.TermStore.WorkingLanguage);
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string Owner
	{
		get
		{
			EnsureValidItem();
			return SharedTerm.Owner;
		}
		set
		{
			ULS.SendTraceTag(845510454u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set Term.Owner");
			EnsureValidItem();
			EnsureNotOrphanedTermsTermSet();
			EnsureNotPinned();
			BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
			SetOwnerWithoutPermissionCheck(value, "Owner", doValidateOwnerName: true);
			ULS.SendTraceTag(845510455u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set Term.Owner");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term Parent
	{
		get
		{
			EnsureValidItem();
			if (Membership.ParentTermId == 0)
			{
				return null;
			}
			SharedTerm term = base.TermStore.ObjectManager.GetTerm(Membership.ParentTermId);
			if (term == null)
			{
				ULS.SendTraceTag(1868986727u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Parent term '{0}' of term '{1}' does not exist. The data is probably outdated", Membership.ParentTermId, SharedTerm.Id);
				return null;
			}
			return TryCreateTerm(term, SharedTermSet, base.TermStore);
		}
	}

	[ClientCallable(Name = "PathOfTerm", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal string PathCsom => GetPath();

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsPinned => PinSourceTermSetId != 0;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsPinnedRoot
	{
		get
		{
			if (IsPinned)
			{
				if (Parent != null)
				{
					return !Parent.IsPinned;
				}
				return true;
			}
			return false;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet PinSourceTermSet
	{
		get
		{
			EnsureValidItem();
			TermSet result = null;
			if (Membership.PinSourceTermSetId != 0)
			{
				SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(Membership.PinSourceTermSetId);
				result = TermSet.TryCreateTermSet(termSet, base.TermStore);
			}
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection ReusedTerms
	{
		get
		{
			EnsureValidItem();
			Collection<Term> collection = new Collection<Term>();
			foreach (SharedTermMembership value in SharedTerm.Memberships.Values)
			{
				if (value.TermSetId == Membership.TermSetId)
				{
					continue;
				}
				SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(value.TermSetId);
				if (termSet != null)
				{
					Term term = TryCreateTerm(SharedTerm, termSet, base.TermStore);
					if (term != null)
					{
						collection.Add(term);
					}
				}
				else
				{
					ULS.SendTraceTag(1868986728u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "TermSet '{0}' of term '{1}' does not exist. The data is probably outdated", value.TermSetId, SharedTerm.Id);
				}
			}
			return new TermCollection(collection);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term SourceTerm
	{
		get
		{
			EnsureValidItem();
			Term result = null;
			if (Membership.IsSource)
			{
				result = this;
			}
			else
			{
				foreach (Term reusedTerm in ReusedTerms)
				{
					if (reusedTerm.IsSourceTerm)
					{
						result = reusedTerm;
						break;
					}
				}
			}
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override TermCollection Terms
	{
		get
		{
			EnsureValidItem();
			List<SharedTerm> list = null;
			bool shouldSort = false;
			if (!base.TermStore.IsOnline || !SharedTerm.InCache || !Membership.InCache)
			{
				list = base.TermStore.ObjectManager.GetTerms(Membership.ChildTermIds);
				shouldSort = true;
			}
			else
			{
				list = base.TermStore.ObjectManager.GetTerms(GetSortedChildUniqueIds(base.TermStore.WorkingLanguage));
			}
			return ConvertToTermCollection(list, shouldSort);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet TermSet
	{
		get
		{
			EnsureValidItem();
			return TermSet.TryCreateTermSet(SharedTermSet, base.TermStore);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSetCollection TermSets
	{
		get
		{
			EnsureValidItem();
			Collection<TermSet> collection = new Collection<TermSet>();
			foreach (int key in SharedTerm.Memberships.Keys)
			{
				SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(key);
				if (termSet != null)
				{
					TermSet termSet2 = TermSet.TryCreateTermSet(termSet, base.TermStore);
					if (termSet2 != null)
					{
						collection.Add(termSet2);
					}
				}
				else
				{
					ULS.SendTraceTag(1868986729u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "TermSet {0} of Term {1} does not exist. The data is outdated", key, SharedTerm.Id);
				}
			}
			return new TermSetCollection(collection);
		}
	}

	internal string LeafIdForSearch => "0" + IdForSearch;

	internal string IdForSearch
	{
		get
		{
			string newValue = "";
			return base.Id.ToString().Replace("{", newValue).Replace("}", newValue)
				.Replace("-", newValue);
		}
	}

	internal override ItemType ItemType => ItemType.Term;

	internal string CanonicalId => TaxonomyClientObjectFactory.GetCanonicalId(this);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int TermsCount => Membership.ChildTermIds.Count;

	internal SharedTermMembership Membership
	{
		get
		{
			if (!SharedTerm.Memberships.ContainsKey(SharedTermSetId))
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorInvalidOrOutdatedObject"));
			}
			return SharedTerm.Memberships[SharedTermSetId];
		}
	}

	internal int ClientId
	{
		get
		{
			EnsureValidItem();
			return SharedTerm.ClientId;
		}
		set
		{
			EnsureValidItem();
			BeginUpdateWithoutAclCheck();
			SharedTerm.ClientId = value;
		}
	}

	internal int PinSourceTermSetId => Membership.PinSourceTermSetId;

	internal List<Term> ReusedPinnedTerms
	{
		get
		{
			List<Term> list = new List<Term>();
			foreach (Term reusedTerm in ReusedTerms)
			{
				if (reusedTerm.PinSourceTermSetId == TermSet.InternalId && reusedTerm.TermSet.Type != TermSetType.Orphaned)
				{
					list.Add(reusedTerm);
				}
			}
			return list;
		}
	}

	internal SharedTerm SharedTerm => base.SharedItem as SharedTerm;

	internal override SharedTermSet SharedTermSet => base.TermStore.ObjectManager.GetTermSet(SharedTermSetId);

	internal override List<int> ChildTermIdList => Membership.ChildTermIds;

	private TermSetItem ParentItem
	{
		get
		{
			TermSetItem result = TermSet;
			if (Parent != null)
			{
				result = Parent;
			}
			return result;
		}
	}

	private int SharedTermSetId { get; set; }

	internal static Term TryCreateTerm(SharedTerm sharedTerm, SharedTermSet sharedTermSet, TermStore termStore)
	{
		CommonUtilities.ConfirmNotNull(sharedTerm, "sharedTerm");
		CommonUtilities.ConfirmNotNull(sharedTermSet, "sharedTermSet");
		CommonUtilities.ConfirmNotNull(termStore, "termStore");
		if (!termStore.ItemMap.TryGetTerm(sharedTerm, sharedTermSet, out var term))
		{
			term = new Term(sharedTerm, sharedTermSet, termStore);
			termStore.ItemMap.AddItem(term);
		}
		else
		{
			term.ReplaceSharedItem(sharedTerm);
			term.IsInvalid = false;
		}
		if (!termStore.IsElevated && !Security.CanUserSeeTerm(term))
		{
			return null;
		}
		return term;
	}

	internal static Term CreateTermInSandbox(string name, int lcid, Guid newTermId, SharedTermSet parentSharedTermSet, SharedTerm parentSharedTerm, TermStore termStore)
	{
		SharedTerm sharedTerm = new SharedTerm(name, lcid, newTermId, parentSharedTermSet, parentSharedTerm, termStore.GetTemporaryNewItemId(), termStore.PartitionId);
		Term term = new Term(sharedTerm, parentSharedTermSet, termStore);
		term.BeginCreateWithoutAclCheck();
		if (lcid != termStore.DefaultLanguage)
		{
			term.CreateLabel(name, termStore.DefaultLanguage, isDefault: true, doPermissionCheck: false);
		}
		if (parentSharedTerm != null)
		{
			Term parent = term.Parent;
			parent.AddChildTerm(term);
		}
		else
		{
			TermSet termSet = term.TermSet;
			termSet.BeginMembershipUpdate();
			termSet.SharedTermSet.AddRootTermId(term.SharedTerm.Id);
			term.ReplaceSharedTermSet(termSet.SharedTermSet);
		}
		return term;
	}

	private Term(SharedTerm sharedTerm, SharedTermSet sharedTermSet, TermStore termStore)
		: base(sharedTerm, termStore)
	{
		SharedTermSetId = sharedTermSet.Id;
	}

	private Term()
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term Copy(bool doCopyChildren)
	{
		ULS.SendTraceTag(845510245u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Copy(bool)");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		EnsureParentNotPinned();
		Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, TermSet);
		Term term = CopyTermInSandbox(this, Owner, doCopyChildren);
		if (Parent != null)
		{
			List<Term> reusedPinnedTerms = Parent.ReusedPinnedTerms;
			foreach (Term item in reusedPinnedTerms)
			{
				item.ReuseTermCore(term, doCopyChildren, withPinning: true);
			}
		}
		ULS.SendTraceTag(845510246u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.Copy(bool)");
		return term;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Label CreateLabel(string labelName, int lcid, bool isDefault)
	{
		return CreateLabel(labelName, lcid, isDefault, doPermissionCheck: true);
	}

	private Label CreateLabel(string labelName, int lcid, bool isDefault, bool doPermissionCheck)
	{
		ULS.SendTraceTag(845510251u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.CreateLabel(string, int, bool, bool)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		EnsureNotPinned();
		if (doPermissionCheck)
		{
			BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
		}
		else
		{
			BeginUpdateWithoutAclCheck();
		}
		labelName = TaxonomyItem.NormalizeName(labelName);
		ValidateName(labelName, "labelName");
		labelName = labelName.Trim();
		if (TermSet.IsHashTagsTermSet)
		{
			lcid = base.TermStore.DefaultLanguage;
		}
		base.TermStore.ValidateLanguage(lcid);
		SharedTerm.CreateLabel(labelName, lcid, isDefault);
		Label result = new Label(this, lcid, labelName, isDefault);
		if (isDefault)
		{
			ClearCachedSortOrder(lcid);
		}
		ULS.SendTraceTag(845510252u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.CreateLabel(string, int, bool, bool)");
		return result;
	}

	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override void Delete()
	{
		ULS.SendTraceTag(845510253u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Delete()");
		EnsureValidItem();
		if (IsReused)
		{
			EnsureNotOrphanedTermsTermSet();
		}
		EnsureParentNotPinned();
		Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, TermSet);
		bool shouldRevert = false;
		try
		{
			base.TermStore.RunWithElevation(ref shouldRevert);
			foreach (Term reusedPinnedTerm in ReusedPinnedTerms)
			{
				reusedPinnedTerm.DeleteCore();
			}
			DeleteCore();
		}
		finally
		{
			if (shouldRevert)
			{
				base.TermStore.RevertElevation();
			}
		}
		ULS.SendTraceTag(845510254u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.Delete()");
	}

	private void DeleteCore()
	{
		if (!base.IsInvalid)
		{
			PrepareDescendentsForDelete();
			PrepareForDelete();
			BeginDeleteWithoutAclCheck();
			int id = TermSet.SharedTermSet.Id;
			Term parent = Parent;
			if (parent != null)
			{
				parent.BeginMembershipUpdate();
				parent.SharedTerm.Memberships[id].ChildTermIds.Remove(SharedTerm.Id);
			}
			else
			{
				TermSet termSet = TermSet;
				termSet.BeginMembershipUpdate();
				termSet.SharedTermSet.RemoveRootTermId(SharedTerm.Id);
			}
			SharedTerm.Memberships.Remove(id);
			base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override void DeleteCustomProperty(string name)
	{
		CommonValidator.ValidateName(name);
		if (!IsSourceTerm && !SourceTerm.DoesUserHavePermissions(TaxonomyRights.EditTerm))
		{
			throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
		}
		DeleteCustomProperty(name, isLocal: false);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void DeleteLocalCustomProperty(string name)
	{
		CommonValidator.ValidateName(name);
		DeleteCustomProperty(name, isLocal: true);
	}

	public override void DeleteAllCustomProperties()
	{
		DeleteCustomProperty(null, isLocal: false);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void DeleteAllLocalCustomProperties()
	{
		DeleteCustomProperty(null, isLocal: true);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Deprecate(bool doDeprecate)
	{
		ULS.SendTraceTag(845510255u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Deprecate()");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		EnsureNotPinned();
		BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
		SharedTerm.IsDeprecated = doDeprecate;
		ULS.SendTraceTag(845510256u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.Deprecate()");
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public LabelCollection GetAllLabels(int lcid)
	{
		ULS.SendTraceTag(845510257u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.GetAllLabels(int)");
		EnsureValidItem();
		if (TermSet.IsHashTagsTermSet)
		{
			lcid = base.TermStore.DefaultLanguage;
		}
		base.TermStore.ValidateLanguage(lcid);
		Collection<Label> collection = new Collection<Label>();
		if (SharedTerm.DefaultLabels.ContainsKey(lcid))
		{
			collection.Add(new Label(this, lcid, SharedTerm.DefaultLabels[lcid], isDefaultLabel: true));
		}
		if (SharedTerm.NonDefaultLabels.ContainsKey(lcid))
		{
			foreach (string item in SharedTerm.NonDefaultLabels[lcid])
			{
				collection.Add(new Label(this, lcid, item, isDefaultLabel: false));
			}
		}
		LabelCollection result = new LabelCollection(collection);
		ULS.SendTraceTag(845510258u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.GetAllLabels(int)");
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetDefaultLabel(int lcid)
	{
		EnsureValidItem();
		base.TermStore.ValidateLanguage(lcid);
		if (!SharedTerm.DefaultLabels.ContainsKey(lcid))
		{
			return string.Empty;
		}
		return SharedTerm.DefaultLabels[lcid];
	}

	internal string GetEffectiveDefaultLabel(int lcid)
	{
		EnsureValidItem();
		return SharedTerm.DefaultLabels[GetEffectiveLcid(lcid)];
	}

	private int GetEffectiveLcid(int preferredLcid)
	{
		if (!SharedTerm.DefaultLabels.ContainsKey(preferredLcid) || SharedTermSet.Type == TermSetType.Keyword || SharedTermSet.IsHashTagsTermSet)
		{
			return base.TermStore.DefaultLanguage;
		}
		return preferredLcid;
	}

	private int GetEffectiveLcid()
	{
		return GetEffectiveLcid(base.TermStore.WorkingLanguage);
	}

	public string GetDescription()
	{
		EnsureValidItem();
		int effectiveLcid = GetEffectiveLcid();
		if (!SharedTerm.Descriptions.ContainsKey(effectiveLcid))
		{
			return string.Empty;
		}
		return SharedTerm.Descriptions[effectiveLcid];
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetDescription(int lcid)
	{
		EnsureValidItem();
		base.TermStore.ValidateLanguage(lcid);
		if (!SharedTerm.Descriptions.ContainsKey(lcid))
		{
			return string.Empty;
		}
		return SharedTerm.Descriptions[lcid];
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTerms(string termLabel, int lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(942893416u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.GetTerms(string, lcid, bool, StringMatchOptions, int, bool)");
		EnsureValidItem();
		base.TermStore.ValidateLanguage(lcid);
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		ValidateName(termLabel, "termLabel");
		TermCollection result = SearchTermByLabel(termLabel, lcid, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(942893417u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerms(string, lcid, bool, StringMatchOptions, int)");
		return result;
	}

	internal string SearchTermsByLabelAsXml(string termLabel, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int searchResultSize, int? defaultLcid)
	{
		EnsureValidItem();
		List<int> sortedTermIds = null;
		return base.TermStore.DataAccessManager.SearchTermByLabelAsXml(SharedTermSetId, SharedTerm.Id, termLabel, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, searchResultSize, defaultLcid, out sortedTermIds);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term Merge(Term termToMerge)
	{
		CommonUtilities.ConfirmNotNull(termToMerge, "termToMerge");
		ULS.SendTraceTag(845510261u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Merge(Term)");
		EnsureValidItem();
		EnsureNotPinned();
		termToMerge.EnsureNotPinned();
		if (termToMerge.SharedTerm == null || termToMerge.SharedTermSet == null)
		{
			throw new ArgumentException(Resources.GetString("InvalidParameterObject"));
		}
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		termToMerge.EnsureNotOrphanedTermsOrHashTagsTermSet();
		if (SharedTerm.Id == termToMerge.SharedTerm.Id)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotMergeReusedTerms"));
		}
		if (!IsSourceTerm || !termToMerge.IsSourceTerm)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotMergeNonsourceTerms"));
		}
		ValidateMergeRights(termToMerge);
		ValidateReusedTermsForMerge(termToMerge);
		bool shouldRevert = false;
		try
		{
			base.TermStore.RunWithElevation(ref shouldRevert);
			MergeTermInSandbox(termToMerge);
		}
		finally
		{
			if (shouldRevert)
			{
				base.TermStore.RevertElevation();
			}
		}
		ULS.SendTraceTag(845510262u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Merge(Term)");
		return termToMerge;
	}

	[ClientCallable(Name = "Move", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal void MoveCsom(TermSetItem newParent)
	{
		if (newParent is Term newParentTerm)
		{
			Move(newParentTerm);
			return;
		}
		if (newParent is TermSet parentTermSet)
		{
			Move(parentTermSet);
			return;
		}
		throw new ArgumentException("parent");
	}

	public void Move(Term newParentTerm)
	{
		ULS.SendTraceTag(845510263u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Move(Term)");
		CommonUtilities.ConfirmNotNull(newParentTerm, "newParentTerm");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		EnsureParentNotPinned();
		newParentTerm.EnsureNotPinned();
		Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, TermSet);
		newParentTerm.EnsureNotOrphanedTermsOrHashTagsTermSet();
		Security.CheckPermissions(TaxonomyRights.EditTerm, newParentTerm.Acl, base.TermStore, newParentTerm.ParentGroup, newParentTerm.TermSet);
		if (Parent != null && Parent.Id == newParentTerm.Id && TermSet.Id == newParentTerm.TermSet.Id)
		{
			return;
		}
		if (newParentTerm.IsKeyword)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorHierarchyNotAllowedInKeywordTermSet"));
		}
		if (newParentTerm.TermSet == null)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidObject"), "newParentTerm.TermSet");
		}
		List<Term> reusedPinnedTerms = ReusedPinnedTerms;
		if (newParentTerm.TermSet.Id != TermSet.Id)
		{
			if (ContainsReusedTerms(newParentTerm.TermSet))
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotMoveToReusedTermSet"));
			}
		}
		else
		{
			if (newParentTerm.Id == base.Id)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotMoveToTermSelf"));
			}
			if (newParentTerm.GetIsDescendantOf(this))
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotMoveToDescendentTerm"));
			}
		}
		TermSet termSet = TermSet;
		MoveTermInSandbox(ParentItem, newParentTerm);
		PinSyncMove(reusedPinnedTerms, termSet, newParentTerm);
		ULS.SendTraceTag(845510264u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.Move(Term)");
	}

	public void Move(TermSet parentTermSet)
	{
		ULS.SendTraceTag(845510265u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.Move(TermSet)");
		CommonUtilities.ConfirmNotNull(parentTermSet, "parentTermSet");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		EnsureParentNotPinned();
		Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, TermSet);
		parentTermSet.EnsureNotOrphanedTermsOrHashTagsTermSet();
		Security.CheckPermissions(TaxonomyRights.EditTerm, parentTermSet.Acl, base.TermStore, parentTermSet.ParentGroup, parentTermSet);
		if (TermSet.Id == parentTermSet.Id && Parent == null)
		{
			return;
		}
		if (Terms.Count > 0 && parentTermSet.Type == TermSetType.Keyword)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorHierarchyNotAllowedInKeywordTermSet"));
		}
		if (ContainsReusedTerms(parentTermSet))
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotMoveToReusedTermSet"));
		}
		List<Term> reusedPinnedTerms = ReusedPinnedTerms;
		MoveTermInSandbox(ParentItem, parentTermSet);
		if (reusedPinnedTerms != null && reusedPinnedTerms.Count > 0)
		{
			foreach (Term item in reusedPinnedTerms)
			{
				if (!item.IsPinnedRoot)
				{
					item.DeleteCore();
				}
			}
		}
		ULS.SendTraceTag(845510266u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.Move(TermSet)");
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void ReassignSourceTerm(Term reusedTerm)
	{
		ULS.SendTraceTag(845510448u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.ReassignSourceTerm(Term)");
		EnsureValidItem();
		CommonUtilities.ConfirmNotNull(reusedTerm, "reusedTerm");
		CommonUtilities.ConfirmNotNull(reusedTerm.SharedTerm, "reusedTerm");
		CommonUtilities.ConfirmNotNull(reusedTerm.SharedTermSet, "reusedTerm");
		if (TermSet.Type != TermSetType.Orphaned)
		{
			Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, TermSet);
		}
		if (!IsSourceTerm)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorMustBeSourceToReassignSource"));
		}
		if (reusedTerm.Id != base.Id)
		{
			throw new ArgumentException(Resources.GetString("ErrorSourceMustBeAssignedToReusedTerm"), "reusedTerm");
		}
		if (base.Id == reusedTerm.Id && TermSet.Id == reusedTerm.TermSet.Id)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotReassignSourceToSelf"));
		}
		reusedTerm.EnsureNotPinned();
		reusedTerm.BeginUpdate(TaxonomyRights.None);
		reusedTerm.SharedTerm.SetAsSourceTerm(reusedTerm.SharedTermSetId);
		base.TermStore.Sandbox.FlushSandboxItem(reusedTerm.GetSandboxItem());
		ReplaceSharedItem(reusedTerm.SharedItem);
		if (SharedTermSet.UniqueId == base.TermStore.SharedTermStore.OrphanedTermSetId)
		{
			bool shouldRevert = false;
			try
			{
				base.TermStore.RunWithElevation(ref shouldRevert);
				BeginDeleteWithoutAclCheck();
				TermSet orphanedTermsTermSet = base.TermStore.OrphanedTermsTermSet;
				orphanedTermsTermSet.BeginMembershipUpdate();
				orphanedTermsTermSet.SharedTermSet.RemoveRootTermId(SharedTerm.Id);
				int id = orphanedTermsTermSet.SharedTermSet.Id;
				if (SharedTerm.Memberships.ContainsKey(id))
				{
					SharedTerm.Memberships.Remove(id);
				}
				base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
			}
			finally
			{
				if (shouldRevert)
				{
					base.TermStore.RevertElevation();
				}
			}
		}
		ULS.SendTraceTag(845510449u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.ReassignSourceTerm(Term)");
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetDescription(string description, int lcid)
	{
		ULS.SendTraceTag(845510450u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.SetDescription(string, int)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		EnsureNotPinned();
		BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
		base.TermStore.ValidateLanguage(lcid);
		CommonValidator.ValidateDescription(description, "description");
		SharedTerm.Descriptions[lcid] = description;
		ULS.SendTraceTag(845510451u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.SetDescription(string, int)");
	}

	public override void SetCustomProperty(string name, string value)
	{
		if (!IsSourceTerm && !SourceTerm.DoesUserHavePermissions(TaxonomyRights.EditTerm))
		{
			throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
		}
		EnsureNotPinned();
		SetCustomProperty(name, value, isLocal: false);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetLocalCustomProperty(string name, string value)
	{
		SetCustomProperty(name, value, isLocal: true);
	}

	private void SetCustomProperty(string name, string value, bool isLocal)
	{
		ULS.SendTraceTag(284109u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.SetCustomProperty(string, string, bool)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		if (value == null)
		{
			value = string.Empty;
		}
		BeginUpdate(TaxonomyRights.EditTerm, !isLocal);
		if (!isLocal)
		{
			SetCustomPropertyWithoutSecurityCheck(name, value);
		}
		else
		{
			TermSetItem.SetCustomPropertyWithoutSecurityCheck(Membership.LocalCustomProperties, name, value);
		}
		ULS.SendTraceTag(284110u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.SetCustomProperty(string, string, bool)");
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool GetIsDescendantOf(Term ancestorTerm)
	{
		if (ancestorTerm == null)
		{
			throw new ArgumentNullException("ancestorTerm");
		}
		bool result = false;
		if (base.Id != ancestorTerm.Id && Parent != null)
		{
			result = Parent.Id == ancestorTerm.Id || Parent.GetIsDescendantOf(ancestorTerm);
		}
		return result;
	}

	public string GetPath()
	{
		int defaultLanguage = base.TermStore.DefaultLanguage;
		return GetPath(defaultLanguage);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetPath(int lcid)
	{
		return GetPath(lcid, 0);
	}

	internal string GetPath(int lcid, int rootId)
	{
		EnsureValidItem();
		string result = null;
		int parentTermId = Membership.ParentTermId;
		string effectiveDefaultLabel = GetEffectiveDefaultLabel(lcid);
		if (parentTermId == 0 || parentTermId == rootId)
		{
			result = effectiveDefaultLabel;
		}
		else
		{
			bool shouldRevert = false;
			try
			{
				base.TermStore.RunWithElevation(ref shouldRevert);
				result = Parent.GetPath(lcid, rootId) + ';' + effectiveDefaultLabel;
			}
			finally
			{
				if (shouldRevert)
				{
					base.TermStore.RevertElevation();
				}
			}
		}
		return result;
	}

	internal override void BeginOperation(SandboxItem sandboxItem, SandboxOperationType operation)
	{
		sandboxItem.BeginOperation(operation, TermSet.InternalId);
		base.TermStore.Sandbox.AddTermSetIdMapping(TermSet.InternalId, TermSet.Id);
	}

	internal void BeginUpdate(TaxonomyRights permissions, bool checkPermissionsOnSourceTerm)
	{
		BeginUpdate(permissions);
		if (checkPermissionsOnSourceTerm)
		{
			CheckPermissionOnSourceTerm(permissions);
		}
	}

	internal void EnsureNotPinned()
	{
		if (IsPinned)
		{
			throw new TermStoreOperationException(Resources.GetFormattedString("InvalidOperationOnPinned", Name));
		}
	}

	internal void EnsureParentNotPinned()
	{
		if (Parent != null && Parent.IsPinned)
		{
			throw new TermStoreOperationException(Resources.GetFormattedString("InvalidOperationOnPinnedNonRoot", Name));
		}
	}

	internal void SetOwnerWithoutPermissionCheck(string ownerName, string parameterName, bool doValidateOwnerName)
	{
		if (doValidateOwnerName)
		{
			CommonValidator.ValidateUserName(base.TermStore.Session, ownerName, parameterName);
		}
		SharedTerm.Owner = ownerName;
	}

	internal void ClearCachedSortOrder(int lcid)
	{
		Term parent = Parent;
		if (parent != null)
		{
			if (parent.Membership.SortedChildUniqueIds.ContainsKey(lcid) && parent.Membership.SortedChildUniqueIds[lcid] != null)
			{
				parent.Membership.SortedChildUniqueIds[lcid].Clear();
				parent.Membership.SortedChildUniqueIds[lcid] = null;
			}
			return;
		}
		TermSet termSet = TermSet;
		if (termSet.SharedTermSet.SortedChildUniqueIds.ContainsKey(lcid) && termSet.SharedTermSet.SortedChildUniqueIds[lcid] != null)
		{
			termSet.SharedTermSet.SortedChildUniqueIds[lcid].Clear();
			termSet.SharedTermSet.SortedChildUniqueIds[lcid] = null;
		}
	}

	private void UpdateParentsCustomSort(string newGuid)
	{
		UpdateParentsCustomSortHelper(this, newGuid);
		TermCollection reusedTerms = ReusedTerms;
		foreach (Term item in reusedTerms)
		{
			UpdateParentsCustomSortHelper(item, newGuid);
		}
	}

	internal void ForceAddToParentCustomSortOrder()
	{
		TermSetItem termSetItem = null;
		if (Parent != null)
		{
			Parent.BeginUpdate(TaxonomyRights.EditTerm);
			termSetItem = Parent;
		}
		else
		{
			TermSet.BeginUpdate(TaxonomyRights.EditTermSet);
			termSetItem = TermSet;
		}
		AddTermToEndOfCustomSortOrder(termSetItem, this);
	}

	private void UpdateParentsCustomSortHelper(Term term, string newGuid)
	{
		if (term.Parent != null)
		{
			term.Parent.BeginUpdate(TaxonomyRights.EditTerm);
		}
		else
		{
			term.TermSet.BeginUpdate(TaxonomyRights.EditTermSet);
		}
		string text = null;
		text = ((term.Parent == null) ? term.TermSet.CustomSortOrder : term.Parent.CustomSortOrder);
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace(base.Id.ToString(), newGuid);
		}
		if (term.Parent != null)
		{
			term.Parent.CustomSortOrder = text;
		}
		else
		{
			term.TermSet.CustomSortOrder = text;
		}
	}

	private string GenerateCopiedName(SharedTerm sourceSharedTerm, string sourceName, int nameLcid)
	{
		List<string> list = new List<string>();
		List<string> value = null;
		if (sourceSharedTerm.NonDefaultLabels.TryGetValue(nameLcid, out value) && value != null)
		{
			list.AddRange(value);
		}
		value = GetSiblingNames(nameLcid);
		if (value != null)
		{
			list.AddRange(value);
		}
		return CommonUtilities.GetCopiedName(sourceName, list);
	}

	private void CopyTermsInSandboxInner(Queue<Term> sourceTerms, ref Dictionary<Guid, Term> newTerms, string owner, bool isCurrentTermChild)
	{
		Term term = null;
		if (sourceTerms.Count <= 0)
		{
			return;
		}
		int defaultLanguage = base.TermStore.DefaultLanguage;
		TermSet termSet = sourceTerms.Peek().TermSet;
		while (sourceTerms.Count > 0)
		{
			Term term2 = sourceTerms.Dequeue();
			SharedTerm sharedTerm = term2.SharedTerm;
			Term term3 = term2.Parent;
			SharedTerm sharedTerm2 = null;
			bool flag = false;
			if (term3 != null)
			{
				if (!string.IsNullOrEmpty(term3.CustomSortOrder))
				{
					flag = true;
				}
				if (newTerms.ContainsKey(term3.Id))
				{
					term3 = newTerms[term3.Id];
				}
				sharedTerm2 = term3.SharedTerm;
			}
			string name = sharedTerm.DefaultLabels[defaultLanguage];
			SharedTerm sharedTerm3 = new SharedTerm(name, defaultLanguage, Guid.NewGuid(), termSet.SharedTermSet, sharedTerm2, base.TermStore.GetTemporaryNewItemId(), base.TermStore.PartitionId);
			term = new Term(sharedTerm3, termSet.SharedTermSet, base.TermStore);
			term.BeginCopyWithoutAclCheck(term2.SharedTerm);
			sharedTerm3 = term.SharedTerm;
			sharedTerm3.Owner = owner;
			if (flag)
			{
				AddTermToEndOfCustomSortOrder(term3, term);
				base.TermStore.Sandbox.FlushSandboxItem(term3.GetSandboxItem());
			}
			foreach (KeyValuePair<int, string> description in sharedTerm.Descriptions)
			{
				sharedTerm3.Descriptions[description.Key] = description.Value;
			}
			if (!isCurrentTermChild)
			{
				foreach (KeyValuePair<int, string> defaultLabel in sharedTerm.DefaultLabels)
				{
					sharedTerm3.DefaultLabels[defaultLabel.Key] = GenerateCopiedName(sharedTerm, defaultLabel.Value, defaultLabel.Key);
				}
			}
			foreach (KeyValuePair<int, List<string>> nonDefaultLabel in sharedTerm.NonDefaultLabels)
			{
				sharedTerm3.NonDefaultLabels[nonDefaultLabel.Key] = new List<string>(nonDefaultLabel.Value);
			}
			foreach (KeyValuePair<string, string> customProperty in sharedTerm.CustomProperties)
			{
				sharedTerm3.CustomProperties[customProperty.Key] = customProperty.Value;
			}
			sharedTerm3.Memberships.Clear();
			int id = termSet.SharedTermSet.Id;
			SharedTermMembership sharedTermMembership = term2.SharedTerm.Memberships[id];
			SharedTermMembership value = new SharedTermMembership(id, sharedTerm2?.Id ?? 0, sharedTerm3.Id, string.Empty, sharedTermMembership.IsAvailableForTagging, null, isSource: true, null, null, sharedTermMembership.LocalCustomProperties);
			sharedTerm3.Memberships[id] = value;
			if (term3 == null)
			{
				termSet.BeginMembershipUpdate();
				termSet.SharedTermSet.AddRootTermId(term.SharedTerm.Id);
				term.ReplaceSharedTermSet(termSet.SharedTermSet);
			}
			else
			{
				term3.BeginMembershipUpdate();
				term3.SharedTerm.Memberships[termSet.SharedTermSet.Id].ChildTermIds.Add(term.SharedTerm.Id);
			}
			base.TermStore.Sandbox.FlushSandboxItem(term.GetSandboxItem());
			newTerms[sharedTerm.UniqueId] = term;
		}
	}

	private static void AddTermToEndOfCustomSortOrder(TermSetItem parentTermSetItem, Term termToAdd)
	{
		if (string.IsNullOrEmpty(parentTermSetItem.CustomSortOrder))
		{
			parentTermSetItem.CustomSortOrder = termToAdd.Id.ToString();
		}
		else
		{
			parentTermSetItem.CustomSortOrder = parentTermSetItem.CustomSortOrder + ':' + termToAdd.Id.ToString();
		}
	}

	private void AddChildrenForCopy(ref Queue<Term> childTerms, Term parentTerm)
	{
		if (string.IsNullOrEmpty(parentTerm.CustomSortOrder))
		{
			foreach (Term term2 in parentTerm.Terms)
			{
				childTerms.Enqueue(term2);
				AddChildrenForCopy(ref childTerms, term2);
			}
			return;
		}
		List<Guid> sortedChildUniqueIds = parentTerm.GetSortedChildUniqueIds(base.TermStore.WorkingLanguage);
		foreach (Guid item in sortedChildUniqueIds)
		{
			Term term = parentTerm.Terms[item];
			childTerms.Enqueue(term);
			AddChildrenForCopy(ref childTerms, term);
		}
	}

	internal Term CopyTermInSandbox(Term sourceTerm, string owner, bool doCopyChildren)
	{
		_ = sourceTerm.TermSet;
		_ = sourceTerm.SharedTerm;
		Queue<Term> queue = new Queue<Term>();
		queue.Enqueue(sourceTerm);
		Dictionary<Guid, Term> newTerms = new Dictionary<Guid, Term>();
		CopyTermsInSandboxInner(queue, ref newTerms, owner, isCurrentTermChild: false);
		if (doCopyChildren)
		{
			Queue<Term> childTerms = new Queue<Term>();
			AddChildrenForCopy(ref childTerms, sourceTerm);
			CopyTermsInSandboxInner(childTerms, ref newTerms, owner, isCurrentTermChild: true);
		}
		return newTerms[sourceTerm.Id];
	}

	private void MoveTermInSandbox(TermSetItem sourceParent, TermSetItem targetParent)
	{
		BeginMoveWithoutAclCheck();
		sourceParent.BeginMembershipUpdate();
		if (!(sourceParent is Term term))
		{
			sourceParent.SharedTermSet.RemoveRootTermId(base.SharedItem.Id);
		}
		else
		{
			term.SharedTerm.Memberships[SharedTermSet.Id].ChildTermIds.Remove(base.SharedItem.Id);
		}
		targetParent.BeginMembershipUpdate();
		if (!(targetParent is Term term2))
		{
			targetParent.SharedTermSet.AddRootTermId(base.SharedItem.Id);
		}
		else
		{
			term2.SharedTerm.Memberships[term2.TermSet.SharedTermSet.Id].ChildTermIds.Add(base.SharedItem.Id);
		}
		MoveChildTermInSandbox(this, targetParent);
		base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
	}

	internal void PrepareForDeleteRecursively()
	{
		PrepareForDelete();
		foreach (Term term in Terms)
		{
			term.PrepareForDeleteRecursively();
		}
	}

	internal void PrepareForDelete()
	{
		if (ReusedTerms.Count == 1 && ReusedTerms[0].TermSet.Type == TermSetType.Orphaned)
		{
			TermSet orphanedTermsTermSet = base.TermStore.OrphanedTermsTermSet;
			Term term = ReusedTerms[0];
			BeginUpdateWithoutAclCheck();
			if (term.IsSourceTerm)
			{
				Membership.IsSource = true;
				SharedTerm.Memberships[orphanedTermsTermSet.InternalId].IsSource = false;
				base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
			}
			BeginDeleteWithoutAclCheck();
			SharedTerm.Memberships.Remove(orphanedTermsTermSet.InternalId);
			orphanedTermsTermSet.BeginMembershipUpdate();
			orphanedTermsTermSet.SharedTermSet.RemoveRootTermId(base.InternalId);
			base.TermStore.Sandbox.FlushSandboxItem(term.GetSandboxItem());
		}
		else if (IsReused && IsSourceTerm && ReusedTerms.Count != ReusedPinnedTerms.Count)
		{
			if (SharedTermSet.UniqueId == base.TermStore.SharedTermStore.OrphanedTermSetId)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotDeleteReusedTermInOrphanTermSet"));
			}
			Term term2 = base.TermStore.OrphanedTermsTermSet.ReuseTermWithoutValidation(this, reassignSourceTerm: true);
			ULS.SendTraceTag(830040434u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Trying to move the source Term '{0}' to Orphaned Terms TermSet", term2.Name);
		}
		else
		{
			BeginMembershipUpdate();
		}
	}

	internal void PrepareForTermSetCopyRecursively(TermSet targetTermSet)
	{
		PrepareForTermSetCopy(targetTermSet);
		foreach (Term term in Terms)
		{
			term.PrepareForTermSetCopyRecursively(targetTermSet);
		}
	}

	internal void PrepareForTermSetCopy(TermSet targetTermSet)
	{
		BeginMembershipUpdate();
		SharedTermMembership membership = Membership;
		SharedTermMembership value = new SharedTermMembership(targetTermSet.SharedTermSet.Id, membership.ParentTermId, membership.TermId, string.Empty, membership.IsAvailableForTagging, membership.CustomSortOrder, isSource: false, membership.ChildTermIds, membership.SortedChildUniqueIds, membership.LocalCustomProperties, membership.PinSourceTermSetId);
		SharedTerm.EnsureItemNotInCache();
		SharedTerm.Memberships[targetTermSet.SharedTermSet.Id] = value;
	}

	internal override List<SharedTerm> GetDescendentTerms()
	{
		return base.TermStore.ObjectManager.GetDescendentTerms(SharedTermSetId, SharedTerm.Id);
	}

	internal override List<Guid> GetSortedChildUniqueIds(int locale)
	{
		List<Guid> list = Membership.GetSortedChildUniqueIds(locale);
		if (list == null)
		{
			bool flag = true;
			List<SharedTerm> list2 = new List<SharedTerm>();
			base.TermStore.Cache.GetItemsFromSandboxOrCache(list2, base.TermStore, ChildTermIdList, ItemType.Term, out var missingIdList);
			if (missingIdList.Count > 0)
			{
				flag = false;
			}
			if (flag)
			{
				list = new List<Guid>();
				list2.Sort(new SharedTermNameComparer(base.TermStore.DefaultLanguage, locale));
				foreach (SharedTerm item in list2)
				{
					list.Add(item.UniqueId);
				}
			}
			else
			{
				list = base.TermStore.DataAccessManager.GetSortedChildTermIds(SharedTermSetId, SharedTerm.Id, locale);
			}
			if (!string.IsNullOrEmpty(CustomSortOrder))
			{
				list = CommonUtilities.MergeSortOrder(list, CustomSortOrder);
			}
			Membership.SortedChildUniqueIds[locale] = list;
			UpdateCachedItem();
		}
		return list;
	}

	internal static string CompressGuid(Guid id)
	{
		return Convert.ToBase64String(id.ToByteArray(), Base64FormattingOptions.None);
	}

	internal static Guid DecompressGuid(string guid)
	{
		try
		{
			return new Guid(Convert.FromBase64String(guid));
		}
		catch (FormatException)
		{
			return Guid.Empty;
		}
	}

	internal void GetSearchData(bool includeTermSetData, out string pathInfo, out string labelInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(CompressGuid(TermSet.TermStore.Id));
		stringBuilder.Append("|");
		stringBuilder.Append(CompressGuid(TermSet.Id));
		if (includeTermSetData)
		{
			Term term = this;
			do
			{
				stringBuilder.Append("|");
				stringBuilder.Append(CompressGuid(term.Id));
				term = term.Parent;
			}
			while (term != null && stringBuilder.Length < 230);
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		if (Name.Length > 50)
		{
			stringBuilder2.Append(Name.Substring(0, 50));
		}
		else
		{
			stringBuilder2.Append(Name);
		}
		stringBuilder2.Append("#");
		stringBuilder2.Append((char)checked((ushort)base.TermStore.DefaultLanguage));
		stringBuilder2.Append("|");
		foreach (Label label in Labels)
		{
			if (label.IsDefaultForLanguage && label.Value != Name)
			{
				if (label.Value.Length > 50)
				{
					stringBuilder2.Append(label.Value.Substring(0, 50));
				}
				else
				{
					stringBuilder2.Append(label.Value);
				}
				stringBuilder2.Append("#");
				stringBuilder2.Append((char)checked((ushort)label.Language));
				stringBuilder2.Append("|");
			}
		}
		pathInfo = stringBuilder.ToString();
		labelInfo = stringBuilder2.ToString();
		if (labelInfo.Length > 255)
		{
			labelInfo = labelInfo.Substring(0, 254);
		}
		if (labelInfo.Length > 255)
		{
			labelInfo = labelInfo.Substring(0, 254);
		}
	}

	internal override TermSet GetAssociatedTermSet()
	{
		return TermSet;
	}

	internal void ReplaceSharedTermSet(SharedTermSet termSet)
	{
		SharedTermSetId = termSet.Id;
	}

	internal Dictionary<Guid, string> GetAssociations()
	{
		return LoadAssocProperties();
	}

	public void AddAssociation(Guid termId, string userName)
	{
		Dictionary<Guid, string> dictionary = LoadAssocProperties();
		if (!dictionary.ContainsKey(termId) && !string.IsNullOrEmpty(userName))
		{
			dictionary[termId] = userName;
		}
		SaveAssocProperties(dictionary);
	}

	internal void RemoveAssociation(Guid termId)
	{
		Dictionary<Guid, string> dictionary = LoadAssocProperties();
		if (dictionary.ContainsKey(termId))
		{
			dictionary.Remove(termId);
		}
		SaveAssocProperties(dictionary);
	}

	private Dictionary<Guid, string> LoadAssocProperties()
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		string value = "";
		if (CustomProperties.TryGetValue("_Sys_HashAssoc", out value) && value != null)
		{
			string[] array = value.Split(assocPropertyDelimiters, StringSplitOptions.None);
			if (array.Length % 2 != 0)
			{
				ULS.SendTraceTag(2476104u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hashtag {0} has bad data in the sys_HashAssoc field.  Value was {1}. The data is cleared", Name, value);
				return dictionary;
			}
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						dictionary[new Guid(array[i])] = array[++i];
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(2476105u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hashtag {0} has bad data in the sys_HashAssoc field.  Value was {1}. Skipping over association", Name, value);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(2476106u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hashtag {0} has bad data in the sys_HashAssoc field.  Value was {1}. Skipping over association", Name, value);
					}
				}
			}
		}
		return dictionary;
	}

	private void SaveAssocProperties(Dictionary<Guid, string> assocProperties)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<Guid, string> assocProperty in assocProperties)
		{
			if (!flag)
			{
				stringBuilder.Append("||");
			}
			else
			{
				flag = false;
			}
			stringBuilder.Append(assocProperty.Key.ToString());
			stringBuilder.Append("||");
			stringBuilder.Append(assocProperty.Value);
		}
		SetCustomProperty("_Sys_HashAssoc", stringBuilder.ToString());
	}

	private void AddChildTerm(Term childTerm)
	{
		BeginMembershipUpdate();
		SharedTerm.Memberships[SharedTermSetId].ChildTermIds.Add(childTerm.SharedTerm.Id);
		foreach (Term reusedTerm in ReusedTerms)
		{
			if (reusedTerm.PinSourceTermSetId == SharedTermSetId)
			{
				reusedTerm.ReuseTermWithoutValidation(childTerm, reassignSourceTerm: false, withPinning: true);
			}
		}
	}

	private void DeleteCustomProperty(string name, bool isLocal)
	{
		ULS.SendTraceTag(284107u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Term.DeleteCustomProperty(string, bool)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		if (!isLocal)
		{
			EnsureNotPinned();
		}
		BeginUpdate(TaxonomyRights.EditTerm, !isLocal);
		if (isLocal)
		{
			if (name == null)
			{
				Membership.LocalCustomProperties.Clear();
			}
			else
			{
				TermSetItem.DeleteCustomPropertyWithoutSecurityCheck(Membership.LocalCustomProperties, name);
			}
		}
		else if (name == null)
		{
			SharedTerm.CustomProperties.Clear();
		}
		else
		{
			DeleteCustomPropertyWithoutSecurityCheck(name);
		}
		ULS.SendTraceTag(284108u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Term.DeleteCustomProperty(string, bool)");
	}

	internal List<string> GetSiblingNames(int lcid)
	{
		List<string> list = new List<string>();
		TermSetItem termSetItem = null;
		termSetItem = ((Parent != null) ? ((TermSetItem)Parent) : ((TermSetItem)TermSet));
		foreach (Term term in termSetItem.Terms)
		{
			list.Add(term.GetEffectiveDefaultLabel(lcid));
		}
		return list;
	}

	private bool ContainsReusedTerms(TermSet targetTermSet)
	{
		bool flag = false;
		List<Term> list = new List<Term>();
		if (!TryGetTermsRecursively(list, includeDeprecated: true))
		{
			GetDescendentTerms();
			flag = IsTermReusedInTargetTermSetRecursively(targetTermSet);
		}
		else
		{
			flag = IsTermReusedInTargetTermSet(targetTermSet);
			if (!flag)
			{
				foreach (Term item in list)
				{
					if (item != null && item.IsTermReusedInTargetTermSet(targetTermSet))
					{
						flag = true;
						break;
					}
				}
			}
		}
		return flag;
	}

	private bool IsTermReusedInTargetTermSetRecursively(TermSet targetTermSet)
	{
		bool flag = false;
		flag = IsTermReusedInTargetTermSet(targetTermSet);
		if (!flag)
		{
			foreach (Term term in Terms)
			{
				if (term.IsTermReusedInTargetTermSetRecursively(targetTermSet))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	private bool IsTermReusedInTargetTermSet(TermSet targetTermSet)
	{
		bool result = false;
		foreach (Term reusedTerm in ReusedTerms)
		{
			if (reusedTerm.TermSet.Id == targetTermSet.Id)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void MoveChildTermInSandbox(Term childTerm, TermSetItem parentItem)
	{
		SharedTermSet sharedTermSet = childTerm.SharedTermSet;
		int id = sharedTermSet.Id;
		int id2 = parentItem.SharedTermSet.Id;
		SharedTermMembership sharedTermMembership = childTerm.SharedTerm.Memberships[id];
		int parentTermId = 0;
		Term term = parentItem as Term;
		if (term != null)
		{
			parentTermId = parentItem.SharedItem.Id;
		}
		int pinSourceTermSetId = ((term == null || !term.IsPinned) ? sharedTermMembership.PinSourceTermSetId : term.PinSourceTermSetId);
		SharedTermMembership value = new SharedTermMembership(id2, parentTermId, childTerm.SharedTerm.Id, string.Empty, sharedTermMembership.IsAvailableForTagging, sharedTermMembership.CustomSortOrder, sharedTermMembership.IsSource, sharedTermMembership.ChildTermIds, null, sharedTermMembership.LocalCustomProperties, pinSourceTermSetId);
		childTerm.SharedTerm.EnsureItemNotInCache();
		childTerm.SharedTerm.Memberships.Remove(id);
		childTerm.SharedTerm.Memberships[id2] = value;
		childTerm.SharedTermSetId = parentItem.SharedTermSet.Id;
		if (id == id2)
		{
			return;
		}
		List<SharedTerm> terms = base.TermStore.ObjectManager.GetTerms(sharedTermMembership.ChildTermIds);
		foreach (SharedTerm item in terms)
		{
			Term term2 = new Term(item, sharedTermSet, base.TermStore);
			term2.BeginMembershipUpdate();
			MoveChildTermInSandbox(term2, childTerm);
		}
	}

	private TermCollection ConvertToTermCollection(List<SharedTerm> sharedTerms, bool shouldSort)
	{
		Collection<Term> collection = new Collection<Term>();
		if (sharedTerms != null)
		{
			foreach (SharedTerm sharedTerm in sharedTerms)
			{
				Term term = TryCreateTerm(sharedTerm, SharedTermSet, base.TermStore);
				if (term != null)
				{
					collection.Add(term);
				}
			}
		}
		List<Guid> customSortOrder = null;
		if (shouldSort)
		{
			customSortOrder = CommonUtilities.GetCustomSortOrder(CustomSortOrder);
		}
		return new TermCollection(collection, shouldSort, customSortOrder);
	}

	private void CheckPermissionOnSourceTerm(TaxonomyRights permissions)
	{
		if (!IsSourceTerm)
		{
			bool flag = false;
			if (SourceTerm == null || !Security.DoesUserHavePermissions(permissions, SourceTerm.Acl, base.TermStore, SourceTerm.ParentGroup, SourceTerm.TermSet))
			{
				throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
			}
		}
	}

	private void PinSyncMove(List<Term> pinnedTerms, TermSet sourceTermSet, Term newParentTerm)
	{
		base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
		Dictionary<int, Term> dictionary = new Dictionary<int, Term>();
		foreach (Term pinnedTerm in pinnedTerms)
		{
			dictionary[pinnedTerm.TermSet.InternalId] = pinnedTerm;
		}
		foreach (Term reusedTerm in newParentTerm.ReusedTerms)
		{
			if (reusedTerm.TermSet.Type == TermSetType.Orphaned)
			{
				continue;
			}
			int internalId = reusedTerm.TermSet.InternalId;
			if (reusedTerm.PinSourceTermSetId == sourceTermSet.InternalId)
			{
				if (dictionary.ContainsKey(internalId))
				{
					Term term = dictionary[internalId];
					term.MoveTermInSandbox(term.ParentItem, reusedTerm);
					dictionary.Remove(internalId);
				}
				else
				{
					reusedTerm.ReuseTermCore(this, reuseBranch: true, withPinning: true);
				}
			}
		}
		if (dictionary.Count <= 0)
		{
			return;
		}
		foreach (Term value in dictionary.Values)
		{
			if (!value.IsPinnedRoot)
			{
				value.DeleteCore();
			}
		}
	}

	private void MergeTermInSandbox(Term termToMerge)
	{
		UpdateParentsCustomSort(termToMerge.Id.ToString());
		BeginMergeWithoutAclCheck(termToMerge);
		string customSortOrder = CustomSortOrder;
		MergeSharedTerm(termToMerge.SharedTerm);
		base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
		termToMerge.GetSandboxItem().RefreshOriginalSharedItem();
		if (base.TermStore.ItemMap.TryGetTerm(SharedTerm, SharedTermSet, out var term))
		{
			term.ReplaceSharedItem(termToMerge.SharedTerm);
		}
		MergeCustomSortOrder(customSortOrder, termToMerge);
	}

	private void MergeCustomSortOrder(string sourceSortOrder, Term targetTerm)
	{
		SharedTerm.EnsureItemNotInCache();
		string customSortOrder = targetTerm.CustomSortOrder;
		if (!string.IsNullOrEmpty(customSortOrder))
		{
			if (!string.IsNullOrEmpty(sourceSortOrder))
			{
				if (customSortOrder.EndsWith(new string(':', 1), StringComparison.Ordinal))
				{
					targetTerm.CustomSortOrder = customSortOrder + sourceSortOrder;
				}
				else
				{
					targetTerm.CustomSortOrder = customSortOrder + ':' + sourceSortOrder;
				}
			}
		}
		else if (!string.IsNullOrEmpty(sourceSortOrder))
		{
			List<Guid> list = targetTerm.GetSortedChildUniqueIds(base.TermStore.WorkingLanguage);
			if (list == null)
			{
				list = base.TermStore.DataAccessManager.GetSortedChildTermIds(targetTerm.TermSet.InternalId, targetTerm.InternalId, base.TermStore.WorkingLanguage);
			}
			targetTerm.CustomSortOrder = CommonUtilities.GetListString(list, ':') + ':' + sourceSortOrder;
		}
	}

	private void MergeSharedTerm(SharedTerm termToMerge)
	{
		SharedTerm sharedTerm = SharedTerm;
		sharedTerm.MergeLabels(termToMerge);
		sharedTerm.MergeDescriptions(termToMerge);
		sharedTerm.MergeCustomProperties(termToMerge);
		sharedTerm.MergeMemberships(termToMerge, base.TermStore.OrphanedTermsTermSet.SharedTermSet.Id, out var childTermsToModify, out var parentTermsToModify, out var parentTermSetsToModify);
		FetchMergeRelatedObjects(childTermsToModify, parentTermsToModify, parentTermSetsToModify);
		UpdateChildTermsForMerge(childTermsToModify, termToMerge.Id);
		UpdateParentTermsForMerge(parentTermsToModify, termToMerge.Id);
		UpdateTermSetForMerge(parentTermSetsToModify, termToMerge.Id);
		termToMerge.MergedUniqueIds.Add(termToMerge.UniqueId);
	}

	private void FetchMergeRelatedObjects(Dictionary<int, List<int>> childTermsToModify, Dictionary<int, int> parentTermsToModify, List<int> parentTermSetsToModify)
	{
		List<int> list = new List<int>();
		foreach (List<int> value in childTermsToModify.Values)
		{
			list.AddRange(value);
		}
		list.AddRange(parentTermsToModify.Values);
		ICollection<int> listWithoutDuplicates = CommonUtilities.GetListWithoutDuplicates(list);
		ICollection<int> listWithoutDuplicates2 = CommonUtilities.GetListWithoutDuplicates(parentTermSetsToModify);
		base.TermStore.ObjectManager.GetTermSets(listWithoutDuplicates2);
		base.TermStore.ObjectManager.GetTerms(listWithoutDuplicates);
	}

	private void UpdateChildTermsForMerge(Dictionary<int, List<int>> childTermsToModify, int mergedTargetTermId)
	{
		foreach (int key in childTermsToModify.Keys)
		{
			SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(key);
			if (termSet != null)
			{
				foreach (int item in childTermsToModify[key])
				{
					SharedTerm term = base.TermStore.ObjectManager.GetTerm(item);
					if (term == null)
					{
						ULS.SendTraceTag(862155886u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Cannot find Term with Id '{0}'", item);
						break;
					}
					Term term2 = TryCreateTerm(term, termSet, base.TermStore);
					if (term2 == null)
					{
						ULS.SendTraceTag(862155887u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "User does not have enough rights to acccess the child Term '{0}' for merge.", item);
						throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissionsToMerge"));
					}
					if (term.Memberships.ContainsKey(key))
					{
						term2.BeginMembershipUpdate();
						term2.SharedTerm.Memberships[key].ParentTermId = mergedTargetTermId;
					}
					else
					{
						ULS.SendTraceTag(862155888u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Child Term '{0}' does not exist in the TermSet '{1}' anymore", item, key);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(862155889u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Skip missing TermSet '{0}' when updating for Term merge. '{1}'", key, mergedTargetTermId);
			}
		}
	}

	private void UpdateParentTermsForMerge(Dictionary<int, int> parentTermsToModify, int mergedTargetTermId)
	{
		foreach (KeyValuePair<int, int> item in parentTermsToModify)
		{
			int key = item.Key;
			SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(key);
			SharedTerm term = base.TermStore.ObjectManager.GetTerm(item.Value);
			if (termSet != null && term != null)
			{
				Term term2 = TryCreateTerm(term, termSet, base.TermStore);
				if (term2 == null)
				{
					ULS.SendTraceTag(862155891u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "User does not have enough rights to acccess the parent Term '{0}' for merge.", item.Value);
					throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissionsToMerge"));
				}
				if (term.Memberships.ContainsKey(key))
				{
					term2.BeginMembershipUpdate();
					List<int> childTermIds = term2.SharedTerm.Memberships[key].ChildTermIds;
					if (childTermIds.Contains(SharedTerm.Id))
					{
						childTermIds.Remove(SharedTerm.Id);
					}
					if (!childTermIds.Contains(mergedTargetTermId))
					{
						childTermIds.Add(mergedTargetTermId);
					}
				}
				else
				{
					ULS.SendTraceTag(862155892u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TODO");
				}
			}
			else
			{
				ULS.SendTraceTag(862155893u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Skip parent Term '{0}' because TermSet '{1}' or the parent Term cannot be found when updating for Term merge. '{2}'", item.Value, key, mergedTargetTermId);
			}
		}
	}

	private void UpdateTermSetForMerge(List<int> parentTermSetsToModify, int mergedTargetTermId)
	{
		foreach (int item in parentTermSetsToModify)
		{
			SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(item);
			if (termSet != null)
			{
				TermSet termSet2 = TermSet.TryCreateTermSet(termSet, base.TermStore);
				if (termSet2 == null)
				{
					ULS.SendTraceTag(862155895u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "User does not have enough rights to acccess the TermSet '{0}' for merge.", item);
					throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissionsToMerge"));
				}
				termSet2.BeginMembershipUpdate();
				if (termSet2.ChildTermIdList.Contains(SharedTerm.Id))
				{
					termSet2.ChildTermIdList.Remove(SharedTerm.Id);
				}
				if (termSet2.Type != TermSetType.Orphaned && !termSet2.ChildTermIdList.Contains(mergedTargetTermId))
				{
					termSet2.ChildTermIdList.Add(mergedTargetTermId);
				}
			}
			else
			{
				ULS.SendTraceTag(862156084u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Skip the missing TermSet '{0}' when updating parent TermSets for Term merge '{1}'.", item, mergedTargetTermId);
			}
		}
	}

	private TermCollection SearchTermByLabel(string termLabel, int? lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		List<SharedTerm> sharedTerms = base.TermStore.ObjectManager.SearchTermByLabel(SharedTermSetId, SharedTerm.Id, termLabel, lcid, defaultLabelOnly, includeIdPath: false, stringMatchOption, resultCollectionSize, getFullPath: false, null, trimUnavailable);
		return TermCollection.CreateTermCollection(sharedTerms, SharedTermSet, base.TermStore, shouldSort: false);
	}

	private void ValidateMergeRights(Term termToMerge)
	{
		Security.CheckPermissions(TaxonomyRights.EditTerm, Acl, base.TermStore, ParentGroup, TermSet);
		Security.CheckPermissions(TaxonomyRights.EditTerm, termToMerge.Acl, base.TermStore, termToMerge.ParentGroup, termToMerge.TermSet);
	}

	private void ValidateReusedTermsForMerge(Term termToMerge)
	{
		SharedTerm sharedTerm = termToMerge.SharedTerm;
		foreach (int key in SharedTerm.Memberships.Keys)
		{
			if (sharedTerm.Memberships.ContainsKey(key))
			{
				SharedTermMembership sharedTermMembership = SharedTerm.Memberships[key];
				SharedTermMembership sharedTermMembership2 = sharedTerm.Memberships[key];
				if (sharedTermMembership.ParentTermId != sharedTermMembership2.ParentTermId)
				{
					throw new TermStoreOperationException(Resources.GetString("ErrorInvalidMerge"));
				}
			}
		}
	}
}
