using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Schema
{
	public const int MaxManagedPropertiesPerSchema = 1000;

	public const int MaxCrawledPropertiesPerManagedProperty = 100;

	public const int MaxManagedPropertiesPerCrawledProperty = 10;

	private IInternalSearchServiceApplication searchApplication;

	private Func<ISchemaDatabase> createDatabase;

	private ISchemaDatabase database;

	private ManagedPropertyCollection managedProperties;

	private CategoryCollection categories;

	private bool includeHiddenProperties;

	private bool schemaSpecificManagedPropertiesOnly;

	private readonly bool skipPropertyAccessControl;

	private Guid tenantId = Guid.Empty;

	private Guid siteCollectionId = Guid.Empty;

	private int ownerSchemaId = -1;

	private int schemaId = -1;

	private readonly SearchObjectOwner owner;

	private int managedPropertiesFirstLevelCount = 1;

	internal static int MaxCharactersInCrawledPropName = 440;

	internal static int MaxCharactersInName = 64;

	internal static int MaxCharactersInSplitString = 63;

	internal static int MaxCharactersInDescription = 2048;

	public IInternalSearchServiceApplication SearchApplication => searchApplication;

	public Guid TenantId => tenantId;

	public Guid SiteCollectionId => siteCollectionId;

	public ManagedPropertyCollection AllManagedProperties
	{
		get
		{
			EnsureManagedPropertiesIsInitialized();
			return managedProperties;
		}
	}

	public int ManagedPropertiesFirstLevelCount
	{
		get
		{
			return managedPropertiesFirstLevelCount;
		}
		set
		{
			managedPropertiesFirstLevelCount = Math.Max(1, value);
		}
	}

	public DateTime LastChangeTime
	{
		get
		{
			SecurityCheck(SearchObjectRight.Read);
			EnsureDatabaseIsInitialized();
			SchemaDatabase.SchemaHighLevelInfo schemaHighLevelInfo = database.GetSchemaHighLevelInfo();
			return new DateTime[7] { schemaHighLevelInfo.lastCatChange, schemaHighLevelInfo.lastCPAddsBenignModified, schemaHighLevelInfo.lastCPDelete, schemaHighLevelInfo.lastForceIndexConfigUpdate, schemaHighLevelInfo.lastGlobalProps, schemaHighLevelInfo.lastManagedProp, schemaHighLevelInfo.lastManagedPropDeleted }.Max();
		}
	}

	public DateTime LastForceIndexConfigUpdateTime
	{
		get
		{
			SecurityCheck(SearchObjectRight.Read);
			EnsureDatabaseIsInitialized();
			return database.GetSchemaHighLevelInfo().lastForceIndexConfigUpdate;
		}
	}

	public CategoryCollection AllCategories
	{
		get
		{
			SecurityCheck(SearchObjectRight.Read);
			EnsureCategoriesIsInitialized();
			return categories;
		}
	}

	internal bool AreManagedPropertiesInitialized => null != managedProperties;

	internal ISchemaDatabase Database
	{
		get
		{
			EnsureDatabaseIsInitialized();
			return database;
		}
	}

	internal bool IncludeHiddenProperties => includeHiddenProperties;

	internal bool SchemaSpecificManagedPropertiesOnly => schemaSpecificManagedPropertiesOnly;

	internal bool IsCentralAdmin => schemaId == 0;

	internal bool IsTenant => tenantId != Guid.Empty;

	internal bool IsSiteCollection => siteCollectionId != Guid.Empty;

	internal bool IsSchemaWithoutModifications => schemaId < 0;

	internal bool IsTenantWithoutModifications
	{
		get
		{
			if (IsTenant)
			{
				if (IsSiteCollection)
				{
					return ownerSchemaId < 0;
				}
				return schemaId < 0;
			}
			return false;
		}
	}

	internal SearchObjectOwner Owner => owner;

	[Obsolete("This constructor is deprecated now.")]
	public Schema(SearchContext searchContext)
	{
		if (searchContext == null)
		{
			throw new ArgumentNullException("searchContext");
		}
		Initialize(searchContext.SearchApplication.CreateSchemaDatabase, searchContext.SearchApplication, includeHiddenProperties: false, schemaSpecificManagedPropertiesOnly: false, Guid.Empty, Guid.Empty);
	}

	public Schema(SearchServiceApplication searchApplication)
		: this(searchApplication, includeHiddenProperties: false)
	{
	}

	internal Schema(ISearchServiceApplicationAccessor searchApplicationAccessor)
		: this(SearchServiceApplication.GetApplication(searchApplicationAccessor.SearchServiceApplicationId))
	{
	}

	public Schema(SearchServiceApplication searchApplication, Guid tenantId, Guid siteCollectionId)
		: this(searchApplication, includeHiddenProperties: false, tenantId, siteCollectionId)
	{
	}

	internal Schema(SearchServiceApplication searchApplication, bool includeHiddenProperties)
		: this(searchApplication, includeHiddenProperties, Guid.Empty, Guid.Empty)
	{
	}

	internal Schema(SearchServiceApplication searchApplication, bool includeHiddenProperties, Guid tenantId, Guid siteCollectionId)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		Initialize(searchApplication.CreateSchemaDatabase, searchApplication, includeHiddenProperties, schemaSpecificManagedPropertiesOnly: false, tenantId, siteCollectionId);
	}

	internal Schema(SearchServiceApplication searchApplication, bool includeHiddenProperties, bool schemaSpecificManagedPropertiesOnly, Guid tenantId, Guid siteCollectionId)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		Initialize(searchApplication.CreateSchemaDatabase, searchApplication, includeHiddenProperties, schemaSpecificManagedPropertiesOnly, tenantId, siteCollectionId);
	}

	internal Schema(Func<ISchemaDatabase> createDatabase, IInternalSearchServiceApplication searchApplication)
		: this(createDatabase, searchApplication, includeHiddenProperties: false)
	{
	}

	internal Schema(Func<ISchemaDatabase> createDatabase, IInternalSearchServiceApplication searchApplication, SearchObjectOwner owner, bool skipPropertyAccessControl)
		: this(createDatabase, searchApplication, includeHiddenproperties: false, owner, skipPropertyAccessControl)
	{
	}

	internal Schema(Func<ISchemaDatabase> createDatabase, IInternalSearchServiceApplication searchApplication, bool includeHiddenproperties, SearchObjectOwner owner, bool skipPropertyAccessControl)
	{
		if (createDatabase == null)
		{
			throw new ArgumentNullException("createDatabase");
		}
		if (searchApplication == null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		this.owner = owner;
		this.skipPropertyAccessControl = skipPropertyAccessControl;
		Initialize(createDatabase, searchApplication, includeHiddenproperties, schemaSpecificManagedPropertiesOnly: false, owner.SPSiteSubscriptionId, owner.SPSiteId);
	}

	internal Schema(Func<ISchemaDatabase> createDatabase, IInternalSearchServiceApplication searchApplication, bool includeHiddenProperties, Guid tenantId, Guid siteCollectionId)
	{
		if (createDatabase == null)
		{
			throw new ArgumentNullException("createDatabase");
		}
		if (searchApplication == null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		Initialize(createDatabase, searchApplication, includeHiddenProperties, schemaSpecificManagedPropertiesOnly: false, tenantId, siteCollectionId);
	}

	internal Schema(Func<ISchemaDatabase> createDatabase, IInternalSearchServiceApplication searchApplication, bool includeHiddenProperties)
		: this(createDatabase, searchApplication, includeHiddenProperties, Guid.Empty, Guid.Empty)
	{
	}

	internal void ResetManagedProperties()
	{
		managedProperties = null;
	}

	public void ForceIndexConfigUpdate()
	{
		SecurityCheck(SearchObjectRight.Manage);
		ForceIndexConfigUpdateInternal();
	}

	internal void ForceIndexConfigUpdateInternal()
	{
		EnsureDatabaseIsInitialized();
		database.ForceIndexConfigUpdate();
	}

	public void Activate()
	{
		SecurityCheck(SearchObjectRight.Manage);
		searchApplication.ActiveTopology.Synchronize();
	}

	public IEnumerable QueryCrawledProperties(string filter, int cMaxProps, Guid lastPropset, string lastPropertyName, bool forwardDirection)
	{
		SecurityCheck(SearchObjectRight.Read);
		EnsureDatabaseIsInitialized();
		return Database.QueryCrawledProperties(this, "%%", filter, cMaxProps, lastPropset, lastPropertyName, forwardDirection);
	}

	[Obsolete("VariantType is no longer supported. Use GetCrawledProperty(Guid, string) instead.")]
	public CrawledProperty GetCrawledProperty(Guid propset, string name, int variantType)
	{
		return GetCrawledProperty(propset, name);
	}

	public CrawledProperty GetCrawledProperty(Guid propset, string name)
	{
		SecurityCheck(SearchObjectRight.Read);
		EnsureDatabaseIsInitialized();
		return Database.GetCrawledProperty(this, propset, name);
	}

	public void DeleteSchema()
	{
		SecurityCheck(SearchObjectRight.Manage);
		EnsureDatabaseIsInitialized();
		Database.DeleteSchema(this);
	}

	internal bool IsSchema(int schemaId)
	{
		return schemaId == this.schemaId;
	}

	internal void SecurityCheck(SearchObjectRight right)
	{
		if (owner == null)
		{
			if (right == SearchObjectRight.Manage)
			{
				UserVerification.ThrowIfNotSearchAdmin(searchApplication);
			}
		}
		else
		{
			SearchObjectAccessChecker.CheckParentFarmRights(searchApplication, owner.Level, right, throwException: true);
		}
	}

	internal int GetSchemaIdForRead()
	{
		if (schemaId < 0)
		{
			if (ownerSchemaId < 0)
			{
				return 0;
			}
			return ownerSchemaId;
		}
		return schemaId;
	}

	internal int GetSchemaIdForWrite()
	{
		if (schemaId < 0)
		{
			CreateSchemaIdInDataBase();
		}
		return schemaId;
	}

	internal HashSet<int> GetChildSchemaIds()
	{
		EnsureDatabaseIsInitialized();
		return database.GetChildSchemaIds(schemaId);
	}

	internal HashSet<Schema> GetChildSchemas()
	{
		HashSet<Schema> hashSet = new HashSet<Schema>();
		HashSet<Guid> childSiteCollectionIds = GetChildSiteCollectionIds();
		foreach (Guid item in childSiteCollectionIds)
		{
			Schema schema = new Schema(createDatabase, searchApplication, includeHiddenProperties: false, tenantId, item);
			if (schema != null)
			{
				hashSet.Add(schema);
			}
		}
		return hashSet;
	}

	internal Dictionary<Guid, Category> GetPropSets()
	{
		EnsureDatabaseIsInitialized();
		return database.GetPropsets(this);
	}

	internal List<Mapping> GetPropertyMappings()
	{
		EnsureDatabaseIsInitialized();
		return Database.GetMappings(schemaId);
	}

	internal List<ManagedPropertyOverride> GetOverrides()
	{
		SecurityCheck(SearchObjectRight.Read);
		EnsureDatabaseIsInitialized();
		return Database.GetOverrides();
	}

	internal List<ManagedPropertyAlias> GetAllAliases()
	{
		SecurityCheck(SearchObjectRight.Read);
		EnsureDatabaseIsInitialized();
		return Database.GetAllAliases(schemaId);
	}

	private static Guid NormalizeDefaultTenantId(Guid tenantId)
	{
		if (tenantId == SearchObjectOwner.DefaultTenantId)
		{
			return Guid.Empty;
		}
		return tenantId;
	}

	private HashSet<Guid> GetChildSiteCollectionIds()
	{
		EnsureDatabaseIsInitialized();
		return database.GetChildSiteCollectionIds(schemaId);
	}

	private void Initialize(Func<ISchemaDatabase> createDatabase, IInternalSearchServiceApplication searchApplication, bool includeHiddenProperties, bool schemaSpecificManagedPropertiesOnly, Guid tenantId, Guid siteCollectionId)
	{
		SearchAdminUtils.ThrowIfConnectorSearchApplication(searchApplication);
		this.searchApplication = searchApplication;
		this.createDatabase = createDatabase;
		this.includeHiddenProperties = includeHiddenProperties;
		this.schemaSpecificManagedPropertiesOnly = schemaSpecificManagedPropertiesOnly;
		this.tenantId = NormalizeDefaultTenantId(tenantId);
		this.siteCollectionId = siteCollectionId;
		EnsureSchemaIdIsLoaded();
	}

	private void EnsureDatabaseIsInitialized()
	{
		if (database == null)
		{
			database = createDatabase();
			if (owner != null && !skipPropertyAccessControl)
			{
				database.EnablePropertyAccessControl();
			}
		}
	}

	private void EnsureCategoriesIsInitialized()
	{
		EnsureDatabaseIsInitialized();
		if (categories == null)
		{
			categories = new CategoryCollection(this);
		}
	}

	private void EnsureManagedPropertiesIsInitialized()
	{
		EnsureDatabaseIsInitialized();
		if (managedProperties == null)
		{
			managedProperties = new ManagedPropertyCollection(this);
		}
	}

	private void EnsureSchemaIdIsLoaded()
	{
		if (schemaId >= 0)
		{
			return;
		}
		if (tenantId == Guid.Empty && siteCollectionId == Guid.Empty)
		{
			schemaId = 0;
			return;
		}
		EnsureDatabaseIsInitialized();
		if (siteCollectionId != Guid.Empty)
		{
			schemaId = database.GetSchemaIdBySiteCollectionId(siteCollectionId, out var tenantSchemaId, out var guid);
			if (tenantId != Guid.Empty)
			{
				ownerSchemaId = database.GetSchemaIdByTenantId(tenantId);
				if (guid != Guid.Empty && tenantId != guid)
				{
					string text = string.Format(StringResourceManager.GetString(LocStringId.TenantForSiteCollectionMismatch_FormatMessage), tenantId, siteCollectionId, guid);
					ULS.SendTraceTag(1049479u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
					throw new TenantSiteCollectionMismatchException(text);
				}
			}
			else
			{
				ownerSchemaId = tenantSchemaId;
				tenantId = guid;
			}
		}
		else
		{
			schemaId = database.GetSchemaIdByTenantId(tenantId);
		}
	}

	internal void CreateSchemaIdInDataBase()
	{
		if (schemaId >= 0)
		{
			return;
		}
		if (siteCollectionId != Guid.Empty)
		{
			if (tenantId != Guid.Empty && ownerSchemaId < 0)
			{
				ownerSchemaId = database.AddTenant(tenantId);
			}
			schemaId = database.AddSiteCollection(siteCollectionId, tenantId);
		}
		else
		{
			if (!(tenantId != Guid.Empty))
			{
				throw new CouldNotModifySchemaException(StringResourceManager.GetString(LocStringId.CannotCreateMasterSchema_Exception));
			}
			schemaId = database.AddTenant(tenantId);
		}
	}

	[Obsolete("VariantType is no longer supported. Use IsMappable(ManagedDataType) instead.")]
	public static bool IsMappable(ManagedDataType managedDataType, int varType)
	{
		return true;
	}
}
