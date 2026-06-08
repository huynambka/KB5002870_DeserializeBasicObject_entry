using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class TaxonomyDatabaseMapper : TaxonomyDatabaseMapperBase, IMetadataWebServiceApplication, IDataAccessReadWrite, IDataAccessReadOnly
{
	private ReaderWriterLock collationLock = new ReaderWriterLock();

	private TaxonomyDatabaseChangeCache changeCache;

	private Dictionary<int, string> collationMap = new Dictionary<int, string>();

	public TaxonomyDatabaseMapper(ITaxonomyDatabaseMapperContext databaseMapperContext)
		: base(databaseMapperContext)
	{
		changeCache = new TaxonomyDatabaseChangeCache(this);
	}

	internal static PartitionSettings DeserializeServiceSettings(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		PartitionSettings result = null;
		while (dataReader.Read())
		{
			if (dataReader.LocalName.Equals("SS", StringComparison.OrdinalIgnoreCase))
			{
				string s = dataReader.GetString("a62");
				result = PartitionSettings.DeserializeServiceSettings(HttpUtility.HtmlDecode(s));
			}
		}
		return result;
	}

	internal PartitionSettings GetServiceApplicationPartitionSettings()
	{
		using IDataReader dataReader = new XmlDataReader(GetServiceSettingsLocal(Guid.Empty));
		return DeserializeServiceSettings(dataReader);
	}

	internal Uri GetContentTypeSyndicationHubLocal(Guid resolvedPartitionId)
	{
		Uri result = null;
		using (IDataReader dataReader = new XmlDataReader(GetServiceSettingsLocal(resolvedPartitionId)))
		{
			PartitionSettings partitionSettings = DeserializeServiceSettings(dataReader);
			if (partitionSettings != null)
			{
				result = partitionSettings.hubUri;
			}
		}
		return result;
	}

	internal bool GetIsSyndicationErrorReportEnabledLocal(Guid resolvedPartitionId)
	{
		bool result = false;
		using (IDataReader dataReader = new XmlDataReader(GetServiceSettingsLocal(resolvedPartitionId)))
		{
			PartitionSettings partitionSettings = DeserializeServiceSettings(dataReader);
			if (partitionSettings != null)
			{
				result = partitionSettings.isSyndicationErrorReportEnabled;
			}
		}
		return result;
	}

	internal Guid GetTermStoreIdLocal(Guid resolvedPartitionId)
	{
		Guid result = Guid.Empty;
		using (IDataReader dataReader = new XmlDataReader(GetServiceSettingsLocal(resolvedPartitionId)))
		{
			PartitionSettings partitionSettings = DeserializeServiceSettings(dataReader);
			if (partitionSettings != null)
			{
				result = partitionSettings.termStoreId;
			}
			else
			{
				ULS.SendTraceTag(7115473u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy service settings not found. Unable to resolve term store id for partition {0}.", resolvedPartitionId.ToString());
			}
		}
		return result;
	}

	internal PartitionSettings GetPartitionSettingsLocal(Guid resolvedPartitionId)
	{
		PartitionSettings partitionSettings = null;
		using (IDataReader dataReader = new XmlDataReader(GetServiceSettingsLocal(resolvedPartitionId)))
		{
			partitionSettings = DeserializeServiceSettings(dataReader);
			if (partitionSettings == null)
			{
				ULS.SendTraceTag(16876948u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy service settings not found for partition {0}.", resolvedPartitionId);
			}
		}
		return partitionSettings;
	}

	public void DeleteServiceSettings(Guid rawPartitionId)
	{
		ULS.SendTraceTag(1647865398u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.DeleteServiceSettings called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		adapterForPartition.DeleteServiceSettings(guid);
	}

	public void InitiateCacheFlush()
	{
		ULS.SendTraceTag(1667774769u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.InitiateCacheFlush called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)8192);
		InitiateCacheFlushLocal();
	}

	internal void InitiateCacheFlushLocal()
	{
		if (!string.IsNullOrEmpty(base.DatabaseMapperContext.Name))
		{
			ULS.SendTraceTag(1454547u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.InitiateCacheFlushLocal called on '{0}'.", base.DatabaseMapperContext.Name);
		}
		GetAdapterForServiceDatabase().AddChangeLog(CommonUtilities.AllPartitionsId, ChangedItemType.TermStore, ChangedOperationType.Edit);
	}

	internal void AddChangeLogEventForMigratedPartition(Guid contentDatabaseId, Guid partitionId)
	{
		ULS.SendTraceTag(7989384u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.AddChangeLogEventForMigratedPartition called with contentDatabaseId={0}, partitionId={1}, Proxy='{2}'", contentDatabaseId, partitionId, base.DatabaseMapperContext.Name);
		TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
		adapterForDatabase.AddChangeLog(partitionId, ChangedItemType.TermStore, ChangedOperationType.Move);
	}

	public string GetServiceSettings(Guid rawPartitionId)
	{
		ULS.SendTraceTag(1647865399u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.GetServiceSettings called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		if (rawPartitionId == Guid.Empty)
		{
			return GetServiceApplicationSettings();
		}
		return GetServiceSettingsLocal(ResolvePartitionId(rawPartitionId));
	}

	public string GetServiceApplicationSettings()
	{
		ULS.SendTraceTag(1668113205u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.GetServiceSettings called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		return GetServiceSettingsLocal(Guid.Empty);
	}

	public void SetServiceSettings(Guid rawPartitionId, string settingsXml, bool unpublishAllPackages)
	{
		ULS.SendTraceTag(1647865400u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.SetServiceSettings called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		SetServiceSettingsLocal(rawPartitionId, settingsXml, unpublishAllPackages);
	}

	internal void SetServiceSettingsLocal(Guid rawPartitionId, string settingsXml, bool unpublishAllPackages)
	{
		PartitionSettings partitionSettings = PartitionSettings.DeserializeServiceSettings(settingsXml);
		Guid guid = ResolvePartitionId(rawPartitionId);
		Guid guid2 = GetTermStoreIdLocal(guid);
		if (guid2 == Guid.Empty)
		{
			guid2 = Guid.NewGuid();
		}
		string hubUri = string.Empty;
		Uri contentTypeSyndicationHubLocal = GetContentTypeSyndicationHubLocal(guid);
		if (partitionSettings.hubUri != null)
		{
			if (contentTypeSyndicationHubLocal != null)
			{
				if (!SyndicationUtility.IsHubSite(contentTypeSyndicationHubLocal, partitionSettings.hubUri) && unpublishAllPackages)
				{
					UnpublishAllPackages(guid);
				}
				hubUri = partitionSettings.hubUri.ToString();
			}
			else
			{
				hubUri = partitionSettings.hubUri.ToString();
			}
		}
		else if (contentTypeSyndicationHubLocal != null)
		{
			hubUri = contentTypeSyndicationHubLocal.ToString();
		}
		settingsXml = PartitionSettings.GenerateServiceSettingsXml(guid2, hubUri, partitionSettings.isSyndicationErrorReportEnabled, partitionSettings.cacheCheckIntervalInSeconds, partitionSettings.maxChannelCacheSize, partitionSettings.isSearchNotified, partitionSettings.taxonomyReplicationParameters);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		adapterForPartition.SetServiceSettings(guid, HttpUtility.HtmlEncode(settingsXml));
	}

	public void SetSearchNotified(Guid rawPartitionId, bool isSearchNotified)
	{
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		PartitionSettings partitionSettingsLocal = GetPartitionSettingsLocal(rawPartitionId);
		if (partitionSettingsLocal.isSearchNotified != isSearchNotified)
		{
			ULS.SendTraceTag(16876949u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.SetSearchNotified called for '{0}', rawPartitionId={1}.", base.DatabaseMapperContext.Name, rawPartitionId);
			partitionSettingsLocal.isSearchNotified = isSearchNotified;
			string settingsXml = partitionSettingsLocal.GenerateServiceSettingsXml();
			SetServiceSettingsLocal(rawPartitionId, settingsXml, unpublishAllPackages: false);
		}
		else
		{
			ULS.SendTraceTag(16876950u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.SetSearchNotified called for '{0}', rawPartitionId={1} but existing value of isSearchNotified is same as new value = {2}", base.DatabaseMapperContext.Name, rawPartitionId, isSearchNotified);
		}
	}

	public void SetTaxonomyReplicationParameters(Guid rawPartitionId, TaxonomyReplicationParameters taxonomyReplicationParameters)
	{
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		PartitionSettings partitionSettingsLocal = GetPartitionSettingsLocal(rawPartitionId);
		partitionSettingsLocal.taxonomyReplicationParameters = taxonomyReplicationParameters;
		string settingsXml = partitionSettingsLocal.GenerateServiceSettingsXml();
		SetServiceSettingsLocal(rawPartitionId, settingsXml, unpublishAllPackages: false);
	}

	public void SetReadOnlyMode(Guid rawPartitionId, bool isReadOnly)
	{
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		adapterForPartition.SetReadOnlyMode(guid, isReadOnly);
	}

	public string GetReadOnlyMode(Guid rawPartitionId)
	{
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		return adapterForPartition.GetReadOnlyMode(guid);
	}

	public string GetServiceApplicationName()
	{
		ULS.SendTraceTag(1647865401u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.GetServiceApplicationName called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		return base.DatabaseMapperContext.Name;
	}

	public bool GetIsServiceApplicationPartitioned()
	{
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		return base.DatabaseMapperContext.IsPartitioned;
	}

	public bool GetIsServiceDataMapEnabled()
	{
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		return base.DatabaseMapperContext.UseServiceDataMap;
	}

	public void PublishPackage(byte[] packageContent)
	{
		ULS.SendTraceTag(1647865441u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.PublishPackage called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		ReadPackageInformation(packageContent, out var rawPartitionId, out var packageId, out var packageType, out var position);
		Guid guid = ResolvePartitionId(rawPartitionId);
		checked
		{
			byte[] array = new byte[packageContent.Length - position];
			Array.Copy(packageContent, position, array, 0, packageContent.Length - position);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			adapterForPartition.SetPackage(guid, packageId, packageType, isPublished: true, array.Length, array);
		}
	}

	public void UnpublishPackage(Guid rawPartitionId, string packageId, Guid packageType)
	{
		ULS.SendTraceTag(1647865442u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.UnpublishPackage called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		adapterForPartition.SetPackage(guid, packageId, packageType, isPublished: false, 0, null);
	}

	public Stream DownloadPackage(Guid rawPartitionId, string packageId, Guid packageType)
	{
		ULS.SendTraceTag(1647865443u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.DownloadPackage called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		Guid guid = ResolvePartitionId(rawPartitionId);
		CommonValidator.ValidatePackageId(packageId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		byte[] array = adapterForPartition.GetPackage(guid, packageId, packageType);
		if (array == null)
		{
			array = new byte[0];
		}
		return new MemoryStream(array);
	}

	public Stream GetUpdateInformation(Guid rawPartitionId, DateTime lastUpdateTime)
	{
		ULS.SendTraceTag(1647865444u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.GetUpdateInformation called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		MemoryStream memoryStream = adapterForPartition.GetUpdatedPackagesInformation(guid, lastUpdateTime);
		if (memoryStream == null)
		{
			memoryStream = new MemoryStream(new byte[0]);
		}
		return memoryStream;
	}

	public void UploadStatus(Guid rawPartitionId, string siteUrl, string objectName, SyndicationStatus status, string message)
	{
		ULS.SendTraceTag(1647865445u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.UploadStatus called on '{0}'.", base.DatabaseMapperContext.Name);
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
		CommonUtilities.ConfirmNotNullOrEmpty(siteUrl, "siteUrl");
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		adapterForPartition.AddApplicationLogEntry(guid, siteUrl, objectName, status, message);
	}

	public void ClearApplicationLog(Guid rawPartitionId, DateTime endTime)
	{
		SendTraceStart("ClearApplicationLog");
		base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
		Guid guid = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
		adapterForPartition.ClearApplicationLog(guid, endTime);
		SendTraceEnd("ClearApplicationLog");
	}

	public Stream GetApplicationLog(Guid rawPartitionId)
	{
		SendTraceStart("GetApplicationLog");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			string applicationLog = adapterForPartition.GetApplicationLog(guid);
			return new MemoryStream(Encoding.Unicode.GetBytes(applicationLog));
		}
		finally
		{
			SendTraceEnd("GetApplicationLog");
		}
	}

	public void ExportPartitionData(Guid rawPartitionId, string filePath)
	{
		ExportPartitionData(rawPartitionId, filePath, noCompression: false);
	}

	public void ExportPartitionData(Guid rawPartitionId, string folderPath, bool noCompression)
	{
		SendTraceStart("ExportPartitoinData");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			PartitionExportImport.Export(adapterForPartition, guid, folderPath, noCompression);
		}
		finally
		{
			SendTraceEnd("ExportPartitionData");
		}
	}

	public void ImportPartitionData(Guid rawPartitionId, string filePath, bool overwriteExistingData)
	{
		ImportPartitionData(rawPartitionId, filePath, overwriteExistingData, noCompression: false);
	}

	public void ImportPartitionData(Guid rawPartitionId, string path, bool overwriteExistingData, bool noCompression)
	{
		SendTraceStart("ImportPartitionData");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			PartitionExportImport.Import(adapterForPartition, guid, path, overwriteExistingData, noCompression);
		}
		finally
		{
			SendTraceEnd("ImportPartitionData");
		}
	}

	public void ImportPartitionDataToDatabase(Guid contentDatabaseId, Guid rawPartitionId, string path, bool overwriteExistingData, bool noCompression)
	{
		SendTraceStart("ImportPartitionDataToDatabase");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
			Guid partitionId = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			PartitionExportImport.Import(adapterForDatabase, partitionId, path, overwriteExistingData, noCompression);
		}
		finally
		{
			SendTraceEnd("ImportPartitionDataToDatabase");
		}
	}

	public void ClearPartitionData(Guid rawPartitionId)
	{
		SendTraceStart("ClearPartitionData");
		try
		{
			ULS.SendTraceTag(1647865450u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.ClearPartitionData called on '{0}'.", base.DatabaseMapperContext.Name);
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			PartitionExportImport.Clear(adapterForPartition, guid);
		}
		finally
		{
			SendTraceEnd("ClearPartitionData");
		}
	}

	public void ClearPartitionDataForDatabase(Guid contentDatabaseId, Guid rawPartitionId)
	{
		string function = string.Format(CultureInfo.InvariantCulture, "ClearPartitionDataForDatabase({0},{1})", new object[2] { contentDatabaseId, rawPartitionId });
		SendTraceStart(function);
		try
		{
			ULS.SendTraceTag(7377745u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.ClearPartitionDataForDatabase called on '{0}'.", base.DatabaseMapperContext.Name);
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			Guid partitionId = ResolvePartitionId(rawPartitionId);
			PartitionExportImport.Clear(adapterForDatabase, partitionId);
		}
		finally
		{
			SendTraceEnd(function);
		}
	}

	public List<Guid?> GetMappedDatabasesForPartitions(List<Guid> rawPartitionIds)
	{
		SendTraceStart("GetMappedDatabasesForPartitions");
		try
		{
			ULS.SendTraceTag(7115474u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.GetMappedDatabasesForPartitions called on '{0}'.", base.DatabaseMapperContext.Name);
			CommonUtilities.ConfirmNotNull(rawPartitionIds, "rawPartitionIds");
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			List<Guid?> list = new List<Guid?>(rawPartitionIds.Count);
			foreach (Guid rawPartitionId in rawPartitionIds)
			{
				Guid? item = null;
				try
				{
					Guid resolvedPartitionId = ResolvePartitionId(rawPartitionId);
					TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(resolvedPartitionId);
					item = adapterForPartition.ContentDatabaseId;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7115475u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetMappedDatabasesForPartitions failed to map partition {0}: {1}", rawPartitionId, ex.Message);
				}
				list.Add(item);
			}
			return list;
		}
		finally
		{
			SendTraceEnd("GetMappedDatabasesForPartitions");
		}
	}

	public Guid GetMappedDatabaseForPartition(Guid rawPartitionId)
	{
		SendTraceStart("GetMappedDatabaseForPartition");
		try
		{
			ULS.SendTraceTag(7120538u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.GetMappedDatabaseForPartition called on '{0}'.", base.DatabaseMapperContext.Name);
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid resolvedPartitionId = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(resolvedPartitionId);
			return adapterForPartition.ContentDatabaseId;
		}
		finally
		{
			SendTraceEnd("GetMappedDatabaseForPartition");
		}
	}

	public List<Guid> GetAllMappedDatabases()
	{
		SendTraceStart("GetAllMappedDatabases");
		try
		{
			ULS.SendTraceTag(7353434u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceApplication.GetAllMappedDatabases called on '{0}'.", base.DatabaseMapperContext.Name);
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			List<Guid> list = (from db in SPServiceDataMap.GetAllServiceDataDsn((ServiceExtensionType)64, (ServiceExtensionOption)0)
				select ((SPPersistedObject)db).Id).ToList();
			ULS.SendTraceTag(7353435u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.GetAllMappedDatabases found {0} content databases in '{1}'.", list.Count, base.DatabaseMapperContext.Name);
			return list;
		}
		finally
		{
			SendTraceEnd("GetAllMappedDatabases");
		}
	}

	public string GetSessionData(out Guid termStoreId, Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsetName, string orphanedTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		SendTraceStart("GetSessionData");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			bool flag = false;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning))
			{
				PartitionSettings partitionSettingsLocal = GetPartitionSettingsLocal(guid);
				termStoreId = partitionSettingsLocal?.termStoreId ?? Guid.Empty;
				bool flag2 = partitionSettingsLocal?.isSearchNotified ?? false;
				flag = !flag2;
			}
			else
			{
				termStoreId = GetTermStoreIdLocal(guid);
			}
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			string sessionData = adapterForPartition.GetSessionData(guid);
			bool flag3 = false;
			using (IDataReader dataReader = new XmlDataReader(sessionData))
			{
				while (dataReader.Read())
				{
					string localName = dataReader.LocalName;
					if (localName.Equals("L", StringComparison.OrdinalIgnoreCase))
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					try
					{
						InitializePartition(rawPartitionId, lcid, systemGroupName, systemGroupDescription, keywordsTermsetName, keywordsTermsetDescription, orphanedTermsetName, orphanedTermsetDescription, hashtagsTermsetName, hashtagsTermsetDescription);
					}
					catch (TermStoreOperationException ex)
					{
						ULS.SendTraceTag(528664u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to initialize. If this partition has already been initialized, this error is expected. {0}", ex.Message);
						flag = false;
					}
					sessionData = adapterForPartition.GetSessionData(guid);
				}
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning))
			{
				return sessionData.Substring(0, sessionData.IndexOf("</Root>", StringComparison.OrdinalIgnoreCase)) + "<partition new=\"" + flag.ToString(CultureInfo.InvariantCulture) + "\" contentDatabaseId=\"" + adapterForPartition.ContentDatabaseId.ToString() + "\"/></Root>";
			}
			return sessionData.Substring(0, sessionData.IndexOf("</Root>", StringComparison.OrdinalIgnoreCase)) + "<partition new=\"" + (!flag3).ToString(CultureInfo.InvariantCulture) + "\" contentDatabaseId=\"" + adapterForPartition.ContentDatabaseId.ToString() + "\"/></Root>";
		}
		finally
		{
			SendTraceEnd("GetSessionData");
		}
	}

	public string GetSessionData(Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsetName, string orphanedTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		Guid termStoreId;
		return GetSessionData(out termStoreId, rawPartitionId, lcid, systemGroupName, systemGroupDescription, keywordsTermsetName, keywordsTermsetDescription, orphanedTermsetName, orphanedTermsetDescription, hashtagsTermsetName, hashtagsTermsetDescription);
	}

	public string GetGroupByGuid(Guid rawPartitionId, Guid groupGuid)
	{
		SendTraceStart("GetGroupByGuid");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetGroupByGuid(guid, groupGuid);
		}
		finally
		{
			SendTraceEnd("GetGroupByGuid");
		}
	}

	public string GetGroups(Guid rawPartitionId, List<int> groupIds)
	{
		SendTraceStart("GetGroups");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetGroups(guid, groupIds);
		}
		finally
		{
			SendTraceEnd("GetGroups");
		}
	}

	public string GetTerm(Guid rawPartitionId, Guid termGuid, int termSetId)
	{
		SendTraceStart("GetTerm");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetTerm(guid, termGuid, termSetId);
		}
		finally
		{
			SendTraceEnd("GetTerm");
		}
	}

	public string GetTerms(Guid rawPartitionId, ICollection<int> termIds)
	{
		SendTraceStart("GetTerms");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetTerms(guid, termIds);
		}
		finally
		{
			SendTraceEnd("GetTerms");
		}
	}

	public string GetTerms(Guid rawPartitionId, ICollection<Guid> termGuids)
	{
		SendTraceStart("GetTerms");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetTerms(guid, termGuids);
		}
		finally
		{
			SendTraceEnd("GetTerms");
		}
	}

	public string GetTermSets(Guid rawPartitionId, ICollection<Guid> termSetGuids)
	{
		SendTraceStart("GetTermSets");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetTermSets(guid, termSetGuids);
		}
		finally
		{
			SendTraceEnd("GetTermSets");
		}
	}

	public string GetTermSets(Guid rawPartitionId, ICollection<int> termSetIds)
	{
		SendTraceStart("GetTermSets");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetTermSets(guid, termSetIds);
		}
		finally
		{
			SendTraceEnd("GetTermSets");
		}
	}

	public string GetSortedChildTermIds(Guid rawPartitionId, int termSetId, int parentTermId, int locale)
	{
		SendTraceStart("GetSortedChildTermIds");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetSortedChildTermIds(guid, termSetId, parentTermId, locale);
		}
		finally
		{
			SendTraceEnd("GetSortedChildTermIds");
		}
	}

	public string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated, bool limitMembership)
	{
		string function = $"GetTermSetWithAllTerms(rawPartitionId='{rawPartitionId}', termSetId='{termSetGuid}')";
		SendTraceStart(function);
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid;
			TaxonomyDatabaseAdapter taxonomyDatabaseAdapter;
			if (rawPartitionId == Guid.Empty)
			{
				ULS.SendTraceTag(7353436u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Cross-partition boundary request with termSetGuid={0}", termSetGuid);
				guid = Guid.Empty;
				taxonomyDatabaseAdapter = GetAdapterForServiceDatabase();
			}
			else
			{
				guid = ResolvePartitionId(rawPartitionId);
				taxonomyDatabaseAdapter = GetAdapterForPartition(guid);
			}
			return taxonomyDatabaseAdapter.GetTermSetWithAllTerms(guid, termSetGuid, limitMembership);
		}
		finally
		{
			SendTraceEnd(function);
		}
	}

	public string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated)
	{
		return GetTermSetWithAllTerms(rawPartitionId, termSetGuid, includeDeprecated, limitMembership: false);
	}

	public string GetTermSetWithAllTermsForDatabase(Guid contentDatabaseId, Guid termSetGuid, bool includeDeprecated, bool limitMembership)
	{
		string function = $"GetTermSetWithAllTermsForDatabase(contentDatabaseId='{contentDatabaseId}', termSetGuid='{termSetGuid}')";
		SendTraceStart(function);
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid empty = Guid.Empty;
			TaxonomyDatabaseAdapter taxonomyDatabaseAdapter = ((!(contentDatabaseId == Guid.Empty)) ? GetAdapterForDatabase(contentDatabaseId) : GetAdapterForServiceDatabase());
			return taxonomyDatabaseAdapter.GetTermSetWithAllTerms(empty, termSetGuid, limitMembership);
		}
		finally
		{
			SendTraceEnd(function);
		}
	}

	public string GetDescendentTerms(Guid rawPartitionId, int termSetId, int termId)
	{
		SendTraceStart("GetDescendentTerms");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetDescendentTerms(guid, termSetId, termId);
		}
		finally
		{
			SendTraceEnd("GetDescendentTerms");
		}
	}

	public string GetChangesForListSync(DateTime sinceTime, Guid webAppId)
	{
		string empty = string.Empty;
		SendTraceStart("GetChangesForListSync");
		ULS.SendTraceTag(1718969140u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetChangesForListSync called on WebApp {0} with time {1}", webAppId, sinceTime);
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			return base.LegacyDatabaseAdapter.GetChangesForListSync(sinceTime, webAppId);
		}
		finally
		{
			SendTraceEnd("GetChangesForListSync");
		}
	}

	public string GetChangesForListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime, Guid webAppId)
	{
		SendTraceStart("GetChangesForListSyncForDatabase");
		ULS.SendTraceTag(7120539u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetChangesForListSyncForDatabase called for database {0} on WebApp {1} with time {2}", contentDatabaseId, webAppId, sinceTime);
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			return adapterForDatabase.GetChangesForListSync(sinceTime, webAppId);
		}
		finally
		{
			SendTraceEnd("GetChangesForFullListSyncForDatabase");
		}
	}

	public string GetChangesForFullListSync(DateTime sinceTime)
	{
		SendTraceStart("GetChangesForFullListSync");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			return base.LegacyDatabaseAdapter.GetChangesForFullListSync(sinceTime);
		}
		finally
		{
			SendTraceEnd("GetChangesForFullListSync");
		}
	}

	public string GetChangesForFullListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime)
	{
		SendTraceStart("GetChangesForFullListSyncForDatabase");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			return adapterForDatabase.GetChangesForFullListSync(sinceTime);
		}
		finally
		{
			SendTraceEnd("GetChangesForFullListSyncForDatabase");
		}
	}

	public string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType)
	{
		return GetChanges(rawPartitionId, sinceTime, groupId, termSetId, changedItemType, changedOperationType, false);
	}

	public string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate)
	{
		SendTraceStart("GetChanges");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			string text = null;
			Guid? guid = null;
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyMinDbGetChanges);
			TaxonomyDatabaseAdapter taxonomyDatabaseAdapter = null;
			if (rawPartitionId.HasValue)
			{
				guid = ResolvePartitionId(rawPartitionId.Value);
				if (flag && GetIsServiceDataMapEnabled() && guid != MetadataWebServiceApplicationProxy.DefaultRawPartitionId)
				{
					taxonomyDatabaseAdapter = GetAdapterForPartition(guid.Value);
				}
			}
			else if (!enforceUpdate.HasValue || !enforceUpdate.Value)
			{
				text = changeCache.GetCachedChanges(sinceTime, base.LegacyDatabaseAdapter.ContentDatabaseId);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = ((!flag || taxonomyDatabaseAdapter == null) ? base.LegacyDatabaseAdapter.GetChanges(guid, sinceTime, groupId, termSetId, changedItemType, changedOperationType) : taxonomyDatabaseAdapter.GetChanges(guid, sinceTime, groupId, termSetId, changedItemType, changedOperationType));
			}
			return text;
		}
		finally
		{
			SendTraceEnd("GetChanges");
		}
	}

	public string GetChangesOverInterval(Guid rawPartitionId, TimeSpan sinceTimeAgo)
	{
		SendTraceStart("GetChangesOverInterval");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetChangesOverInterval(guid, sinceTimeAgo);
		}
		finally
		{
			SendTraceEnd("GetChangesOverInterval");
		}
	}

	public string GetChangesForDatabase(Guid contentDatabaseId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate)
	{
		SendTraceStart("GetChangesForDatabase");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			string text = null;
			if (!enforceUpdate.HasValue || !enforceUpdate.Value)
			{
				text = changeCache.GetCachedChanges(sinceTime, contentDatabaseId);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = adapterForDatabase.GetChanges(null, sinceTime, groupId, termSetId, changedItemType, changedOperationType);
			}
			return text;
		}
		finally
		{
			SendTraceEnd("GetChangesForDatabase");
		}
	}

	public string GetChangeTime(Guid rawPartitionId, Guid? groupGuid, Guid? termSetGuid)
	{
		SendTraceStart("GetChangeTime");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			if (rawPartitionId == Guid.Empty)
			{
				return base.LegacyDatabaseAdapter.GetChangeTime(Guid.Empty, groupGuid, termSetGuid);
			}
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetChangeTime(guid, groupGuid, termSetGuid);
		}
		finally
		{
			SendTraceEnd("GetChangeTime");
		}
	}

	public string GetChangeTimeForDatabase(Guid contentDatabaseId, Guid? groupGuid, Guid? termSetGuid)
	{
		SendTraceStart("GetChangeTimeForDatabase");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			return adapterForDatabase.GetChangeTime(Guid.Empty, groupGuid, termSetGuid);
		}
		finally
		{
			SendTraceEnd("GetChangeTimeForDatabase");
		}
	}

	public string GetChangedTermSets(DateTime sinceTime, string propertyName, string propertyValue)
	{
		SendTraceStart("GetChangedTermSets");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			return base.LegacyDatabaseAdapter.GetChangedTermSets(sinceTime, propertyName, propertyValue);
		}
		finally
		{
			SendTraceEnd("GetChangedTermSets");
		}
	}

	public string GetChangedTermSetsForDatabase(Guid contentDatabaseId, DateTime sinceTime, string propertyName, string propertyValue)
	{
		SendTraceStart("GetChangedTermSetsForDatabase");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
			return adapterForDatabase.GetChangedTermSets(sinceTime, propertyName, propertyValue);
		}
		finally
		{
			SendTraceEnd("GetChangedTermSetsForDatabase");
		}
	}

	public string SearchTermByLabel(Guid rawPartitionId, int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool isOptimized, bool getAllLocalTermSets, int? siteGroupId)
	{
		SendTraceStart("SearchTermByLabel");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			string collationForLcid = GetCollation(lcid);
			bool flag = string.IsNullOrEmpty(collationForLcid);
			string collationForDefaultLcid = ((lcid == defaultLcid) ? collationForLcid : GetCollation(defaultLcid));
			bool flag2 = lcid != defaultLcid && string.IsNullOrEmpty(collationForDefaultLcid);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			string result = adapterForPartition.SearchTermByLabel(guid, termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath, defaultLcid, isOptimized, getAllLocalTermSets, siteGroupId, ref collationForLcid, ref collationForDefaultLcid);
			if (flag && !string.IsNullOrEmpty(collationForLcid) && lcid.HasValue)
			{
				SetCollation(lcid.Value, collationForLcid);
			}
			if (flag2 && !string.IsNullOrEmpty(collationForDefaultLcid) && defaultLcid.HasValue)
			{
				SetCollation(defaultLcid.Value, collationForDefaultLcid);
			}
			return result;
		}
		finally
		{
			SendTraceEnd("SearchTermByLabel");
		}
	}

	public string SearchTermSetByName(Guid rawPartitionId, string termSetName, int lcid)
	{
		SendTraceStart("SearchTermSetByName");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.SearchTermSetByName(guid, termSetName, lcid);
		}
		finally
		{
			SendTraceEnd("SearchTermSetByName");
		}
	}

	public string SearchTermSetsByProperty(Guid rawPartitionId, int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		SendTraceStart("SearchTermSetsByProperty");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.SearchTermSetsByProperty(guid, groupId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
		}
		finally
		{
			SendTraceEnd("SearchTermSetsByProperty");
		}
	}

	public string SearchAllTermSetsByProperty(string propertyName, string propertyValue, int resultSize, int startId, Guid? partitionId)
	{
		SendTraceEnd("SearchAllTermSetsByProperty");
		try
		{
			return base.LegacyDatabaseAdapter.SearchAllTermSetsByProperty(propertyName, propertyValue, resultSize, startId, partitionId);
		}
		finally
		{
			SendTraceEnd("SearchAllTermSetsByProperty");
		}
	}

	public string GetTermSetsByLabel(Guid rawPartitionId, string[] labels, int? lcid)
	{
		SendTraceStart("GetTermSetsByLabel");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetTermSetsByLabel(guid, labels, lcid);
		}
		finally
		{
			SendTraceEnd("GetTermSetsByLabel");
		}
	}

	public string SearchTermByProperty(Guid rawPartitionId, int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		SendTraceStart("SearchTermByProperty");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.SearchTermByProperty(guid, termSetId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
		}
		finally
		{
			SendTraceEnd("SearchTermByProperty");
		}
	}

	public string GetSitesContainingTerms(Guid rawPartitionId, Dictionary<Guid, List<Guid>> termSetIdMappings)
	{
		SendTraceStart("GetSitesContainingTerms");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			return adapterForPartition.GetSitesContainingTerms(guid, termSetIdMappings);
		}
		finally
		{
			SendTraceEnd("GetSitesContainingTerms");
		}
	}

	public void Write(string data)
	{
		SendTraceStart("Write");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)8192);
			bool isRestrictedWrite = !base.DatabaseMapperContext.DoesUserHavePermissions((SPIisWebServiceApplicationRights)16384);
			Guid rawPartitionId = SqlCommandFactory.ParseRawPartitionId(data);
			Guid resolvedPartitionId = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(resolvedPartitionId);
			adapterForPartition.Write(resolvedPartitionId, data, isRestrictedWrite, base.DatabaseMapperContext);
		}
		finally
		{
			SendTraceEnd("Write");
		}
	}

	public void WriteUsedTerm(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId)
	{
		SendTraceStart("WriteUsedTerm");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			adapterForPartition.WriteUsedTerm(guid, webAppId, contentDatabaseId, siteId, termSetId, termId);
		}
		finally
		{
			SendTraceEnd("WriteUsedTerm");
		}
	}

	public void WriteUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds)
	{
		SendTraceStart("WriteUsedTerms");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			adapterForPartition.WriteUsedTerms(guid, webAppId, contentDatabaseId, siteId, termSetIds, termIds);
		}
		finally
		{
			SendTraceEnd("WriteUsedTerms");
		}
	}

	public void WriteClearUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId)
	{
		SendTraceStart("WriteClearUsedTerms");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)4096);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			adapterForPartition.WriteClearUsedTerms(guid, webAppId, contentDatabaseId, siteId);
		}
		finally
		{
			SendTraceEnd("WriteClearUsedTerms");
		}
	}

	public void RemoveUsedTermSet(Guid rawPartitionId, Guid termSetId)
	{
		SendTraceStart("RemoveUsedTermSet");
		try
		{
			base.DatabaseMapperContext.CheckPermission((SPIisWebServiceApplicationRights)16384);
			Guid guid = ResolvePartitionId(rawPartitionId);
			TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(guid);
			adapterForPartition.RemoveUsedTermSet(guid, termSetId);
		}
		finally
		{
			SendTraceEnd("RemoveUsedTermSet");
		}
	}

	public void CleanUpECMChangeLog()
	{
		ULS.SendTraceTag(5293955u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "CleanUpECMChangeLog called on WebApp");
		if (((SPDatabase)base.DatabaseMapperContext.Database).IsReadOnly)
		{
			ULS.SendTraceTag(5820439u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "CleanUpECMChangeLog called, but the db was read only, so not attempting.");
			return;
		}
		SendTraceStart("CleanupChangeLog");
		try
		{
			ULS.SendTraceTag(5293956u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Begin MetadataWebServiceApplication.CleanUpECMChangeLog called on '{0}'", base.DatabaseMapperContext.Name);
			GetAdapterForServiceDatabase().CleanUpECMChangeLog();
			ULS.SendTraceTag(5293957u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "End MetadataWebServiceApplication.CleanUpECMChangeLog called on '{0}'", base.DatabaseMapperContext.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5293958u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "MetadataWebServiceApplication.CleanUpECMChangeLog failed with Exception: {0}", ex.ToString());
		}
		finally
		{
			SendTraceEnd("CleanupChangeLog");
		}
	}

	public void CleanUpECMChangeLogForDatabase(Guid contentDatabaseId)
	{
		ULS.SendTraceTag(7120543u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "CleanUpECMChangeLogForDatabase called on WebApp");
		TaxonomyDatabaseAdapter adapterForDatabase = GetAdapterForDatabase(contentDatabaseId);
		SendTraceStart("CleanupChangeLogForDatabase");
		try
		{
			ULS.SendTraceTag(7120545u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Begin CleanUpECMChangeLog called on '{0}'", contentDatabaseId);
			adapterForDatabase.CleanUpECMChangeLog();
			ULS.SendTraceTag(7120546u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "End CleanUpECMChangeLog called on '{0}'", contentDatabaseId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7120547u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "CleanUpECMChangeLogForDatabase failed with Exception: {0}", ex.ToString());
		}
		finally
		{
			SendTraceEnd("CleanUpECMChangeLogForDatabase");
		}
	}

	private void InitializePartition(Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordTermsetName, string keywordTermsetDescription, string orphanedTermsetName, string orphanedTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		Guid guid = Guid.NewGuid();
		Guid guid2 = Guid.NewGuid();
		Guid guid3 = Guid.NewGuid();
		StringBuilder stringBuilder = new StringBuilder();
		ULS.SendTraceTag(895841122u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Starting import of default data");
		using (XmlWriter xmlWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("Root");
			xmlWriter.WriteStartElement("Partition");
			xmlWriter.WriteAttributeString("Id", XmlConvert.ToString(rawPartitionId));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("L", null);
			xmlWriter.WriteAttributeString("a59", lcid.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("a58", "True");
			xmlWriter.WriteAttributeString("a0", XmlConvert.ToString(rawPartitionId));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("G", null);
			xmlWriter.WriteAttributeString("a6", "-1");
			xmlWriter.WriteAttributeString("a9", guid.ToString());
			xmlWriter.WriteAttributeString("a12", systemGroupName);
			xmlWriter.WriteAttributeString("a11", systemGroupDescription);
			xmlWriter.WriteAttributeString("a0", XmlConvert.ToString(rawPartitionId));
			xmlWriter.WriteAttributeString("a15", "1");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("TS", null);
			xmlWriter.WriteAttributeString("a6", "-101");
			xmlWriter.WriteAttributeString("a9", guid2.ToString());
			xmlWriter.WriteAttributeString("a12", CommonUtilities.ConvertToTermSetDBName(lcid, keywordTermsetName));
			xmlWriter.WriteAttributeString("a11", keywordTermsetDescription);
			xmlWriter.WriteAttributeString("a16", "True");
			xmlWriter.WriteAttributeString("a15", "1");
			xmlWriter.WriteAttributeString("a14", "");
			xmlWriter.WriteAttributeString("a67", null);
			xmlWriter.WriteAttributeString("a1", "-1");
			xmlWriter.WriteAttributeString("a17", "True");
			xmlWriter.WriteAttributeString("a0", XmlConvert.ToString(rawPartitionId));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("TS", null);
			xmlWriter.WriteAttributeString("a6", "-102");
			xmlWriter.WriteAttributeString("a9", guid3.ToString());
			xmlWriter.WriteAttributeString("a12", CommonUtilities.ConvertToTermSetDBName(lcid, orphanedTermsetName));
			xmlWriter.WriteAttributeString("a11", orphanedTermsetDescription);
			xmlWriter.WriteAttributeString("a16", "False");
			xmlWriter.WriteAttributeString("a15", "2");
			xmlWriter.WriteAttributeString("a14", "");
			xmlWriter.WriteAttributeString("a67", null);
			xmlWriter.WriteAttributeString("a1", "-1");
			xmlWriter.WriteAttributeString("a17", "False");
			xmlWriter.WriteAttributeString("a0", XmlConvert.ToString(rawPartitionId));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("TS", null);
			xmlWriter.WriteAttributeString("a6", "-103");
			xmlWriter.WriteAttributeString("a9", SharedTermStore.HashTagsTermSetId.ToString());
			xmlWriter.WriteAttributeString("a12", CommonUtilities.ConvertToTermSetDBName(lcid, hashtagsTermsetName));
			xmlWriter.WriteAttributeString("a11", hashtagsTermsetDescription);
			xmlWriter.WriteAttributeString("a16", "true");
			xmlWriter.WriteAttributeString("a15", "0");
			xmlWriter.WriteAttributeString("a14", "");
			xmlWriter.WriteAttributeString("a67", null);
			xmlWriter.WriteAttributeString("a1", "-1");
			xmlWriter.WriteAttributeString("a17", "true");
			xmlWriter.WriteAttributeString("a0", XmlConvert.ToString(rawPartitionId));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		Guid resolvedPartitionId = ResolvePartitionId(rawPartitionId);
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(resolvedPartitionId);
		adapterForPartition.Write(resolvedPartitionId, stringBuilder.ToString(), isRestrictedWrite: false, base.DatabaseMapperContext);
		string hubUri = string.Empty;
		Uri contentTypeSyndicationHubLocal = GetContentTypeSyndicationHubLocal(resolvedPartitionId);
		if (contentTypeSyndicationHubLocal != null)
		{
			hubUri = contentTypeSyndicationHubLocal.ToString();
		}
		SetServiceSettingsLocal(rawPartitionId, PartitionSettings.GenerateServiceSettingsXml(hubUri, GetIsSyndicationErrorReportEnabledLocal(resolvedPartitionId), isSearchNotified: false, null), unpublishAllPackages: false);
		ULS.SendTraceTag(895841125u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Completed import of default data");
	}

	internal void DisablePartitionQuota()
	{
		ULS.SendTraceTag(1946712u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "DisablePartitionQuta on service app: '{0}' started.", base.DatabaseMapperContext.Name);
		GetAdapterForServiceDatabase().DisablePartitionQuota();
		ULS.SendTraceTag(1946713u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "DisablePartitionQuta on service app: '{0}' ended.", base.DatabaseMapperContext.Name);
	}

	internal void EnableAndUpdatePartitionQuota(int groupsPerPartition, int termSetsPerPartition, int termsPerPartition, int labelsPerPartition, int propertiesPerPartition)
	{
		ULS.SendTraceTag(1946714u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "EnableAndUpdatePartitionQuota on service app: '{0}' started.", base.DatabaseMapperContext.Name);
		GetAdapterForServiceDatabase().EnableAndUpdatePartitionQuota(groupsPerPartition, termSetsPerPartition, termsPerPartition, labelsPerPartition, propertiesPerPartition);
		ULS.SendTraceTag(1946715u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "EnableAndUpdatePartitionQuota on service app: '{0}' ended.", base.DatabaseMapperContext.Name);
	}

	internal void LogRestore(bool isFullFarm)
	{
		base.LegacyDatabaseAdapter.LogRestore(isFullFarm);
	}

	internal void RefreshLocalData()
	{
		changeCache.ClearLocalCache();
		collationMap.Clear();
	}

	internal static bool ProvisionContentTypeSyndicationHub(Uri hubUri)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(hubUri, "hubUri");
		bool result = false;
		using (new SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				SPSite val = new SPSite(hubUri.ToString());
				try
				{
					if (val.Features[FeatureIds.MetadataHub] == null)
					{
						val.Features.Add(FeatureIds.MetadataHub);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				result = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630562166u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Failed to activate hub feature on the site {0}. {1}", hubUri.ToString(), ex.ToString());
				result = false;
			}
		}
		return result;
	}

	internal string GetServiceSettingsLocal(Guid resolvedPartitionId)
	{
		if (resolvedPartitionId == Guid.Empty)
		{
			TaxonomyDatabaseAdapter adapterForServiceDatabase = GetAdapterForServiceDatabase();
			return adapterForServiceDatabase.GetServiceSettings(Guid.Empty);
		}
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(resolvedPartitionId);
		return adapterForPartition.GetServiceSettings(resolvedPartitionId);
	}

	private Guid ResolvePartitionId(Guid rawPartitionId)
	{
		return base.DatabaseMapperContext.ResolvePartitionId(rawPartitionId);
	}

	private static void ReadPackageInformation(byte[] packageContent, out Guid rawPartitionId, out string packageId, out Guid packageType, out int position)
	{
		position = 0;
		rawPartitionId = GetGuidFromStream(packageContent, ref position);
		byte[] array = new byte[512];
		checked
		{
			int i;
			for (i = 0; i < array.Length && position + i < packageContent.Length && packageContent[position + i] != 32; i++)
			{
			}
			if (i > array.Length || position + i >= packageContent.Length || packageContent[position + i] != 32)
			{
				throw new InvalidDataException(Resources.GetString("ErrorInvalidPackage"));
			}
			Array.Copy(packageContent, position, array, 0, i);
			position += i + 1;
			packageId = Encoding.ASCII.GetString(array, 0, i);
			CommonValidator.ValidatePackageId(packageId);
			packageType = GetGuidFromStream(packageContent, ref position);
		}
	}

	private static Guid GetGuidFromStream(byte[] content, ref int index)
	{
		byte[] array = new byte[16];
		checked
		{
			if (content == null || index + 16 > content.Length)
			{
				throw new InvalidDataException(Resources.GetString("ErrorInvalidPackage"));
			}
			Array.Copy(content, index, array, 0, 16);
			index += 16;
			return new Guid(array);
		}
	}

	private void UnpublishAllPackages(Guid resolvedPartitionId)
	{
		TaxonomyDatabaseAdapter adapterForPartition = GetAdapterForPartition(resolvedPartitionId);
		adapterForPartition.UnpublishAllPackages(resolvedPartitionId);
	}

	private string GetCollation(int? lcid)
	{
		string text = null;
		if (lcid.HasValue)
		{
			int value = lcid.Value;
			collationLock.AcquireReaderLock(-1);
			try
			{
				if (collationMap.ContainsKey(value))
				{
					text = collationMap[value];
				}
			}
			finally
			{
				collationLock.ReleaseLock();
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = null;
		}
		return text;
	}

	private void SetCollation(int lcid, string collation)
	{
		collationLock.AcquireWriterLock(-1);
		try
		{
			collationMap[lcid] = collation;
		}
		finally
		{
			collationLock.ReleaseWriterLock();
		}
	}

	private void SendTraceStart(string function)
	{
		ULS.SendTraceTag(1718969141u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.{0} called on '{1}' starting.", function, base.DatabaseMapperContext.Name);
	}

	private void SendTraceEnd(string function)
	{
		ULS.SendTraceTag(1718969142u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplication.{0} called on '{1}' completed.", function, base.DatabaseMapperContext.Name);
	}
}
