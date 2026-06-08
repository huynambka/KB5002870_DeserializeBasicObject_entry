using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Hybrid;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class HubSharedContentTypeManager
{
	private TaxonomySession session;

	private SPWeb hubWeb;

	private SPSite hubSite;

	private Dictionary<SPContentTypeId, DateTime> sharedContentTypeIdList;

	private List<MetadataWebServiceApplicationProxy> relevantProxyList;

	private string temporaryLocation;

	private SPList packageList;

	private List<MetadataWebServiceApplicationProxy> RelevantProxyList
	{
		get
		{
			if (relevantProxyList == null)
			{
				relevantProxyList = new List<MetadataWebServiceApplicationProxy>();
				SPWebApplication webApplication = HubSite.WebApplication;
				foreach (SPServiceApplicationProxy proxy in webApplication.ServiceApplicationProxyGroup.Proxies)
				{
					MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = proxy as MetadataWebServiceApplicationProxy;
					if (IsRelevantProxy(metadataWebServiceApplicationProxy))
					{
						relevantProxyList.Add(metadataWebServiceApplicationProxy);
					}
				}
				if (relevantProxyList.Count == 0)
				{
					ULS.SendTraceTag(1647406961u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "No proxy associated with the site {0} recognizes the site as a hub site", hubWeb.Url);
				}
			}
			return relevantProxyList;
		}
	}

	private Dictionary<SPContentTypeId, DateTime> SharedContentTypeIdList
	{
		get
		{
			if (sharedContentTypeIdList == null)
			{
				sharedContentTypeIdList = GetSharedContentTypeIds();
			}
			return sharedContentTypeIdList;
		}
	}

	private string TemporaryLocation
	{
		get
		{
			if (string.IsNullOrEmpty(temporaryLocation))
			{
				temporaryLocation = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
			}
			return temporaryLocation;
		}
	}

	private SPList PackageList
	{
		get
		{
			if (packageList == null)
			{
				packageList = HubConstants.GetPackageList(hubWeb);
			}
			return packageList;
		}
	}

	private SPSite HubSite => hubSite;

	internal HubSharedContentTypeManager(SPWeb rootWeb)
	{
		ULS.ShipAssertTag(947482932u, ULSCat.msoulscat_OSRV_Taxonomy, rootWeb != null);
		hubWeb = rootWeb;
		hubSite = rootWeb.Site;
		session = new TaxonomySession(hubSite);
	}

	public ContentTypeReplicationStatus Replicate(TermStore localTermStore, ref TaxonomyReplicationParameters replicationParameters, bool fullReplication, string graphApiEndPoint = null)
	{
		ContentTypeReplicationStatus contentTypeReplicationStatus = ContentTypeReplicationStatus.Successful;
		CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
		TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore(new Uri(replicationParameters.RemoteHubUrl), "ContentTypeReplication");
		CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
		TaxonomyUserPrincipalNameMapper userPrincipalNameMapper = new TaxonomyUserPrincipalNameMapper(new Uri(localTermStore.Session.Context.UrlOrEmpty), null, null, graphApiEndPoint);
		try
		{
			SyndicationResult result = new SyndicationResult();
			DateTime lastUpdateTimeUtc = (fullReplication ? DateTime.MinValue.ToUniversalTime() : replicationParameters.ContentTypeLastUpdateTimeUtc);
			Dictionary<string, string> dictionary = replicationParameters.ReplicatedPackagesIdAndMd5.Select((string package) => package.Split(TaxonomyReplicationParameters.PackageMd5Separator, StringSplitOptions.RemoveEmptyEntries)).ToDictionary((string[] package) => package[0], (string[] package) => (package.Length <= 1) ? string.Empty : package[1]);
			ClientResult<Stream> packageInfostream = null;
			CommonUtilities.RunCsomQueryWithRetries(delegate
			{
				packageInfostream = remoteTermStore.GetPackagesUpdateInformation(lastUpdateTimeUtc);
				((ClientObject)remoteTermStore).Context.ExecuteQuery();
			}, 3);
			CommonUtilities.ConfirmNotNull(packageInfostream, "packageInfostream");
			CommonUtilities.ConfirmNotNull(packageInfostream.Value, "packageInfostream.Value");
			List<PackageInfo> list = new List<PackageInfo>();
			EnsureTemporaryFolder();
			string text = Path.Combine(TemporaryLocation, "packageinfo.xml");
			using (FileStream destination = new FileStream(text, FileMode.Create))
			{
				packageInfostream.Value.CopyTo(destination);
			}
			DateTime dateTime = Subscriber.ReadInfoFile(session.DefaultSiteCollectionTermStore.SharedServiceProxy, result, text, list);
			ULS.SendTraceTag(21607936u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "[XGeo Content Type] Start replicating Content Types, temporary folder: {0}, last replicate time: {1:u}, pacakge count: {2}", TemporaryLocation, lastUpdateTimeUtc, list.Count);
			TaxonomyUserEngagement.WriteLog("SharePointContentType_ReplicationUpdatedPackages", new Dictionary<string, object> { { "count", list.Count } });
			foreach (PackageInfo item in list)
			{
				contentTypeReplicationStatus |= ReplicateContentType(remoteTermStore, localTermStore, item, dictionary, replicationParameters.IsReplicateAllPackages, userPrincipalNameMapper);
			}
			ULS.SendTraceTag(21607939u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "[XGeo Content Type] Finished replicating Content Types, new timestamp: {0:u}", dateTime);
			replicationParameters.ContentTypeLastUpdateTimeUtc = dateTime;
			replicationParameters.ReplicatedPackagesIdAndMd5 = dictionary.Select((KeyValuePair<string, string> packageMd5) => packageMd5.Key + TaxonomyReplicationParameters.PackageMd5Separator[0] + packageMd5.Value).ToArray();
			return contentTypeReplicationStatus;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21607940u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "[XGeo Content Type] Replication failed");
			throw;
		}
		finally
		{
			CleanUpTemporaryFolder();
		}
	}

	internal void ProcessContentTypeChange(SPChangeContentType contentTypeChange)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (contentTypeChange != null && IsSharedContentType(contentTypeChange.Id) && (int)((SPChange)contentTypeChange).ChangeType == 3)
		{
			UnpublishContentType(contentTypeChange.Id, null);
		}
	}

	internal bool IsSharedContentType(SPContentTypeId contentTypeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SharedContentTypeIdList.ContainsKey(contentTypeId);
	}

	internal DateTime GetLastPublishedDate(SPContentTypeId contentTypeId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		DateTime result = DateTime.MinValue;
		if (SharedContentTypeIdList.ContainsKey(contentTypeId))
		{
			result = SharedContentTypeIdList[contentTypeId];
		}
		return result;
	}

	internal Dictionary<MetadataWebServiceApplicationProxy, bool> PublishContentTypes(List<SPContentType> contentTypeList)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		PublishingContext publishingContext = new PublishingContext();
		if (contentTypeList.Count == 0)
		{
			return publishingContext.Result;
		}
		SPContentType val = contentTypeList[0];
		try
		{
			EnsureTemporaryFolder();
			foreach (MetadataWebServiceApplicationProxy relevantProxy in RelevantProxyList)
			{
				TermStore termStore = session.GetTermStore(relevantProxy);
				if (termStore == null)
				{
					HubTimerJobDefinition.AddLogItem(hubWeb, ((SPPersistedObject)relevantProxy).Name, Guid.Empty, string.Empty, "", val.Name, null, SyndicationUtility.GetReadableStatus(SyndicationStatus.Publishing), Resources.GetString("ErrorTermStoreNotFound"), DateTime.Now.ToLocalTime());
					ULS.SendTraceTag(1647406947u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Metadata web service application proxy {0} is not in a working state. Skip it.", ((SPPersistedObject)relevantProxy).Name);
					publishingContext.Result[relevantProxy] = false;
					continue;
				}
				Guid id = termStore.Id;
				ULS.SendTraceTag(1647406948u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Publishing to term store {0}", id.ToString());
				string serviceApplicationName = id.ToString();
				try
				{
					serviceApplicationName = relevantProxy.ServiceApplicationName;
					foreach (SPContentType contentType in contentTypeList)
					{
						if (!publishingContext.ContainsModifiedPackage(contentType.Id, termStore.Id))
						{
							PublishContentTypeCore(publishingContext, contentType, termStore, relevantProxy, serviceApplicationName);
							continue;
						}
						ULS.SendTraceTag(1668965428u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skipped term store {0} for content type {1} because it has been processed already.", termStore.Id.ToString(), contentType.Name);
					}
					publishingContext.Result[relevantProxy] = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1718235765u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Content type publish failed with exception. Proxy {0}. Content type {1}. {2}.", ((SPPersistedObject)relevantProxy).Name, val.Name, ex.ToString());
					HubTimerJobDefinition.AddLogItem(hubWeb, ((SPPersistedObject)relevantProxy).Name, termStore.Id, serviceApplicationName, "", val.Name, null, SyndicationUtility.GetReadableStatus(SyndicationStatus.Publishing), ex.Message, DateTime.Now.ToLocalTime());
					publishingContext.Result[relevantProxy] = false;
				}
			}
		}
		finally
		{
			CleanUpTemporaryFolder();
		}
		ULS.SendTraceTag(1647406953u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "PublishContentType ends for content type list");
		return publishingContext.Result;
	}

	internal unsafe Dictionary<MetadataWebServiceApplicationProxy, bool> UnpublishContentType(SPContentTypeId contentTypeId, string contentTypeName)
	{
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1647406954u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UnpublishContentType starts for content type {0}", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString());
		List<Guid> list = new List<Guid>();
		string packageId = ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString();
		Dictionary<MetadataWebServiceApplicationProxy, bool> dictionary = new Dictionary<MetadataWebServiceApplicationProxy, bool>();
		foreach (MetadataWebServiceApplicationProxy relevantProxy in RelevantProxyList)
		{
			TermStore termStore = session.GetTermStore(relevantProxy);
			if (termStore == null)
			{
				string text = contentTypeName;
				if (string.IsNullOrEmpty(text))
				{
					text = ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString();
				}
				HubTimerJobDefinition.AddLogItem(hubWeb, ((SPPersistedObject)relevantProxy).Name, Guid.Empty, string.Empty, "", text, null, SyndicationUtility.GetReadableStatus(SyndicationStatus.Unpublishing), Resources.GetString("ErrorTermStoreNotFound"), DateTime.Now.ToLocalTime());
				ULS.SendTraceTag(1647406955u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Metadata web service application proxy {0} is not in a working state. Skip it.", ((SPPersistedObject)relevantProxy).Name);
				dictionary[relevantProxy] = false;
				continue;
			}
			Guid id = termStore.Id;
			ULS.SendTraceTag(1647406956u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Unpublishing content type to term store {0}", id.ToString());
			if (!list.Contains(id))
			{
				string serviceApplicationName = id.ToString();
				try
				{
					list.Add(id);
					string serviceApplicationName2 = relevantProxy.ServiceApplicationName;
					serviceApplicationName = serviceApplicationName2;
					Guid partitionId = termStore.PartitionId;
					relevantProxy.UnpublishPackage(partitionId, packageId, HubConstants.TypeIdContentType);
					ULS.SendTraceTag(1647406957u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Unpublished the content type on term store {0}", id.ToString());
					UpdatePackageList(id, serviceApplicationName2, packageId, HubConstants.TypeIdContentType, isPublished: false);
					dictionary[relevantProxy] = true;
					Audit(relevantProxy, contentTypeId, isPublishing: false);
					ULS.SendTraceTag(1647406958u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updated the package list");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1667773814u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to unpublish content type {0} for proxy {1}: {2}", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), ((SPPersistedObject)relevantProxy).Name, ex.ToString());
					dictionary[relevantProxy] = false;
					HubTimerJobDefinition.AddLogItem(hubWeb, ((SPPersistedObject)relevantProxy).Name, id, serviceApplicationName, hubWeb.Url, ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), null, SyndicationUtility.GetReadableStatus(SyndicationStatus.Unpublishing), ex.Message, DateTime.Now.ToLocalTime());
				}
			}
			else
			{
				ULS.SendTraceTag(1647406959u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skipped term store {0} because it has been processed", id.ToString());
			}
		}
		ULS.SendTraceTag(1647406960u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "UnpublishContentType ends for content type {0}", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString());
		return dictionary;
	}

	private void EnsureTemporaryFolder()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(TemporaryLocation);
		CleanUpTemporaryFolder();
		directoryInfo.Create();
	}

	private void CleanUpTemporaryFolder()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(TemporaryLocation);
		if (directoryInfo.Exists)
		{
			directoryInfo.Delete(recursive: true);
		}
	}

	private void PublishContentTypeCore(PublishingContext publishingContext, SPContentType contentType, TermStore store, MetadataWebServiceApplicationProxy proxy, string serviceApplicationName)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Guid partitionId = store.PartitionId;
		string packageId = ((object)contentType.Id/*cast due to .constrained prefix*/).ToString();
		string text = null;
		if (publishingContext.ExportedPackages.ContainsKey(contentType.Id))
		{
			text = publishingContext.ExportedPackages[contentType.Id];
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ExportContentType(proxy, contentType);
			publishingContext.ExportedPackages[contentType.Id] = text;
			ULS.SendTraceTag(1647406946u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Content type {0} has been exported to a local path {1}", contentType.Name, text);
		}
		else
		{
			ULS.SendTraceTag(1668965429u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Content type {0} is using a previously exported package for proxy {1}.", contentType.Name, ((SPPersistedObject)proxy).Name);
		}
		string text2 = ModifyPackageForUpload(text, store.Id, partitionId, packageId, HubConstants.TypeIdContentType);
		ULS.SendTraceTag(1647406949u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Prepared the content type package.");
		publishingContext.SetModifiedPackage(store.Id, contentType.Id, text2);
		proxy.PublishPackage(text2);
		ULS.SendTraceTag(1668965430u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Published to term store {0}", store.Id.ToString());
		UpdatePackageList(store.Id, serviceApplicationName, packageId, HubConstants.TypeIdContentType, isPublished: true);
		Audit(proxy, contentType.Id, isPublishing: true);
		ULS.SendTraceTag(1647406951u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updated the package list");
	}

	private unsafe void Audit(MetadataWebServiceApplicationProxy proxy, SPContentTypeId contentTypeId, bool isPublishing)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Uri uri = new Uri(HubSite.Url);
		stringBuilder.AppendFormat("<ContentTypeHub Uri=\"{0}\">", uri.AbsoluteUri);
		stringBuilder.AppendFormat("<Proxy>{0}</Proxy>", ((SPPersistedObject)proxy).Name);
		stringBuilder.AppendFormat("<ContentType Id='{0}' Publishing='{1}' />", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), XmlConvert.ToString(isPublishing));
		stringBuilder.Append("</ContentTypeHub>");
		string text = (isPublishing ? Resources.GetString("AuditEventNamePublishContentType") : Resources.GetString("AuditEventNameUnpublishContentType"));
		HubSite.Audit.WriteAuditEvent(text, Resources.GetString("AuditEventSourceHub"), stringBuilder.ToString());
	}

	private string ExportContentType(MetadataWebServiceApplicationProxy proxy, SPContentType contentType)
	{
		ExportHelper exportHelper = new ExportHelper(proxy, hubWeb.Site, TemporaryLocation);
		return exportHelper.Export(contentType);
	}

	private void UpdatePackageList(Guid storeId, string serviceApplicationName, string packageId, Guid typeId, bool isPublished)
	{
		int num = DeletePackageListItemIfExisting(storeId, packageId);
		if (isPublished || num != 0)
		{
			SPListItem val = PackageList.AddItem();
			val[HubConstants.FieldIdStoreId] = storeId.ToString();
			val[HubConstants.FieldIdStoreName] = serviceApplicationName;
			val[HubConstants.FieldIdPackageId] = packageId;
			val[HubConstants.FieldIdPackageType] = typeId.ToString();
			val[HubConstants.FieldIdUnpublished] = !isPublished;
			((SPItem)val).Update();
		}
	}

	private int DeletePackageListItemIfExisting(Guid storeId, string packageId)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		int count = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq>");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef ID=\"{0}\" />", new object[1] { HubConstants.FieldIdPackageId.ToString() });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type=\"Text\">{0}</Value>", new object[1] { packageId });
		stringBuilder.Append("</Eq></Where>");
		stringBuilder.Append(ContentIterator.ItemEnumerationOrderByNVPField);
		SPQuery val = new SPQuery();
		val.Query = stringBuilder.ToString();
		val.RowLimit = 200u;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(PackageList, val, checked(delegate(SPListItem item)
		{
			string text = (string)item[HubConstants.FieldIdStoreId];
			if (!string.IsNullOrEmpty(text))
			{
				Guid guid = Guid.Empty;
				try
				{
					guid = new Guid(text);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1634022710u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Package list contains a list item {0} that has an invalid service application Id", ((SPItem)item).ID);
				}
				if (guid == storeId)
				{
					((SPItem)item).Delete();
					count++;
				}
			}
		}), (SPListItem item, Exception e) => true);
		return count;
	}

	private Dictionary<SPContentTypeId, DateTime> GetSharedContentTypeIds()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SPList val = HubConstants.GetPackageList(hubWeb);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		ContentIterator contentIterator = new ContentIterator();
		SPQuery val2 = new SPQuery();
		val2.Query = ContentIterator.ItemEnumerationOrderByID;
		val2.RowLimit = 200u;
		Dictionary<SPContentTypeId, DateTime> contentTypeIdList = new Dictionary<SPContentTypeId, DateTime>();
		contentIterator.ProcessListItems(val, val2, fIterateInReverseOrder: false, delegate(SPListItem item)
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			if (item[HubConstants.FieldIdPackageType] != null && item[HubConstants.FieldIdUnpublished] != null)
			{
				string g = (string)item[HubConstants.FieldIdPackageType];
				bool flag = (bool)item[HubConstants.FieldIdUnpublished];
				Guid empty = Guid.Empty;
				try
				{
					empty = new Guid(g);
				}
				catch (FormatException)
				{
					empty = Guid.Empty;
				}
				if (empty == HubConstants.TypeIdContentType && !flag)
				{
					string text = (string)item[HubConstants.FieldIdPackageId];
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							SPContentTypeId key = new SPContentTypeId(text);
							string s = (string)item[SPBuiltInFieldId.Last_x0020_Modified];
							if (!DateTime.TryParse(s, out var result))
							{
								result = DateTime.MinValue;
							}
							if (!contentTypeIdList.ContainsKey(key) || contentTypeIdList[key] < result)
							{
								contentTypeIdList[key] = result;
							}
							return;
						}
						catch (ArgumentException)
						{
							ULS.SendTraceTag(1630562100u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Skip item {0} in the package list because its package Id is not a valid content type id", ((SPItem)item).ID);
							return;
						}
					}
					ULS.SendTraceTag(1630562101u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Skip item {0} in the package list because it has empty package Id.", ((SPItem)item).ID);
				}
			}
			else
			{
				ULS.SendTraceTag(1634022711u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid list item in the packages list. Item Id: {0}", ((SPItem)item).ID);
			}
		}, (SPListItem item, Exception e) => true);
		return contentTypeIdList;
	}

	internal static string ModifyPackageForUpload(string filePath, Guid storeId, Guid rawPartitionId, string packageId, Guid typeId)
	{
		string modifiedFilePath = GetModifiedFilePath(filePath, storeId);
		byte[] array = WriteHeader(rawPartitionId, packageId, typeId);
		int num = 0;
		using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
		using FileStream fileStream2 = new FileStream(modifiedFilePath, FileMode.CreateNew, FileAccess.Write);
		fileStream2.Write(array, 0, array.Length);
		byte[] array2 = new byte[4096];
		while ((num = fileStream.Read(array2, 0, array2.Length)) > 0)
		{
			fileStream2.Write(array2, 0, num);
		}
		return modifiedFilePath;
	}

	private static string GetModifiedFilePath(string filePath, Guid storeId)
	{
		FileInfo fileInfo = new FileInfo(filePath);
		string directoryName = fileInfo.DirectoryName;
		string name = fileInfo.Name;
		return Path.Combine(directoryName, storeId.ToString("N") + name);
	}

	private static byte[] WriteHeader(Guid rawPartitionId, string packageId, Guid typeId)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(packageId);
		checked
		{
			byte[] array = new byte[32 + bytes.Length + 1];
			int num = 0;
			Array.Copy(rawPartitionId.ToByteArray(), 0, array, num, 16);
			num += 16;
			Array.Copy(bytes, 0, array, num, bytes.Length);
			num += bytes.Length;
			array[num++] = 32;
			Array.Copy(typeId.ToByteArray(), 0, array, num, 16);
			return array;
		}
	}

	private bool IsRelevantProxy(MetadataWebServiceApplicationProxy metadataProxy)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if ((SPPersistedObject)(object)metadataProxy != (SPPersistedObject)null && (int)((SPPersistedObject)metadataProxy).Status == 0)
		{
			try
			{
				Guid rawPartitionId = metadataProxy.GetRawPartitionId(HubSite);
				Uri contentTypeSyndicationHub = metadataProxy.GetContentTypeSyndicationHub(rawPartitionId);
				Uri targetUri = new Uri(hubWeb.Url);
				if (contentTypeSyndicationHub != null && SyndicationUtility.IsHubSite(contentTypeSyndicationHub, targetUri))
				{
					if (HubSite.SiteSubscription != null && !metadataProxy.GetIsServiceApplicationPartitioned())
					{
						result = false;
						ULS.SendTraceTag(1664641633u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "A site {0} in a subscription cannot be used as a hub for non-partitioned service application {1}", contentTypeSyndicationHub, ((SPPersistedObject)metadataProxy).Name);
						HubTimerJobDefinition.AddLogItem(hubWeb, ((SPPersistedObject)metadataProxy).Name, Guid.Empty, string.Empty, hubWeb.Url, string.Empty, null, SyndicationUtility.GetReadableStatus(SyndicationStatus.None), Resources.GetString("ErrorIncompatibleHub"), DateTime.Now.ToLocalTime());
					}
					else
					{
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667773815u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to get term store {0}", ex.ToString());
			}
		}
		return result;
	}

	private ContentTypeReplicationStatus ReplicateContentType(TermStore remoteTermStore, TermStore localTermStore, PackageInfo packageInfo, IDictionary<string, string> packageMd5Map, bool replicateAllContentTypes, UserPrincipalNameMapper userPrincipalNameMapper)
	{
		string value;
		bool flag = packageMd5Map.TryGetValue(packageInfo.PackageId, out value);
		ContentTypeReplicationStatus replicationStatus = ContentTypeReplicationStatus.Successful;
		if (packageInfo.IsPublished && (replicateAllContentTypes || packageMd5Map.ContainsKey(packageInfo.PackageId)))
		{
			ClientResult<Stream> packageStream = null;
			CommonUtilities.RunCsomQueryWithRetries(delegate
			{
				packageStream = remoteTermStore.GetPackage(packageInfo.PackageId, packageInfo.PackageType, string.Empty, 0);
				((ClientObject)remoteTermStore).Context.ExecuteQuery();
			}, 3);
			CommonUtilities.ConfirmNotNull(packageStream, "packageStream");
			CommonUtilities.ConfirmNotNull(packageStream.Value, "packageStream.Value");
			string text;
			using (MD5 mD = MD5.Create())
			{
				byte[] source = mD.ComputeHash(packageStream.Value);
				text = string.Concat(source.Select((byte x) => x.ToString("X2")));
			}
			if (!string.Equals(text, value, StringComparison.InvariantCultureIgnoreCase))
			{
				packageMd5Map[packageInfo.PackageId] = text;
				string text2 = Path.Combine(TemporaryLocation, Guid.NewGuid().ToString("N") + ".cab");
				packageStream.Value.Position = 0L;
				using (FileStream destination = new FileStream(text2, FileMode.Create))
				{
					packageStream.Value.CopyTo(destination);
				}
				if (!SPFarm.IsSPO)
				{
					text2 = HybridContentTypeUtility.ModifyContentTypePackage(temporaryLocation, text2, remoteTermStore.Id, localTermStore.Id, userPrincipalNameMapper, ref replicationStatus, isReplicate: true, isMigrate: false);
				}
				ULS.SendTraceTag(21872901u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[XGeo Content Type] Start publishing content type package, package id: {0}, term store id: {1}, partition id: {2}", packageInfo.PackageId, localTermStore.Id, localTermStore.PartitionId);
				string filePath = ModifyPackageForUpload(text2, localTermStore.Id, localTermStore.PartitionId, packageInfo.PackageId, HubConstants.TypeIdContentType);
				localTermStore.SharedServiceProxy.PublishPackage(filePath);
				ULS.SendTraceTag(21607937u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[XGeo Content Type] Package uploaded successfullly, package id: {0}", packageInfo.PackageId);
				TaxonomyUserEngagement.WriteLog("SharePointContentType_ReplicationPublishedPackage", new Dictionary<string, object>
				{
					{ "packageId", packageInfo.PackageId },
					{
						"length",
						packageStream.Value.Length
					},
					{ "md5", text }
				});
			}
			else
			{
				ULS.SendTraceTag(21872902u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "[XGeo Content Type] Skip publishing the package with un-changed MD5, package id: {0}, MD5: {1}", packageInfo.PackageId, text);
			}
		}
		else
		{
			ULS.SendTraceTag(21607938u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "[XGeo Content Type] Skip downloading the unpulished package, package id: {0}", packageInfo.PackageId);
			if (!flag || !string.IsNullOrWhiteSpace(value))
			{
				localTermStore.SharedServiceProxy.UnpublishPackage(localTermStore.PartitionId, packageInfo.PackageId, packageInfo.PackageType);
				if (replicateAllContentTypes || packageMd5Map.ContainsKey(packageInfo.PackageId))
				{
					packageMd5Map[packageInfo.PackageId] = string.Empty;
				}
				ULS.SendTraceTag(22073440u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "[XGeo Content Type] Unpublish the package in local term store successfully, package id: {0}", packageInfo.PackageId);
			}
			else
			{
				ULS.SendTraceTag(22073441u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "[XGeo Content Type] The package was already unpublished, package id: {0}", packageInfo.PackageId);
			}
		}
		return replicationStatus;
	}
}
