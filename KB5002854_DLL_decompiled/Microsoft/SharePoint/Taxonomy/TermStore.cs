using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Hybrid;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "9D8A8884-B1DC-4dbc-81C5-DDEA8AD3184C", FactoryType = typeof(TaxonomyClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TermStore
{
	private class TermSetElevationScope : IDisposable
	{
		private TermStore termStore;

		private Guid termSetId;

		public TermSetElevationScope(TermStore termStore, Guid termSetId)
		{
			this.termStore = termStore;
			this.termSetId = termSetId;
			if (this.termStore.elevatedTermSetIds == null)
			{
				this.termStore.elevatedTermSetIds = new List<Guid>();
			}
			this.termStore.elevatedTermSetIds.Add(termSetId);
		}

		public void Dispose()
		{
			if (termStore != null)
			{
				List<Guid> elevatedTermSetIds = termStore.elevatedTermSetIds;
				int num = -1;
				if (elevatedTermSetIds != null)
				{
					num = elevatedTermSetIds.LastIndexOf(termSetId);
				}
				if (num < 0)
				{
					throw new InvalidOperationException();
				}
				elevatedTermSetIds.RemoveAt(num);
				termStore = null;
			}
		}
	}

	private class TermStoreElevationScope : IDisposable
	{
		private TermStore termStore;

		public TermStoreElevationScope(TermStore termStore)
		{
			this.termStore = termStore;
		}

		public void Dispose()
		{
			if (termStore != null)
			{
				termStore.isElevatedForReading = false;
				termStore = null;
			}
		}
	}

	internal const int ResultCollectionSize = 100;

	private const string SITE_COLLECTION_GROUP_ID = "SiteCollectionGroupId";

	private Guid termStoreId = Guid.Empty;

	private int workingLanguage;

	private bool workingLanguageSet;

	private TermSet hashTagsTermSet;

	private Collection<int> internalLanguages;

	private bool isGettingSiteCollectionGroup;

	private static readonly Guid OpenPermissionsKillSwitch = new Guid("920d35c8-740c-4c4a-b839-5fdb8efa224c");

	private bool checkedTermStoreManagerRequest;

	private bool isFromTermStoreManagerUI;

	private bool isValidTermStoreManagerRequest;

	private Dictionary<int, bool> knownGroupIds = new Dictionary<int, bool>();

	private DataAccessManager dataAccessManager;

	private SharedItemManager objectManager;

	private TaxonomyItemMap itemMap = new TaxonomyItemMap();

	private Guid rawPartitionId;

	private Guid sharedServiceId;

	private MetadataWebServiceApplicationProxy sharedServiceProxy;

	private TaxonomyCache cache;

	private SharedTermStore sharedTermStore;

	private Sandbox sandbox;

	private int temporaryItemIdCounter = -1;

	private readonly bool updateCacheRequested;

	private bool implicitCacheCheckNeeded = true;

	private Dictionary<Guid, TaxonomyRights> groupToRightsMap = new Dictionary<Guid, TaxonomyRights>();

	private bool previousElevationState;

	private bool isElevated;

	private bool isElevatedForReading;

	private List<Guid> elevatedTermSetIds;

	private TaxonomySession session;

	private static readonly Guid SearchDictionaryTermSetGuidCompanyInclusions = new Guid("C866CA65-F095-4A16-9249-028D500F7703");

	private static readonly Guid SearchDictionaryTermSetGuidCompanyExclusions = new Guid("D41A92EC-33DC-4720-BD03-3A00287653E4");

	private static readonly Guid SearchDictionaryTermSetGuidQuerySpellCheckInclusions = new Guid("22035077-2E30-450F-99AC-889A3BEC24D8");

	private static readonly Guid SearchDictionaryTermSetGuidQuerySpellCheckExclusions = new Guid("190A2C19-CB43-4B06-B5BB-DB50945AEFBF");

	private static readonly Guid GlobalSearchPeopleTermSetGUID_JobTitle = new Guid("386095D1-C68D-4C6D-B587-48DDAF1AECC9");

	private static readonly Guid GlobalSearchPeopleTermSetGUID_Department = new Guid("8ED8C9EA-7052-4C1D-A4D7-B9C10BFFEA6F");

	private static readonly Guid GlobalSearchPeopleTermSetGUID_Location = new Guid("B49F64B3-4722-4336-9A5C-56C326B344D4");

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int DefaultLanguage
	{
		get
		{
			if (IsInitialized)
			{
				return SharedTermStore.DefaultLanguage;
			}
			return SharedTermStore.OfflineDefaultLanguage;
		}
		set
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected O, but got Unknown
			ULS.SendTraceTag(930640997u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: set TermStore.DefaultLanguage)");
			int defaultLanguage = DefaultLanguage;
			BeginUpdate(TaxonomyRights.ManageTermStore);
			SharedTermStore.DefaultLanguage = value;
			if (SPAuditLog.Enabled && defaultLanguage != value)
			{
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				ModifiedProperty val = new ModifiedProperty();
				val.Name = "DefaultLanguage";
				val.OldValue = defaultLanguage.ToString(CultureInfo.InvariantCulture.NumberFormat);
				val.NewValue = value.ToString(CultureInfo.InvariantCulture.NumberFormat);
				list.Add(val);
				SharePointAuditRecord val2 = new SharePointAuditRecord();
				((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)23).ToString();
				((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)8).ToString();
				val2.ModifiedProperties = list;
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
			}
			CommitAll();
			Cache.Flush(PartitionId);
			ULS.SendTraceTag(930640998u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: set TermStore.DefaultLanguage)");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid Id
	{
		get
		{
			if (IsInitialized)
			{
				if (SharedTermStore.Id == Guid.Empty)
				{
					ULS.SendTraceTag(6881823u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term store was initialized with empty id.");
				}
				return SharedTermStore.Id;
			}
			return SharedTermStore.OfflineTermStoreId;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Name => ((SPPersistedObject)sharedServiceProxy).DisplayName;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int WorkingLanguage
	{
		get
		{
			if (!workingLanguageSet)
			{
				int lCID = CultureInfo.CurrentUICulture.LCID;
				if (Languages.Contains(lCID))
				{
					workingLanguage = lCID;
				}
				else
				{
					workingLanguage = DefaultLanguage;
				}
				workingLanguageSet = true;
			}
			return workingLanguage;
		}
		set
		{
			if (Languages.Contains(value))
			{
				workingLanguage = value;
				workingLanguageSet = true;
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public GroupCollection Groups
	{
		get
		{
			RequireInitialized();
			SPSite siteOrNull = Session.Context.SiteOrNull;
			GroupCollection groupCollection = null;
			if (Security.DoesUserHaveServiceAdminPermissions(Session.Context))
			{
				List<SharedGroup> groups = ObjectManager.GetGroups(SharedTermStore.GroupIds);
				return GroupCollection.CreateGroupCollection(groups, this, doIncludeSiteCollectionGroups: true);
			}
			if (siteOrNull != null && !isGettingSiteCollectionGroup)
			{
				return GetSiteCollectionGroups(siteOrNull);
			}
			List<SharedGroup> groups2 = ObjectManager.GetGroups(SharedTermStore.GroupIds);
			return GroupCollection.CreateGroupCollection(groups2, this, doIncludeSiteCollectionGroups: false);
		}
	}

	internal GroupCollection TrimmedGroups
	{
		get
		{
			RequireInitialized();
			SPSite siteOrNull = Session.Context.SiteOrNull;
			GroupCollection groupCollection = null;
			if (siteOrNull != null && !isGettingSiteCollectionGroup)
			{
				return GetSiteCollectionGroups(siteOrNull);
			}
			List<SharedGroup> groups = ObjectManager.GetGroups(SharedTermStore.GroupIds);
			return GroupCollection.CreateGroupCollection(groups, this, doIncludeSiteCollectionGroups: false);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Uri ContentTypePublishingHub
	{
		get
		{
			Uri result = null;
			try
			{
				RequireOnline();
				result = SharedServiceProxy.GetContentTypeSyndicationHub(rawPartitionId);
			}
			catch (NullReferenceException)
			{
			}
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsOnline
	{
		get
		{
			if (IsInitialized)
			{
				return SharedTermStore.IsOnline;
			}
			return false;
		}
	}

	internal bool IsAccessDenied => SharedTermStore.IsAccessDenied;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet KeywordsTermSet
	{
		get
		{
			RequireInitialized();
			return TermSet.TryCreateTermSet(ObjectManager.GetTermSet(SharedTermStore.KeywordsTermSetId), this);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet HashTagsTermSet
	{
		get
		{
			RequireInitialized();
			hashTagsTermSet = GetTermSet(SharedTermStore.HashTagsTermSetId);
			if (hashTagsTermSet == null)
			{
				hashTagsTermSet = SystemGroup.CreateHashTagsTermSet();
			}
			return hashTagsTermSet;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Collection<int> Languages
	{
		get
		{
			if (IsInitialized)
			{
				if (internalLanguages == null)
				{
					internalLanguages = new Collection<int>(new ReadOnlyCollection<int>(SharedTermStore.LanguageIds));
				}
				return internalLanguages;
			}
			return new Collection<int>(new ReadOnlyCollection<int>(SharedTermStore.OfflineLanguageIds));
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet OrphanedTermsTermSet
	{
		get
		{
			RequireInitialized();
			return TermSet.TryCreateTermSet(ObjectManager.GetTermSet(SharedTermStore.OrphanedTermSetId), this);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Group SystemGroup
	{
		get
		{
			RequireInitialized();
			return Group.CreateGroup(ObjectManager.GetGroup(SharedTermStore.SystemGroupId), this);
		}
	}

	public SPAcl<TaxonomyRights> TermStoreAdministrators
	{
		get
		{
			RequireInitialized();
			if (!DoesUserHavePermissions(TaxonomyRights.AddManageTermStorePermissions) && !DoesUserHavePermissions(TaxonomyRights.TermStoreAdministrator))
			{
				throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
			}
			return Security.GetPermissions(TaxonomyRights.ManageTermStore | TaxonomyRights.TermStoreAdministrator, exactMatch: false, SharedTermStore.Acl);
		}
	}

	internal bool IsFromTermStoreManagerUI
	{
		get
		{
			if (!checkedTermStoreManagerRequest)
			{
				HttpContext current = HttpContext.Current;
				if (current != null && current.Request != null && current.Request.UrlReferrer != null && (current.Request.UrlReferrer.AbsolutePath.EndsWith(CommonUtilities.LayoutsVersionUrl + "termstoremanager.aspx", StringComparison.OrdinalIgnoreCase) || current.Request.UrlReferrer.AbsolutePath.EndsWith(CommonUtilities.LayoutsVersionUrl + "taxonomytreepicker.aspx", StringComparison.OrdinalIgnoreCase)))
				{
					isFromTermStoreManagerUI = true;
				}
			}
			return isFromTermStoreManagerUI;
		}
	}

	private bool IsValidTermStoreManagerRequest
	{
		get
		{
			if (!checkedTermStoreManagerRequest)
			{
				if (IsFromTermStoreManagerUI && Security.DoesUserHaveServiceAdminPermissions(Session.Context))
				{
					isValidTermStoreManagerRequest = true;
				}
				checkedTermStoreManagerRequest = true;
			}
			return isValidTermStoreManagerRequest;
		}
	}

	internal bool IsInitialized => SharedTermStore.IsInitialized;

	internal string CanonicalId
	{
		get
		{
			RequireInitialized();
			return TaxonomyClientObjectFactory.GetCanonicalId(this);
		}
	}

	internal SharedItemManager ObjectManager
	{
		get
		{
			if (objectManager == null)
			{
				objectManager = new SharedItemManager(this, dataAccessManager);
			}
			return objectManager;
		}
	}

	internal DataAccessManager DataAccessManager
	{
		get
		{
			RequireOnline();
			return dataAccessManager;
		}
	}

	internal TaxonomyItemMap ItemMap => itemMap;

	internal Guid PartitionId => rawPartitionId;

	internal Sandbox Sandbox
	{
		get
		{
			if (sandbox == null)
			{
				sandbox = new Sandbox(this, dataAccessManager);
			}
			return sandbox;
		}
	}

	internal Guid SharedServiceId => sharedServiceId;

	internal MetadataWebServiceApplicationProxy SharedServiceProxy => sharedServiceProxy;

	internal SharedTermStore SharedTermStore
	{
		get
		{
			EnsureTermStoreInitialized();
			return sharedTermStore;
		}
	}

	internal TaxonomyCache Cache
	{
		get
		{
			if (cache == null)
			{
				cache = TaxonomyCacheHelpers.GetCache(this);
			}
			if (implicitCacheCheckNeeded)
			{
				DisableImplicitCacheCheckWithRollback(delegate
				{
					Guid? contentDatabaseIdForCacheCheck = GetContentDatabaseIdForCacheCheck();
					if (updateCacheRequested)
					{
						Cache.CheckDatabaseChangeLog(contentDatabaseIdForCacheCheck);
					}
					else if (contentDatabaseIdForCacheCheck.HasValue)
					{
						Cache.ProcessForegroundChecks(contentDatabaseIdForCacheCheck.Value);
					}
				});
			}
			return cache;
		}
	}

	internal bool IsElevated => isElevated;

	internal bool IsElevatedForReading => isElevatedForReading;

	internal ReadOnlyCollection<Guid> ElevatedTermSetIds => new ReadOnlyCollection<Guid>(elevatedTermSetIds ?? ((IList<Guid>)new Guid[0]));

	internal TaxonomySession Session => session;

	private string SiteCollectionGroupKey => "SiteCollectionGroupId" + Id.ToString();

	private TermStore()
	{
	}

	internal TermStore(MetadataWebServiceApplicationProxy applicationProxy, SPSite site)
	{
		CommonUtilities.ConfirmNotNull(applicationProxy, "applicationProxy");
		CommonUtilities.ConfirmNotNull(site, "site");
		session = null;
		updateCacheRequested = true;
		Initialize(applicationProxy, applicationProxy.GetRawPartitionId(site));
	}

	internal TermStore(MetadataWebServiceApplicationProxy applicationProxy, Guid partitionId, IDataAccessReadOnly dataAccessor = null)
	{
		session = null;
		updateCacheRequested = true;
		Initialize(applicationProxy, partitionId, dataAccessor);
	}

	internal TermStore(MetadataWebServiceApplicationProxy applicationProxy, TaxonomySession session, Guid rawPartitionId, bool updateCache)
	{
		CommonUtilities.ConfirmNotNull(session, "session");
		this.session = session;
		updateCacheRequested = updateCache;
		Initialize(applicationProxy, rawPartitionId);
	}

	private void Initialize(MetadataWebServiceApplicationProxy proxy, Guid partitionIdRaw, IDataAccessReadOnly dataAccessor = null)
	{
		CommonUtilities.ConfirmNotNull(proxy, "proxy");
		rawPartitionId = partitionIdRaw;
		sharedServiceId = ((SPPersistedObject)proxy).Id;
		sharedServiceProxy = proxy;
		dataAccessManager = new DataAccessManager(proxy, rawPartitionId, dataAccessor);
		bool addOfflineWhileFetching = HttpContext.Current != null;
		bool partitionCreated = false;
		sharedTermStore = ObjectManager.GetTermStore(addOfflineWhileFetching, updateCacheRequested, out partitionCreated);
		internalLanguages = null;
		if (partitionCreated)
		{
			PartitionCreated();
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void AddLanguage(int lcid)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		ULS.SendTraceTag(930640744u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.AddLanguage(int)");
		if (Session != null && Session.Context != null && Security.DoesUserHaveServiceAdminPermissions(Session.Context))
		{
			BeginUpdate(TaxonomyRights.None);
		}
		else
		{
			BeginUpdate(TaxonomyRights.ManageTermStore);
		}
		SharedTermStore.AddLanguage(lcid);
		if (SPAuditLog.Enabled)
		{
			List<ModifiedProperty> list = new List<ModifiedProperty>();
			ModifiedProperty val = new ModifiedProperty();
			val.Name = "LanguageAdded";
			val.OldValue = string.Empty;
			val.NewValue = lcid.ToString(CultureInfo.InvariantCulture.NumberFormat);
			list.Add(val);
			SharePointAuditRecord val2 = new SharePointAuditRecord();
			((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)47).ToString();
			((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)8).ToString();
			val2.ModifiedProperties = list;
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
		}
		EnsureOOBNamesLocalized(lcid);
		ULS.SendTraceTag(930640745u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.AddLanguage(int)");
	}

	public void AddTermStoreAdministrator(string principalName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		BeginUpdate(TaxonomyRights.AddManageTermStorePermissions);
		CommonValidator.ValidateUserName(session, principalName, "principalName");
		SharedTermStore.SetPermissions(principalName, TaxonomyRights.ManageTermStore | TaxonomyRights.TermStoreAdministrator, doAppend: true);
		if (SPAuditLog.Enabled)
		{
			List<ModifiedProperty> list = new List<ModifiedProperty>();
			ModifiedProperty val = new ModifiedProperty();
			val.Name = "AdministratorAdded";
			val.OldValue = string.Empty;
			val.NewValue = principalName;
			list.Add(val);
			SharePointAuditRecord val2 = new SharePointAuditRecord();
			((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)11).ToString();
			((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)8).ToString();
			val2.ModifiedProperties = list;
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void CommitAll()
	{
		ULS.SendTraceTag(930640746u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.CommitAll()");
		RequireOnline();
		Sandbox.CommitSandbox();
		ULS.SendTraceTag(930640747u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.CommitAll()");
	}

	private Group CreateGroup(string name, GroupType type, SPSite currentSite, Guid groupId)
	{
		ULS.SendTraceTag(930640748u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.CreateGroup(string)");
		Security.CheckPermissions(TaxonomyRights.ManageTermStore, SharedTermStore.Acl, this, null, null, GroupType.SiteCollectionGroup == type, currentSite);
		name = TaxonomyItem.NormalizeName(name);
		CommonValidator.ValidateName(name, "name");
		name = name.Trim();
		foreach (Group group in Groups)
		{
			if (name.Equals(group.Name, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(Resources.GetString("ErrorDuplicatedGroupName"));
			}
		}
		Group obj = Group.CreateGroupInSandbox(name, this, type, groupId);
		Sandbox.FlushSandboxItem(obj.GetSandboxItem());
		ULS.SendTraceTag(930640749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.CreateGroup(string)");
		return obj;
	}

	public Group CreateGroup(string name)
	{
		return CreateGroup(name, GroupType.RegularGroup, null, Guid.NewGuid());
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Group CreateGroup(string name, Guid groupId)
	{
		return CreateGroup(name, GroupType.RegularGroup, null, groupId);
	}

	private Group CreateSiteCollectionGroup(string name, SPSite currentSite)
	{
		return CreateSiteCollectionGroup(name, currentSite, Guid.NewGuid());
	}

	private Group CreateSiteCollectionGroup(string name, SPSite currentSite, Guid groupId)
	{
		Group obj = null;
		bool flag = false;
		int count = SharedTermStore.GroupIds.Count;
		int num = 0;
		do
		{
			string text = name;
			if (num > 0)
			{
				text = text + "-" + num.ToString(CultureInfo.InvariantCulture.NumberFormat);
			}
			num = checked(num + 1);
			try
			{
				obj = CreateGroup(text, GroupType.SiteCollectionGroup, currentSite, groupId);
				flag = true;
			}
			catch (ArgumentException)
			{
			}
			if (flag)
			{
				try
				{
					obj.AddSiteCollectionToGroup(currentSite.ID, checkAccess: false);
					CommitAll();
				}
				catch (TermStoreOperationException)
				{
					flag = false;
				}
			}
		}
		while (!flag && num <= count);
		return obj;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void DeleteLanguage(int lcid)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		ULS.SendTraceTag(930640750u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.DeleteLanguage(int)");
		if (Session != null && Session.Context != null && Security.DoesUserHaveServiceAdminPermissions(Session.Context))
		{
			BeginUpdate(TaxonomyRights.None);
		}
		else
		{
			BeginUpdate(TaxonomyRights.ManageTermStore);
		}
		if (SharedTermStore.LanguageIds.Count <= 1)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorLastLanguageCannotBeDeleted"));
		}
		if (SharedTermStore.DefaultLanguage == lcid)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorDefaultLanguageCannotBeDeleted"));
		}
		SharedTermStore.RemoveLanguage(lcid);
		if (SPAuditLog.Enabled)
		{
			List<ModifiedProperty> list = new List<ModifiedProperty>();
			ModifiedProperty val = new ModifiedProperty();
			val.Name = "LanguageRemoved";
			val.OldValue = lcid.ToString(CultureInfo.InvariantCulture.NumberFormat);
			val.NewValue = string.Empty;
			list.Add(val);
			SharePointAuditRecord val2 = new SharePointAuditRecord();
			((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)48).ToString();
			((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)8).ToString();
			val2.ModifiedProperties = list;
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
		}
		ULS.SendTraceTag(930640751u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.DeleteLanguage(int)");
	}

	public void DeleteTermStoreAdministrator(string principalName)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		BeginUpdate(TaxonomyRights.AddManageTermStorePermissions);
		SPAce<TaxonomyRights> val = SharedTermStore.Acl[principalName];
		if (val != null && val.GrantRightsMask == (TaxonomyRights.ManageTermStore | TaxonomyRights.TermStoreAdministrator))
		{
			SharedTermStore.Acl.Remove(val);
			if (SPAuditLog.Enabled)
			{
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				ModifiedProperty val2 = new ModifiedProperty();
				val2.Name = "AdministratorRemoved";
				val2.OldValue = principalName;
				val2.NewValue = string.Empty;
				list.Add(val2);
				SharePointAuditRecord val3 = new SharePointAuditRecord();
				((BaseAuditRecord)val3).Operation = ((object)(SharePointAuditOperation)12).ToString();
				((SharePointBaseAuditRecord)val3).ItemType = ((object)(ItemType)8).ToString();
				val3.ModifiedProperties = list;
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val3);
			}
			return;
		}
		throw new ArgumentException(Resources.GetString("ErrorUnknownUserForTermStoreAdminDelete"), "principalName");
	}

	public bool DoesUserHavePermissions(TaxonomyRights rights)
	{
		RequireInitialized();
		return Security.DoesUserHavePermissions(rights, GetEffectiveRights(SharedTermStore.Acl, Guid.Empty), this, null, null);
	}

	public ChangedItemCollection GetChanges(DateTime startTime)
	{
		return ChangedItemCollection.CreateCollection(DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), null, null, null, null));
	}

	public ChangedItemCollection GetChanges(TimeSpan sinceTimeAgo)
	{
		return ChangedItemCollection.CreateCollection(DataAccessManager.GetChanges(sinceTimeAgo));
	}

	public ChangedItemCollection GetChanges(DateTime startTime, ChangedItemType itemType)
	{
		return ChangedItemCollection.CreateCollection(DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), null, null, itemType, null));
	}

	public ChangedItemCollection GetChanges(DateTime startTime, ChangedItemType itemType, ChangedOperationType operationType)
	{
		return ChangedItemCollection.CreateCollection(DataAccessManager.GetChanges(CommonValidator.GetValidDBTime(startTime), null, null, itemType, operationType));
	}

	[ClientCallable(Name = "GetChanges", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal ChangedItemCollection GetChangesCsom(ChangeInformationCsom changeInformation)
	{
		CommonUtilities.ConfirmNotNull(changeInformation, "changeInformation");
		if (changeInformation.WithinTimeSpanInternal.HasValue)
		{
			if (changeInformation.StartTimeInternal.HasValue)
			{
				throw new ArgumentException("changeInformation.StartTime");
			}
			if (changeInformation.ItemTypeInternal.HasValue)
			{
				throw new ArgumentException("changeInformation.ItemType");
			}
			if (changeInformation.OperationTypeInternal.HasValue)
			{
				throw new ArgumentException("changeInformation.OperationType");
			}
			return GetChanges(changeInformation.WithinTimeSpan);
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
	public Group GetGroup(Guid id)
	{
		CommonUtilities.ConfirmNotNull(id, "id");
		Group result = null;
		SharedGroup sharedGroup = ObjectManager.GetGroup(id);
		if (sharedGroup != null)
		{
			bool flag = false;
			if (!Security.DoesUserHaveServiceAdminPermissions(Session.Context) && sharedGroup.Type == GroupType.SiteCollectionGroup)
			{
				SPSite siteOrNull = session.Context.SiteOrNull;
				if (siteOrNull == null)
				{
					flag = true;
				}
				else if (!sharedGroup.SiteCollectionIds.Contains(siteOrNull.ID) && !sharedGroup.SiteCollectionUrls.Contains(siteOrNull.Url))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				result = Group.CreateGroup(sharedGroup, this);
			}
		}
		return result;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Stream GetPackagesUpdateInformation(DateTime lastUpdateTime)
	{
		using Stream stream = SharedServiceProxy.GetUpdateInformation(rawPartitionId, lastUpdateTime);
		return CommonUtilities.GetMemoryStream(stream);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Stream GetPackage(string packageId, Guid packageType, string farmVersion, int siteCompatibilityLevel)
	{
		using Stream stream = SharedServiceProxy.DownloadPackage(rawPartitionId, packageId, packageType);
		return CommonUtilities.GetMemoryStream(stream);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void UploadPackages(string packageId, Stream stream, string farmVersion, int siteCompatibilityLevel)
	{
		HybridContentTypeUtility.ImportPackage(packageId, stream, session, SPContext.Current.Site);
	}

	public ImportManager GetImportManager()
	{
		RequireOnline();
		return new ImportManager(this);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term GetTerm(Guid termId)
	{
		CommonUtilities.ConfirmNotNull(termId, "termId");
		SharedTerm term = ObjectManager.GetTerm(termId);
		if (term == null)
		{
			return null;
		}
		SharedTermSet randomTermSet = GetRandomTermSet(term, getAllSiteCollectionTermSets: false);
		if (randomTermSet == null)
		{
			return null;
		}
		return Term.TryCreateTerm(term, randomTermSet, this);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, Name = "GetTermInTermSet", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term GetTerm(Guid termSetId, Guid termId)
	{
		SharedTerm term = ObjectManager.GetTerm(termId);
		SharedTermSet termSet = ObjectManager.GetTermSet(termSetId);
		Term result = null;
		if (term != null && termSet != null && term.Memberships.ContainsKey(termSet.Id) && IsAccessibleLocalTermSet(termSet))
		{
			result = Term.TryCreateTerm(term, termSet, this);
		}
		return result;
	}

	[ClientCallable(Name = "GetTermsById", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTerms(Guid[] termIds)
	{
		return GetTerms(termIds, getAllSiteCollectionTermSets: false);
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
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue && labelMatchInformation.StringMatchOptionInternal.HasValue && labelMatchInformation.ResultCollectionSizeInternal.HasValue && labelMatchInformation.TrimDeprecatedInternal.HasValue && labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.Lcid, labelMatchInformation.DefaultLabelOnly, labelMatchInformation.StringMatchOption, labelMatchInformation.ResultCollectionSize, labelMatchInformation.TrimUnavailable, labelMatchInformation.TrimDeprecated, labelMatchInformation.ExcludeKeyword);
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

	public TermCollection GetTerms(string termLabel, bool trimUnavailable)
	{
		ULS.SendTraceTag(930640755u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTerms(string)");
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		TermCollection result = SearchTermByLabel(termLabel, null, defaultLabelOnly: false, StringMatchOption.ExactMatch, 100, trimUnavailable);
		ULS.SendTraceTag(930640756u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTerms(string)");
		return result;
	}

	public TermCollection GetTerms(string termLabel, int lcid, bool trimUnavailable)
	{
		ULS.SendTraceTag(930640757u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTerms(string, int)");
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		ValidateLanguage(lcid);
		TermCollection result = SearchTermByLabel(termLabel, lcid, defaultLabelOnly: false, StringMatchOption.ExactMatch, 100, trimUnavailable);
		ULS.SendTraceTag(930640758u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTerms(string, int)");
		return result;
	}

	public TermCollection GetTerms(string termLabel, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(930640759u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTerms(string, bool, StringMatchOption, int)");
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		TermCollection result = SearchTermByLabel(termLabel, null, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(930640760u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTerms(string, bool, StringMatchOption, int)");
		return result;
	}

	internal TermCollection GetTerms(Guid[] termIds, bool getAllSiteCollectionTermSets)
	{
		ULS.SendTraceTag(930640753u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTerms(Guid[])");
		CommonUtilities.ConfirmNotNull(termIds, "termIds");
		List<SharedTerm> terms = ObjectManager.GetTerms(termIds);
		if (terms == null)
		{
			return null;
		}
		Collection<Term> collection = new Collection<Term>();
		foreach (SharedTerm item in terms)
		{
			SharedTermSet randomTermSet = GetRandomTermSet(item, getAllSiteCollectionTermSets);
			if (randomTermSet != null)
			{
				Term term = Term.TryCreateTerm(item, randomTermSet, this);
				if (term != null)
				{
					collection.Add(term);
				}
			}
		}
		ULS.SendTraceTag(930640754u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTerms(Guid[])");
		return new TermCollection(collection, shouldSort: false);
	}

	internal string SearchTermsByLabelAsXml(string termLabel, int lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int searchResultSize)
	{
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		bool getAllLocalTermSets = false;
		int? siteGroupId = null;
		if (IsFromTermStoreManagerUI)
		{
			SPSite siteOrNull = Session.Context.SiteOrNull;
			if (siteOrNull != null)
			{
				Group siteCollectionGroup = GetSiteCollectionGroup(siteOrNull, createIfMissing: false);
				if (siteCollectionGroup != null)
				{
					siteGroupId = siteCollectionGroup.InternalId;
				}
			}
		}
		List<int> sortedTermIds = null;
		return DataAccessManager.SearchTermByLabelAsXml(null, null, termLabel, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, searchResultSize, DefaultLanguage, out sortedTermIds, getAllLocalTermSets, siteGroupId);
	}

	public TermCollection GetTerms(string termLabel, int lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable, bool trimDeprecated, bool excludeKeyword)
	{
		ULS.SendTraceTag(930640761u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTerms(string, int, bool, StringMatchOption, int)");
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		CommonValidator.ValidateLabel(termLabel, "termLabel");
		lcid = TaxonomyField.GetEffectiveLcid(lcid, this);
		ValidateLanguage(lcid);
		TermCollection result = SearchTermByLabel(termLabel, lcid, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable, trimDeprecated, excludeKeyword);
		ULS.SendTraceTag(930640762u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTerms(string, int, bool, StringMatchOption, int)");
		return result;
	}

	[ClientCallable(Name = "GetTermSetsByName", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSetCollection GetTermSets(string termSetName, int lcid)
	{
		ULS.SendTraceTag(930640944u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTermSet(string termSetName)");
		CommonUtilities.ConfirmNotNullOrEmpty(termSetName, "termSetName");
		termSetName = TaxonomyItem.NormalizeName(termSetName);
		CommonValidator.ValidateLabel(termSetName, "termSetName");
		TermSetCollection result = SearchTermSetByName(termSetName, lcid);
		ULS.SendTraceTag(930640945u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTermSet(string termSetName)");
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
		CommonUtilities.ConfirmNotNullOrEmpty(customPropertyName, "customPropertyName");
		return GetTermsWithCustomProperty(customPropertyName, 100, trimUnavailable);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(930640946u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Start: TermStore.GetTermsWithCustomProperty(string, int)");
		CommonValidator.ValidatePropertyName(customPropertyName, "customPropertyName");
		if (resultCollectionSize <= 0)
		{
			throw new ArgumentOutOfRangeException("resultCollectionSize");
		}
		TermCollection result = SearchTermByProperty(customPropertyName, null, StringMatchOption.ExactMatch, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(930640947u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTermsWithCustomProperty(string, int)");
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, bool trimUnavailable)
	{
		return GetTermsWithCustomProperty(customPropertyName, customPropertyValue, StringMatchOption.ExactMatch, trimUnavailable);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, bool trimUnavailable)
	{
		return GetTermsWithCustomProperty(customPropertyName, customPropertyValue, stringMatchOption, 100, trimUnavailable);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		ULS.SendTraceTag(930640948u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Start: TermStore.GetTermsWithCustomProperty(string, string, StringMatchOption, int)");
		CommonValidator.ValidatePropertyName(customPropertyName, "customPropertyName");
		CommonValidator.ValidatePropertyValue(customPropertyValue, "customPropertyValue", isForSearchByProperty: true);
		if (resultCollectionSize <= 0)
		{
			throw new ArgumentOutOfRangeException("resultCollectionSize");
		}
		TermCollection result = SearchTermByProperty(customPropertyName, customPropertyValue, stringMatchOption, resultCollectionSize, trimUnavailable);
		ULS.SendTraceTag(930640949u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTermsWithCustomProperty(string, string, StringMatchOption, int)");
		return result;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSet GetTermSet(Guid termSetId)
	{
		SharedTermSet termSet = ObjectManager.GetTermSet(termSetId);
		if (termSet == null || !IsAccessibleLocalTermSet(termSet))
		{
			return null;
		}
		return TermSet.TryCreateTermSet(termSet, this);
	}

	public TermSetCollection GetTermSets(string[] requiredTermLabels)
	{
		ULS.SendTraceTag(930640950u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTermSets(string[])");
		CommonUtilities.ConfirmNotNull(requiredTermLabels, "requiredTermLabels");
		for (int i = 0; i < requiredTermLabels.Length; i = checked(i + 1))
		{
			requiredTermLabels[i] = TaxonomyItem.NormalizeName(requiredTermLabels[i]);
		}
		foreach (string label in requiredTermLabels)
		{
			CommonValidator.ValidateLabel(label, "label");
		}
		List<SharedTermSet> termSetsByLabel = ObjectManager.GetTermSetsByLabel(requiredTermLabels, null);
		TermSetCollection result = TermSetCollection.CreateTermSetCollection(termSetsByLabel, this);
		ULS.SendTraceTag(930640951u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTermSets(string[])");
		return result;
	}

	[ClientCallable(Name = "GetTermSetsByTermLabel", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSetCollection GetTermSets(string[] requiredTermLabels, int lcid)
	{
		ULS.SendTraceTag(930640952u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.GetTermSets(string[], int)");
		CommonUtilities.ConfirmNotNull(requiredTermLabels, "requiredTermLabels");
		ValidateLanguage(lcid);
		for (int i = 0; i < requiredTermLabels.Length; i = checked(i + 1))
		{
			requiredTermLabels[i] = TaxonomyItem.NormalizeName(requiredTermLabels[i]);
		}
		foreach (string label in requiredTermLabels)
		{
			CommonValidator.ValidateLabel(label, "label");
		}
		List<SharedTermSet> termSetsByLabel = ObjectManager.GetTermSetsByLabel(requiredTermLabels, lcid);
		TermSetCollection result = TermSetCollection.CreateTermSetCollection(termSetsByLabel, this);
		ULS.SendTraceTag(930640953u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.GetTermSets(string[], int)");
		return result;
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
		CommonValidator.ValidatePropertyName(customPropertyName, "customPropertyName");
		CommonValidator.ValidatePropertyValue(customPropertyValue, "customPropertyValue", isForSearchByProperty: true);
		if (resultCollectionSize <= 0)
		{
			throw new ArgumentOutOfRangeException("resultCollectionSize");
		}
		return SearchTermSetsByProperty(null, customPropertyName, customPropertyValue, stringMatchOption, resultCollectionSize);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void RollbackAll()
	{
		ULS.SendTraceTag(930640993u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.RollbackAll()");
		RequireOnline();
		Sandbox.RollbackSandbox();
		ULS.SendTraceTag(930640994u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.RollbackAll()");
	}

	public void FlushCache()
	{
		ULS.SendTraceTag(930640995u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermStore.FlushCache()");
		Cache.Flush();
		sharedTermStore = null;
		internalLanguages = null;
		ULS.SendTraceTag(930640996u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermStore.FlushCache()");
	}

	public void RemoveItemFromCache(TaxonomyItem taxonomyItem)
	{
		Cache.RemoveItem(taxonomyItem.SharedItem);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void UpdateCache()
	{
		DisableImplicitCacheCheckWithRollback(delegate
		{
			Guid? contentDatabaseIdForCacheCheck = GetContentDatabaseIdForCacheCheck();
			Cache.CheckDatabaseChangeLog(contentDatabaseIdForCacheCheck);
		});
	}

	private void DisableImplicitCacheCheckWithRollback(Action action)
	{
		bool flag = implicitCacheCheckNeeded;
		try
		{
			implicitCacheCheckNeeded = false;
			action();
			flag = false;
		}
		finally
		{
			implicitCacheCheckNeeded = flag;
		}
	}

	private GroupCollection GetSiteCollectionGroups(SPSite currentSite)
	{
		RequireInitialized();
		List<SharedGroup> groups = ObjectManager.GetGroups(SharedTermStore.GroupIds);
		Group siteCollectionGroup = GetSiteCollectionGroup(currentSite, createIfMissing: false);
		return GroupCollection.CreateGroupCollection(groups, this, currentSite, siteCollectionGroup);
	}

	public Group GetSiteCollectionGroup(SPSite currentSite)
	{
		return GetSiteCollectionGroup(currentSite, createIfMissing: true);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Group GetSiteCollectionGroup(SPSite currentSite, bool createIfMissing)
	{
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		Group obj = null;
		bool flag = false;
		if (currentSite != null)
		{
			try
			{
				Guid siteCollectionGroupId = GetSiteCollectionGroupId(currentSite);
				if (siteCollectionGroupId != Guid.Empty)
				{
					SharedGroup sharedGroup = ObjectManager.GetGroup(siteCollectionGroupId);
					if (sharedGroup != null && (sharedGroup.SiteCollectionIds.Contains(currentSite.ID) || sharedGroup.SiteCollectionIds.Count == 0))
					{
						obj = Group.CreateGroup(sharedGroup, this);
						if (obj != null)
						{
							if (!obj.IsSiteCollectionGroup)
							{
								ULS.SendTraceTag(1735484729u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Attempt was made to access a non-site collection group as a site collection group.  Group {0}, site ID {1}", sharedGroup.Name, currentSite.ID);
								throw new InvalidOperationException(Resources.GetString("TMTGenericException"));
							}
							obj.TryAddSiteCollectionIdsIfEmpty(currentSite);
						}
					}
					else if (sharedGroup != null)
					{
						ULS.SendTraceTag(1735484976u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Site collection has insufficient access to local site collection group.  Group {0}, site collection {1} with ID {2}", sharedGroup.Name, currentSite.ServerRelativeUrl, currentSite.ID);
					}
				}
				if (obj == null && SPContext.Current != null && currentSite.ID == SPContext.Current.Site.ID)
				{
					isGettingSiteCollectionGroup = true;
					GroupCollection groups = Groups;
					isGettingSiteCollectionGroup = false;
					string siteCollectionGroupName = GetSiteCollectionGroupName(currentSite);
					if (groups != null)
					{
						foreach (Group item in groups)
						{
							if (item.IsSiteCollectionGroup && item.Name.Equals(siteCollectionGroupName, StringComparison.OrdinalIgnoreCase) && (item.SharedGroup.SiteCollectionIds.Contains(currentSite.ID) || item.SharedGroup.SiteCollectionIds.Count == 0))
							{
								flag = true;
								obj = item;
								break;
							}
						}
					}
				}
			}
			catch (FormatException)
			{
			}
			catch (ArgumentException)
			{
			}
			if (flag || (obj == null && createIfMissing))
			{
				if (!flag)
				{
					obj = CreateSiteCollectionGroup(GetSiteCollectionGroupName(currentSite), currentSite);
				}
				GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
				try
				{
					bool allowUnsafeUpdates = currentSite.RootWeb.AllowUnsafeUpdates;
					try
					{
						currentSite.RootWeb.AllowUnsafeUpdates = true;
						currentSite.RootWeb.AllProperties[SiteCollectionGroupKey] = obj.Id.ToString();
						currentSite.RootWeb.Update();
					}
					finally
					{
						currentSite.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				ULS.SendTraceTag(930640999u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Created Site Collection TermSet Group");
			}
		}
		return obj;
	}

	internal Guid GetSiteCollectionGroupId(SPSite currentSite)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		Guid result = Guid.Empty;
		SPBasePermissions val = (SPKillSwitch.IsActivated(OpenPermissionsKillSwitch, "6/23/2017", "Change permissions AddAndCustomizePages to Open") ? ((SPBasePermissions)262144) : ((SPBasePermissions)65536));
		GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope(val);
		try
		{
			if (currentSite.RootWeb.AllProperties.ContainsKey(SiteCollectionGroupKey))
			{
				string g = currentSite.RootWeb.AllProperties[SiteCollectionGroupKey] as string;
				result = new Guid(g);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return result;
	}

	internal void AddUsedTerm(Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId)
	{
		DataAccessManager.AddUsedTerm(webAppId, contentDatabaseId, siteId, termSetId, termId);
	}

	internal void AddUsedTerms(Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds)
	{
		DataAccessManager.AddUsedTerms(webAppId, contentDatabaseId, siteId, termSetIds, termIds);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void UpdateUsedTermsOnSite(SPSite site)
	{
		if (site == null)
		{
			return;
		}
		if (site.RootWeb.UserIsSiteAdmin)
		{
			DataAccessManager.ClearUsedTerms(((SPPersistedObject)site.WebApplication).Id, ((SPPersistedObject)site.ContentDatabase).Id, site.ID);
			SPList lookupList = TaxonomyField.GetLookupList(site);
			TaxonomyField.EnsureHiddenListLCIDs(lookupList);
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(lookupList, ContentIterator.ItemEnumerationOrderByID, fRecursive: true, delegate(SPListItemCollection items)
			{
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Expected O, but got Unknown
				List<Guid> list = new List<Guid>();
				List<Guid> list2 = new List<Guid>();
				try
				{
					bool flag = false;
					foreach (SPListItem item in (SPBaseCollection)items)
					{
						SPListItem val = item;
						try
						{
							if (((SPItem)val)["IdForTermStore"] != null)
							{
								Guid guid = new Guid(((SPItem)val)["IdForTermStore"].ToString());
								if (guid == Id)
								{
									list2.Add(new Guid(((SPItem)val)["IdForTerm"].ToString()));
									list.Add(new Guid(((SPItem)val)["IdForTermSet"].ToString()));
									flag = true;
								}
							}
							else
							{
								ULS.SendTraceTag(1731292532u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "UpdateUsedTermsOnSite Encountered an item with no TermStoreId set.  Skipping over to next term.");
							}
						}
						catch (NullReferenceException)
						{
							ULS.SendTraceTag(1731292533u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "UpdateUsedTermsOnSite stopped due to null reference exception.  Skipping over to next term.");
						}
					}
					if (flag)
					{
						AddUsedTerms(((SPPersistedObject)site.WebApplication).Id, ((SPPersistedObject)site.ContentDatabase).Id, site.ID, list, list2);
					}
				}
				catch (NullReferenceException)
				{
					ULS.SendTraceTag(1731292534u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "UpdateUsedTermsOnSite stopped due to null reference exception.");
				}
			}, null);
			return;
		}
		throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
	}

	public void ResyncHiddenList(SPSite site)
	{
		if (site != null)
		{
			SPList lookupList = TaxonomyField.GetLookupList(site);
			if (lookupList != null)
			{
				ResyncHiddenList(lookupList);
			}
		}
	}

	internal void ResyncHiddenList(SPList hiddenList)
	{
		TaxonomyField.EnsureHiddenListLCIDs(hiddenList);
		SPSite site = hiddenList.ParentWeb.Site;
		DataAccessManager.ClearUsedTerms(((SPPersistedObject)site.WebApplication).Id, ((SPPersistedObject)site.ContentDatabase).Id, site.ID);
		List<int> listItemIdsForCatalogPush = new List<int>();
		ULS.SendTraceTag(1714845545u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "HiddenListFulLSync update of hidden list on site {0} starting.", hiddenList.ParentWeb.Site.Url);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(hiddenList, ContentIterator.ItemEnumerationOrderByID, fRecursive: true, delegate(SPListItemCollection items)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			List<Guid> list = new List<Guid>();
			List<Guid> list2 = new List<Guid>();
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val = item;
				try
				{
					if (((SPItem)val)["IdForTermStore"] != null)
					{
						Guid guid = new Guid(((SPItem)val)["IdForTermStore"].ToString());
						if (guid == Id)
						{
							Term term = null;
							Guid guid2 = new Guid(((SPItem)val)["IdForTermSet"].ToString());
							Guid guid3 = new Guid(((SPItem)val)["IdForTerm"].ToString());
							term = ((!(guid2 == Guid.Empty)) ? GetTerm(guid2, guid3) : GetTerm(guid3));
							if (term != null)
							{
								TaxonomyField.UpdateHiddenListItem(val, term, guid2 == Guid.Empty, ref listItemIdsForCatalogPush);
							}
							list2.Add(guid3);
							list.Add(guid2);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1714845546u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error updating list item {0} on the hidden list of site {1}, error was {2}.", val.Path, hiddenList.ParentWeb.Site.Url, ex.Message);
				}
			}
			AddUsedTerms(((SPPersistedObject)site.WebApplication).Id, ((SPPersistedObject)site.ContentDatabase).Id, site.ID, list, list2);
		}, null);
		if (listItemIdsForCatalogPush.Count > 0)
		{
			TaxonomyField.UpdateCatalogListItems(site, listItemIdsForCatalogPush);
		}
	}

	internal void RemovedUsedTermSet(Guid termSetId)
	{
		DataAccessManager.RemovedUsedTermSet(termSetId);
	}

	internal void BeginMembershipUpdate()
	{
		RequireInitialized();
		TermStoreSandboxItem termStoreSandboxItem = EnsureItemInSandbox();
		termStoreSandboxItem.BeginOperation(SandboxOperationType.MembershipChange);
	}

	internal void BeginUpdate(TaxonomyRights permissions)
	{
		RequireInitialized();
		Security.CheckPermissions(permissions, SharedTermStore.Acl, this, null, null);
		TermStoreSandboxItem termStoreSandboxItem = EnsureItemInSandbox();
		termStoreSandboxItem.BeginOperation(SandboxOperationType.Edit);
	}

	private static string GetSiteCollectionGroupName(SPSite currentSite)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPWeb val = currentSite.OpenWeb();
		try
		{
			Uri uri = new Uri(currentSite.Url);
			stringBuilder.Append(Resources.GetString("SiteCollectionGroupPrefix", val.UICulture.LCID));
			stringBuilder.Append(" - ");
			stringBuilder.Append(uri.Host);
			if (!uri.IsDefaultPort)
			{
				stringBuilder.Append("-");
				stringBuilder.Append(uri.Port);
			}
			if (uri.LocalPath.Length > 1)
			{
				stringBuilder.Append(uri.LocalPath.Replace("/", "-"));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return stringBuilder.ToString();
	}

	private TermStoreSandboxItem EnsureItemInSandbox()
	{
		RequireInitialized();
		TermStoreSandboxItem termStoreSandboxItem = null;
		if (Sandbox.ContainsTermStore())
		{
			return Sandbox.GetTermStoreItem();
		}
		return Sandbox.AddItem(this);
	}

	internal bool IsAccessibleLocalTermSet(SharedTermSet sharedTermSet)
	{
		if (sharedTermSet == null)
		{
			ULS.SendTraceTag(25531670u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "IsAccessibleLocalTermSet: sharedTermSet is null");
			return false;
		}
		bool flag = false;
		try
		{
			int groupId = sharedTermSet.GroupId;
			if (knownGroupIds.ContainsKey(groupId))
			{
				flag = knownGroupIds[groupId];
			}
			else if (IsValidTermStoreManagerRequest)
			{
				flag = true;
				knownGroupIds.Add(groupId, flag);
			}
			else if (sharedTermSet.Type == TermSetType.Keyword || sharedTermSet.IsHashTagsTermSet)
			{
				flag = true;
				knownGroupIds.Add(groupId, flag);
			}
			else
			{
				SharedGroup sharedGroup = ObjectManager.GetGroup(groupId);
				Group obj = Group.CreateGroup(sharedGroup, this);
				if (obj.IsSiteCollectionGroup)
				{
					if (Session != null && Session.Context != null)
					{
						SPSite siteOrNull = Session.Context.SiteOrNull;
						if (siteOrNull != null)
						{
							if (sharedGroup.SiteCollectionIds.Contains(siteOrNull.ID))
							{
								flag = true;
							}
							else if (sharedGroup.SiteCollectionIds.Count == 0)
							{
								if (GetSiteCollectionGroupId(siteOrNull) == obj.Id)
								{
									obj.TryAddSiteCollectionIdsIfEmpty(siteOrNull);
									flag = true;
								}
								else
								{
									flag = false;
								}
							}
							else if (sharedGroup.SiteCollectionUrls.Contains(siteOrNull.Url))
							{
								flag = true;
							}
						}
						if (!flag && Security.DoesUserHaveServiceAdminPermissions(Session.Context))
						{
							flag = true;
						}
					}
				}
				else
				{
					flag = true;
				}
				knownGroupIds.Add(groupId, flag);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(25531671u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "IsAccessibleLocalTermSet: Unexpected exception occurred");
		}
		return flag;
	}

	internal void ReplaceSharedTermStore(TermStoreSandboxItem sandboxItem)
	{
		RequireInitialized();
		if (sandboxItem != null)
		{
			if (sandboxItem.SharedTermStore != null)
			{
				sandboxItem.SharedTermStore.RequireInitialized();
			}
			sharedTermStore = sandboxItem.SharedTermStore;
		}
		else
		{
			sharedTermStore = null;
		}
		internalLanguages = null;
	}

	internal int GetTemporaryNewItemId()
	{
		return checked(temporaryItemIdCounter--);
	}

	internal string GetTermSetsWithAllTerms(Guid[] termSetIds, CultureInfo culture, DateTime[] clientTimes, int[] clientVersions, out string serverTimes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int lCID = culture.LCID;
		int num = 1;
		ValidateLanguage(lCID);
		checked
		{
			for (int i = 0; i < termSetIds.Length; i++)
			{
				SharedTermSet termSet = ObjectManager.GetTermSet(termSetIds[i]);
				if (!IsAccessibleLocalTermSet(termSet))
				{
					continue;
				}
				DateTime changeTime = DataAccessManager.GetChangeTime(null, termSetIds[i]);
				if ((changeTime > clientTimes[i] || clientVersions[i] < num) && termSet.Type == TermSetType.Regular)
				{
					List<TermStore> list = new List<TermStore>();
					Dictionary<int, SharedItem> dictionary = new Dictionary<int, SharedItem>();
					Stack<SharedTerm> stack = new Stack<SharedTerm>();
					List<int> list2 = new List<int>();
					Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
					Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
					dictionary[0] = termSet;
					list.Add(this);
					bool flag = false;
					if (termSet.IsAvailableForTagging)
					{
						List<SharedTerm> termSetWithAllTerms = ObjectManager.GetTermSetWithAllTerms(termSet, includeDeprecated: false, skipCacheSandbox: true);
						if (termSetWithAllTerms != null)
						{
							if (string.IsNullOrEmpty(termSet.CustomSortOrder))
							{
								foreach (SharedTerm item in termSetWithAllTerms)
								{
									if (!string.IsNullOrEmpty(item.Memberships[termSet.Id].CustomSortOrder))
									{
										flag = true;
										break;
									}
									if (item.Memberships[termSet.Id] == null || (!item.Memberships[termSet.Id].IsAvailableForTagging && item.Memberships[termSet.Id].ChildTermIds.Count == 0))
									{
										list2.Add(item.Id);
										continue;
									}
									if (item.IsDeprecated)
									{
										stack.Push(item);
									}
									dictionary[item.Id] = item;
								}
							}
							else
							{
								flag = true;
							}
							if (flag)
							{
								list.Clear();
								dictionary.Clear();
								list2.Clear();
								stack.Clear();
								list.Add(this);
								dictionary[0] = termSet;
								dictionary2[0] = 0;
								dictionary3[0] = 0;
								TermSet termSet2 = TermSet.TryCreateTermSet(termSet, this);
								if (termSet2 != null)
								{
									bool hasMoreItemsBefore;
									bool hasMoreItemsAfter;
									TermCollection terms = termSet2.GetTerms(Guid.Empty, termSet2.ChildTermIdList.Count, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
									if (terms != null)
									{
										AbsolutelyOrderTerms(terms, 1, dictionary2, dictionary3, dictionary, list2, stack);
									}
								}
							}
						}
					}
					SerializationContext<SharedItem> serializationContext = new SerializationContext<SharedItem>(dictionary, dictionary2, dictionary3);
					serializationContext.TrimTermSet(list2, stack);
					for (int j = 0; j < serializationContext.ItemCollection.Count - 1; j++)
					{
						list.Add(this);
					}
					stringBuilder.Append(CommonUtilities.SerializeToExternalFormat(list, serializationContext, lCID, termSet.Id, null, null, includeStartDocument: false));
					stringBuilder2.Append("<Node Time=\"");
					stringBuilder2.Append(changeTime.Ticks.ToString(CultureInfo.InvariantCulture));
					stringBuilder2.Append("\" Version=\"");
					stringBuilder2.Append(num.ToString(CultureInfo.InvariantCulture));
					stringBuilder2.Append("\" TermId=\"");
					stringBuilder2.Append(termSetIds[i].ToString("D"));
					stringBuilder2.Append("\" />");
				}
				else
				{
					stringBuilder.Append("<TermStore />");
					stringBuilder2.Append("<Node Time=\"\" TermId=\"");
					stringBuilder2.Append(termSetIds[i].ToString("D"));
					stringBuilder2.Append("\" />");
				}
			}
			serverTimes = stringBuilder2.ToString();
			return stringBuilder.ToString();
		}
	}

	private int AbsolutelyOrderTerms(TermCollection collection, int currentIndex, Dictionary<int, int> itemIdToOrder, Dictionary<int, int> orderToItemId, Dictionary<int, SharedItem> items, List<int> unavailableTermIds, Stack<SharedTerm> deprecatedTerms)
	{
		foreach (Term item in collection)
		{
			if (!item.IsAvailableForTagging && item.ChildTermIdList.Count == 0)
			{
				unavailableTermIds.Add(item.SharedTerm.Id);
				continue;
			}
			if (item.IsDeprecated)
			{
				deprecatedTerms.Push(item.SharedTerm);
			}
			itemIdToOrder[item.SharedTerm.Id] = currentIndex;
			orderToItemId[checked(currentIndex++)] = item.SharedTerm.Id;
			items[item.SharedTerm.Id] = item.SharedTerm;
			if (item.ChildTermIdList.Count > 0)
			{
				bool hasMoreItemsBefore;
				bool hasMoreItemsAfter;
				TermCollection terms = item.GetTerms(Guid.Empty, item.ChildTermIdList.Count, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
				if (terms != null)
				{
					currentIndex = AbsolutelyOrderTerms(terms, currentIndex, itemIdToOrder, orderToItemId, items, unavailableTermIds, deprecatedTerms);
				}
			}
		}
		return currentIndex;
	}

	internal void ValidateLanguage(int lcid)
	{
		if (!Languages.Contains(lcid))
		{
			throw new ArgumentOutOfRangeException("lcid");
		}
	}

	internal List<TermCollection> GetTerms(Dictionary<Guid, List<Guid>> idList)
	{
		return GetTerms(idList, getAllSiteCollectionTermSets: false);
	}

	internal List<TermCollection> GetTerms(Dictionary<Guid, List<Guid>> idList, bool getAllSiteCollectionTermSets)
	{
		ULS.SendTraceTag(930641001u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting a list of TermCollections");
		List<Guid> list = new List<Guid>();
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		foreach (List<Guid> value in idList.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (Guid item in value)
			{
				if (!dictionary.ContainsKey(item))
				{
					list.Add(item);
					dictionary[item] = true;
				}
			}
		}
		List<SharedTermSet> termSets = ObjectManager.GetTermSets(idList.Keys);
		List<SharedTerm> terms = ObjectManager.GetTerms(list);
		ULS.SendTraceTag(930641002u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got TermSets and Terms from Cache or database");
		Dictionary<Guid, SharedTerm> dictionary2 = new Dictionary<Guid, SharedTerm>();
		Dictionary<Guid, SharedTermSet> dictionary3 = new Dictionary<Guid, SharedTermSet>();
		foreach (SharedTerm item2 in terms)
		{
			dictionary2[item2.UniqueId] = item2;
			foreach (Guid mergedUniqueId in item2.MergedUniqueIds)
			{
				dictionary2[mergedUniqueId] = item2;
			}
		}
		foreach (SharedTermSet item3 in termSets)
		{
			if (getAllSiteCollectionTermSets || IsAccessibleLocalTermSet(item3))
			{
				dictionary3[item3.UniqueId] = item3;
			}
		}
		List<TermCollection> list2 = new List<TermCollection>();
		foreach (KeyValuePair<Guid, List<Guid>> id in idList)
		{
			if (!dictionary3.ContainsKey(id.Key))
			{
				continue;
			}
			SharedTermSet sharedTermSet = dictionary3[id.Key];
			if (id.Value == null)
			{
				continue;
			}
			List<SharedTerm> list3 = new List<SharedTerm>();
			dictionary = new Dictionary<Guid, bool>();
			foreach (Guid item4 in id.Value)
			{
				if (dictionary2.ContainsKey(item4) && dictionary2[item4].Memberships.ContainsKey(dictionary3[id.Key].Id) && !dictionary.ContainsKey(item4))
				{
					dictionary.Add(item4, value: true);
					list3.Add(dictionary2[item4]);
				}
			}
			list2.Add(TermCollection.CreateTermCollection(list3, sharedTermSet, this, shouldSort: true));
		}
		ULS.SendTraceTag(930641003u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got a list of TermCollections");
		return list2;
	}

	internal TaxonomyRights GetEffectiveRights(SPAcl<TaxonomyRights> acl, Guid groupId)
	{
		if (!groupToRightsMap.TryGetValue(groupId, out var value))
		{
			if (groupId != Guid.Empty)
			{
				TaxonomyRights effectiveRights = GetEffectiveRights(SharedTermStore.Acl, Guid.Empty);
				if ((effectiveRights & TaxonomyRights.ManageTermStore) == TaxonomyRights.ManageTermStore)
				{
					value = TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.ManageTermStore;
				}
			}
			value |= SharedTermStore.GetTaxonomyRights(acl);
			groupToRightsMap[groupId] = value;
		}
		return value;
	}

	internal void RunWithElevation(ref bool shouldRevert)
	{
		if (!isElevated)
		{
			previousElevationState = isElevated;
			isElevated = true;
			shouldRevert = true;
		}
		else
		{
			shouldRevert = false;
		}
	}

	internal void RevertElevation()
	{
		isElevated = previousElevationState;
	}

	internal IDisposable BeginReaderElevation()
	{
		isElevatedForReading = true;
		return new TermStoreElevationScope(this);
	}

	internal IDisposable BeginTermSetElevation(Guid termSetId)
	{
		return new TermSetElevationScope(this, termSetId);
	}

	internal TermSetCollection SearchTermSetsByProperty(int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		List<SharedTermSet> sharedTermSets = ObjectManager.SearchTermSetsByProperty(groupId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
		return TermSetCollection.CreateTermSetCollection(sharedTermSets, this);
	}

	internal TermSet LoadTermSet(Guid contextTermStoreId, SPWeb contextWeb, string data)
	{
		if (contextWeb == null)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorTermStoreNotInWebContext"));
		}
		if (IsOnline)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorTermStoreNotOnline"));
		}
		SharedTermSet sharedTermSet = ObjectManager.LoadTermSet(contextTermStoreId, data, contextWeb);
		Session.WebIdForPersistedTermSet = contextWeb.ID;
		return TermSet.TryCreateTermSet(sharedTermSet, this);
	}

	internal void UpdateStoreFromPersistedData(Guid persistedTermStoreId, SharedTermStore persistedStore)
	{
		SharedTermStore.LoadFromPersistedData(persistedTermStoreId, persistedStore);
	}

	internal HybridTaxonomyStatus Replicate(TermStore remoteTermStore, bool isIncremental, bool isFullProperties, HashSet<Guid> targetGroupIds, DateTime lastReplicationTime, out DateTime lastChangedItemTime)
	{
		TaxonomyUserPrincipalNameMapper userPrincipalNameMapper = new TaxonomyUserPrincipalNameMapper(new Uri(Session.Context.UrlOrEmpty));
		ITaxonomyReplicator taxonomyReplicator = new TaxonomyReplicator(remoteTermStore, this, userPrincipalNameMapper);
		return taxonomyReplicator.Replicate(isIncremental, isFullProperties, targetGroupIds, lastReplicationTime, out lastChangedItemTime);
	}

	internal void EnsureTermStoreInitialized()
	{
		bool partitionCreated = false;
		if (sharedTermStore == null)
		{
			sharedTermStore = ObjectManager.GetTermStore(out partitionCreated);
			internalLanguages = null;
		}
		if (partitionCreated)
		{
			PartitionCreated();
		}
	}

	private Guid? GetContentDatabaseIdForCacheCheck()
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning) && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyMinDbForegroundFlushing))
		{
			return null;
		}
		SharedTermStore termStore = sharedTermStore;
		if (termStore == null)
		{
			bool partitionCreated = false;
			termStore = ObjectManager.GetTermStore(out partitionCreated);
		}
		return termStore?.ContentDatabaseId;
	}

	internal void PartitionCreated()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ULS.SendTraceTag(893656u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Begin: TermStore.PartitionCreated");
		bool shouldRevert = false;
		try
		{
			RunWithElevation(ref shouldRevert);
			ULS.SendTraceTag(893657u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TermStore.PartitionCreated: loading the assembly Microsoft.Office.Server.Search.dll");
			INotificationHandler notificationHandler = (INotificationHandler)new MetadataServiceNotificationHandler();
			if (notificationHandler == null)
			{
				ULS.SendTraceTag(2195720u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not get INotificationHandler interface of MetadataServiceNotificationHandler.");
			}
			else
			{
				ULS.SendTraceTag(1155924u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TermStore.PartitionCreated: invoking Search INotificationHandler with elevated privileges");
				notificationHandler.TermStorePartitionCreated(this);
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning))
			{
				dataAccessManager.SetSearchNotified(isSearchNotified: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1155925u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TermStore.PartitionCreated: failure when calling SearchProvisionUtils.ProvisionOOBSearchTermSets. Proceed without blocking taxonomy store initialization. [Exception = {0}]", ex.Message);
		}
		finally
		{
			if (shouldRevert)
			{
				RevertElevation();
			}
		}
		ULS.SendTraceTag(893658u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "End: TermStore.PartitionCreated");
	}

	private SharedTermSet GetRandomTermSet(SharedTerm sharedTerm, bool getAllSiteCollectionTermSets)
	{
		CommonUtilities.ConfirmNotNull(sharedTerm, "sharedTerm");
		SharedTermSet result = null;
		SharedTermSet sharedTermSet = null;
		foreach (int key in sharedTerm.Memberships.Keys)
		{
			int termSetId = key;
			sharedTermSet = ObjectManager.GetTermSet(termSetId);
			if ((getAllSiteCollectionTermSets || IsAccessibleLocalTermSet(sharedTermSet)) && sharedTermSet != null && Term.TryCreateTerm(sharedTerm, sharedTermSet, this) != null)
			{
				result = sharedTermSet;
				break;
			}
		}
		return result;
	}

	private TermCollection SearchTermByLabel(string termLabel, int? lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable, bool trimDeprecated, bool excludeKeyword)
	{
		termLabel = TaxonomyItem.NormalizeName(termLabel);
		List<SharedTerm> list = ObjectManager.SearchTermByLabel(null, null, termLabel, lcid, defaultLabelOnly, includeIdPath: false, stringMatchOption, resultCollectionSize, getFullPath: false, null, trimUnavailable, trimDeprecated, excludeKeyword);
		Collection<Term> collection = new Collection<Term>();
		foreach (SharedTerm item in list)
		{
			using Dictionary<int, SharedTermMembership>.KeyCollection.Enumerator enumerator2 = item.Memberships.Keys.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				int current2 = enumerator2.Current;
				Term term = Term.TryCreateTerm(item, ObjectManager.GetTermSet(current2), this);
				if (term != null)
				{
					collection.Add(term);
				}
			}
		}
		return new TermCollection(collection, shouldSort: false);
	}

	private TermCollection SearchTermByLabel(string termLabel, int? lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		return SearchTermByLabel(termLabel, lcid, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable, trimDeprecated: true, excludeKeyword: false);
	}

	private TermSetCollection SearchTermSetByName(string termSetName, int lcid)
	{
		termSetName = TaxonomyItem.NormalizeName(termSetName);
		List<SharedTermSet> sharedTermSets = ObjectManager.SearchTermSetByName(termSetName, lcid);
		return TermSetCollection.CreateTermSetCollection(sharedTermSets, this);
	}

	private TermCollection SearchTermByProperty(string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		List<SharedTerm> list = ObjectManager.SearchTermByProperty(null, propertyName, propertyValue, stringMatchOption, resultCollectionSize, trimUnavailable);
		Collection<Term> collection = new Collection<Term>();
		foreach (SharedTerm item in list)
		{
			List<int> matchingTermSetIdsByProperty = item.GetMatchingTermSetIdsByProperty(propertyName, propertyValue, stringMatchOption);
			foreach (int item2 in matchingTermSetIdsByProperty)
			{
				SharedTermSet termSet = ObjectManager.GetTermSet(item2);
				if (!IsAccessibleLocalTermSet(termSet))
				{
					continue;
				}
				Term term = Term.TryCreateTerm(item, termSet, this);
				if (term != null)
				{
					collection.Add(term);
					if (collection.Count >= resultCollectionSize)
					{
						break;
					}
				}
			}
		}
		return new TermCollection(collection);
	}

	private void EnsureOOBNamesLocalized(int lcid)
	{
		string value = Resources.GetString("KeywordsTermSetName", lcid);
		string value2 = Resources.GetString("OrphanedTermsTermSetName", lcid);
		if (!string.IsNullOrEmpty(value))
		{
			KeywordsTermSet.SetName(value, lcid, checkSecurity: false);
		}
		if (!string.IsNullOrEmpty(value2))
		{
			OrphanedTermsTermSet.SetName(value2, lcid, checkSecurity: false);
		}
		LocalizeOOBSearchDictionaryTermSet(SearchDictionaryTermSetGuidCompanyInclusions, Resources.GetString("CompanyInclusionsTermSetName", lcid), lcid);
		LocalizeOOBSearchDictionaryTermSet(SearchDictionaryTermSetGuidCompanyExclusions, Resources.GetString("CompanyExclusionsTermSetName", lcid), lcid);
		LocalizeOOBSearchDictionaryTermSet(SearchDictionaryTermSetGuidQuerySpellCheckInclusions, Resources.GetString("QuerySpellingInclusionsTermSetName", lcid), lcid);
		LocalizeOOBSearchDictionaryTermSet(SearchDictionaryTermSetGuidQuerySpellCheckExclusions, Resources.GetString("QuerySpellingExclusionsTermSetName", lcid), lcid);
		LocalizeOOBPeopleTermSets(GlobalSearchPeopleTermSetGUID_JobTitle, Resources.GetString("TermSets_JobTitle", lcid), lcid);
		LocalizeOOBPeopleTermSets(GlobalSearchPeopleTermSetGUID_Department, Resources.GetString("TermSets_Department", lcid), lcid);
		LocalizeOOBPeopleTermSets(GlobalSearchPeopleTermSetGUID_Location, Resources.GetString("TermSets_Location", lcid), lcid);
	}

	private void LocalizeOOBSearchDictionaryTermSet(Guid termSetId, string localizedName, int lcid)
	{
		if (!string.IsNullOrWhiteSpace(localizedName))
		{
			GetTermSet(termSetId)?.SetName(localizedName, lcid, checkSecurity: false);
		}
	}

	private void LocalizeOOBPeopleTermSets(Guid termSetId, string localizedName, int lcid)
	{
		if (!string.IsNullOrWhiteSpace(localizedName))
		{
			GetTermSet(termSetId)?.SetName(localizedName, lcid, checkSecurity: false);
		}
	}

	private void RequireInitialized()
	{
		SharedTermStore.RequireInitialized();
	}

	internal void RequireOnline()
	{
		SharedTermStore.RequireOnline();
	}
}
