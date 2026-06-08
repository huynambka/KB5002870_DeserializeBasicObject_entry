using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.Web.Constraint;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Taxonomy;

[Guid("E9E9EF85-DFD9-4a5b-8206-48B2352CED9D")]
[MetadataWebServiceApplicationBackupBehavior]
[ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession, ConcurrencyMode = ConcurrencyMode.Multiple, IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
internal sealed class MetadataWebServiceApplication : SPIisWebServiceApplication, IMetadataWebServiceApplication, IDataAccessReadWrite, IDataAccessReadOnly, ITaxonomyDatabaseMapperContext
{
	internal const string IsPartitionedPropertyName = "IsPartitioned";

	internal const string ConfigurationNameHttp = "http";

	internal const string ConfigurationNameHttps = "https";

	internal const string ApplicationIdQueryString = "appid";

	internal const string TermStoreIdQueryString = "tsid";

	internal const string SharedApplicationCreateEditLink = "/_admin/ManageMetadataService.aspx";

	private const string RelativeInstallPath = "WebServices\\Metadata";

	private const string ListName = "MetadataPackages";

	private static readonly Guid DisableTaxonomyDatabaseKillswitch = new Guid("8b421a0c-cbce-4c73-9a87-8316670e9f4c");

	[Persisted]
	private MetadataWebServiceDatabase database;

	[Persisted]
	private bool useServiceDataMap;

	private readonly TaxonomyDatabaseMapper databaseMapper;

	public override string TypeName => Resources.GetString("ServiceApplicationName");

	protected override string InstallPath => Path.Combine(GetMOSSInstallPath(), "WebServices\\Metadata");

	protected override string VirtualPath => "MetadataWebService.svc";

	public override Guid ApplicationClassId => new Guid("B7130291-C7B0-4fff-92F3-65A6FA0E3F7C");

	public override Version ApplicationVersion => new Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);

	public override SPAdministrationLink ManageLink
	{
		get
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			SPAdministrationLink result = null;
			try
			{
				result = ((!IsPartitioned) ? new SPAdministrationLink(SharedApplicationManageLink + "?tsid=" + DatabaseMapper.GetTermStoreIdLocal(SPServiceApplicationUtilities.DefaultPartitionId).ToString()) : new SPAdministrationLink(SharedApplicationManageLink));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651928882u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to create ManageLink for service application '{0}'. Exception: {1}", ((SPPersistedObject)this).DisplayName, ex.ToString());
			}
			return result;
		}
	}

	public override SPAdministrationLink PropertiesLink
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			SPAdministrationLink result = null;
			try
			{
				result = new SPAdministrationLink("/_admin/ManageMetadataService.aspx?appid=" + ((SPPersistedObject)this).Id.ToString());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651928883u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to create PropertiesLink for service application '{0}'. Exception: {1}", ((SPPersistedObject)this).DisplayName, ex.ToString());
			}
			return result;
		}
	}

	internal bool IsPartitioned
	{
		get
		{
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this);
			return partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription;
		}
		set
		{
			SPPartitionOptions partitionOptions = SPPartitionOptions.UniquePartitionPerSubscription;
			if (!value)
			{
				partitionOptions = SPPartitionOptions.UnPartitioned;
			}
			SPServiceApplicationUtilities.SetPartitionOptions((SPServiceApplication)(object)this, partitionOptions);
		}
	}

	internal static bool IsServiceDatabaseEnabled
	{
		get
		{
			if (ServerApplication.IsSPO)
			{
				return SPKillSwitch.IsActivated(DisableTaxonomyDatabaseKillswitch, "9/20/2017", "WEX_TaxonomyServiceDatabaseDisabled");
			}
			return true;
		}
	}

	internal string DatabaseName => ((SPPersistedObject)Database).Name;

	internal string DatabaseServer => ((SPDatabase)Database).ServiceInstance.NormalizedDataSource;

	internal string FailoverServer
	{
		get
		{
			string result = string.Empty;
			if ((SPPersistedObject)(object)((SPDatabase)Database).FailoverServer != (SPPersistedObject)null)
			{
				result = ((SPDatabase)Database).FailoverServer.Address;
			}
			return result;
		}
	}

	internal string SqlAuthenticationUserName => ((SPDatabase)Database).Username;

	internal string SqlAuthenticationPassword => ((SPDatabase)Database).Password;

	internal bool UseWindowsAuthentication => string.IsNullOrEmpty(SqlAuthenticationUserName);

	bool ITaxonomyDatabaseMapperContext.IsPartitioned => IsPartitioned;

	string ITaxonomyDatabaseMapperContext.Name => ((SPPersistedObject)this).Name;

	MetadataWebServiceDatabase ITaxonomyDatabaseMapperContext.Database => Database;

	public bool UseServiceDataMap
	{
		get
		{
			if (!ServerApplication.IsSPO)
			{
				return false;
			}
			return useServiceDataMap;
		}
		set
		{
			if (value && !ServerApplication.IsSPO)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorInvalidOperationForServerConfiguration"));
			}
			useServiceDataMap = value;
		}
	}

	public MetadataWebServiceDatabase Database
	{
		get
		{
			return database;
		}
		private set
		{
			database = value;
			if (!IsServiceDatabaseEnabled && (SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(36753438u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' with DB provision disabled: ServiceDB no longer supported in SPO.", ((SPPersistedObject)this).Name);
			}
		}
	}

	internal TaxonomyDatabaseMapper DatabaseMapper => databaseMapper;

	internal static string SharedApplicationManageLink => CommonUtilities.LayoutsVersionUrl + "termstoremanager.aspx";

	protected override SPNamedIisWebServiceApplicationRights[] AccessRights => (SPNamedIisWebServiceApplicationRights[])(object)new SPNamedIisWebServiceApplicationRights[3]
	{
		MetadataServiceApplicationNamedRights.MetadataRead,
		MetadataServiceApplicationNamedRights.MetadataReadMostly,
		MetadataServiceApplicationNamedRights.MetadataFull
	};

	protected override string DefaultEndpointName => "http";

	public MetadataWebServiceApplication()
	{
		databaseMapper = new TaxonomyDatabaseMapper(this);
	}

	internal MetadataWebServiceApplication(string name, MetadataWebService service, MetadataWebServiceDatabase database, SPIisWebServiceApplicationPool appPool)
		: base(name, (SPIisWebService)(object)service, appPool)
	{
		if (IsServiceDatabaseEnabled)
		{
			CommonUtilities.ConfirmNotNull(database, "database");
			ULS.SendTraceTag(36753431u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision enabled: Successfully confirmed that ServiceDB is not null in constructor.", name);
		}
		this.database = database;
		databaseMapper = new TaxonomyDatabaseMapper(this);
	}

	internal static string GetMOSSInstallPath()
	{
		return Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0").GetValue("InstallPath").ToString();
	}

	public override void Provision()
	{
		string name = ((SPPersistedObject)this).Name;
		ULS.SendTraceTag(1633776178u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' provision started.", name);
		try
		{
			if (IsServiceDatabaseEnabled || (SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				((SPPersistedObject)database).Provision();
			}
			else
			{
				ULS.SendTraceTag(36753432u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}': Database provisioning skipped", name);
			}
			((SPIisWebServiceApplication)this).Provision();
			((SPPersistedObject)this).Update();
			((SPPersistedObject)this).Status = (SPObjectStatus)0;
			((SPPersistedObject)this).Update();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1107538u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Failed to Provision.");
			throw;
		}
		finally
		{
			ULS.SendTraceTag(1633776179u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' provision complete.", name);
		}
	}

	public override void Unprovision(bool deleteData)
	{
		string name = ((SPPersistedObject)this).Name;
		ULS.SendTraceTag(1633776180u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' unprovision started.", name);
		try
		{
			((SPIisWebServiceApplication)this).Unprovision(deleteData);
			if (deleteData && (SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				((SPPersistedObject)database).Unprovision();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1107539u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Failed to Unprovision.");
			throw;
		}
		ULS.SendTraceTag(1633776181u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' unprovision complete.", name);
	}

	public override void Delete()
	{
		string name = ((SPPersistedObject)this).Name;
		ULS.SendTraceTag(1633776182u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' delete started.", name);
		try
		{
			((SPIisWebServiceApplication)this).Delete();
			if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				((SPPersistedObject)database).Delete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1107540u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Failed to Delete.");
			throw;
		}
		ULS.SendTraceTag(1633776183u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' delete complete.", name);
	}

	internal static bool GetBoolProperty(Hashtable hashTable, string propertyName, bool defaultValue)
	{
		bool result = defaultValue;
		if (hashTable.Contains(propertyName))
		{
			result = Convert.ToBoolean(hashTable[propertyName].ToString(), CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static void SetBoolProperty(Hashtable hashTable, string propertyName, bool value)
	{
		if (hashTable.Contains(propertyName))
		{
			hashTable[propertyName] = value;
		}
		else
		{
			hashTable.Add(propertyName, value);
		}
	}

	internal static string GetStringProperty(Hashtable hashTable, string propertyName, string defaultValue)
	{
		string result = defaultValue;
		if (hashTable.Contains(propertyName))
		{
			result = hashTable[propertyName].ToString();
		}
		return result;
	}

	internal static void SetStringProperty(Hashtable hashTable, string propertyName, string value)
	{
		if (hashTable.Contains(propertyName))
		{
			hashTable[propertyName] = value;
		}
		else
		{
			hashTable.Add(propertyName, value);
		}
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void DeleteServiceSettings(Guid rawPartitionId)
	{
		DatabaseMapper.DeleteServiceSettings(rawPartitionId);
	}

	public void InitiateCacheFlush()
	{
		ULS.SendTraceTag(7382103u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication.InitiateCacheFlush is no longer supported.");
		throw new NotSupportedException();
	}

	internal void AddChangeLogEventForCacheFlush()
	{
		DatabaseMapper.InitiateCacheFlushLocal();
	}

	internal void AddChangeLogEventForMovedPartition(Guid contentDatabaseId, Guid partitionId)
	{
		DatabaseMapper.AddChangeLogEventForMigratedPartition(contentDatabaseId, partitionId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetServiceSettings(Guid rawPartitionId)
	{
		return DatabaseMapper.GetServiceSettings(rawPartitionId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetServiceApplicationSettings()
	{
		return DatabaseMapper.GetServiceApplicationSettings();
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void SetServiceSettings(Guid rawPartitionId, string settingsXml, bool unpublishAllPackages)
	{
		DatabaseMapper.SetServiceSettings(rawPartitionId, settingsXml, unpublishAllPackages);
	}

	public string GetServiceApplicationName()
	{
		return DatabaseMapper.GetServiceApplicationName();
	}

	public bool GetIsServiceApplicationPartitioned()
	{
		return DatabaseMapper.GetIsServiceApplicationPartitioned();
	}

	public bool GetIsServiceDataMapEnabled()
	{
		return DatabaseMapper.GetIsServiceDataMapEnabled();
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void PublishPackage(byte[] packageContent)
	{
		DatabaseMapper.PublishPackage(packageContent);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void UnpublishPackage(Guid rawPartitionId, string packageId, Guid packageType)
	{
		DatabaseMapper.UnpublishPackage(rawPartitionId, packageId, packageType);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public Stream DownloadPackage(Guid rawPartitionId, string packageId, Guid packageType)
	{
		return DatabaseMapper.DownloadPackage(rawPartitionId, packageId, packageType);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public Stream GetUpdateInformation(Guid rawPartitionId, DateTime lastUpdateTime)
	{
		return DatabaseMapper.GetUpdateInformation(rawPartitionId, lastUpdateTime);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void UploadStatus(Guid rawPartitionId, string siteUrl, string objectName, SyndicationStatus status, string message)
	{
		DatabaseMapper.UploadStatus(rawPartitionId, siteUrl, objectName, status, message);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ClearApplicationLog(Guid rawPartitionId, DateTime endTime)
	{
		DatabaseMapper.ClearApplicationLog(rawPartitionId, endTime);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public Stream GetApplicationLog(Guid rawPartitionId)
	{
		return DatabaseMapper.GetApplicationLog(rawPartitionId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ExportPartitionData(Guid rawPartitionId, string filePath)
	{
		DatabaseMapper.ExportPartitionData(rawPartitionId, filePath);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ExportPartitionData(Guid rawPartitionId, string folderPath, bool noCompression)
	{
		DatabaseMapper.ExportPartitionData(rawPartitionId, folderPath, noCompression);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ImportPartitionData(Guid rawPartitionId, string filePath, bool overwriteExistingData)
	{
		DatabaseMapper.ImportPartitionData(rawPartitionId, filePath, overwriteExistingData);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ImportPartitionData(Guid rawPartitionId, string path, bool overwriteExistingData, bool noCompression)
	{
		DatabaseMapper.ImportPartitionData(rawPartitionId, path, overwriteExistingData, noCompression);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ImportPartitionDataToDatabase(Guid contentDatabaseId, Guid rawPartitionId, string path, bool overwriteExistingData, bool noCompression)
	{
		DatabaseMapper.ImportPartitionDataToDatabase(contentDatabaseId, rawPartitionId, path, overwriteExistingData, noCompression);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ClearPartitionData(Guid rawPartitionId)
	{
		DatabaseMapper.ClearPartitionData(rawPartitionId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void ClearPartitionDataForDatabase(Guid contentDatabaseId, Guid rawPartitionId)
	{
		DatabaseMapper.ClearPartitionDataForDatabase(contentDatabaseId, rawPartitionId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public List<Guid?> GetMappedDatabasesForPartitions(List<Guid> rawPartitionIds)
	{
		return DatabaseMapper.GetMappedDatabasesForPartitions(rawPartitionIds);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public Guid GetMappedDatabaseForPartition(Guid rawPartitionId)
	{
		return DatabaseMapper.GetMappedDatabaseForPartition(rawPartitionId);
	}

	public List<Guid> GetAllMappedDatabases()
	{
		return DatabaseMapper.GetAllMappedDatabases();
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetSessionData(out Guid termStoreId, Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsetName, string orphanedTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		return DatabaseMapper.GetSessionData(out termStoreId, rawPartitionId, lcid, systemGroupName, systemGroupDescription, keywordsTermsetName, keywordsTermsetDescription, orphanedTermsetName, orphanedTermsetDescription, hashtagsTermsetName, hashtagsTermsetDescription);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetSessionData(Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsetName, string orphanedTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		return DatabaseMapper.GetSessionData(rawPartitionId, lcid, systemGroupName, systemGroupDescription, keywordsTermsetName, keywordsTermsetDescription, orphanedTermsetName, orphanedTermsetDescription, hashtagsTermsetName, hashtagsTermsetDescription);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetGroupByGuid(Guid rawPartitionId, Guid groupGuid)
	{
		return DatabaseMapper.GetGroupByGuid(rawPartitionId, groupGuid);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetGroups(Guid rawPartitionId, List<int> groupIds)
	{
		return DatabaseMapper.GetGroups(rawPartitionId, groupIds);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTerm(Guid rawPartitionId, Guid termGuid, int termSetId)
	{
		return DatabaseMapper.GetTerm(rawPartitionId, termGuid, termSetId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTerms(Guid rawPartitionId, ICollection<int> termIds)
	{
		return DatabaseMapper.GetTerms(rawPartitionId, termIds);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTerms(Guid rawPartitionId, ICollection<Guid> termGuids)
	{
		return DatabaseMapper.GetTerms(rawPartitionId, termGuids);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTermSets(Guid rawPartitionId, ICollection<Guid> termSetGuids)
	{
		return DatabaseMapper.GetTermSets(rawPartitionId, termSetGuids);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTermSets(Guid rawPartitionId, ICollection<int> termSetIds)
	{
		return DatabaseMapper.GetTermSets(rawPartitionId, termSetIds);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetSortedChildTermIds(Guid rawPartitionId, int termSetId, int parentTermId, int locale)
	{
		return DatabaseMapper.GetSortedChildTermIds(rawPartitionId, termSetId, parentTermId, locale);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated, bool limitMembership)
	{
		return DatabaseMapper.GetTermSetWithAllTerms(rawPartitionId, termSetGuid, includeDeprecated, limitMembership);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated)
	{
		return DatabaseMapper.GetTermSetWithAllTerms(rawPartitionId, termSetGuid, includeDeprecated);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTermSetWithAllTermsForDatabase(Guid contentDatabaseId, Guid termSetGuid, bool includeDeprecated, bool limitMembership)
	{
		return DatabaseMapper.GetTermSetWithAllTermsForDatabase(contentDatabaseId, termSetGuid, includeDeprecated, limitMembership);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetDescendentTerms(Guid rawPartitionId, int termSetId, int termId)
	{
		return DatabaseMapper.GetDescendentTerms(rawPartitionId, termSetId, termId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangesForListSync(DateTime sinceTime, Guid webAppId)
	{
		return DatabaseMapper.GetChangesForListSync(sinceTime, webAppId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangesForListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime, Guid webAppId)
	{
		return DatabaseMapper.GetChangesForListSyncForDatabase(contentDatabaseId, sinceTime, webAppId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangesForFullListSync(DateTime sinceTime)
	{
		return DatabaseMapper.GetChangesForFullListSync(sinceTime);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangesForFullListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime)
	{
		return DatabaseMapper.GetChangesForFullListSyncForDatabase(contentDatabaseId, sinceTime);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType)
	{
		return DatabaseMapper.GetChanges(rawPartitionId, sinceTime, groupId, termSetId, changedItemType, changedOperationType);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate)
	{
		return DatabaseMapper.GetChanges(rawPartitionId, sinceTime, groupId, termSetId, changedItemType, changedOperationType, enforceUpdate);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangesOverInterval(Guid rawPartitionId, TimeSpan sinceTimeAgo)
	{
		return DatabaseMapper.GetChangesOverInterval(rawPartitionId, sinceTimeAgo);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangesForDatabase(Guid contentDatabaseId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate)
	{
		return DatabaseMapper.GetChangesForDatabase(contentDatabaseId, sinceTime, groupId, termSetId, changedItemType, changedOperationType, enforceUpdate);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangeTime(Guid rawPartitionId, Guid? groupGuid, Guid? termSetGuid)
	{
		return DatabaseMapper.GetChangeTime(rawPartitionId, groupGuid, termSetGuid);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangeTimeForDatabase(Guid contentDatabaseId, Guid? groupGuid, Guid? termSetGuid)
	{
		return DatabaseMapper.GetChangeTimeForDatabase(contentDatabaseId, groupGuid, termSetGuid);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangedTermSets(DateTime sinceTime, string propertyName, string propertyValue)
	{
		return DatabaseMapper.GetChangedTermSets(sinceTime, propertyName, propertyValue);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetChangedTermSetsForDatabase(Guid contentDatabaseId, DateTime sinceTime, string propertyName, string propertyValue)
	{
		return DatabaseMapper.GetChangedTermSetsForDatabase(contentDatabaseId, sinceTime, propertyName, propertyValue);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string SearchTermByLabel(Guid rawPartitionId, int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool isOptimized, bool getAllLocalTermSets, int? siteGroupId)
	{
		return DatabaseMapper.SearchTermByLabel(rawPartitionId, termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath, defaultLcid, isOptimized, getAllLocalTermSets, siteGroupId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string SearchTermSetByName(Guid rawPartitionId, string termSetName, int lcid)
	{
		return DatabaseMapper.SearchTermSetByName(rawPartitionId, termSetName, lcid);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string SearchTermSetsByProperty(Guid rawPartitionId, int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		return DatabaseMapper.SearchTermSetsByProperty(rawPartitionId, groupId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(Parameter = "partitionId")]
	public string SearchAllTermSetsByProperty(string propertyName, string propertyValue, int resultSize, int startId, Guid? partitionId)
	{
		return DatabaseMapper.SearchAllTermSetsByProperty(propertyName, propertyValue, resultSize, startId, partitionId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetTermSetsByLabel(Guid rawPartitionId, string[] labels, int? lcid)
	{
		return DatabaseMapper.GetTermSetsByLabel(rawPartitionId, labels, lcid);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string SearchTermByProperty(Guid rawPartitionId, int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		return DatabaseMapper.SearchTermByProperty(rawPartitionId, termSetId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public string GetSitesContainingTerms(Guid rawPartitionId, Dictionary<Guid, List<Guid>> termSetIdMappings)
	{
		return DatabaseMapper.GetSitesContainingTerms(rawPartitionId, termSetIdMappings);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void Write(string data)
	{
		DatabaseMapper.Write(data);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void WriteUsedTerm(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId)
	{
		DatabaseMapper.WriteUsedTerm(rawPartitionId, webAppId, contentDatabaseId, siteId, termSetId, termId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void WriteUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds)
	{
		DatabaseMapper.WriteUsedTerms(rawPartitionId, webAppId, contentDatabaseId, siteId, termSetIds, termIds);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void WriteClearUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId)
	{
		DatabaseMapper.WriteClearUsedTerms(rawPartitionId, webAppId, contentDatabaseId, siteId);
	}

	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	[WebServiceConstraint(/*Could not decode attribute arguments.*/)]
	public void RemoveUsedTermSet(Guid rawPartitionId, Guid termSetId)
	{
		DatabaseMapper.RemoveUsedTermSet(rawPartitionId, termSetId);
	}

	public void CleanUpECMChangeLog()
	{
		DatabaseMapper.CleanUpECMChangeLog();
	}

	public void CleanUpECMChangeLogForDatabase(Guid contentDatabaseId)
	{
		DatabaseMapper.CleanUpECMChangeLogForDatabase(contentDatabaseId);
	}

	void ITaxonomyDatabaseMapperContext.CheckPermission(SPIisWebServiceApplicationRights requiredPermissions)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CheckPermission(requiredPermissions);
	}

	bool ITaxonomyDatabaseMapperContext.DoesUserHavePermissions(SPIisWebServiceApplicationRights requiredPermissions)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return DoesUserHavePermissions(requiredPermissions);
	}

	Guid ITaxonomyDatabaseMapperContext.ResolvePartitionId(Guid rawPartitionId)
	{
		return ResolvePartitionId(rawPartitionId);
	}

	internal static MetadataWebServiceApplication Create(string name, MetadataWebService service, SPDatabaseParameters databaseParameters, SPIisWebServiceApplicationPool applicationPool)
	{
		return Create(name, service, databaseParameters, applicationPool, fDeferUpgradeActions: false);
	}

	internal static MetadataWebServiceApplication Create(string name, MetadataWebService service, SPDatabaseParameters databaseParameters, SPIisWebServiceApplicationPool applicationPool, bool fDeferUpgradeActions)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1633776184u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' simple create started.", name);
		CommonUtilities.ConfirmNotNullOrEmpty(name, "name");
		CommonUtilities.ConfirmNotNull(service, "service");
		if (IsServiceDatabaseEnabled)
		{
			CommonUtilities.ConfirmNotNull(databaseParameters, "databaseParameters");
		}
		else
		{
			ULS.SendTraceTag(36753433u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision disabled: Create method skipped null check for databaseParameters.", name);
		}
		if (!IsNameValid(name, out var errorMessage))
		{
			throw new SPException(errorMessage);
		}
		MetadataWebServiceDatabase metadataWebServiceDatabase = null;
		if (IsServiceDatabaseEnabled || databaseParameters != null)
		{
			metadataWebServiceDatabase = MetadataWebServiceDatabase.Create(databaseParameters);
			((SPPersistedUpgradableObject)metadataWebServiceDatabase).ShouldDeferUpgradeActions = fDeferUpgradeActions;
		}
		else
		{
			ULS.SendTraceTag(36753434u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision disabled: Create method skipped creation of MetadataWebServiceDatabase.", name);
		}
		MetadataWebServiceApplication metadataWebServiceApplication = new MetadataWebServiceApplication(name, service, metadataWebServiceDatabase, applicationPool);
		metadataWebServiceApplication.IsPartitioned = false;
		((SPPersistedObject)metadataWebServiceApplication).Update();
		((SPIisWebServiceApplication)metadataWebServiceApplication).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
		((SPIisWebServiceApplication)metadataWebServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2);
		ULS.SendTraceTag(1633776185u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' simple create complete.", name);
		return metadataWebServiceApplication;
	}

	internal static MetadataWebServiceApplication Create(string sharedAppName, string databaseName, string databaseServer, string sqlAuthUserName, string sqlAuthPassword, string failoverServer, SPIisWebServiceApplicationPool applicationPool, string hubUriString, bool isErrorReportEnabled, bool isInDefaultAssociation, bool isPartitioned, int cacheCheckInterval, int maxChannelCache, bool forceProxyCreation)
	{
		return Create(sharedAppName, databaseName, databaseServer, sqlAuthUserName, sqlAuthPassword, failoverServer, applicationPool, hubUriString, isErrorReportEnabled, isInDefaultAssociation, isPartitioned, cacheCheckInterval, maxChannelCache, forceProxyCreation, fDeferUpgradeActions: false);
	}

	internal static MetadataWebServiceApplication Create(string sharedAppName, string databaseName, string databaseServer, string sqlAuthUserName, string sqlAuthPassword, string failoverServer, SPIisWebServiceApplicationPool applicationPool, string hubUriString, bool isErrorReportEnabled, bool isInDefaultAssociation, bool isPartitioned, int cacheCheckInterval, int maxChannelCache, bool forceProxyCreation, bool fDeferUpgradeActions)
	{
		ULS.SendTraceTag(1633776432u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' create started.", sharedAppName);
		if (!isPartitioned && !string.IsNullOrEmpty(hubUriString) && !CommonValidator.IsValidHubUrl(hubUriString))
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidHubUrl", hubUriString), "hubUriString");
		}
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<MetadataWebService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorMetadataServiceNotInstalled"));
		}
		SPDatabaseParameters databaseParameters = null;
		if (IsServiceDatabaseEnabled || !string.IsNullOrEmpty(databaseName))
		{
			databaseParameters = MetadataWebServiceDatabase.CreateDatabaseParameters(databaseName, databaseServer, sharedAppName, sqlAuthUserName, sqlAuthPassword);
		}
		else
		{
			ULS.SendTraceTag(36753435u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision disabled: Create method skipped creation of databaseParameters.", sharedAppName);
		}
		MetadataWebServiceApplication metadataWebServiceApplication = null;
		try
		{
			metadataWebServiceApplication = Create(sharedAppName, value, databaseParameters, applicationPool, fDeferUpgradeActions);
			metadataWebServiceApplication.IsPartitioned = isPartitioned;
			((SPPersistedObject)metadataWebServiceApplication).Update(true);
			metadataWebServiceApplication.Update(sharedAppName, databaseName, databaseServer, doSetAuthenticationMode: true, sqlAuthUserName, sqlAuthPassword, doSetFailoverServer: true, failoverServer, applicationPool, unpublishAllPackages: false, hubUriString, doSetErrorReport: true, isErrorReportEnabled, cacheCheckInterval, maxChannelCache, doProvision: true);
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(1667457848u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "MetadataWebServiceApplication '{0}' create failed. Exception: {1}", sharedAppName, ex.ToString());
				if ((SPPersistedObject)(object)metadataWebServiceApplication != (SPPersistedObject)null)
				{
					((SPServiceApplication)metadataWebServiceApplication).Unprovision(false);
					((SPPersistedObject)metadataWebServiceApplication).Delete();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1667457849u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "MetadataWebServiceApplication attempt to delete incorrectly provisioned service application '{0}' failed . Exception: {1}", sharedAppName, ex2.ToString());
			}
			throw;
		}
		if (forceProxyCreation)
		{
			Uri hubUrl = null;
			bool isContentTypeSyndicationEnabled = false;
			if (!string.IsNullOrEmpty(hubUriString))
			{
				hubUrl = new Uri(hubUriString);
				isContentTypeSyndicationEnabled = true;
			}
			MetadataWebServiceApplicationProxy.CreateProxy(((SPIisWebServiceApplication)metadataWebServiceApplication).Uri, ((SPPersistedObject)metadataWebServiceApplication).Name, isDefaultKeywordTaxonomy: false, isDefaultSiteCollectionTaxonomy: false, isContentTypeSyndicationEnabled, hubUrl, isContentTypePushdownEnabled: true, isInDefaultAssociation, isPartitioned);
		}
		if (!isPartitioned)
		{
			string currentUserName = CommonUtilities.GetCurrentUserName();
			SPAcl<TaxonomyRights> val = new SPAcl<TaxonomyRights>();
			SPAce<TaxonomyRights> val2 = val.Add(currentUserName, TaxonomyRights.ManageTermStore | TaxonomyRights.TermStoreAdministrator, TaxonomyRights.None);
			TaxonomyDatabaseAdapter legacyDatabaseAdapter = metadataWebServiceApplication.DatabaseMapper.LegacyDatabaseAdapter;
			legacyDatabaseAdapter.WritePermission(SPServiceApplicationUtilities.DefaultPartitionId, 0, val2.PrincipalName, val2.DisplayName, val2.GrantRightsMask);
			ULS.SendTraceTag(1718052401u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Added {0} as a term store admin in MetadataWebServiceApplication '{1}'.", currentUserName, sharedAppName);
		}
		ULS.SendTraceTag(1633776433u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' create complete.", sharedAppName);
		return metadataWebServiceApplication;
	}

	internal static bool IsNameValid(string sharedAppName, out string errorMessage)
	{
		bool flag = true;
		errorMessage = string.Empty;
		char[] anyOf = new char[3] { ',', ':', '=' };
		if (sharedAppName.IndexOfAny(anyOf, 0) >= 0)
		{
			flag = false;
			errorMessage = Resources.GetFormattedString("ErrorInvalidCharsInSharedApplicationName");
		}
		if (flag)
		{
			List<MetadataWebServiceApplication> applications = GetApplications();
			foreach (MetadataWebServiceApplication item in applications)
			{
				if (((SPPersistedObject)item).Name.Equals(sharedAppName, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					errorMessage = Resources.GetFormattedString("ErrorDuplicateSharedApplicationName");
					break;
				}
			}
		}
		return flag;
	}

	internal static MetadataWebServiceApplication GetApplicationById(Guid applicationId)
	{
		MetadataWebServiceApplication result = null;
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<MetadataWebService>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<MetadataWebServiceApplication>(applicationId);
		}
		else
		{
			ULS.SendTraceTag(895841126u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Metadata service is not installed.");
		}
		return result;
	}

	internal static MetadataWebServiceApplication GetApplicationByName(string applicationName)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(applicationName, "applicationName");
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<MetadataWebService>();
		MetadataWebServiceApplication result = null;
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<MetadataWebServiceApplication>(applicationName);
		}
		else
		{
			ULS.SendTraceTag(895841127u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Metadata service is not installed.");
		}
		return result;
	}

	internal static MetadataWebServiceApplication GetApplicationByIdOrName(string idOrName)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(idOrName, "idOrName");
		MetadataWebServiceApplication metadataWebServiceApplication = null;
		try
		{
			Guid applicationId = new Guid(idOrName);
			return GetApplicationById(applicationId);
		}
		catch (FormatException)
		{
			return GetApplicationByName(idOrName);
		}
	}

	internal void Update(string sharedAppName, string databaseName, string databaseServer, bool doSetAuthenticationMode, string sqlAuthUserName, string sqlAuthPassword, bool doSetFailoverServer, string failoverServer, SPIisWebServiceApplicationPool applicationPool, bool unpublishAllPackages, string hubUri, bool doSetErrorReport, bool isErrorReportEnabled, int cacheCheckInterval, int maxChannelCache)
	{
		Update(sharedAppName, databaseName, databaseServer, doSetAuthenticationMode, sqlAuthUserName, sqlAuthPassword, doSetFailoverServer, failoverServer, applicationPool, unpublishAllPackages, hubUri, doSetErrorReport, isErrorReportEnabled, cacheCheckInterval, maxChannelCache, doProvision: false);
	}

	private void Update(string sharedAppName, string databaseName, string databaseServer, bool doSetAuthenticationMode, string sqlAuthUserName, string sqlAuthPassword, bool doSetFailoverServer, string failoverServer, SPIisWebServiceApplicationPool applicationPool, bool unpublishAllPackages, string hubUri, bool doSetErrorReport, bool isErrorReportEnabled, int cacheCheckInterval, int maxChannelCache, bool doProvision)
	{
		MetadataWebServiceDatabase oldDatabase = null;
		if (IsServiceDatabaseEnabled || !string.IsNullOrEmpty(databaseName))
		{
			UpdateDatabaseSettings(databaseName, databaseServer, doSetAuthenticationMode, sqlAuthUserName, sqlAuthPassword, doSetFailoverServer, failoverServer, cacheCheckInterval, maxChannelCache, out oldDatabase);
		}
		else
		{
			ULS.SendTraceTag(36753436u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision disabled: Update method skipped updating database settings.", ((SPPersistedObject)this).Name);
		}
		UpdateData(sharedAppName, applicationPool, unpublishAllPackages, hubUri, doSetErrorReport, isErrorReportEnabled, doProvision);
		if (IsServiceDatabaseEnabled)
		{
			if ((SPPersistedObject)(object)oldDatabase != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(2171720u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The old database persisted object {0} is being deleted", ((SPPersistedObject)oldDatabase).Name);
				((SPPersistedObject)oldDatabase).Delete();
			}
		}
		else
		{
			ULS.SendTraceTag(36753437u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision disabled: Update method skipped deletion of the database.", ((SPPersistedObject)this).Name);
		}
	}

	private void UpdateDatabaseSettings(string databaseName, string databaseServer, bool doSetAuthenticationMode, string sqlAuthUserName, string sqlAuthPassword, bool doSetFailoverServer, string failoverServer, int cacheCheckInterval, int maxChannelCache, out MetadataWebServiceDatabase oldDatabase)
	{
		ULS.SendTraceTag(804617u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication database '{0}' settings update started.", databaseName);
		bool flag = false;
		bool flag2 = false;
		oldDatabase = null;
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(databaseName) || !string.IsNullOrEmpty(databaseServer))
		{
			text = (string.IsNullOrEmpty(databaseName) ? DatabaseName : databaseName);
			text2 = (string.IsNullOrEmpty(databaseServer) ? DatabaseServer : databaseServer);
			if (!string.Equals(DatabaseName, text, StringComparison.OrdinalIgnoreCase) || !string.Equals(DatabaseServer, text2, StringComparison.OrdinalIgnoreCase))
			{
				SPDatabaseParameters val = null;
				if (doSetAuthenticationMode)
				{
					val = MetadataWebServiceDatabase.CreateDatabaseParameters(databaseName, databaseServer, ((SPPersistedObject)this).Name, sqlAuthUserName, sqlAuthPassword);
					flag2 = true;
				}
				else
				{
					val = MetadataWebServiceDatabase.CreateDatabaseParameters(databaseName, databaseServer, ((SPPersistedObject)this).Name);
				}
				MetadataWebServiceDatabase metadataWebServiceDatabase = MetadataWebServiceDatabase.Create(val);
				oldDatabase = database;
				database = metadataWebServiceDatabase;
				flag = true;
				DatabaseMapper.RefreshLocalData();
			}
		}
		if (flag)
		{
			SetDatabase(cacheCheckInterval, maxChannelCache);
		}
		bool flag3 = false;
		if (doSetAuthenticationMode && !flag2)
		{
			Database.SetAuthenticationMode(sqlAuthUserName, sqlAuthPassword);
			flag3 = true;
		}
		if (doSetFailoverServer)
		{
			if (failoverServer == null)
			{
				failoverServer = string.Empty;
			}
			if (!string.Equals(FailoverServer, failoverServer, StringComparison.OrdinalIgnoreCase))
			{
				((SPDatabase)Database).AddFailoverServiceInstance(failoverServer);
				flag3 = true;
			}
		}
		if (flag3)
		{
			((SPPersistedObject)Database).Update();
		}
		ULS.SendTraceTag(804618u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication database '{0}' settings update ended.", databaseName);
	}

	private void UpdateData(string sharedAppName, SPIisWebServiceApplicationPool applicationPool, bool unpublishAllPackages, string hubUri, bool doSetErrorReport, bool isErrorReportEnabled, bool doProvision)
	{
		ULS.SendTraceTag(1633776434u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' property update started.", sharedAppName);
		if (!string.IsNullOrEmpty(sharedAppName) && !string.Equals(((SPPersistedObject)this).Name, sharedAppName, StringComparison.Ordinal))
		{
			((SPPersistedObject)this).Name = sharedAppName;
		}
		if ((SPPersistedObject)(object)applicationPool != (SPPersistedObject)null && (SPPersistedObject)(object)applicationPool != (SPPersistedObject)(object)((SPIisWebServiceApplication)this).ApplicationPool)
		{
			((SPIisWebServiceApplication)this).ApplicationPool = applicationPool;
		}
		((SPPersistedObject)this).Update();
		if (doProvision)
		{
			((SPPersistedObject)this).Provision();
		}
		if (!IsPartitioned && (doSetErrorReport || !string.IsNullOrEmpty(hubUri)))
		{
			bool flag = false;
			flag = ((!doSetErrorReport) ? DatabaseMapper.GetIsSyndicationErrorReportEnabledLocal(SPServiceApplicationUtilities.DefaultPartitionId) : isErrorReportEnabled);
			PartitionSettings partitionSettingsLocal = DatabaseMapper.GetPartitionSettingsLocal(SPServiceApplicationUtilities.DefaultPartitionId);
			bool isSearchNotified = false;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning))
			{
				isSearchNotified = partitionSettingsLocal?.isSearchNotified ?? false;
			}
			TaxonomyReplicationParameters taxonomyReplicationParameters = null;
			if (!PartitionSettings.IsTaxonomyReplicationParametersKillSwitchActivated)
			{
				taxonomyReplicationParameters = partitionSettingsLocal?.taxonomyReplicationParameters;
			}
			DatabaseMapper.SetServiceSettingsLocal(SPServiceApplicationUtilities.DefaultPartitionId, PartitionSettings.GenerateServiceSettingsXml(hubUri, flag, isSearchNotified, taxonomyReplicationParameters), unpublishAllPackages);
		}
		ULS.SendTraceTag(1633776435u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' property update complete.", sharedAppName);
	}

	internal void UpdatePermissions(string administratorsList, string fullTermStoreUsersList, string readMostlyTermStoreUsersList, string readOnlyTermStoreUsersList)
	{
		ULS.SendTraceTag(1667458096u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "UpdatePermissions on service app: '{0}' started.", ((SPPersistedObject)this).Name);
		SPIisWebServiceApplicationSecurity accessControl = ((SPIisWebServiceApplication)this).GetAccessControl();
		((SPObjectSecurity)accessControl).PurgeAccessRules();
		SPCentralAdministrationSecurity administrationAccessControl = ((SPServiceApplication)this).GetAdministrationAccessControl();
		((SPObjectSecurity)administrationAccessControl).PurgeAccessRules();
		UpdatePermissions<SPCentralAdministrationRights>((SPAclSecurity<SPCentralAdministrationRights>)(object)administrationAccessControl, administratorsList, (SPCentralAdministrationRights)(-1), ulong.MaxValue);
		UpdatePermissions<SPIisWebServiceApplicationRights>((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)accessControl, fullTermStoreUsersList, (SPIisWebServiceApplicationRights)28672, 28672uL);
		UpdatePermissions<SPIisWebServiceApplicationRights>((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)accessControl, readMostlyTermStoreUsersList, (SPIisWebServiceApplicationRights)12288, 12288uL);
		UpdatePermissions<SPIisWebServiceApplicationRights>((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)accessControl, readOnlyTermStoreUsersList, (SPIisWebServiceApplicationRights)4096, 4096uL);
		((SPIisWebServiceApplication)this).SetAccessControl(accessControl);
		((SPServiceApplication)this).SetAdministrationAccessControl(administrationAccessControl);
		ULS.SendTraceTag(1667458097u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "UpdatePermissions on service app: '{0}' completed successfully.", ((SPPersistedObject)this).Name);
	}

	internal static List<MetadataWebServiceApplication> GetApplications()
	{
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<MetadataWebService>();
		List<MetadataWebServiceApplication> list = new List<MetadataWebServiceApplication>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
			{
				MetadataWebServiceApplication metadataWebServiceApplication = item as MetadataWebServiceApplication;
				if ((SPPersistedObject)(object)metadataWebServiceApplication != (SPPersistedObject)null)
				{
					list.Add(metadataWebServiceApplication);
				}
			}
		}
		return list;
	}

	public void SetSearchNotified(Guid rawPartitionId, bool isSearchNotified)
	{
		DatabaseMapper.SetSearchNotified(rawPartitionId, isSearchNotified);
	}

	public void SetTaxonomyReplicationParameters(Guid rawPartitionId, TaxonomyReplicationParameters taxonomyReplicationParameters)
	{
		DatabaseMapper.SetTaxonomyReplicationParameters(rawPartitionId, taxonomyReplicationParameters);
	}

	public void SetReadOnlyMode(Guid rawPartitionId, bool isReadOnly)
	{
		DatabaseMapper.SetReadOnlyMode(rawPartitionId, isReadOnly);
	}

	public bool GetReadOnlyMode(Guid rawPartitionId)
	{
		return bool.Parse(DatabaseMapper.GetReadOnlyMode(rawPartitionId));
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		ULS.SendTraceTag(1633776436u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' OnProcessIdentityChanged started.  Ensure new SID has permissions.", ((SPPersistedObject)this).Name);
		CommonUtilities.ConfirmNotNull(processSecurityIdentifier, "processSecurityIdentifier");
		string value = processSecurityIdentifier.Translate(typeof(NTAccount)).Value;
		ULS.SendTraceTag(1633776437u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' application pool account to be set: {1}.", ((SPPersistedObject)this).Name, value);
		if (IsServiceDatabaseEnabled)
		{
			database.EnsureApplicationAccess(value);
		}
		else
		{
			ULS.SendTraceTag(36753439u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication '{0}' with DB provision disabled: OnProcessIdentityChanged method skipped EnsureApplicationAccess call to the database", ((SPPersistedObject)this).Name);
		}
		((SPIisWebServiceApplication)this).OnProcessIdentityChanged(processSecurityIdentifier);
		ULS.SendTraceTag(1633776438u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplication '{0}' OnProcessIdentityChanged completed.  New SID has been given permissions.", ((SPPersistedObject)this).Name);
	}

	private void CheckPermission(SPIisWebServiceApplicationRights requiredPermissions)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!DoesUserHavePermissions(requiredPermissions))
		{
			throw new UnauthorizedAccessException("AccessDeniedEx:" + Resources.GetString("ErrorInsufficientPermissions"));
		}
	}

	private bool DoesUserHavePermissions(SPIisWebServiceApplicationRights requiredPermissions)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ((SPIisWebServiceApplication)this).CheckAccess(requiredPermissions);
		if (!flag)
		{
			ULS.SendTraceTag(1718052402u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Permission check failed for WFE web app user: permission check: '{0}' term store: '{1}'.", ((Enum)requiredPermissions).ToString("X"), ((SPPersistedObject)this).Name);
		}
		return flag;
	}

	private void SetDatabase(int cacheCheckInterval, int maxChannelCache)
	{
		((SPPersistedObject)database).Update();
		database.cacheCheckInterval = cacheCheckInterval;
		database.maxChannelCache = maxChannelCache;
		((SPPersistedObject)database).Provision();
		AddChangeLogEventForCacheFlush();
		if ((SPPersistedObject)(object)((SPIisWebServiceApplication)this).ApplicationPool != (SPPersistedObject)null)
		{
			string value = ((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier().Translate(typeof(NTAccount)).Value;
			database.EnsureApplicationAccess(value);
		}
		else
		{
			ULS.SendTraceTag(1651928884u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.SetDatabase() skipped updating database permissions because ApplicationPool was null.");
		}
	}

	private void UpdatePermissions<TRightsEnum>(SPAclSecurity<TRightsEnum> appSecurity, string delimitedUsers, TRightsEnum permissions, ulong permissionsUlong) where TRightsEnum : struct
	{
		string name = ((SPPersistedObject)this).Name;
		if (!string.IsNullOrEmpty(delimitedUsers))
		{
			string[] array = delimitedUsers.Split(',');
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				appSecurity.SetAccessRule(new SPAclAccessRule<TRightsEnum>((IdentityReference)new NTAccount(array[i]), permissions));
				ULS.SendTraceTag(1667458099u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "UpdatePermissions: service app: '{0}' user: '{1}' permission: '{2}'.", name, array[i], permissionsUlong.ToString("X", CultureInfo.InvariantCulture));
			}
		}
	}

	internal Guid ResolvePartitionId(Guid rawPartitionId)
	{
		return SPServiceApplicationUtilities.ResolvePartitionId((SPServiceApplication)(object)this, rawPartitionId);
	}
}
