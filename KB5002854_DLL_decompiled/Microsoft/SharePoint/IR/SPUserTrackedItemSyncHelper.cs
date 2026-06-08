using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR;

internal class SPUserTrackedItemSyncHelper : IDisposable
{
	private const uint DefaultBatchSize = 100u;

	private const uint MaxBatchSize = 5000u;

	private const int MaxRedirectCount = 3;

	internal static readonly Guid KillswitchHandleExternalItemInLocalFarm = new Guid("{EB287B1F-3328-4F2F-AE65-326A30558F64}");

	internal static readonly Guid KillswitchAddServiceContextToConstructor = new Guid("{BA96EC6B-F174-47D7-8C9D-28B9788AFE9B}");

	private SPSite remoteSiteCache;

	private bool cachedSiteInLocalFarm;

	private Guid mySiteId;

	private readonly IIRStorageManager storageManager;

	private readonly SPServiceContext serviceContext;

	private readonly uint batchSize;

	private static readonly Guid CheckSiteMoveKillswitch = new Guid("{045B983E-B31B-4743-9BA0-8D009A4B8B3F}");

	protected string UserLogin { get; private set; }

	protected string UserEmail { get; private set; }

	protected Guid CurrentTenantId { get; private set; }

	internal SPUserTrackedItemSyncHelper(SPSite mySite)
		: this(IRStorageManager.GetSPIRStorageManager(mySite.RootWeb), mySite.ID, mySite.Owner.LoginName, 100u)
	{
	}

	internal SPUserTrackedItemSyncHelper(IIRStorageManager storageManager, Guid mySiteId, string userLogin, uint batchSize)
	{
		if (storageManager == null)
		{
			throw new ArgumentNullException("storageManager");
		}
		if (string.IsNullOrEmpty(userLogin))
		{
			throw new ArgumentNullException("userLogin");
		}
		if (batchSize == 0 || batchSize > 5000)
		{
			throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "batchSize must be between 1 and {0}", new object[1] { 5000u }));
		}
		this.storageManager = storageManager;
		UserLogin = userLogin;
		this.batchSize = batchSize;
		this.mySiteId = mySiteId;
	}

	internal SPUserTrackedItemSyncHelper(IIRStorageManager storageManager, Guid mySiteId, Guid currentTenantId, string userLogin, string userEmail, uint batchSize)
	{
		if (storageManager == null)
		{
			throw new ArgumentNullException("storageManager");
		}
		if (string.IsNullOrEmpty(userLogin))
		{
			throw new ArgumentNullException("userLogin");
		}
		if (batchSize == 0 || batchSize > 5000)
		{
			throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "batchSize must be between 1 and {0}", new object[1] { 5000u }));
		}
		this.storageManager = storageManager;
		UserLogin = userLogin;
		this.batchSize = batchSize;
		this.mySiteId = mySiteId;
		UserEmail = userEmail;
		CurrentTenantId = currentTenantId;
	}

	internal SPUserTrackedItemSyncHelper(IIRStorageManager storageManager, SPServiceContext serviceContext, Guid currentTenantId, Guid mySiteId, string userLogin, string userEmail, uint batchSize)
	{
		if (storageManager == null)
		{
			throw new ArgumentNullException("storageManager");
		}
		if (string.IsNullOrEmpty(userLogin))
		{
			throw new ArgumentNullException("userLogin");
		}
		if (batchSize == 0 || batchSize > 5000)
		{
			throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "batchSize must be between 1 and {0}", new object[1] { 5000u }));
		}
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		this.storageManager = storageManager;
		this.serviceContext = serviceContext;
		UserLogin = userLogin;
		this.batchSize = batchSize;
		this.mySiteId = mySiteId;
		UserEmail = userEmail;
		CurrentTenantId = currentTenantId;
	}

	public void Dispose()
	{
		ClearSiteCache();
	}

	internal static SPUserTrackedItemSyncHelper CreateHelper(SPSite mySite)
	{
		if (!SPKillSwitch.IsActivated(KillswitchAddServiceContextToConstructor, "3/8/2018", "Add a service context object to the constructors"))
		{
			return new SPUserTrackedItemSyncHelper(IRStorageManager.GetSPIRStorageManager(mySite.RootWeb), SPServiceContext.GetContext(mySite), mySite.SafeSubScriptionId, mySite.ID, mySite.Owner.LoginName, mySite.Owner.Email, 100u);
		}
		return new SPUserTrackedItemSyncHelper(IRStorageManager.GetSPIRStorageManager(mySite.RootWeb), mySite.ID, mySite.SafeSubScriptionId, mySite.Owner.LoginName, mySite.Owner.Email, 100u);
	}

	internal void FullSync()
	{
		FullSync(logOnly: false);
	}

	internal void FullSync(bool logOnly)
	{
		int num = 0;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		HashSet<Guid> hashSet3 = new HashSet<Guid>();
		try
		{
			Collection<IRReference> references = GetReferences(num);
			List<IRReference> list = new List<IRReference>();
			IRReference iRReference = null;
			while (references != null && references.Count > 0)
			{
				num += references.Count;
				foreach (IRReference item in references)
				{
					if (item == null)
					{
						ULS.SendTraceTag(25473688u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Found a null in the reference bucket. Skip.");
						continue;
					}
					if (iRReference == null)
					{
						iRReference = item;
					}
					else if (item.RemoteItemSiteId != iRReference.RemoteItemSiteId)
					{
						CheckUpdate(iRReference.RemoteItemSiteId, list, logOnly);
						list = new List<IRReference>();
						iRReference = item;
					}
					list.Add(item);
					hashSet.Add(item.RemoteItemSiteId);
					hashSet2.Add(item.RemoteItemWebId);
					hashSet3.Add(item.RemoteItemListId);
				}
				references = GetReferences(num);
			}
			if (list.Count > 0)
			{
				CheckUpdate(iRReference.RemoteItemSiteId, list, logOnly);
			}
		}
		finally
		{
			LogRemoteItemStatistics(hashSet.Count, hashSet2.Count, hashSet3.Count, num);
		}
	}

	protected virtual SPSiteTrackedItemUpdateHelper GetUpdateHelper(SPSite remoteSite)
	{
		return new SPSiteTrackedItemUpdateHelper(remoteSite);
	}

	protected virtual SPSite OpenSiteWithImpersonation(Guid siteId, out bool inLocalFarm)
	{
		SPSite sPSite = null;
		try
		{
			try
			{
				sPSite = new SPSite(siteId);
				inLocalFarm = true;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(25473689u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find site '{0}' in local farm.", siteId);
				inLocalFarm = false;
			}
			catch (SPException ex2)
			{
				if (SPKillSwitch.IsActivated(CheckSiteMoveKillswitch, "3/20/2018", "Check if a site has been moved to another geo-location."))
				{
					throw;
				}
				if (ex2.ErrorCode != -2130575358)
				{
					throw;
				}
				ULS.SendTraceTag(36706013u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The site '{0}' has been moved to another farm.", siteId);
				inLocalFarm = false;
			}
			if (sPSite != null)
			{
				SPUserToken userToken = GetUserToken(sPSite);
				if (userToken != null)
				{
					return new SPSite(siteId, userToken);
				}
			}
		}
		finally
		{
			sPSite?.Dispose();
		}
		return null;
	}

	protected virtual void LogRemoteItemStatistics(int siteCount, int webCount, int listCount, int itemCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ODBId", mySiteId);
		dictionary.Add("SiteCount", siteCount);
		dictionary.Add("WebCount", webCount);
		dictionary.Add("ListCount", listCount);
		dictionary.Add("ItemCount", itemCount);
		SPReliabilityMonitorBase.WriteUsageTag(TaggingUtilities.ReserveTag(25473690u), "SharedWithMe Statistics", null, default(Guid), dictionary);
	}

	protected virtual void LogQosEvent(IncomingRequestQosEvent qosEvent)
	{
		SPLogger.LogEvent(qosEvent, SPLogLevel.Information, "LogQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncHelper.cs", 354);
	}

	protected virtual bool IsFlightEnabled(ExpFeatureId fetureId)
	{
		return ItemReferenceUtil.IsFlightEnabledForUser(UserLogin, CurrentTenantId, fetureId);
	}

	private SPUserToken GetUserToken(SPSite elevatedSite)
	{
		using SPWeb sPWeb = elevatedSite.RootWeb;
		SPUser byEmailCore;
		if (!SPKillSwitch.IsActivated(KillswitchHandleExternalItemInLocalFarm, "2/14/2018", "Handle external item in Sync Job") && elevatedSite.SafeSubScriptionId != CurrentTenantId)
		{
			byEmailCore = sPWeb.AllUsers.GetByEmailCore(UserEmail, bNoThrow: true);
			if (byEmailCore == null)
			{
				ULS.SendTraceTag(36247448u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user with email '{0}' on site '{1}'. Assuming the user does not have permission.", UserEmail, elevatedSite.Url);
				return null;
			}
			if (!byEmailCore.IsShareByEmailGuestUser)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Found an internal user '{0}' with email '{1}' on site '{2}'.", new object[3] { byEmailCore.LoginName, UserEmail, elevatedSite.Url });
				ULS.SendTraceTag(36247449u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			return byEmailCore.UserToken;
		}
		byEmailCore = sPWeb.AllUsers.GetByLoginNoThrow(UserLogin);
		if (byEmailCore == null)
		{
			ULS.SendTraceTag(25473691u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user '{0}' on site '{1}'. Assuming the user does not have permission.", UserLogin, elevatedSite.Url);
			return null;
		}
		return byEmailCore.UserToken;
	}

	private void GetRemoteSiteInfo(Guid siteId, out SPSite remoteSite, out bool remoteSiteInLocalFarm)
	{
		using (new SPMonitoredScope("SPUserTrackedItemSyncHelper.GetRemoteSiteInfo"))
		{
			EnsureRemoteSiteCache(siteId);
			remoteSite = remoteSiteCache;
			remoteSiteInLocalFarm = cachedSiteInLocalFarm;
		}
	}

	private void EnsureRemoteSiteCache(Guid siteId)
	{
		if (remoteSiteCache == null || remoteSiteCache.ID != siteId)
		{
			ClearSiteCache();
			remoteSiteCache = OpenSiteWithImpersonation(siteId, out cachedSiteInLocalFarm);
		}
	}

	private Collection<IRReference> GetReferences(int skip)
	{
		using (new SPMonitoredScope("SPUserTrackedItemSyncHelper.GetReferences"))
		{
			return storageManager.ReferenceReadAllItems(skip, (int)batchSize, "CompositeKey", isAscendingSort: true, isHidden: false, allowExternal: true, allowInaccessible: true);
		}
	}

	private void ClearSiteCache()
	{
		if (remoteSiteCache != null)
		{
			remoteSiteCache.Dispose();
			remoteSiteCache = null;
		}
	}

	private void CheckUpdate(Guid remoteSiteId, List<IRReference> references, bool logOnly)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.Sharing_SharedWithMe_CheckUpdates), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.Sharing), NullableEnum.op_Implicit((Enum)SPFeatureId.Sharing_SharedWithMe), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), default(Guid));
		try
		{
			GetRemoteSiteInfo(remoteSiteId, out var remoteSite, out var remoteSiteInLocalFarm);
			DateTime utcNow = DateTime.UtcNow;
			List<IRReference> updates = new List<IRReference>();
			if (remoteSiteInLocalFarm)
			{
				if (remoteSite != null)
				{
					SPSiteTrackedItemUpdateHelper updateHelper = GetUpdateHelper(remoteSite);
					updates = updateHelper.GetUpdates(references, utcNow);
				}
				else
				{
					updates = SPSiteTrackedItemUpdateHelper.CreateUpdatesForInaccessibleItems(references, utcNow);
				}
			}
			else
			{
				ULS.SendTraceTag(25473692u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Remote site is not in local farm.");
			}
			if (logOnly)
			{
				LogAllUpdates(updates);
			}
			else
			{
				SaveAllUpdates(updates, utcNow);
			}
			((QosEventBase)val).SetResult((QosErrorType)0, "Successfully checked update.", 0, (string)null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25473694u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed to check update of items on site '{0}'. Error: {1}", remoteSiteId, ex);
			((QosEventBase)val).SetResult((QosErrorType)2, "Failed to check update.", 0, (string)null);
		}
		finally
		{
			LogQosEvent(val);
		}
	}

	internal static Uri GetRequestUri(string sourceSiteUrl)
	{
		string uriString = SPUrlUtility.CombineUrl(sourceSiteUrl, "/_api/Microsoft.SharePoint.Internal.TrackedItemService.GetTrackedItemUpdatesForUser");
		return new Uri(uriString);
	}

	private Uri GetRequestUri(List<IRReference> references, out Guid remoteSiteTenantId)
	{
		IRReference iRReference = null;
		foreach (IRReference reference in references)
		{
			if (iRReference == null || (iRReference.LastSyncDateTime < reference.LastSyncDateTime && !string.IsNullOrEmpty(reference.RemoteItemSiteUrl)))
			{
				iRReference = reference;
			}
		}
		if (iRReference == null)
		{
			throw new InvalidOperationException("No reference can be found.");
		}
		if (string.IsNullOrEmpty(iRReference.RemoteItemSiteUrl))
		{
			throw new InvalidOperationException("Cannot find remote site Url.");
		}
		remoteSiteTenantId = iRReference.OwnerTenantId;
		return GetRequestUri(iRReference.RemoteItemSiteUrl);
	}

	private List<IRReference> GetUpdatesFromRemoteFarm(Guid targetTenantId, Uri requestUri, List<IRReference> references, DateTime syncDateTime, out Uri redirectUri)
	{
		HttpWebRequest httpWebRequest = CreateWebRequest(requestUri, targetTenantId, references, syncDateTime);
		using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		if (httpWebResponse.StatusCode == HttpStatusCode.OK)
		{
			using (Stream stream = httpWebResponse.GetResponseStream())
			{
				redirectUri = null;
				return ParseResponseStream(stream);
			}
		}
		if (httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently)
		{
			redirectUri = new Uri(httpWebResponse.Headers[HttpResponseHeader.Location]);
			return new List<IRReference>();
		}
		string message = string.Format(CultureInfo.InvariantCulture, "Unexpected status code {0} while getting tracked item updates from a remote site '{1}'", new object[2] { httpWebResponse.StatusCode, requestUri });
		throw new InvalidOperationException(message);
	}

	private List<IRReference> GetUpdatesFromRemoteFarm(List<IRReference> references, DateTime syncDateTime)
	{
		IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(serviceContext, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_CheckUpdatesInRemoteFarm);
		try
		{
			if (references.Count == 0)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Item list is empty.", 0, (string)null);
				return new List<IRReference>();
			}
			List<IRReference> list = new List<IRReference>();
			Guid remoteSiteTenantId;
			Uri uri = GetRequestUri(references, out remoteSiteTenantId);
			try
			{
				int num = -1;
				Uri redirectUri = null;
				do
				{
					list = GetUpdatesFromRemoteFarm(remoteSiteTenantId, uri, references, syncDateTime, out redirectUri);
					num++;
					uri = redirectUri;
				}
				while (num < 3 && redirectUri != null);
				if (redirectUri != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Cannot locate the remote site after {0} redirects.", new object[1] { num });
					ULS.SendTraceTag(36545923u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
					throw new InvalidOperationException(text);
				}
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Updates are retrieved successfully. Redirect count: " + num, 0, (string)null);
				return list;
			}
			catch (WebException ex)
			{
				if (ex.Response is HttpWebResponse { StatusCode: HttpStatusCode.NotFound })
				{
					ULS.SendTraceTag(36545924u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find the remote site '{0}'.", uri);
					list = SPSiteTrackedItemUpdateHelper.CreateUpdatesForInaccessibleItems(references, syncDateTime);
					((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "User lost access to all items.", 0, (string)null);
					return list;
				}
				throw;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36545925u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to get tracked item updates in remote farm. Error: {0}", ex2);
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, "Get unexpected failure.", 0, ex2.ToString());
			throw;
		}
		finally
		{
			SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetUpdatesFromRemoteFarm", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncHelper.cs", 700);
		}
	}

	internal static List<IRReference> ParseResponseStream(Stream stream)
	{
		using TextReader textReader = new StreamReader(stream);
		string text = textReader.ReadToEnd();
		Dictionary<string, Dictionary<string, string>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(text);
		return JsonConvert.DeserializeObject<List<IRReference>>(dictionary["d"]["GetTrackedItemUpdatesForUser"]);
	}

	private HttpWebRequest CreateWebRequest(Uri requestUri, Guid targetTenantId, List<IRReference> references, DateTime syncDateTime)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.Accept = "application/json;odata=verbose";
		httpWebRequest.Method = "POST";
		httpWebRequest.AllowAutoRedirect = false;
		string requestPayload = GetRequestPayload(references, targetTenantId, syncDateTime);
		SPOAuth2BearerCredentials credentials = null;
		using (new SPServiceContextScope(serviceContext))
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				credentials = SPOAuth2BearerCredentials.Create();
			});
		}
		credentials.CrossTenant = targetTenantId != CurrentTenantId;
		httpWebRequest.Credentials = credentials;
		httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Bearer";
		httpWebRequest.PreAuthenticate = true;
		using Stream stream = httpWebRequest.GetRequestStream();
		using StreamWriter streamWriter = new StreamWriter(stream);
		streamWriter.Write(requestPayload);
		return httpWebRequest;
	}

	internal string GetRequestPayload(List<IRReference> references, Guid targetTenantId, DateTime syncDateTime)
	{
		if (references == null)
		{
			throw new ArgumentNullException("references");
		}
		if (references.Count == 0)
		{
			throw new ArgumentException("The references must have at least one element.");
		}
		SPTrackedItemUpdatesRequest sPTrackedItemUpdatesRequest = new SPTrackedItemUpdatesRequest();
		sPTrackedItemUpdatesRequest.TrackedItemsAsJson = ReferencesToJson(references);
		sPTrackedItemUpdatesRequest.TimeStamp = syncDateTime;
		SPTrackedItemUpdatesRequest sPTrackedItemUpdatesRequest2 = sPTrackedItemUpdatesRequest;
		if (CurrentTenantId == targetTenantId)
		{
			sPTrackedItemUpdatesRequest2.UserLogin = UserLogin;
		}
		else
		{
			if (string.IsNullOrWhiteSpace(UserEmail))
			{
				throw new InvalidOperationException("User email is missing.");
			}
			sPTrackedItemUpdatesRequest2.UserEmail = UserEmail;
		}
		Dictionary<string, SPTrackedItemUpdatesRequest> dictionary = new Dictionary<string, SPTrackedItemUpdatesRequest>();
		dictionary.Add("request", sPTrackedItemUpdatesRequest2);
		return JsonConvert.SerializeObject((object)dictionary);
	}

	private static string ReferencesToJson(List<IRReference> references)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (IRReference reference in references)
		{
			Dictionary<string, object> asDictionary = reference.GetAsDictionary(onlyChangedFields: false);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(SPIRReference.IdField, asDictionary[SPIRReference.IdField]);
			dictionary.Add(SPIRReference.RemoteItemUniqueIdField, asDictionary[SPIRReference.RemoteItemUniqueIdField]);
			Dictionary<string, object> dictionary2 = dictionary;
			string[] compositeKeyFields = SPIRReference.CompositeKeyFields;
			foreach (string key in compositeKeyFields)
			{
				dictionary2.Add(key, asDictionary[key]);
			}
			string[] fieldsToCheckUpdate = SPSiteTrackedItemUpdateHelper.FieldsToCheckUpdate;
			foreach (string key2 in fieldsToCheckUpdate)
			{
				if (asDictionary.ContainsKey(key2))
				{
					dictionary2.Add(key2, asDictionary[key2]);
				}
			}
			list.Add(dictionary2);
		}
		return JsonConvert.SerializeObject((object)list);
	}

	private void LogAllUpdates(IList<IRReference> updates)
	{
		foreach (IRReference update in updates)
		{
			ULS.SendTraceTag(25473693u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Updating item [SiteId = '{0}', WebId = '{1}', ListId = '{2}', Id = '{3}']: Inaccessible = {4}", update.RemoteItemSiteId, update.RemoteItemWebId, update.RemoteItemListId, update.RemoteItemItemId, update.Inaccessible);
		}
	}

	private void SaveAllUpdates(IList<IRReference> updates, DateTime syncDateTime)
	{
		using (new SPMonitoredScope("SPUserTrackedItemSyncHelper.SaveAllUpdates"))
		{
			if (updates.Count <= 0)
			{
				return;
			}
			bool eventFiringDisabled = SPEventManager.EventFiringDisabled;
			if (!eventFiringDisabled)
			{
				SPEventManager.EventFiringDisabled = true;
			}
			try
			{
				foreach (IRReference update in updates)
				{
					if (SPSiteTrackedItemUpdateHelper.ShouldDeleteReference(update, syncDateTime))
					{
						if (!SPKillSwitch.IsActivated(KillswitchHandleExternalItemInLocalFarm, "2/14/2018", "Handle external item in Sync Job"))
						{
							if (update.OwnerTenantId == CurrentTenantId)
							{
								storageManager.ReferenceDelete(update.ReferenceId);
								continue;
							}
							ULS.SendTraceTag(36247450u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Skip deleting reference '{0}:{1}:{2}' since it is not in local tenant.", update.OwnerTenantId, update.RemoteItemSiteId, update.RemoteItemItemUniqueId);
						}
						else
						{
							storageManager.ReferenceDelete(update.ReferenceId);
						}
					}
					else
					{
						storageManager.ReferenceUpdate(update);
					}
				}
			}
			finally
			{
				if (!eventFiringDisabled)
				{
					SPEventManager.EventFiringDisabled = false;
				}
			}
			ULS.SendTraceTag(34627847u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully updated {0} references.", updates.Count);
		}
	}
}
