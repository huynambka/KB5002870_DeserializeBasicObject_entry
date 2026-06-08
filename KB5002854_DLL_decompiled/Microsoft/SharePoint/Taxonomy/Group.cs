using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(Name = "TermGroup", ServerTypeId = "65D76872-0B65-42de-8EBD-D76F6D3491C6", FactoryType = typeof(TaxonomyClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Group : TaxonomyItem
{
	private bool isReadOnlySiteCollectionGroupSet;

	private bool isReadOnlySiteCollectionGroup;

	public SPAcl<TaxonomyRights> Contributors
	{
		get
		{
			EnsureValidItem();
			if (!DoesUserHavePermissions(TaxonomyRights.AddTermSetEditPermissions) && !DoesUserHavePermissions(TaxonomyRights.Contributor))
			{
				throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
			}
			return Security.GetPermissions(TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor, exactMatch: false, SharedGroup.Acl);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<string> ContributorPrincipalNames
	{
		get
		{
			int count = Contributors.Count;
			string[] array = new string[count];
			for (int i = 0; i < count; i = checked(i + 1))
			{
				array[i] = Contributors[i].PrincipalName;
			}
			return new ReadOnlyCollection<string>(array);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Description
	{
		get
		{
			EnsureValidItem();
			return SharedGroup.Description;
		}
		set
		{
			EnsureValidItem();
			ULS.SendTraceTag(845509985u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set Group.Description");
			BeginUpdate(TaxonomyRights.EditGroup);
			CommonValidator.ValidateDescription(value, "Description");
			SharedGroup.Description = value;
			ULS.SendTraceTag(845509986u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set Group.Description");
		}
	}

	public SPAcl<TaxonomyRights> GroupManagers
	{
		get
		{
			EnsureValidItem();
			if (!DoesUserHavePermissions(TaxonomyRights.ManageTermStore) && !DoesUserHavePermissions(TaxonomyRights.GroupManager))
			{
				throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
			}
			return Security.GetPermissions(TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager, exactMatch: false, SharedGroup.Acl);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<string> GroupManagerPrincipalNames
	{
		get
		{
			int count = GroupManagers.Count;
			string[] array = new string[count];
			for (int i = 0; i < count; i = checked(i + 1))
			{
				array[i] = GroupManagers[i].PrincipalName;
			}
			return new ReadOnlyCollection<string>(array);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsSystemGroup
	{
		get
		{
			EnsureValidItem();
			return SharedGroup.Type == GroupType.SystemGroup;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsSiteCollectionGroup
	{
		get
		{
			EnsureValidItem();
			return SharedGroup.Type == GroupType.SiteCollectionGroup;
		}
	}

	public bool IsReadOnlySiteCollectionGroup
	{
		get
		{
			if (!isReadOnlySiteCollectionGroupSet)
			{
				EnsureValidItem();
				isReadOnlySiteCollectionGroup = false;
				if (SharedGroup.Type == GroupType.SiteCollectionGroup)
				{
					SPSite siteOrNull = base.TermStore.Session.Context.SiteOrNull;
					if (siteOrNull != null)
					{
						Guid siteCollectionGroupId = base.TermStore.GetSiteCollectionGroupId(siteOrNull);
						if (base.Id != siteCollectionGroupId && SharedGroup.SiteCollectionUrls.Contains(siteOrNull.Url))
						{
							isReadOnlySiteCollectionGroup = true;
						}
					}
				}
				isReadOnlySiteCollectionGroupSet = true;
			}
			return isReadOnlySiteCollectionGroup;
		}
	}

	public List<Guid> SiteCollectionAccessIds => CommonUtilities.Clone(SharedGroup.SiteCollectionIds);

	public ReadOnlyCollection<string> SiteCollectionReadOnlyAccessUrls
	{
		get
		{
			CheckPermissionsForSiteCollectionReadonlyAccess();
			return new ReadOnlyCollection<string>(SharedGroup.SiteCollectionUrls.UrlStringList);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string Name
	{
		get
		{
			EnsureValidItem();
			return SharedGroup.Name;
		}
		set
		{
			EnsureValidItem();
			ULS.SendTraceTag(845509987u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set Group.Name");
			BeginUpdate(TaxonomyRights.EditGroup);
			if (IsSystemGroup)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotRenameSystemGroup"));
			}
			value = TaxonomyItem.NormalizeName(value);
			CommonValidator.ValidateName(value, "Name");
			string text = value.Trim();
			foreach (Group group in base.TermStore.Groups)
			{
				if (base.Id != group.Id && group.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(Resources.GetString("ErrorDuplicatedGroupName"));
				}
			}
			SharedGroup.Name = text;
			ULS.SendTraceTag(845509988u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set Group.Name");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSetCollection TermSets
	{
		get
		{
			EnsureValidItem();
			return TermSetCollection.CreateTermSetCollection(base.TermStore.ObjectManager.GetTermSets(SharedGroup.TermSetIds), base.TermStore);
		}
	}

	internal override ItemType ItemType => ItemType.Group;

	internal override SPAcl<TaxonomyRights> Acl => SharedGroup.Acl;

	internal string CanonicalId => TaxonomyClientObjectFactory.GetCanonicalId(this);

	internal override Group ParentGroup => this;

	internal SharedGroup SharedGroup => base.SharedItem as SharedGroup;

	internal int TermSetsCount => SharedGroup.TermSetIds.Count;

	internal static Group CreateGroup(SharedGroup sharedGroup, TermStore termStore)
	{
		if (!termStore.ItemMap.TryGetGroup(sharedGroup, out var group))
		{
			group = new Group(sharedGroup, termStore);
			termStore.ItemMap.AddItem(group);
		}
		else
		{
			group.ReplaceSharedItem(sharedGroup);
		}
		return group;
	}

	internal static Group CreateGroupInSandbox(string name, TermStore termStore, GroupType type, Guid groupId)
	{
		if (groupId == Guid.Empty)
		{
			throw new ArgumentException(Resources.GetString("GroupIdInvalid"));
		}
		SharedGroup sharedGroup = new SharedGroup(name, termStore.GetTemporaryNewItemId(), termStore.PartitionId, groupId);
		sharedGroup.Type = type;
		Group obj = new Group(sharedGroup, termStore);
		obj.BeginCreateWithoutAclCheck();
		termStore.BeginMembershipUpdate();
		termStore.SharedTermStore.GroupIds.Add(obj.SharedGroup.Id);
		return obj;
	}

	private Group(SharedGroup sharedGroup, TermStore termStore)
		: base(sharedGroup, termStore)
	{
	}

	private Group()
	{
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void AddContributor(string principalName)
	{
		EnsureValidItem();
		BeginUpdate(TaxonomyRights.AddTermSetEditPermissions);
		CommonValidator.ValidateUserName(base.TermStore.Session, principalName, "principalName");
		SharedGroup.SetPermissions(principalName, TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor, doAppend: true);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void AddGroupManager(string principalName)
	{
		EnsureValidItem();
		BeginUpdate(TaxonomyRights.ManageTermStore);
		CommonValidator.ValidateUserName(base.TermStore.Session, principalName, "principalName");
		SharedGroup.SetPermissions(principalName, TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager, doAppend: true);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet CreateTermSet(string name, Guid newTermSetId, int lcid)
	{
		ULS.SendTraceTag(845509938u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Group.CreateTermSet(string, Guid, int)");
		EnsureValidItem();
		Security.CheckPermissions(TaxonomyRights.EditTermSet, Acl, base.TermStore, this, null);
		base.TermStore.ValidateLanguage(lcid);
		if (IsSystemGroup)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotCreateTermSetInSystemGroup"));
		}
		name = TaxonomyItem.NormalizeName(name);
		CommonValidator.ValidateName(name, "name");
		name = name.Trim();
		TermSet termSet = TermSet.CreateTermSetInSandbox(name, newTermSetId, SharedGroup.Id, base.TermStore, lcid);
		termSet.SetOwnerWithoutPermissionCheck(base.TermStore.Session.CurrentUserName, "Owner", doValidateOwnerName: false);
		base.TermStore.Sandbox.FlushSandboxItem(termSet.GetSandboxItem());
		ULS.SendTraceTag(845509939u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Group.CreateTermSet(string, Guid, int)");
		return termSet;
	}

	internal TermSet CreateHashTagsTermSet()
	{
		ULS.SendTraceTag(2476102u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Group.CreateHashTagsTermSet()");
		EnsureValidItem();
		string name = Resources.GetString("HashtagsTermSetName");
		string description = Resources.GetString("HashtagsTermSetDescription");
		TermSet termSet = TermSet.CreateTermSetInSandbox(name, SharedTermStore.HashTagsTermSetId, SharedGroup.Id, base.TermStore, base.TermStore.DefaultLanguage);
		termSet.SharedTermSet.IsAvailableForTagging = true;
		termSet.SharedTermSet.IsOpen = true;
		termSet.SharedTermSet.Description = description;
		base.TermStore.Sandbox.FlushSandboxItem(termSet.GetSandboxItem());
		base.TermStore.CommitAll();
		ULS.SendTraceTag(2476103u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Group.CreateHashTagsTermSet()");
		return termSet;
	}

	internal TermSet CreateSiteCollectionTermSet(string name)
	{
		string text = CommonValidator.StripIllegalCharactersFromName(name).Trim();
		text = (string.IsNullOrEmpty(text) ? Resources.GetString("Untitled") : text);
		text = GetUniqueTermSetName(text);
		return CreateTermSet(text);
	}

	public TermSet CreateTermSet(string name)
	{
		return CreateTermSet(name, Guid.NewGuid(), base.TermStore.WorkingLanguage);
	}

	public TermSet CreateTermSet(string name, int lcid)
	{
		return CreateTermSet(name, Guid.NewGuid(), lcid);
	}

	public TermSet CreateTermSet(string name, Guid newTermSetId)
	{
		return CreateTermSet(name, newTermSetId, base.TermStore.WorkingLanguage);
	}

	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override void Delete()
	{
		ULS.SendTraceTag(845509940u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Group.Delete()");
		EnsureValidItem();
		Security.CheckPermissions(TaxonomyRights.ManageTermStore, base.TermStore.SharedTermStore.Acl, base.TermStore, this, null);
		BeginDelete(TaxonomyRights.None);
		if (TermSets.Count > 0)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorGroupMustBeEmptyForDelete"));
		}
		if (IsSystemGroup)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotDeleteSystemGroup"));
		}
		TermStore termStore = base.TermStore;
		termStore.BeginMembershipUpdate();
		termStore.SharedTermStore.GroupIds.Remove(SharedGroup.Id);
		base.TermStore.Sandbox.FlushSandboxItem(GetSandboxItem());
		ULS.SendTraceTag(845509941u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Group.Delete()");
	}

	public void DeleteContributor(string principalName)
	{
		EnsureValidItem();
		BeginUpdate(TaxonomyRights.AddTermSetEditPermissions);
		SPAce<TaxonomyRights> val = Acl[principalName];
		if (val != null && (val.GrantRightsMask & (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor)) == (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor))
		{
			if ((val.GrantRightsMask & (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager)) == (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager))
			{
				TaxonomyRights taxonomyRights = TaxonomyRights.Contributor;
				val.GrantRightsMask &= TaxonomyRights.All ^ taxonomyRights;
			}
			else
			{
				Acl.Remove(val);
			}
			return;
		}
		throw new ArgumentException(Resources.GetString("ErrorUnknownUserForContributorDelete"), "principalName");
	}

	public void DeleteGroupManager(string principalName)
	{
		EnsureValidItem();
		BeginUpdate(TaxonomyRights.ManageTermStore);
		SPAce<TaxonomyRights> val = Acl[principalName];
		if (val != null && (val.GrantRightsMask & (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager)) == (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager))
		{
			if ((val.GrantRightsMask & (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor)) == (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor))
			{
				TaxonomyRights taxonomyRights = TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager;
				val.GrantRightsMask &= TaxonomyRights.All ^ taxonomyRights;
			}
			else
			{
				Acl.Remove(val);
			}
			return;
		}
		throw new ArgumentException(Resources.GetString("ErrorUnknownUserForGroupManagerDelete"), "principalName");
	}

	public bool DoesUserHavePermissions(TaxonomyRights rights)
	{
		EnsureValidItem();
		return Security.DoesUserHavePermissions(rights, base.TermStore.GetEffectiveRights(SharedGroup.Acl, base.Id), base.TermStore, this, null);
	}

	public TaxonomyRights GetEffectivePermissions()
	{
		EnsureValidItem();
		TaxonomyRights taxonomyRights = TaxonomyRights.None;
		taxonomyRights = base.TermStore.GetEffectiveRights(SharedGroup.Acl, base.Id);
		if (IsSiteCollectionGroup)
		{
			taxonomyRights |= GetSiteCollectionGroupEffectiveRights();
		}
		return taxonomyRights;
	}

	private TaxonomyRights GetSiteCollectionGroupEffectiveRights()
	{
		TaxonomyRights result = TaxonomyRights.None;
		if (DoesCurrentUserHaveFullSiteCollectionGroupPermissions())
		{
			result = TaxonomyRights.All;
		}
		return result;
	}

	internal bool DoesCurrentUserHaveFullSiteCollectionGroupPermissions()
	{
		bool result = false;
		if (IsSiteCollectionGroup)
		{
			SPSite siteOrNull = base.TermStore.Session.Context.SiteOrNull;
			if (siteOrNull != null && (SharedGroup.SiteCollectionIds.Contains(siteOrNull.ID) || SharedGroup.SiteCollectionIds.Count == 0))
			{
				if (SharedGroup.SiteCollectionIds.Count == 0)
				{
					if (!(base.TermStore.GetSiteCollectionGroupId(siteOrNull) == base.Id))
					{
						return false;
					}
					TryAddSiteCollectionIdsIfEmpty(siteOrNull);
				}
				try
				{
					if (((SPSecurableObject)siteOrNull.RootWeb).DoesUserHavePermissions((SPBasePermissions)65536))
					{
						result = siteOrNull.RootWeb.UserIsSiteAdmin;
					}
				}
				catch (UnauthorizedAccessException)
				{
					result = false;
				}
			}
		}
		return result;
	}

	[ClientCallable(Name = "ExportObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Export()
	{
		EnsureValidItem();
		ULS.SendTraceTag(845509942u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: Group.Export()");
		ULS.SendTraceTag(845509943u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: Group.Export()");
		throw new NotImplementedException();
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

	public ChangedItemCollection GetChanges(DateTime startTime)
	{
		EnsureValidItem();
		return ChangedItemCollection.CreateCollection(base.TermStore.DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), SharedGroup.Id, null, null, null));
	}

	public ChangedItemCollection GetChanges(DateTime startTime, ChangedItemType itemType)
	{
		EnsureValidItem();
		ValidateItemType(itemType);
		return ChangedItemCollection.CreateCollection(base.TermStore.DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), SharedGroup.Id, null, itemType, null));
	}

	public ChangedItemCollection GetChanges(DateTime startTime, ChangedItemType itemType, ChangedOperationType operationType)
	{
		EnsureValidItem();
		ValidateItemType(itemType);
		return ChangedItemCollection.CreateCollection(base.TermStore.DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), SharedGroup.Id, null, itemType, operationType));
	}

	public void AddSiteCollectionAccess(Guid siteCollectionId)
	{
		AddSiteCollectionToGroup(siteCollectionId, checkAccess: true);
	}

	public void AddSiteCollectionReadOnlyAccess(string siteUrl)
	{
		BeginUpdateForSiteCollectionReadOnlyAccess();
		SharedGroup.SiteCollectionUrls.Add(siteUrl);
	}

	public void ClearSiteCollectionReadOnlyAccess()
	{
		BeginUpdateForSiteCollectionReadOnlyAccess();
		SharedGroup.SiteCollectionUrls.Clear();
	}

	public void DeleteSiteCollectionAccess(Guid siteCollectionId)
	{
		RemoveSiteCollectionFromGroup(siteCollectionId, checkAccess: true);
	}

	public bool DeleteSiteCollectionReadOnlyAccess(string siteCollectionUrl)
	{
		BeginUpdateForSiteCollectionReadOnlyAccess();
		return SharedGroup.SiteCollectionUrls.Remove(siteCollectionUrl);
	}

	[ClientCallable(Name = "GetTermSetsWithCustomProperty", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermSetCollection GetTermSetsWithCustomPropertyCsom(CustomPropertyMatchInformationCsom customPropertyMatchInformation)
	{
		CommonUtilities.ConfirmNotNull(customPropertyMatchInformation, "customPropertyMatchInformation");
		if (customPropertyMatchInformation.CustomPropertyName == null)
		{
			throw new ArgumentNullException("customPropertyMatchInformation.CustomPropertyName");
		}
		if (customPropertyMatchInformation.TrimUnavailableInternal.HasValue)
		{
			throw new ArgumentException("customPropertyMatchInformation.TrimUnavailable");
		}
		if (customPropertyMatchInformation.CustomPropertyValue != null)
		{
			if (customPropertyMatchInformation.StringMatchOptionInternal.HasValue)
			{
				if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
				{
					return GetTermSetsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.StringMatchOption, customPropertyMatchInformation.ResultCollectionSize);
				}
				return GetTermSetsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.StringMatchOption);
			}
			if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
			{
				throw new ArgumentException("customPropertyMatchInformation.ResultCollectionSize");
			}
			return GetTermSetsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue);
		}
		if (customPropertyMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("customPropertyMatchInformation.StringMatchOption");
		}
		if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			throw new ArgumentException("customPropertyMatchInformation.ResultCollectionSize");
		}
		return GetTermSetsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName);
	}

	public TermSetCollection GetTermSetsWithCustomProperty(string customPropertyName)
	{
		return GetTermSetsWithCustomProperty(customPropertyName, null);
	}

	public TermSetCollection GetTermSetsWithCustomProperty(string customPropertyName, string customPropertyValue)
	{
		return GetTermSetsWithCustomProperty(customPropertyName, customPropertyValue, StringMatchOption.ExactMatch);
	}

	public TermSetCollection GetTermSetsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption)
	{
		return GetTermSetsWithCustomProperty(customPropertyName, customPropertyValue, stringMatchOption, 100);
	}

	public TermSetCollection GetTermSetsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		return base.TermStore.SearchTermSetsByProperty(base.InternalId, customPropertyName, customPropertyValue, stringMatchOption, resultCollectionSize);
	}

	internal TermSet GetTermSet(Guid termSetId)
	{
		EnsureValidItem();
		SharedTermSet termSet = base.TermStore.ObjectManager.GetTermSet(termSetId);
		return TermSet.TryCreateTermSet(termSet, base.TermStore);
	}

	internal void TryAddSiteCollectionIdsIfEmpty(SPSite currentSite)
	{
		if (SharedGroup.SiteCollectionIds.Count == 0)
		{
			try
			{
				AddSiteCollectionToGroup(currentSite.ID, checkAccess: false);
				base.TermStore.CommitAll();
				ULS.SendTraceTag(1735484726u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Added site collection ID {0) to have access to local site collection group {1}", currentSite.ID, Name);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1735484727u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to update SiteCollection group to have SiteCollection ID, for group {0} and SiteCollection ID {1}.  Error was {2}", Name, currentSite.ID, ex.ToString());
			}
		}
	}

	internal string GetUniqueTermSetName(string title)
	{
		int num = 0;
		int count = TermSets.Count;
		string text = title;
		bool flag = false;
		while (!flag && num <= count)
		{
			flag = true;
			foreach (TermSet termSet in TermSets)
			{
				if (text.Equals(termSet.Name, StringComparison.OrdinalIgnoreCase))
				{
					num = checked(num + 1);
					text = title + "_" + num.ToString(CultureInfo.InvariantCulture.NumberFormat);
					flag = false;
					break;
				}
			}
		}
		return text;
	}

	internal void AddSiteCollectionToGroup(Guid siteId, bool checkAccess)
	{
		if (!IsSiteCollectionGroup)
		{
			ULS.SendTraceTag(1735484728u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Attempt was made to access a non-site collection group as a site collection group.  Group {0}, site ID {1}", Name, siteId);
			throw new InvalidOperationException(Resources.GetString("TMTGenericException"));
		}
		if (checkAccess)
		{
			BeginUpdate(TaxonomyRights.ManageTermStore);
		}
		else
		{
			BeginUpdateWithoutAclCheck();
		}
		if (!SharedGroup.SiteCollectionIds.Contains(siteId))
		{
			SharedGroup.SiteCollectionIds.Add(siteId);
		}
	}

	internal void RemoveSiteCollectionFromGroup(Guid siteId, bool checkAccess)
	{
		if (checkAccess)
		{
			BeginUpdate(TaxonomyRights.ManageTermStore);
		}
		else
		{
			BeginUpdateWithoutAclCheck();
		}
		if (SharedGroup.SiteCollectionIds.Contains(siteId))
		{
			SharedGroup.SiteCollectionIds.Remove(siteId);
		}
	}

	internal override void ReplaceSharedItem(SharedItem item)
	{
		base.ReplaceSharedItem(item);
		isReadOnlySiteCollectionGroupSet = false;
	}

	internal string SerializeSiteCollectionReadOnlyAccessUrls()
	{
		CheckPermissionsForSiteCollectionReadonlyAccess();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string siteCollectionUrl in SharedGroup.SiteCollectionUrls)
		{
			stringBuilder.Append(siteCollectionUrl);
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	internal static bool IsValidSiteCollectionUrl(string urlString)
	{
		bool flag = true;
		Uri result = null;
		flag = Uri.TryCreate(urlString, UriKind.Absolute, out result);
		if (flag && !result.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) && !result.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		return flag;
	}

	private static void ValidateItemType(ChangedItemType itemType)
	{
		if (itemType == ChangedItemType.TermStore || itemType == ChangedItemType.Unknown)
		{
			throw new ArgumentOutOfRangeException("itemType");
		}
	}

	private void CheckPermissionsForSiteCollectionReadonlyAccess()
	{
		if (!DoesUserHavePermissions(TaxonomyRights.ManageTermStore) && !DoesUserHavePermissions(TaxonomyRights.GroupManager))
		{
			throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
		}
	}

	private void BeginUpdateForSiteCollectionReadOnlyAccess()
	{
		if (!IsSiteCollectionGroup)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorNonSiteCollectionGroup"));
		}
		CheckPermissionsForSiteCollectionReadonlyAccess();
		BeginUpdate(TaxonomyRights.None);
	}
}
