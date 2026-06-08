using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.ServiceModel.Security;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("A8462069-2CD8-467d-9F0F-28884D96A9B9")]
[IisWebServiceApplicationProxyBackupBehavior]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("B7130291-C7B0-4fff-92F3-65A6FA0E3F7C", "1.0.0.0", typeof(MetadataWebServiceProxy))]
internal sealed class MetadataWebServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	internal delegate void CodeToRun(IMetadataWebServiceApplication application);

	private const string IsDefaultKeywordTaxonomyPropertyName = "IsDefaultKeywordTaxonomy";

	private const string IsDefaultSiteCollectionTaxonomyPropertyName = "IsDefaultSiteCollectionTaxonomy";

	private const string IsContentTypePushdownEnabledPropertyName = "IsContentTypePushdownEnabled";

	private const string IsNPContentTypeSyndicationEnabledPropertyName = "IsNPContentTypeSyndicationEnabled";

	private const bool DefaultIsSyndicationErrorReportEnabled = false;

	internal const string ProxyIdQueryString = "appid";

	internal const string SharedApplicationProxyCreateEditLink = "/_admin/ManageMetadataProxy.aspx";

	private const double DefaultOperationTimeoutFactor = 1.0;

	private const int WaitTimeToAcquireSettingsLockInMilliseconds = 20000;

	private const int MinRetryTimeToAcquireSettingsLockInMilliseconds = 5000;

	private const int OfflineTermStoreReattemptIntervalMs = 10000;

	private const string RelativeInstallPath = "WebClients\\Metadata";

	private const string HubTimerJobName = "MetadataHubTimerJob";

	private const int MAX_CHANNEL_CACHE_SIZE = 5;

	internal static Guid DefaultRawPartitionId = SPServiceApplicationUtilities.DefaultPartitionId;

	private Queue<IMetadataWebServiceApplication> channelCache = new Queue<IMetadataWebServiceApplication>();

	private bool settingsInitialized;

	private PartitionSettings serviceApplicationSettings;

	private bool isServiceDataMapEnabled;

	private ReaderWriterLock fetchServiceSettingsLock = new ReaderWriterLock();

	private Stopwatch fetchServiceSettingsLastFailureStopwatch;

	[Persisted]
	private SPServiceLoadBalancer loadBalancer;

	private string currentEndpointConfigurationName;

	private ChannelFactory<IMetadataWebServiceApplication> channelFactory;

	private object channelFactoryLock = new object();

	private Stopwatch lastOfflineTermStoreReattemptStopwatch = Stopwatch.StartNew();

	private static TimeSpan defaultOperationTimeout = TimeSpan.MinValue;

	public override string TypeName => Resources.GetString("ServiceApplicationProxyName");

	public override SPAdministrationLink ManageLink
	{
		get
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected O, but got Unknown
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			SPAdministrationLink result = null;
			try
			{
				if (IsPartitioned && SPContext.Current.Site.SiteSubscription == null)
				{
					result = new SPAdministrationLink(MetadataWebServiceApplication.SharedApplicationManageLink);
				}
				else
				{
					try
					{
						result = new SPAdministrationLink(MetadataWebServiceApplication.SharedApplicationManageLink + "?tsid=" + GetTermStoreId(GetRawPartitionId(SPContext.Current.Site)).ToString());
					}
					catch (InvalidOperationException)
					{
						result = new SPAdministrationLink(MetadataWebServiceApplication.SharedApplicationManageLink);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1651928885u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to create ManageLink for service proxy '{0}'. Exception: {1}", ((SPPersistedObject)this).DisplayName, ex2.ToString());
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
				result = new SPAdministrationLink("/_admin/ManageMetadataProxy.aspx?appid=" + ((SPPersistedObject)this).Id.ToString());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651928886u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to create ManageLink for service proxy '{0}'. Exception: {1}", ((SPPersistedObject)this).DisplayName, ex.ToString());
			}
			return result;
		}
	}

	internal string ServiceApplicationName
	{
		get
		{
			string name = null;
			RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
			{
				name = serviceApplication.GetServiceApplicationName();
			}, "GetServiceApplicationName");
			return name;
		}
	}

	internal bool IsNPContentTypeSyndicationEnabled
	{
		get
		{
			return MetadataWebServiceApplication.GetBoolProperty(((SPPersistedObject)this).Properties, "IsNPContentTypeSyndicationEnabled", defaultValue: false);
		}
		set
		{
			MetadataWebServiceApplication.SetBoolProperty(((SPPersistedObject)this).Properties, "IsNPContentTypeSyndicationEnabled", value);
		}
	}

	internal bool IsContentTypePushdownEnabled
	{
		get
		{
			return MetadataWebServiceApplication.GetBoolProperty(((SPPersistedObject)this).Properties, "IsContentTypePushdownEnabled", defaultValue: true);
		}
		set
		{
			MetadataWebServiceApplication.SetBoolProperty(((SPPersistedObject)this).Properties, "IsContentTypePushdownEnabled", value);
		}
	}

	internal bool IsDefaultKeywordTaxonomy
	{
		get
		{
			return MetadataWebServiceApplication.GetBoolProperty(((SPPersistedObject)this).Properties, "IsDefaultKeywordTaxonomy", defaultValue: false);
		}
		set
		{
			MetadataWebServiceApplication.SetBoolProperty(((SPPersistedObject)this).Properties, "IsDefaultKeywordTaxonomy", value);
		}
	}

	internal bool IsDefaultSiteCollectionTaxonomy
	{
		get
		{
			return MetadataWebServiceApplication.GetBoolProperty(((SPPersistedObject)this).Properties, "IsDefaultSiteCollectionTaxonomy", defaultValue: false);
		}
		set
		{
			MetadataWebServiceApplication.SetBoolProperty(((SPPersistedObject)this).Properties, "IsDefaultSiteCollectionTaxonomy", value);
		}
	}

	internal bool IsPartitioned
	{
		get
		{
			SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)this);
			return partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription;
		}
		set
		{
			SPPartitionOptions partitionOptions = SPPartitionOptions.UniquePartitionPerSubscription;
			if (!value)
			{
				partitionOptions = SPPartitionOptions.UnPartitioned;
			}
			SPServiceApplicationProxyUtilities.SetPartitionOptions((SPServiceApplicationProxy)(object)this, partitionOptions);
		}
	}

	private static string InstallPath => Path.Combine(MetadataWebServiceApplication.GetMOSSInstallPath(), "WebClients\\Metadata");

	public MetadataWebServiceApplicationProxy()
	{
	}

	internal MetadataWebServiceApplicationProxy(string name, MetadataWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		loadBalancer = (SPServiceLoadBalancer)new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
	}

	public override void Provision()
	{
		string name = ((SPPersistedObject)this).Name;
		ULS.SendTraceTag(1633776439u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' provision started.", name);
		loadBalancer.Provision();
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1633776440u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' provision complete.", name);
	}

	public override void Unprovision(bool deleteData)
	{
		string name = ((SPPersistedObject)this).Name;
		ULS.SendTraceTag(1633776441u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' unprovision started.", name);
		loadBalancer.Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1633776688u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' unprovision complete.", name);
	}

	internal bool GetIsServiceApplicationPartitioned()
	{
		bool isPartitioned = false;
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			isPartitioned = serviceApplication.GetIsServiceApplicationPartitioned();
		}, "GetIsServiceApplicationPartitioned");
		return isPartitioned;
	}

	internal bool IsContentTypeSyndicationEnabled(Guid rawPartitionId, out Uri hubUrl)
	{
		bool flag = true;
		hubUrl = null;
		if (rawPartitionId == DefaultRawPartitionId)
		{
			flag = IsNPContentTypeSyndicationEnabled;
		}
		if (flag)
		{
			hubUrl = GetContentTypeSyndicationHub(rawPartitionId);
		}
		return flag;
	}

	internal Uri GetContentTypeSyndicationHub(Guid rawPartitionId)
	{
		Uri result = null;
		PartitionSettings partitionSettings = ReadApplicationSettings(rawPartitionId);
		if (partitionSettings != null)
		{
			result = partitionSettings.hubUri;
		}
		return result;
	}

	internal bool GetIsSyndicationErrorReportEnabled(Guid rawPartitionId)
	{
		PartitionSettings partitionSettings = ReadApplicationSettings(rawPartitionId);
		bool result = false;
		if (partitionSettings != null)
		{
			result = partitionSettings.isSyndicationErrorReportEnabled;
		}
		return result;
	}

	public TaxonomyReplicationParameters GetTaxonomyReplicationParameters(Guid rawPartitionId)
	{
		return ReadApplicationSettings(rawPartitionId)?.taxonomyReplicationParameters;
	}

	internal Guid GetTermStoreId(Guid rawPartitionId)
	{
		PartitionSettings partitionSettings = ReadApplicationSettings(rawPartitionId);
		if (partitionSettings != null)
		{
			return partitionSettings.termStoreId;
		}
		ULS.SendTraceTag(1701198190u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetTermStoreId() was called before a term store ID has been created for service proxy '{0}'", ((SPPersistedObject)this).DisplayName);
		throw new InvalidOperationException();
	}

	internal void DeleteServiceSettings(Guid rawPartitionId)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.DeleteServiceSettings(rawPartitionId);
		}, "DeleteServiceSettings");
	}

	internal string DownloadPackage(Guid rawPartitionId, string localFolder, string packageId, Guid packageType)
	{
		string fileName = Guid.NewGuid().ToString("N") + ".cab";
		string filePath = Path.Combine(localFolder, fileName);
		ULS.SendTraceTag(947531874u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The data will be downloaded to {0}.", filePath);
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			using Stream stream = serviceApplication.DownloadPackage(rawPartitionId, packageId, packageType);
			FileStream fileStream = null;
			bool flag = false;
			try
			{
				fileStream = File.Create(filePath);
				byte[] array = new byte[4096];
				int count;
				while ((count = stream.Read(array, 0, array.Length)) > 0)
				{
					fileStream.Write(array, 0, count);
				}
				flag = fileStream.Length > 0;
			}
			finally
			{
				fileStream?.Close();
			}
			if (!flag)
			{
				ULS.SendTraceTag(947531875u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "The package does not exist on the hub {0}", fileName);
				FileInfo fileInfo = new FileInfo(filePath);
				fileInfo.Delete();
				filePath = null;
			}
		}, "DownloadPackage");
		return filePath;
	}

	internal Stream DownloadPackage(Guid rawPartitionId, string packageId, Guid packageType)
	{
		Stream stream = null;
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			stream = serviceApplication.DownloadPackage(rawPartitionId, packageId, packageType);
		}, "DownloadPackage:Stream");
		return stream;
	}

	internal void PublishPackage(string filePath)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			using FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read);
			using MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[4096];
			int num = 0;
			do
			{
				num = fileStream.Read(array, 0, array.Length);
				if (num > 0)
				{
					memoryStream.Write(array, 0, num);
				}
			}
			while (num > 0);
			serviceApplication.PublishPackage(memoryStream.ToArray());
		}, "PublishPackage");
	}

	internal void UnpublishPackage(Guid rawPartitionId, string packageId, Guid packageType)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.UnpublishPackage(rawPartitionId, packageId, packageType);
		}, "UnpublishPackage");
	}

	internal string GetUpdateInformation(Guid rawPartitionId, DateTime lastUpdateTime, string temporaryFolder)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(temporaryFolder, "temporaryFolder");
		string filePath = Path.Combine(temporaryFolder, "packageinfo.xml");
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			using Stream stream = serviceApplication.GetUpdateInformation(rawPartitionId, lastUpdateTime);
			FileStream fileStream = null;
			try
			{
				fileStream = File.Create(filePath);
				byte[] array = new byte[4096];
				int count;
				while ((count = stream.Read(array, 0, array.Length)) > 0)
				{
					fileStream.Write(array, 0, count);
				}
			}
			finally
			{
				fileStream?.Close();
			}
		}, "GetUpdateInformation");
		return filePath;
	}

	internal Stream GetUpdateInformation(Guid rawPartitionId, DateTime lastUpdateTime)
	{
		Stream stream = null;
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			stream = serviceApplication.GetUpdateInformation(rawPartitionId, lastUpdateTime);
		}, "GetUpdateInformation:Stream");
		return stream;
	}

	internal void UploadStatus(Guid rawPartitionId, string siteUrl, string objectName, SyndicationStatus status, string message)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.UploadStatus(rawPartitionId, siteUrl, objectName, status, message);
		}, "UploadStatus");
	}

	internal void ClearApplicationLog(Guid rawPartitionId, DateTime endTime)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.ClearApplicationLog(rawPartitionId, endTime);
		}, "ClearApplicationLog");
	}

	internal Stream GetApplicationLog(Guid rawPartitionId)
	{
		Stream stream = null;
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			stream = serviceApplication.GetApplicationLog(rawPartitionId);
		}, "GetApplicationLog");
		return stream;
	}

	internal void SetServiceSettings(Guid rawPartitionId, string settingsXml, bool unpublishAllPackages)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.SetServiceSettings(rawPartitionId, settingsXml, unpublishAllPackages);
		}, "SetServiceSettings");
	}

	public void SetSearchNotified(Guid rawPartitionId, bool isSearchNotified)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.SetSearchNotified(rawPartitionId, isSearchNotified);
		}, "SetSearchNotified");
	}

	public void SetTaxonomyReplicationParameters(Guid rawPartitionId, TaxonomyReplicationParameters taxonomyReplicationParameters)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.SetTaxonomyReplicationParameters(rawPartitionId, taxonomyReplicationParameters);
		}, "SetTaxonomyReplicationParameters");
	}

	internal void ExportPartitionData(Guid rawPartitionId, string filePath, bool noCompression)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.ExportPartitionData(rawPartitionId, filePath, noCompression);
		}, "ExportPartitionData", 120.0);
	}

	internal void ImportPartitionData(Guid rawPartitionId, string filePath, bool overwriteExistingData, bool noCompression)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.ImportPartitionData(rawPartitionId, filePath, overwriteExistingData, noCompression);
		}, "ImportPartitionData", 1200.0);
	}

	internal void ImportPartitionDataToDatabase(Guid contentDatabaseId, Guid rawPartitionId, string filePath, bool overwriteExistingData, bool noCompression)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.ImportPartitionDataToDatabase(contentDatabaseId, rawPartitionId, filePath, overwriteExistingData, noCompression);
		}, "ImportPartitionDataToDatabase", 1200.0);
	}

	internal void ClearPartitionData(Guid rawPartitionId)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.ClearPartitionData(rawPartitionId);
		}, "ClearPartitionData", 60.0);
	}

	internal void ClearPartitionDataForDatabase(Guid contentDatabaseId, Guid rawPartitionId)
	{
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.ClearPartitionDataForDatabase(contentDatabaseId, rawPartitionId);
		}, "ClearPartitionData", 60.0);
	}

	internal List<Guid?> GetMappedDatabasesForPartitions(List<Guid> rawPartitionIds)
	{
		CommonUtilities.ConfirmNotNull(rawPartitionIds, "rawPartitionIds");
		List<Guid?> databaseIds = null;
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			databaseIds = serviceApplication.GetMappedDatabasesForPartitions(rawPartitionIds);
		}, "GetMappedDatabasesForPartitions");
		if (databaseIds == null)
		{
			databaseIds = new List<Guid?>(0);
		}
		if (databaseIds.Count != rawPartitionIds.Count)
		{
			ULS.SendTraceTag(6391169u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "MetadataWebServiceApplicationProxy.GetMappedDatabasesForPartitions returned {0} items when expecting {1} items", databaseIds.Count, rawPartitionIds.Count);
			throw new ProtocolException();
		}
		return databaseIds;
	}

	internal Guid GetMappedDatabaseForPartition(Guid rawPartitionId)
	{
		Guid databaseId = Guid.Empty;
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			databaseId = serviceApplication.GetMappedDatabaseForPartition(rawPartitionId);
		}, "GetMappedDatabaseForPartition");
		return databaseId;
	}

	internal List<Guid> GetAllMappedDatabases()
	{
		List<Guid> databaseIds = new List<Guid>();
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			databaseIds = serviceApplication.GetAllMappedDatabases();
		}, "GetAllMappedDatabases");
		return databaseIds;
	}

	internal static MetadataWebServiceApplicationProxy CreateProxy(Uri metadataAppUri, string proxyName, bool isDefaultKeywordTaxonomy, bool isDefaultSiteCollectionTaxonomy, bool isContentTypeSyndicationEnabled, Uri hubUrl, bool isContentTypePushdownEnabled, bool isInDefaultAssociationGroup, bool isPartitioned)
	{
		ULS.SendTraceTag(1633776689u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' create started.", proxyName);
		if (!isPartitioned && isContentTypeSyndicationEnabled && hubUrl == null)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorSyndicationEnabledWithoutHub"));
		}
		SPFarm local = SPFarm.Local;
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebService>();
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = value.CreateProxy(proxyName, metadataAppUri) as MetadataWebServiceApplicationProxy;
		((SPPersistedObject)metadataWebServiceApplicationProxy).Update(true);
		if (isInDefaultAssociationGroup)
		{
			if (!isDefaultKeywordTaxonomy)
			{
				isDefaultKeywordTaxonomy = !GetAreKeywordsEnabledInDefaultGroup();
			}
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)metadataWebServiceApplicationProxy);
			((SPPersistedObject)val).Update();
		}
		((SPPersistedObject)metadataWebServiceApplicationProxy).Provision();
		bool flag = false;
		bool flag2 = true;
		try
		{
			flag = metadataWebServiceApplicationProxy.GetIsServiceApplicationPartitioned();
		}
		catch (Exception ex)
		{
			flag2 = false;
			ULS.SendTraceTag(1651928887u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipping partition check for service application proxy '{0}' because an exception was encountered.  Generally this occurs if the service application is still being created. Exception: {1}", ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, ex.ToString());
		}
		if (flag2 && isPartitioned != flag)
		{
			((SPPersistedObject)metadataWebServiceApplicationProxy).Unprovision();
			((SPPersistedObject)metadataWebServiceApplicationProxy).Delete();
			throw new InvalidOperationException(Resources.GetString("ErrorServicePartitionSettingsMustMatch"));
		}
		metadataWebServiceApplicationProxy.IsPartitioned = isPartitioned;
		metadataWebServiceApplicationProxy.Update(doSetDefaultKeyword: true, isDefaultKeywordTaxonomy, doSetDefaultSiteCollection: true, isDefaultSiteCollectionTaxonomy, doSetContentTypeSyndication: true, isContentTypeSyndicationEnabled, hubUrl, doSetContentTypePushdown: true, isContentTypePushdownEnabled);
		ULS.SendTraceTag(1633776690u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' create complete.", proxyName);
		return metadataWebServiceApplicationProxy;
	}

	private static bool GetAreKeywordsEnabledInDefaultGroup()
	{
		bool result = false;
		SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
		foreach (SPServiceApplicationProxy proxy in val.Proxies)
		{
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = proxy as MetadataWebServiceApplicationProxy;
			if (!((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null))
			{
				continue;
			}
			try
			{
				if (metadataWebServiceApplicationProxy.IsDefaultKeywordTaxonomy)
				{
					result = true;
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680945785u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "GetAreKeywordsEnabledInDefaultGroup: Failed to check term store for proxy '{0}'. Exception: {1}", ((SPPersistedObject)metadataWebServiceApplicationProxy).DisplayName, ex.ToString());
				result = true;
				break;
			}
		}
		return result;
	}

	internal static MetadataWebServiceApplicationProxy Get(Guid proxyId)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(895841128u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Failed to find a local farm");
			return null;
		}
		MetadataWebServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(895841129u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebService proxy is not installed.");
			return null;
		}
		MetadataWebServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<MetadataWebServiceApplicationProxy>(proxyId);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
		{
			ULS.SendTraceTag(895841130u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebService application proxy cannot be found.");
			return null;
		}
		return value2;
	}

	internal static MetadataWebServiceApplicationProxy Get(string proxyName)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(947531876u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Failed to find a local farm");
			return null;
		}
		MetadataWebServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(947531877u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebService proxy is not installed.");
			return null;
		}
		MetadataWebServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<MetadataWebServiceApplicationProxy>(proxyName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
		{
			ULS.SendTraceTag(947531878u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebService application proxy cannot be found.");
			return null;
		}
		return value2;
	}

	internal static MetadataWebServiceApplicationProxy GetProxyByNameOrId(string proxyNameOrId)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(proxyNameOrId, "proxyNameOrId");
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = null;
		try
		{
			Guid proxyId = new Guid(proxyNameOrId);
			return Get(proxyId);
		}
		catch (FormatException)
		{
			return Get(proxyNameOrId);
		}
	}

	internal static List<MetadataWebServiceApplicationProxy> GetProxies()
	{
		List<MetadataWebServiceApplicationProxy> list = new List<MetadataWebServiceApplicationProxy>();
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebService>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				MetadataWebServiceProxy value2 = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebServiceProxy>();
				if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
				{
					foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value2).ApplicationProxies)
					{
						MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = item as MetadataWebServiceApplicationProxy;
						if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null)
						{
							list.Add(metadataWebServiceApplicationProxy);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(1630562167u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to find metadata web service proxy");
				}
			}
			else
			{
				ULS.SendTraceTag(1630562168u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to find the metadata web service");
			}
		}
		else
		{
			ULS.SendTraceTag(1630562169u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Failed to find a local farm");
		}
		return list;
	}

	internal static List<MetadataWebServiceApplicationProxy> GetProxies(SPWebApplication webApplication)
	{
		List<MetadataWebServiceApplicationProxy> proxies = GetProxies();
		SPServiceApplicationProxyGroup serviceApplicationProxyGroup = webApplication.ServiceApplicationProxyGroup;
		List<MetadataWebServiceApplicationProxy> list = new List<MetadataWebServiceApplicationProxy>();
		foreach (MetadataWebServiceApplicationProxy item in proxies)
		{
			if (!serviceApplicationProxyGroup.Contains((SPServiceApplicationProxy)(object)item))
			{
				list.Add(item);
			}
		}
		foreach (MetadataWebServiceApplicationProxy item2 in list)
		{
			proxies.Remove(item2);
		}
		return proxies;
	}

	internal void Update(bool doSetDefaultKeyword, bool isDefaultKeywordTaxonomy, bool doSetDefaultSiteCollection, bool isDefaultSiteCollectionTaxonomy, bool doSetContentTypeSyndication, bool isContentTypeSyndicationEnabled, Uri hubUrl, bool doSetContentTypePushdown, bool isContentTypePushdownEnabled)
	{
		Update(doSetDefaultKeyword, isDefaultKeywordTaxonomy, doSetDefaultSiteCollection, isDefaultSiteCollectionTaxonomy, doSetContentTypeSyndication, isContentTypeSyndicationEnabled, hubUrl, doSetContentTypePushdown, isContentTypePushdownEnabled, doSetInDefaultProxyGroup: false, isInDefaultProxyGroup: false);
	}

	internal void Update(bool doSetDefaultKeyword, bool isDefaultKeywordTaxonomy, bool doSetDefaultSiteCollection, bool isDefaultSiteCollectionTaxonomy, bool doSetContentTypeSyndication, bool isContentTypeSyndicationEnabled, Uri hubUrl, bool doSetContentTypePushdown, bool isContentTypePushdownEnabled, bool doSetInDefaultProxyGroup, bool isInDefaultProxyGroup)
	{
		string name = ((SPPersistedObject)this).Name;
		ULS.SendTraceTag(1633776691u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' property update started.", name);
		if (doSetDefaultKeyword)
		{
			IsDefaultKeywordTaxonomy = isDefaultKeywordTaxonomy;
		}
		if (doSetDefaultSiteCollection)
		{
			IsDefaultSiteCollectionTaxonomy = isDefaultSiteCollectionTaxonomy;
		}
		if (doSetInDefaultProxyGroup)
		{
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			bool flag = val.Contains((SPServiceApplicationProxy)(object)this);
			if (isInDefaultProxyGroup && !flag)
			{
				val.Add((SPServiceApplicationProxy)(object)this);
				((SPPersistedObject)val).Update();
			}
			else if (!isInDefaultProxyGroup && flag)
			{
				val.Remove(((SPPersistedObject)this).Id);
				((SPPersistedObject)val).Update();
			}
		}
		if (doSetContentTypePushdown)
		{
			IsContentTypePushdownEnabled = isContentTypePushdownEnabled;
		}
		if (!IsPartitioned && doSetContentTypeSyndication)
		{
			IsNPContentTypeSyndicationEnabled = isContentTypeSyndicationEnabled;
			if (isContentTypeSyndicationEnabled && hubUrl == null)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorSyndicationEnabledWithoutHub"));
			}
		}
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1633776692u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MetadataWebServiceApplicationProxy '{0}' property update complete.", name);
	}

	internal Guid GetRawPartitionId(SPSite site)
	{
		SPSiteSubscription siteSubscription = null;
		if (site != null)
		{
			siteSubscription = site.SiteSubscription;
		}
		return GetRawPartitionId(siteSubscription);
	}

	internal Guid GetRawPartitionId(TaxonomySessionContext context)
	{
		SPSite siteOrNull = context.SiteOrNull;
		if (siteOrNull != null)
		{
			return GetRawPartitionId(siteOrNull);
		}
		return GetRawPartitionId(SPSiteSubscriptionIdentifier.op_Implicit(context.ServiceContext.SiteSubscriptionId));
	}

	internal Guid GetRawPartitionId(SPSiteSubscription siteSubscription)
	{
		Guid siteSubscriptionId = Guid.Empty;
		if (siteSubscription != null)
		{
			siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(siteSubscription.Id);
		}
		return GetRawPartitionId(siteSubscriptionId);
	}

	internal Guid GetRawPartitionId(Guid siteSubscriptionId)
	{
		return SPServiceApplicationProxyUtilities.GetRawPartitionId((SPServiceApplicationProxy)(object)this, siteSubscriptionId);
	}

	internal bool ShouldReattemptOfflineTermStore()
	{
		lock (lastOfflineTermStoreReattemptStopwatch)
		{
			if (lastOfflineTermStoreReattemptStopwatch.ElapsedMilliseconds < 10000)
			{
				return false;
			}
			lastOfflineTermStoreReattemptStopwatch.Restart();
			return true;
		}
	}

	private void PutChannel(IChannel channel)
	{
		if (channel is IMetadataWebServiceApplication item && channel.State == CommunicationState.Opened && serviceApplicationSettings != null && channelCache.Count < GetServiceApplicationSettings().maxChannelCacheSize)
		{
			lock (channelCache)
			{
				ULS.SendTraceTag(1718563446u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding channel to cache in PutChannel.");
				channelCache.Enqueue(item);
				return;
			}
		}
		if (channel != null)
		{
			try
			{
				channel.Close();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718563447u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Closing channel in PutChannel threw exception '{0}'.", ex.ToString());
			}
		}
	}

	private IMetadataWebServiceApplication GetChannel(Uri address, out bool cachedChannel)
	{
		IMetadataWebServiceApplication metadataWebServiceApplication = null;
		cachedChannel = false;
		EndpointAddress endpointAddress = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (channelFactory == null || endpointConfigurationName != currentEndpointConfigurationName)
		{
			lock (channelFactoryLock)
			{
				if (channelFactory == null || endpointConfigurationName != currentEndpointConfigurationName)
				{
					if (channelFactory != null)
					{
						((IDisposable)channelFactory).Dispose();
					}
					channelFactory = CreateChannelFactory<IMetadataWebServiceApplication>(endpointConfigurationName);
					currentEndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		lock (channelCache)
		{
			while (channelCache.Count > 0)
			{
				metadataWebServiceApplication = channelCache.Dequeue();
				if (metadataWebServiceApplication is IChannel channel)
				{
					if (channel.State == CommunicationState.Opened)
					{
						cachedChannel = true;
						break;
					}
					try
					{
						channel.Close();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1718563448u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Closing channel in GetChannel threw exception '{0}'.", ex.ToString());
					}
					metadataWebServiceApplication = null;
				}
			}
		}
		if (metadataWebServiceApplication == null)
		{
			metadataWebServiceApplication = SPChannelFactoryOperations.CreateChannelAsProcess<IMetadataWebServiceApplication>(channelFactory, endpointAddress);
			if (TimeSpan.MinValue == defaultOperationTimeout)
			{
				defaultOperationTimeout = ((IContextChannel)metadataWebServiceApplication).OperationTimeout;
			}
		}
		return metadataWebServiceApplication;
	}

	private static string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		string text = null;
		if (address.Scheme == Uri.UriSchemeHttp)
		{
			return "http";
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		throw new ArgumentOutOfRangeException("address");
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		string installPath = InstallPath;
		Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(installPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)configurationChannelFactory, (SPServiceAuthenticationMode)0);
		return configurationChannelFactory;
	}

	internal void RunOnChannel(CodeToRun codeToRun, string operationName)
	{
		RunOnChannel(codeToRun, operationName, 1.0);
	}

	internal void RunOnChannel(CodeToRun codeToRun, string operationName, double operationTimeoutFactor)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		uint num = 10000u;
		SPMonitoredScope val = new SPMonitoredScope("Proxy Channel call for Enterprise Metadata Service for operation " + operationName, num, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPReliabilityMonitor reliabilityMonitor = new SPReliabilityMonitor("Metadata backend service request", TaggingUtilities.ReserveTag(5297179u), TaggingUtilities.ReserveTag(5297180u), TaggingUtilities.ReserveTag(5297181u), (SPLogType)0);
			try
			{
				Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
				{
					SPServiceLoadBalancerContext val2 = null;
					int num2 = 0;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					while (true)
					{
						num2 = checked(num2 + 1);
						try
						{
							val2 = loadBalancer.BeginOperation();
							bool cachedChannel = false;
							IChannel channel = (IChannel)GetChannel(val2.EndpointAddress, out cachedChannel);
							TimeSpan operationTimeout = defaultOperationTimeout;
							if (channel != null)
							{
								if (operationTimeoutFactor != 1.0)
								{
									operationTimeout = new TimeSpan(Convert.ToInt64(Math.Ceiling((double)defaultOperationTimeout.Ticks * operationTimeoutFactor)));
								}
								((IContextChannel)channel).OperationTimeout = operationTimeout;
							}
							ULS.SendTraceTag(1647865653u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Opened metadata service channel at '{0}'.", val2.EndpointAddress);
							bool flag = false;
							try
							{
								codeToRun((IMetadataWebServiceApplication)channel);
								flag = true;
								reliabilityMonitor.Success();
								if (num2 == 1)
								{
									ULS.SendTraceTag(5784397u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Success at first attempt.");
								}
								else
								{
									ULS.SendTraceTag(5784398u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Succeeded after {0} attempts", num2);
								}
								PutChannel(channel);
								channel = null;
								break;
							}
							catch (Exception ex)
							{
								if (val2 != null && !cachedChannel)
								{
									val2.Status = (SPServiceLoadBalancerStatus)1;
								}
								bool retryAllowed = cachedChannel && !flag;
								HandleExceptionForRunOnChannel(ex, reliabilityMonitor, retryAllowed);
								long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
								if (num2 >= 10 || elapsedMilliseconds > 15000)
								{
									ULS.SendTraceTag(6113030u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Giving up because there were too many retries; attemptCount={0}, totalMs={1} error={2}", num2, elapsedMilliseconds, ex.ToString());
									reliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6041938u), "Retried reusing a cached channel 10 times for operation: " + operationName);
									throw;
								}
							}
							finally
							{
								if (channel != null && channel.State != CommunicationState.Closed)
								{
									channel.Abort();
								}
							}
						}
						finally
						{
							if (val2 != null)
							{
								val2.EndOperation();
							}
						}
					}
				});
			}
			finally
			{
				if (reliabilityMonitor != null)
				{
					((IDisposable)reliabilityMonitor).Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void HandleExceptionForRunOnChannel(Exception e, SPReliabilityMonitor reliabilityMonitor, bool retryAllowed)
	{
		ULS.SendTraceTag(1667314738u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Exception returned from back end service. {0}", e.ToString());
		if (e.Message.StartsWith("TermStoreEx:", StringComparison.Ordinal))
		{
			reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5297182u), "Metadata backend service request failed in a term store exception: " + e.ToString());
			throw new TermStoreOperationException(e.Message.Substring("TermStoreEx:".Length));
		}
		if (e.Message.StartsWith("TermStoreErrorCodeEx:", StringComparison.Ordinal))
		{
			reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5297183u), "Metadata backend service request failed in a term store exception with error code: " + e.ToString());
			throw new TermStoreOperationException(e.Message.Substring("TermStoreErrorCodeEx:".Length));
		}
		if (e.Message.StartsWith("AccessDeniedEx:", StringComparison.Ordinal))
		{
			reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5297184u), "Metadata backend service request failed in a authorized access exception: " + e.ToString());
			throw new UnauthorizedAccessException(e.Message.Substring("AccessDeniedEx:".Length));
		}
		if (retryAllowed)
		{
			if (typeof(MessageSecurityException).IsInstanceOfType(e))
			{
				ULS.SendTraceTag(6113031u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Retrying because the request failed due to an expired security token for a cached channel.  Error was {0}.", e.ToString());
				return;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyRemoveRetries))
			{
				ULS.SendTraceTag(1718563449u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Encountered an exception reusing a cached channel.  Error was {0}.", e.ToString());
				return;
			}
		}
		reliabilityMonitor.UnexpectedFailure("Metadata backend service request failed in an unknown exception: " + e.ToString());
		throw e;
	}

	internal bool ReadIsServiceDataMapEnabled()
	{
		bool isServiceDataMapEnabled = false;
		try
		{
			RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
			{
				isServiceDataMapEnabled = serviceApplication.GetIsServiceDataMapEnabled();
			}, "GetIsServiceDataMapEnabled");
		}
		catch (ActionNotSupportedException)
		{
			ULS.SendTraceTag(6558620u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Taxonomy Web Service Application does not implement the GetIsServiceDataMapEnabled() method");
			isServiceDataMapEnabled = false;
		}
		return isServiceDataMapEnabled;
	}

	internal PartitionSettings ReadServiceApplicationSettings()
	{
		return ReadApplicationSettings(Guid.Empty);
	}

	internal PartitionSettings ReadApplicationSettings(Guid rawPartitionId)
	{
		PartitionSettings result = null;
		string applicationSettingsXml = "";
		RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			applicationSettingsXml = serviceApplication.GetServiceSettings(rawPartitionId);
		}, "ReadApplicationSettings", 0.33333333);
		if (!string.IsNullOrEmpty(applicationSettingsXml))
		{
			using IDataReader dataReader = new XmlDataReader(applicationSettingsXml);
			result = TaxonomyDatabaseMapper.DeserializeServiceSettings(dataReader);
		}
		return result;
	}

	internal static void EnsureHubTimerJob(SPServiceContext serviceContext)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		List<SPServiceApplicationProxy> list = new List<SPServiceApplicationProxy>(serviceContext.GetProxies(typeof(MetadataWebServiceApplicationProxy)));
		if (list.Count == 0)
		{
			ULS.SendTraceTag(308121u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipping check for the metadata hub timer job because no metadata proxies are active");
			return;
		}
		SPFarm local = SPFarm.Local;
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebService>();
		HubTimerJobDefinition value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)value).JobDefinitions).GetValue<HubTimerJobDefinition>("MetadataHubTimerJob");
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			((SPPersistedObject)value2).Delete();
			ULS.SendTraceTag(308122u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Found and deleted a metadata hub timer job from an older installation.");
		}
		value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<HubTimerJobDefinition>("MetadataHubTimerJob");
		if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
		{
			value2 = new HubTimerJobDefinition("MetadataHubTimerJob", (SPService)(object)local.TimerService);
			SPDailySchedule val = new SPDailySchedule();
			val.BeginHour = 1;
			val.EndHour = 2;
			((SPJobDefinition)value2).Schedule = (SPSchedule)(object)val;
			((SPPersistedObject)value2).Update();
			ULS.SendTraceTag(1714775140u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Created the metadata hub timer job for this farm.");
			return;
		}
		if (!(((SPJobDefinition)value2).Schedule is SPDailySchedule))
		{
			SPDailySchedule val2 = new SPDailySchedule();
			val2.BeginHour = 1;
			val2.EndHour = 2;
			((SPJobDefinition)value2).Schedule = (SPSchedule)(object)val2;
			((SPPersistedObject)value2).Update();
		}
		ULS.SendTraceTag(1714775141u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Verified that the metadata hub timer job already exists for this farm.");
	}

	private PartitionSettings GetServiceApplicationSettings()
	{
		if (!Volatile.Read(ref settingsInitialized))
		{
			FetchServiceSettingsIfNeeded();
		}
		return Volatile.Read(ref serviceApplicationSettings);
	}

	internal bool GetIsServiceDataMapEnabled()
	{
		if (!Volatile.Read(ref settingsInitialized))
		{
			FetchServiceSettingsIfNeeded();
		}
		return Volatile.Read(ref isServiceDataMapEnabled);
	}

	internal int GetCacheCheckIntervalInSeconds()
	{
		PartitionSettings partitionSettings = GetServiceApplicationSettings();
		return partitionSettings.cacheCheckIntervalInSeconds;
	}

	private void FetchServiceSettingsIfNeeded()
	{
		fetchServiceSettingsLock.AcquireWriterLock(20000);
		try
		{
			if (settingsInitialized)
			{
				return;
			}
			if (fetchServiceSettingsLastFailureStopwatch != null && fetchServiceSettingsLastFailureStopwatch.ElapsedMilliseconds < 5000)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorTermStoreNotOnline"));
			}
			try
			{
				ULS.SendTraceTag(6558621u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Fetching the taxonomy service setting for the service application proxy named {0}", ((SPPersistedObject)this).DisplayName);
				isServiceDataMapEnabled = ReadIsServiceDataMapEnabled();
				ULS.SendTraceTag(6558622u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "IsServiceDataMapEnabled is set to {0}.", isServiceDataMapEnabled);
				serviceApplicationSettings = ReadServiceApplicationSettings();
				settingsInitialized = true;
				ULS.SendTraceTag(6558623u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Completed fetching the taxonomy service setting from the service application proxy named {0}", ((SPPersistedObject)this).DisplayName);
			}
			finally
			{
				if (settingsInitialized)
				{
					fetchServiceSettingsLastFailureStopwatch = null;
				}
				else
				{
					fetchServiceSettingsLastFailureStopwatch = new Stopwatch();
					fetchServiceSettingsLastFailureStopwatch.Start();
				}
			}
		}
		finally
		{
			fetchServiceSettingsLock.ReleaseWriterLock();
		}
	}
}
