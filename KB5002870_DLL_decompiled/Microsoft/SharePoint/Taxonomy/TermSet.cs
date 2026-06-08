using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "E26FEB13-2940-4db9-A52B-12B160113A80", FactoryType = typeof(TaxonomyClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TermSet : TermSetItem
{
	private static readonly Guid GetAllTermsIncludeDeprecatedGuid = new Guid("9e0b5045-1d77-4c0c-8075-99c7ed43aacd");

	private Dictionary<int, string> names;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Description
	{
		get
		{
			ULS.SendTraceTag(845510758u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Description");
			EnsureValidItem();
			string description = SharedTermSet.Description;
			ULS.SendTraceTag(845510759u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.Description");
			return description;
		}
		set
		{
			ULS.SendTraceTag(845510760u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.Description");
			EnsureValidItem();
			EnsureNotOrphanedTermsOrHashTagsTermSet();
			BeginUpdate(TaxonomyRights.EditTermSet);
			CommonValidator.ValidateDescription(value, "Description");
			SharedTermSet.Description = value;
			ULS.SendTraceTag(845510761u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.Description");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Group Group
	{
		get
		{
			ULS.SendTraceTag(845510762u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Group");
			EnsureValidItem();
			Group parentGroup = ParentGroup;
			ULS.SendTraceTag(845510763u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.Group");
			return parentGroup;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool IsAvailableForTagging
	{
		get
		{
			ULS.SendTraceTag(845510764u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.IsAvailableForTagging");
			EnsureValidItem();
			bool isAvailableForTagging = SharedTermSet.IsAvailableForTagging;
			ULS.SendTraceTag(845510765u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.IsAvailableForTagging");
			return isAvailableForTagging;
		}
		set
		{
			ULS.SendTraceTag(845510766u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.IsAvailableForTagging");
			EnsureValidItem();
			EnsureNotOrphanedTermsOrHashTagsTermSet();
			BeginUpdate(TaxonomyRights.EditTermSet);
			if (SharedTermSet.Type == TermSetType.Orphaned)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorModifyOrphanedTermSet"));
			}
			SharedTermSet.IsAvailableForTagging = value;
			ULS.SendTraceTag(845510767u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.IsAvailableForTagging");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsOpenForTermCreation
	{
		get
		{
			ULS.SendTraceTag(845510768u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.IsOpenForTermCreation");
			EnsureValidItem();
			bool isOpen = SharedTermSet.IsOpen;
			ULS.SendTraceTag(845510769u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.IsOpenForTermCreation");
			return isOpen;
		}
		set
		{
			ULS.SendTraceTag(845510770u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.IsOpenForTermCreation");
			EnsureValidItem();
			EnsureNotOrphanedTermsOrHashTagsTermSet();
			BeginUpdate(TaxonomyRights.EditTermSet);
			if (SharedTermSet.Type == TermSetType.Orphaned)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorModifyOrphanedTermSet"));
			}
			SharedTermSet.IsOpen = value;
			ULS.SendTraceTag(845510771u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.IsOpenForTermCreation");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string Name
	{
		get
		{
			ULS.SendTraceTag(845510772u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Name");
			EnsureValidItem();
			string name = SharedTermSet.GetName(Names, base.TermStore.WorkingLanguage, base.TermStore.DefaultLanguage);
			ULS.SendTraceTag(845510773u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Name");
			return name;
		}
		set
		{
			ULS.SendTraceTag(845510774u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.Name");
			EnsureValidItem();
			EnsureNotOrphanedTermsOrHashTagsTermSet();
			if (SharedTermSet.Type != TermSetType.Regular)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotRenameSystemTermSet"));
			}
			SetName(value, base.TermStore.WorkingLanguage);
			ULS.SendTraceTag(845510775u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.Name");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string Owner
	{
		get
		{
			ULS.SendTraceTag(845510776u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Owner");
			EnsureValidItem();
			string owner = SharedTermSet.Owner;
			ULS.SendTraceTag(845510777u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.Owner");
			return owner;
		}
		set
		{
			ULS.SendTraceTag(845510778u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.Owner");
			EnsureValidItem();
			EnsureNotOrphanedTermsTermSet();
			BeginUpdate(TaxonomyRights.EditTermSet);
			SetOwnerWithoutPermissionCheck(value, "value", doValidateOwnerName: true);
			ULS.SendTraceTag(845510960u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.Owner");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string CustomSortOrder
	{
		get
		{
			EnsureValidItem();
			return SharedTermSet.CustomSortOrder;
		}
		set
		{
			ULS.SendTraceTag(1647802991u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.CustomSortOrder");
			EnsureValidItem();
			EnsureNotOrphanedTermsOrHashTagsTermSet();
			BeginUpdate(TaxonomyRights.EditTermSet);
			SharedTermSet.CustomSortOrder = value;
			ULS.SendTraceTag(1647802992u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.CustomSortOrder");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<string> Stakeholders
	{
		get
		{
			ULS.SendTraceTag(845510961u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Stakeholders");
			EnsureValidItem();
			List<string> stakeholderCollection = SharedTermSet.GetStakeholderCollection();
			ReadOnlyCollection<string> result = new ReadOnlyCollection<string>(stakeholderCollection);
			ULS.SendTraceTag(845510962u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.Stakeholders");
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Contact
	{
		get
		{
			EnsureValidItem();
			return SharedTermSet.Contact;
		}
		set
		{
			ULS.SendTraceTag(1647802993u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermSet.Contact");
			EnsureValidItem();
			EnsureNotOrphanedTermsTermSet();
			BeginUpdate(TaxonomyRights.EditTermSet);
			SharedTermSet.Contact = value;
			ULS.SendTraceTag(1647802994u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermSet.Contact");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override TermCollection Terms
	{
		get
		{
			ULS.SendTraceTag(845510963u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermSet.Terms");
			EnsureValidItem();
			List<SharedTerm> list = null;
			bool flag = false;
			if (!base.TermStore.IsOnline || !SharedTermSet.InCache)
			{
				list = base.TermStore.ObjectManager.GetTerms(SharedTermSet.RootTermIds);
				flag = true;
			}
			else
			{
				list = base.TermStore.ObjectManager.GetTerms(GetSortedChildUniqueIds(base.TermStore.WorkingLanguage));
				flag = false;
			}
			TermCollection result = TermCollection.CreateTermCollection(list, SharedTermSet, base.TermStore, flag);
			ULS.SendTraceTag(845510964u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermSet.Terms");
			return result;
		}
	}

	internal override ItemType ItemType => ItemType.TermSet;

	internal bool IsHashTagsTermSet => SharedTermSet.IsHashTagsTermSet;

	internal string CanonicalId => TaxonomyClientObjectFactory.GetCanonicalId(this);

	internal override SharedTermSet SharedTermSet => base.SharedItem as SharedTermSet;

	internal override List<int> ChildTermIdList => SharedTermSet.RootTermIds;

	internal int TermsCount => SharedTermSet.RootTermIds.Count;

	internal TermSetType Type => SharedTermSet.Type;

	internal string NameInCurrentLcid
	{
		get
		{
			string result = null;
			if (Names.ContainsKey(base.TermStore.WorkingLanguage))
			{
				result = Names[base.TermStore.WorkingLanguage];
			}
			return result;
		}
	}

	internal Dictionary<int, string> Names
	{
		get
		{
			if (names == null)
			{
				names = SharedTermSet.ParseTermSetName();
			}
			return names;
		}
	}

	[ClientCallable(Name = "Names", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Dictionary<string, string> NamesCsom
	{
		get
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<int, string> name in Names)
			{
				dictionary[name.Key.ToString(CultureInfo.InvariantCulture)] = name.Value;
			}
			return dictionary;
		}
	}

	internal static TermSet TryCreateTermSet(SharedTermSet sharedTermSet, TermStore termStore)
	{
		CommonUtilities.ConfirmNotNull(sharedTermSet, "sharedTermSet");
		CommonUtilities.ConfirmNotNull(termStore, "termStore");
		if (!termStore.ItemMap.TryGetTermSet(sharedTermSet, out var termSet))
		{
			termSet = new TermSet(sharedTermSet, termStore);
			termStore.ItemMap.AddItem(termSet);
		}
		else
		{
			termSet.ReplaceSharedItem(sharedTermSet);
		}
		if (!termStore.IsElevated && !Security.CanUserSeeTermSet(termSet))
		{
			return null;
		}
		return termSet;
	}

	internal static TermSet CreateTermSetInSandbox(string name, Guid newTermSetId, int groupId, TermStore termStore, int lcid)
	{
		string allNames = CreateAllNames(termStore, name, lcid);
		SharedTermSet sharedTermSet = new SharedTermSet(allNames, newTermSetId, groupId, termStore.GetTemporaryNewItemId(), termStore.PartitionId);
		TermSet termSet = new TermSet(sharedTermSet, termStore);
		termSet.BeginCreateWithoutAclCheck();
		Group obj = termSet.Group;
		obj.BeginMembershipUpdate();
		obj.SharedGroup.TermSetIds.Add(termSet.SharedTermSet.Id);
		return termSet;
	}

	private TermSet(SharedTermSet sharedTermSet, TermStore termStore)
		: base(sharedTermSet, termStore)
	{
	}

	private TermSet()
	{
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void AddStakeholder(string stakeholderName)
	{
		ULS.SendTraceTag(845510502u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.AddStakeholder(string)");
		EnsureValidItem();
		BeginUpdate(TaxonomyRights.EditTermSet);
		CommonValidator.ValidateUserName(base.TermStore.Session, stakeholderName, "stakeholderName");
		SharedTermSet.AddStakeholder(stakeholderName);
		ULS.SendTraceTag(845510503u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.AddStakeholder(string)");
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet Copy()
	{
		ULS.SendTraceTag(845510504u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.Copy()");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		Security.CheckPermissions(TaxonomyRights.EditTermSet, Acl, base.TermStore, ParentGroup, this);
		if (SharedTermSet.Type != TermSetType.Regular)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotCopySystemTermSet"));
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>(Names);
		List<int> list = new List<int>(dictionary.Keys);
		foreach (int item in list)
		{
			dictionary[item] = CommonUtilities.GetCopiedName(dictionary[item], GetSiblingNames(item));
		}
		string allNames = SharedTermSet.GetAllNames(dictionary);
		TermSet termSet = CopyTermSetInSandbox(allNames, SharedTermSet.Owner, SharedTermSet.CustomSortOrder);
		base.TermStore.Sandbox.FlushSandboxItem(termSet.GetSandboxItem());
		ULS.SendTraceTag(845510505u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.Copy()");
		return termSet;
	}

	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override void Delete()
	{
		ULS.SendTraceTag(845510506u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.Delete()");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		Security.CheckPermissions(TaxonomyRights.EditTermSet, Acl, base.TermStore, ParentGroup, this);
		if (SharedTermSet.Type != TermSetType.Regular)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotDeleteSystemTermSet"));
		}
		PrepareDescendentsForDelete();
		BeginDeleteWithoutAclCheck();
		Group obj = Group;
		obj.BeginMembershipUpdate();
		obj.SharedGroup.TermSetIds.Remove(SharedTermSet.Id);
		base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
		ULS.SendTraceTag(845510507u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.Delete()");
	}

	public override void DeleteCustomProperty(string name)
	{
		ULS.SendTraceTag(82892u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.DeleteCustomProperty(string)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		BeginUpdate(TaxonomyRights.EditTermSet);
		DeleteCustomPropertyWithoutSecurityCheck(name);
		ULS.SendTraceTag(82893u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.DeleteCustomProperty(string)");
	}

	public override void DeleteAllCustomProperties()
	{
		ULS.SendTraceTag(869333u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.DeleteAllCustomProperties()");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		BeginUpdate(TaxonomyRights.EditTermSet);
		SharedTermSet.CustomProperties.Clear();
		ULS.SendTraceTag(869334u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.DeleteAllCustomProperties()");
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void DeleteStakeholder(string stakeholderName)
	{
		ULS.SendTraceTag(845510508u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.DeleteStakeholder(string)");
		EnsureValidItem();
		BeginUpdate(TaxonomyRights.EditTermSet);
		if (!SharedTermSet.DeleteStakeholder(stakeholderName))
		{
			throw new ArgumentException(Resources.GetString("ErrorUnknownStakeholderName"), "stakeholderName");
		}
		ULS.SendTraceTag(845510509u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.DeleteStakeholder(string)");
	}

	[ClientCallable(Name = "ExportObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Export()
	{
		ULS.SendTraceTag(845510510u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.Export()");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		ULS.SendTraceTag(845510511u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.Export()");
		throw new NotImplementedException();
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetAllTerms()
	{
		ULS.SendTraceTag(845510512u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetAllTerms()");
		if (Type == TermSetType.Keyword || SharedTermSet.IsHashTagsTermSet)
		{
			StackTrace stackTrace = new StackTrace();
			ULS.SendTraceTag(2365020u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetAllTerms is called for keyword or hashtag term set {0} from callstack {1}", base.Id.ToString(), stackTrace.ToString());
		}
		EnsureValidItem();
		List<SharedTerm> termSetWithAllTerms = base.TermStore.ObjectManager.GetTermSetWithAllTerms(SharedTermSet, includeDeprecated: true, skipCacheSandbox: false);
		TermCollection result = TermCollection.CreateTermCollection(termSetWithAllTerms, SharedTermSet, base.TermStore, shouldSort: true);
		ULS.SendTraceTag(845510513u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetAllTerms()");
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetAllTermsIncludeDeprecated()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (SPKillSwitch.IsActivated(GetAllTermsIncludeDeprecatedGuid, "5/18/2016", "WEX_Taxonomy_GetAllTermsIncludeDeprecated"))
		{
			throw new SPExperimentalFeatureException();
		}
		ULS.SendTraceTag(18974214u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetAllTermsIncludeDeprecated()");
		if (Type == TermSetType.Keyword || SharedTermSet.IsHashTagsTermSet)
		{
			StackTrace stackTrace = new StackTrace();
			ULS.SendTraceTag(18974215u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetAllTermsIncludeDeprecated is called for keyword or hashtag term set {0} from callstack {1}", base.Id.ToString(), stackTrace.ToString());
		}
		EnsureValidItem();
		List<SharedTerm> termSetWithAllTerms = base.TermStore.ObjectManager.GetTermSetWithAllTerms(SharedTermSet, includeDeprecated: true, skipCacheSandbox: true);
		TermCollection result = TermCollection.CreateTermCollection(termSetWithAllTerms, SharedTermSet, base.TermStore, shouldSort: true);
		ULS.SendTraceTag(18974216u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetAllTermsIncludeDeprecated()");
		return result;
	}

	public ChangedItemCollection GetChanges(DateTime startTime)
	{
		ULS.SendTraceTag(845510516u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetChanges(DateTime)");
		EnsureValidItem();
		ChangedItemCollection result = ChangedItemCollection.CreateCollection(base.TermStore.DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), null, SharedTermSet.Id, null, null));
		ULS.SendTraceTag(845510517u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetChanges(DateTime)");
		return result;
	}

	public ChangedItemCollection GetChanges(DateTime startTime, ChangedItemType itemType)
	{
		ULS.SendTraceTag(845510518u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetChanges(DateTime, ChangedItemType)");
		EnsureValidItem();
		ValidateItemType(itemType);
		ChangedItemCollection result = ChangedItemCollection.CreateCollection(base.TermStore.DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), null, SharedTermSet.Id, itemType, null));
		ULS.SendTraceTag(845510519u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetChanges(DateTime, ChangedItemType)");
		return result;
	}

	public ChangedItemCollection GetChanges(DateTime startTime, ChangedItemType itemType, ChangedOperationType operationType)
	{
		ULS.SendTraceTag(845510520u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetChanges(DateTime, ChangedItemType, ChangedOperationType)");
		EnsureValidItem();
		ValidateItemType(itemType);
		ChangedItemCollection result = ChangedItemCollection.CreateCollection(base.TermStore.DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), null, SharedTermSet.Id, itemType, operationType));
		ULS.SendTraceTag(845510521u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetChanges(DateTime, ChangedItemType, ChangedOperationType)");
		return result;
	}

	[ClientCallable(Name = "GetChanges", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal ChangedItemCollection GetChangesCsom(ChangeInformationCsom changeInformation)
	{
		CommonUtilities.ConfirmNotNull(changeInformation, "changeInformation");
		if (changeInformation.WithinTimeSpanInternal.HasValue)
		{
			throw new ArgumentException("changeInformation.WithinTimeSpan");
		}
		if (changeInformation.StartTimeInternal.HasValue)
		{
			if (changeInformation.ItemTypeInternal.HasValue)
			{
				if (changeInformation.OperationTypeInternal.HasValue)
				{
					return GetChanges(changeInformation.StartTimeInternal.Value, changeInformation.ItemTypeInternal.Value, changeInformation.OperationTypeInternal.Value);
				}
				return GetChanges(changeInformation.StartTimeInternal.Value, changeInformation.ItemTypeInternal.Value);
			}
			if (changeInformation.OperationTypeInternal.HasValue)
			{
				throw new ArgumentException("changeInformation.OperationType");
			}
			return GetChanges(changeInformation.StartTimeInternal.Value);
		}
		throw new ArgumentException("changeInformation.StartTime");
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term GetTerm(Guid termId)
	{
		ULS.SendTraceTag(845510522u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetTerm(Guid)");
		EnsureValidItem();
		SharedTerm term = base.TermStore.ObjectManager.GetTerm(termId, SharedTermSet.Id);
		if (term == null)
		{
			return null;
		}
		Term result = Term.TryCreateTerm(term, SharedTermSet, base.TermStore);
		ULS.SendTraceTag(845510704u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerm(Guid)");
		return result;
	}

	[ClientCallable(Name = "GetTerms", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermCollection GetTermsCsom(LabelMatchInformationCsom labelMatchInformation)
	{
		CommonUtilities.ConfirmNotNull(labelMatchInformation, "labelMatchInformation");
		if (labelMatchInformation.TermLabel == null)
		{
			throw new ArgumentNullException("labelMatchInformation.TermLabel");
		}
		if (!labelMatchInformation.TrimUnavailableInternal.HasValue)
		{
			throw new ArgumentNullException("labelMatchInformation.TrimUnavailable");
		}
		if (labelMatchInformation.LcidInternal.HasValue)
		{
			return GetTermsWithLcid(labelMatchInformation);
		}
		return GetTermsWithNoLcid(labelMatchInformation);
	}

	private TermCollection GetTermsWithLcid(LabelMatchInformationCsom labelMatchInformation)
	{
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue && labelMatchInformation.StringMatchOptionInternal.HasValue && labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.Lcid, labelMatchInformation.DefaultLabelOnly, labelMatchInformation.StringMatchOption, labelMatchInformation.ResultCollectionSize, labelMatchInformation.TrimUnavailable);
		}
		if (!labelMatchInformation.DefaultLabelOnlyInternal.HasValue && !labelMatchInformation.StringMatchOptionInternal.HasValue && !labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.Lcid, labelMatchInformation.TrimUnavailable);
		}
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.DefaultLabelOnly");
		}
		if (labelMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.StringMatchOption");
		}
		if (labelMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ResultCollectionSize");
		}
		if (labelMatchInformation.TrimDeprecatedInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.TrimDeprecated");
		}
		if (labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ExcludeKeyword");
		}
		return null;
	}

	private TermCollection GetTermsWithNoLcid(LabelMatchInformationCsom labelMatchInformation)
	{
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue && labelMatchInformation.StringMatchOptionInternal.HasValue && labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.DefaultLabelOnly, labelMatchInformation.StringMatchOption, labelMatchInformation.ResultCollectionSize, labelMatchInformation.TrimUnavailable);
		}
		if (!labelMatchInformation.DefaultLabelOnlyInternal.HasValue && !labelMatchInformation.StringMatchOptionInternal.HasValue && !labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.TrimUnavailable);
		}
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.DefaultLabelOnly");
		}
		if (labelMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.StringMatchOption");
		}
		if (labelMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ResultCollectionSize");
		}
		if (labelMatchInformation.TrimDeprecatedInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.TrimDeprecated");
		}
		if (labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ExcludeKeyword");
		}
		return null;
	}

	public TermCollection GetTerms(Guid[] termIds)
	{
		CommonUtilities.ConfirmNotNull(termIds, "termIds");
		ULS.SendTraceTag(24474566u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetTerms(Guid[]) Count={0}", termIds.Length);
		Guid[] termGuids = termIds.Distinct().ToArray();
		List<SharedTerm> terms = base.TermStore.ObjectManager.GetTerms(termGuids);
		Collection<Term> collection = new Collection<Term>();
		(from sharedTerm in terms?.Where((SharedTerm sharedTerm) => sharedTerm?.Memberships.ContainsKey(base.InternalId) ?? false)
			select Term.TryCreateTerm(sharedTerm, SharedTermSet, base.TermStore) into term
			where term != null
			select term).Aggregate(collection, delegate(Collection<Term> accumulator, Term term)
		{
			accumulator.Add(term);
			return accumulator;
		});
		ULS.SendTraceTag(24474567u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerms(Guid[]) Count={0}", collection.Count);
		return new TermCollection(collection, shouldSort: false);
	}

	public TermCollection GetTerms(string termLabel, bool trimUnavailable)
	{
		ULS.SendTraceTag(845510707u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetTerms(string)");
		EnsureValidItem();
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		TermCollection result = SearchTermByLabel(termLabel, null, defaultLabelOnly: false, StringMatchOption.ExactMatch, 100, trimUnavailable);
		ULS.SendTraceTag(845510708u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerms(string)");
		return result;
	}

	public TermCollection GetTerms(string termLabel, int lcid, bool trimUnavailable)
	{
		ULS.SendTraceTag(845510709u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetTerms(string, int)");
		EnsureValidItem();
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		base.TermStore.ValidateLanguage(lcid);
		TermCollection result = SearchTermByLabel(termLabel, lcid, defaultLabelOnly: false, StringMatchOption.ExactMatch, 100, trimUnavailable);
		ULS.SendTraceTag(845510710u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerms(string, int)");
		return result;
	}

	public TermCollection GetTerms(string termLabel, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(845510711u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetTerms(string, bool, StringMatchOptions, int)");
		EnsureValidItem();
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		TermCollection result = SearchTermByLabel(termLabel, null, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(845510712u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerms(string, bool, StringMatchOptions, int)");
		return result;
	}

	public TermCollection GetTerms(string termLabel, int lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(845510713u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.GetTerms(string, lcid, bool, StringMatchOptions, int)");
		EnsureValidItem();
		base.TermStore.ValidateLanguage(lcid);
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		TermCollection result = SearchTermByLabel(termLabel, lcid, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(845510753u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTerms(string, lcid, bool, StringMatchOptions, int)");
		return result;
	}

	[ClientCallable(Name = "GetTermsWithCustomProperty", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermCollection GetTermsWithCustomPropertyCsom(CustomPropertyMatchInformationCsom customPropertyMatchInformation)
	{
		CommonUtilities.ConfirmNotNull(customPropertyMatchInformation, "customPropertyMatchInformation");
		if (customPropertyMatchInformation.CustomPropertyName == null)
		{
			throw new ArgumentNullException("customPropertyMatchInformation.CustomPropertyName");
		}
		if (!customPropertyMatchInformation.TrimUnavailableInternal.HasValue)
		{
			throw new ArgumentNullException("customPropertyMatchInformation.TrimUnavailable");
		}
		if (customPropertyMatchInformation.CustomPropertyValue != null)
		{
			if (customPropertyMatchInformation.StringMatchOptionInternal.HasValue)
			{
				if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
				{
					return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.StringMatchOption, customPropertyMatchInformation.ResultCollectionSize, customPropertyMatchInformation.TrimUnavailable);
				}
				return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.StringMatchOption, customPropertyMatchInformation.TrimUnavailable);
			}
			if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
			{
				throw new ArgumentException("customPropertyMatchInformation.ResultCollectionSize");
			}
			return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.TrimUnavailable);
		}
		if (customPropertyMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("customPropertyMatchInformation.StringMatchOption");
		}
		if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.ResultCollectionSize, customPropertyMatchInformation.TrimUnavailable);
		}
		return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.TrimUnavailable);
	}

	public TermCollection GetTermsWithCustomProperty(string customPropertyName, bool trimUnavailable)
	{
		EnsureValidItem();
		return GetTermsWithCustomProperty(customPropertyName, 100, trimUnavailable);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(862156087u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Start: TermSet.GetTermsWithCustomProperty(string, int)");
		EnsureValidItem();
		CommonValidator.ValidatePropertyName(customPropertyName, "customPropertyName");
		if (resultCollectionSize <= 0)
		{
			throw new ArgumentOutOfRangeException("resultCollectionSize");
		}
		TermCollection result = SearchTermByProperty(customPropertyName, null, StringMatchOption.ExactMatch, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(862156088u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTermsWithCustomProperty(string, int)");
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, bool trimUnavailable)
	{
		EnsureValidItem();
		return GetTermsWithCustomProperty(customPropertyName, customPropertyValue, StringMatchOption.ExactMatch, trimUnavailable);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, bool trimUnavailable)
	{
		EnsureValidItem();
		return GetTermsWithCustomProperty(customPropertyName, customPropertyValue, stringMatchOption, 100, trimUnavailable);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(862156089u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Start: TermSet.GetTermsWithCustomProperty(string, string, StringMatchOptions, int)");
		EnsureValidItem();
		CommonValidator.ValidatePropertyName(customPropertyName, "customPropertyName");
		CommonValidator.ValidatePropertyValue(customPropertyValue, "customPropertyValue", isForSearchByProperty: true);
		if (resultCollectionSize <= 0)
		{
			throw new ArgumentOutOfRangeException("resultCollectionSize");
		}
		TermCollection result = SearchTermByProperty(customPropertyName, customPropertyValue, stringMatchOption, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(862156129u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.GetTermsWithCustomProperty(string, string, StringMatchOption, int)");
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Move(Group targetGroup)
	{
		ULS.SendTraceTag(845510754u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.Move(Group)");
		CommonUtilities.ConfirmNotNull(targetGroup, "targetGroup");
		EnsureValidItem();
		EnsureNotOrphanedTermsOrHashTagsTermSet();
		Security.CheckPermissions(TaxonomyRights.EditTermSet, Acl, base.TermStore, ParentGroup, this);
		Security.CheckPermissions(TaxonomyRights.EditTermSet, targetGroup.Acl, base.TermStore, targetGroup, null);
		if (targetGroup.SharedGroup == null)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidObject"));
		}
		if (SharedTermSet.Type != TermSetType.Regular)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotMoveSystemTermSet"));
		}
		if (targetGroup.SharedGroup.Id != SharedTermSet.GroupId)
		{
			if (targetGroup.IsSystemGroup)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotMoveToSystemGroup"));
			}
			MoveTermSetInSandbox(Group, targetGroup);
			ULS.SendTraceTag(845510755u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.Move(Group)");
		}
	}

	public override void SetCustomProperty(string name, string value)
	{
		ULS.SendTraceTag(82894u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermSet.SetCustomProperty(string, string)");
		EnsureValidItem();
		EnsureNotOrphanedTermsTermSet();
		BeginUpdate(TaxonomyRights.EditTermSet);
		SetCustomPropertyWithoutSecurityCheck(name, value);
		ULS.SendTraceTag(82895u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermSet.SetCustomProperty(string, string)");
	}

	internal void SetName(string value, int lcid)
	{
		SetName(value, lcid, checkSecurity: true);
	}

	internal void SetName(string value, int lcid, bool checkSecurity)
	{
		EnsureValidItem();
		value = TaxonomyItem.NormalizeName(value);
		ValidateName(value, "value");
		if (checkSecurity)
		{
			BeginUpdate(TaxonomyRights.EditTermSet);
		}
		else
		{
			BeginUpdate(TaxonomyRights.None);
		}
		string value2 = value.Trim();
		Names[lcid] = value2;
		SharedTermSet.SetName(Names);
	}

	internal TermSet CopyTermSetInSandbox(string allNames, string owner, string customSortOrder)
	{
		SharedTermSet sharedTermSet = new SharedTermSet(allNames, Guid.NewGuid(), SharedTermSet.GroupId, base.TermStore.GetTemporaryNewItemId(), base.TermStore.PartitionId);
		TermSet termSet = new TermSet(sharedTermSet, base.TermStore);
		termSet.BeginCopyWithoutAclCheck(base.SharedItem);
		termSet.SharedTermSet.Owner = owner;
		termSet.SharedTermSet.CustomSortOrder = customSortOrder;
		termSet.SharedTermSet.customProperties = new Dictionary<string, string>(SharedTermSet.CustomProperties, SharedTermSet.CustomProperties.Comparer);
		Group obj = termSet.Group;
		obj.BeginMembershipUpdate();
		obj.SharedGroup.TermSetIds.Add(termSet.SharedTermSet.Id);
		foreach (int rootTermId in SharedTermSet.RootTermIds)
		{
			termSet.SharedTermSet.AddRootTermId(rootTermId);
		}
		ReuseAllChildTerms(termSet);
		return termSet;
	}

	internal void MoveTermSetInSandbox(Group sourceGroup, Group targetGroup)
	{
		BeginMoveWithoutAclCheck();
		SharedTermSet.GroupId = targetGroup.SharedItem.Id;
		sourceGroup.BeginMembershipUpdate();
		sourceGroup.SharedGroup.TermSetIds.Remove(SharedTermSet.Id);
		targetGroup.BeginMembershipUpdate();
		targetGroup.SharedGroup.TermSetIds.Add(SharedTermSet.Id);
		base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
	}

	internal override List<SharedTerm> GetDescendentTerms()
	{
		return base.TermStore.ObjectManager.GetTermSetWithAllTerms(SharedTermSet, includeDeprecated: true, skipCacheSandbox: false);
	}

	internal override List<Guid> GetSortedChildUniqueIds(int locale)
	{
		List<Guid> list = SharedTermSet.GetSortedChildUniqueIds(locale);
		if (list == null)
		{
			bool flag = true;
			List<SharedTerm> list2 = new List<SharedTerm>();
			if (Type != TermSetType.Keyword && Type != TermSetType.HashTag)
			{
				base.TermStore.Cache.GetItemsFromSandboxOrCache(list2, base.TermStore, ChildTermIdList, ItemType.Term, out var missingIdList);
				if (missingIdList.Count > 0)
				{
					flag = false;
				}
			}
			else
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
				list = base.TermStore.DataAccessManager.GetSortedChildTermIds(SharedTermSet.Id, 0, locale);
			}
			if (!string.IsNullOrEmpty(CustomSortOrder))
			{
				list = CommonUtilities.MergeSortOrder(list, CustomSortOrder);
			}
			SharedTermSet.SortedChildUniqueIds[locale] = list;
			UpdateCachedItem();
		}
		return list;
	}

	internal void SetOwnerWithoutPermissionCheck(string ownerName, string parameterName, bool doValidateOwnerName)
	{
		if (doValidateOwnerName)
		{
			CommonValidator.ValidateUserName(base.TermStore.Session, ownerName, parameterName);
		}
		SharedTermSet.Owner = ownerName;
	}

	internal override TermSet GetAssociatedTermSet()
	{
		return this;
	}

	internal override void ReplaceSharedItem(SharedItem item)
	{
		base.ReplaceSharedItem(item);
		names = null;
	}

	internal IDisposable BeginElevation()
	{
		return base.TermStore.BeginTermSetElevation(base.Id);
	}

	private void ReuseAllChildTerms(TermSet targetTermSet)
	{
		List<Term> list = new List<Term>();
		if (!TryGetTermsRecursively(list, includeDeprecated: true))
		{
			GetDescendentTerms();
			{
				foreach (Term term in Terms)
				{
					term.PrepareForTermSetCopyRecursively(targetTermSet);
				}
				return;
			}
		}
		foreach (Term item in list)
		{
			item.PrepareForTermSetCopy(targetTermSet);
		}
	}

	private static void ValidateItemType(ChangedItemType itemType)
	{
		if (itemType != ChangedItemType.TermSet && itemType != ChangedItemType.Term)
		{
			throw new ArgumentOutOfRangeException("itemType");
		}
	}

	private TermCollection SearchTermByLabel(string termLabel, int? lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		List<SharedTerm> sharedTerms = base.TermStore.ObjectManager.SearchTermByLabel(SharedTermSet.Id, null, termLabel, lcid, defaultLabelOnly, includeIdPath: false, stringMatchOption, resultCollectionSize, getFullPath: false, null, trimUnavailable);
		return TermCollection.CreateTermCollection(sharedTerms, SharedTermSet, base.TermStore, shouldSort: false);
	}

	internal string SearchTermsByLabelAsXml(string termLabel, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int searchResultSize, int? defaultLcid)
	{
		List<int> sortedTermIds = null;
		return base.TermStore.DataAccessManager.SearchTermByLabelAsXml(SharedTermSet.Id, null, termLabel, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, searchResultSize, defaultLcid, out sortedTermIds);
	}

	private TermCollection SearchTermByProperty(string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		List<SharedTerm> sharedTerms = base.TermStore.ObjectManager.SearchTermByProperty(SharedTermSet.Id, propertyName, propertyValue, stringMatchOption, resultCollectionSize, trimUnavailable);
		return TermCollection.CreateTermCollection(sharedTerms, SharedTermSet, base.TermStore, shouldSort: true);
	}

	internal List<string> GetSiblingNames(int lcid)
	{
		List<string> list = new List<string>();
		foreach (TermSet termSet in Group.TermSets)
		{
			list.Add(termSet.GetEffectiveName(lcid));
		}
		return list;
	}

	internal string GetEffectiveName(int lcid)
	{
		if (Names.ContainsKey(lcid))
		{
			return Names[lcid];
		}
		return Names[base.TermStore.DefaultLanguage];
	}

	private static string CreateAllNames(TermStore termStore, string name, int lcid)
	{
		string text = null;
		if (lcid != termStore.DefaultLanguage)
		{
			text = CommonUtilities.ConvertToTermSetDBName(termStore.DefaultLanguage, name) + ';';
		}
		if (termStore.Languages.Contains(lcid))
		{
			text += CommonUtilities.ConvertToTermSetDBName(lcid, name);
		}
		return text;
	}
}
