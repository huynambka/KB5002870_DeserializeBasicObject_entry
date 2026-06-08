using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BFB RID: 7163
	internal class SPUserTrackedItemSyncHelper : IDisposable
	{
		// Token: 0x06011CBF RID: 72895 RVA: 0x006E1DEF File Offset: 0x006DFFEF
		internal SPUserTrackedItemSyncHelper(SPSite mySite)
			: this(IRStorageManager.GetSPIRStorageManager(mySite.RootWeb), mySite.ID, mySite.Owner.LoginName, 100U)
		{
		}

		// Token: 0x06011CC0 RID: 72896 RVA: 0x006E1E18 File Offset: 0x006E0018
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
			if (batchSize <= 0U || batchSize > 5000U)
			{
				throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "batchSize must be between 1 and {0}", new object[] { 5000U }));
			}
			this.storageManager = storageManager;
			this.UserLogin = userLogin;
			this.batchSize = batchSize;
			this.mySiteId = mySiteId;
		}

		// Token: 0x06011CC1 RID: 72897 RVA: 0x006E1EA8 File Offset: 0x006E00A8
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
			if (batchSize <= 0U || batchSize > 5000U)
			{
				throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "batchSize must be between 1 and {0}", new object[] { 5000U }));
			}
			this.storageManager = storageManager;
			this.UserLogin = userLogin;
			this.batchSize = batchSize;
			this.mySiteId = mySiteId;
			this.UserEmail = userEmail;
			this.CurrentTenantId = currentTenantId;
		}

		// Token: 0x06011CC2 RID: 72898 RVA: 0x006E1F48 File Offset: 0x006E0148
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
			if (batchSize <= 0U || batchSize > 5000U)
			{
				throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "batchSize must be between 1 and {0}", new object[] { 5000U }));
			}
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.storageManager = storageManager;
			this.serviceContext = serviceContext;
			this.UserLogin = userLogin;
			this.batchSize = batchSize;
			this.mySiteId = mySiteId;
			this.UserEmail = userEmail;
			this.CurrentTenantId = currentTenantId;
		}

		// Token: 0x170056E6 RID: 22246
		// (get) Token: 0x06011CC3 RID: 72899 RVA: 0x006E2003 File Offset: 0x006E0203
		// (set) Token: 0x06011CC4 RID: 72900 RVA: 0x006E200B File Offset: 0x006E020B
		private protected string UserLogin { protected get; private set; }

		// Token: 0x170056E7 RID: 22247
		// (get) Token: 0x06011CC5 RID: 72901 RVA: 0x006E2014 File Offset: 0x006E0214
		// (set) Token: 0x06011CC6 RID: 72902 RVA: 0x006E201C File Offset: 0x006E021C
		private protected string UserEmail { protected get; private set; }

		// Token: 0x170056E8 RID: 22248
		// (get) Token: 0x06011CC7 RID: 72903 RVA: 0x006E2025 File Offset: 0x006E0225
		// (set) Token: 0x06011CC8 RID: 72904 RVA: 0x006E202D File Offset: 0x006E022D
		private protected Guid CurrentTenantId { protected get; private set; }

		// Token: 0x06011CC9 RID: 72905 RVA: 0x006E2036 File Offset: 0x006E0236
		public void Dispose()
		{
			this.ClearSiteCache();
		}

		// Token: 0x06011CCA RID: 72906 RVA: 0x006E2040 File Offset: 0x006E0240
		internal static SPUserTrackedItemSyncHelper CreateHelper(SPSite mySite)
		{
			if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncHelper.KillswitchAddServiceContextToConstructor, "3/8/2018", "Add a service context object to the constructors"))
			{
				return new SPUserTrackedItemSyncHelper(IRStorageManager.GetSPIRStorageManager(mySite.RootWeb), SPServiceContext.GetContext(mySite), mySite.SafeSubScriptionId, mySite.ID, mySite.Owner.LoginName, mySite.Owner.Email, 100U);
			}
			return new SPUserTrackedItemSyncHelper(IRStorageManager.GetSPIRStorageManager(mySite.RootWeb), mySite.ID, mySite.SafeSubScriptionId, mySite.Owner.LoginName, mySite.Owner.Email, 100U);
		}

		// Token: 0x06011CCB RID: 72907 RVA: 0x006E20D2 File Offset: 0x006E02D2
		internal void FullSync()
		{
			this.FullSync(false);
		}

		// Token: 0x06011CCC RID: 72908 RVA: 0x006E20DC File Offset: 0x006E02DC
		internal void FullSync(bool logOnly)
		{
			int num = 0;
			HashSet<Guid> hashSet = new HashSet<Guid>();
			HashSet<Guid> hashSet2 = new HashSet<Guid>();
			HashSet<Guid> hashSet3 = new HashSet<Guid>();
			try
			{
				Collection<IRReference> collection = this.GetReferences(num);
				List<IRReference> list = new List<IRReference>();
				IRReference irreference = null;
				while (collection != null && collection.Count > 0)
				{
					num += collection.Count;
					foreach (IRReference irreference2 in collection)
					{
						if (irreference2 == null)
						{
							ULS.SendTraceTag(25473688U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Found a null in the reference bucket. Skip.");
						}
						else
						{
							if (irreference == null)
							{
								irreference = irreference2;
							}
							else if (irreference2.RemoteItemSiteId != irreference.RemoteItemSiteId)
							{
								this.CheckUpdate(irreference.RemoteItemSiteId, list, logOnly);
								list = new List<IRReference>();
								irreference = irreference2;
							}
							list.Add(irreference2);
							hashSet.Add(irreference2.RemoteItemSiteId);
							hashSet2.Add(irreference2.RemoteItemWebId);
							hashSet3.Add(irreference2.RemoteItemListId);
						}
					}
					collection = this.GetReferences(num);
				}
				if (list.Count > 0)
				{
					this.CheckUpdate(irreference.RemoteItemSiteId, list, logOnly);
				}
			}
			finally
			{
				this.LogRemoteItemStatistics(hashSet.Count, hashSet2.Count, hashSet3.Count, num);
			}
		}

		// Token: 0x06011CCD RID: 72909 RVA: 0x006E2260 File Offset: 0x006E0460
		protected virtual SPSiteTrackedItemUpdateHelper GetUpdateHelper(SPSite remoteSite)
		{
			return new SPSiteTrackedItemUpdateHelper(remoteSite);
		}

		// Token: 0x06011CCE RID: 72910 RVA: 0x006E2268 File Offset: 0x006E0468
		protected virtual SPSite OpenSiteWithImpersonation(Guid siteId, out bool inLocalFarm)
		{
			SPSite spsite = null;
			try
			{
				try
				{
					spsite = new SPSite(siteId);
					inLocalFarm = true;
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(25473689U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find site '{0}' in local farm.", new object[] { siteId });
					inLocalFarm = false;
				}
				catch (SPException ex)
				{
					if (SPKillSwitch.IsActivated(SPUserTrackedItemSyncHelper.CheckSiteMoveKillswitch, "3/20/2018", "Check if a site has been moved to another geo-location."))
					{
						throw;
					}
					if (ex.ErrorCode != -2130575358)
					{
						throw;
					}
					ULS.SendTraceTag(36706013U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The site '{0}' has been moved to another farm.", new object[] { siteId });
					inLocalFarm = false;
				}
				if (spsite != null)
				{
					SPUserToken userToken = this.GetUserToken(spsite);
					if (userToken != null)
					{
						return new SPSite(siteId, userToken);
					}
				}
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return null;
		}

		// Token: 0x06011CCF RID: 72911 RVA: 0x006E2360 File Offset: 0x006E0560
		protected virtual void LogRemoteItemStatistics(int siteCount, int webCount, int listCount, int itemCount)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ODBId", this.mySiteId);
			dictionary.Add("SiteCount", siteCount);
			dictionary.Add("WebCount", webCount);
			dictionary.Add("ListCount", listCount);
			dictionary.Add("ItemCount", itemCount);
			SPReliabilityMonitorBase.WriteUsageTag(TaggingUtilities.ReserveTag(25473690U), "SharedWithMe Statistics", null, default(Guid), dictionary, null);
		}

		// Token: 0x06011CD0 RID: 72912 RVA: 0x006E23EE File Offset: 0x006E05EE
		protected virtual void LogQosEvent(IncomingRequestQosEvent qosEvent)
		{
			SPLogger.LogEvent(qosEvent, SPLogLevel.Information, "LogQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncHelper.cs", 354);
		}

		// Token: 0x06011CD1 RID: 72913 RVA: 0x006E2406 File Offset: 0x006E0606
		protected virtual bool IsFlightEnabled(ExpFeatureId fetureId)
		{
			return ItemReferenceUtil.IsFlightEnabledForUser(this.UserLogin, this.CurrentTenantId, fetureId);
		}

		// Token: 0x06011CD2 RID: 72914 RVA: 0x006E241C File Offset: 0x006E061C
		private SPUserToken GetUserToken(SPSite elevatedSite)
		{
			SPUserToken spuserToken;
			using (SPWeb rootWeb = elevatedSite.RootWeb)
			{
				if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncHelper.KillswitchHandleExternalItemInLocalFarm, "2/14/2018", "Handle external item in Sync Job") && elevatedSite.SafeSubScriptionId != this.CurrentTenantId)
				{
					SPUser spuser = rootWeb.AllUsers.GetByEmailCore(this.UserEmail, true);
					if (spuser == null)
					{
						ULS.SendTraceTag(36247448U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user with email '{0}' on site '{1}'. Assuming the user does not have permission.", new object[] { this.UserEmail, elevatedSite.Url });
						spuserToken = null;
					}
					else
					{
						if (!spuser.IsShareByEmailGuestUser)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Found an internal user '{0}' with email '{1}' on site '{2}'.", new object[] { spuser.LoginName, this.UserEmail, elevatedSite.Url });
							ULS.SendTraceTag(36247449U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
							throw new InvalidOperationException(text);
						}
						spuserToken = spuser.UserToken;
					}
				}
				else
				{
					SPUser spuser = rootWeb.AllUsers.GetByLoginNoThrow(this.UserLogin);
					if (spuser == null)
					{
						ULS.SendTraceTag(25473691U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user '{0}' on site '{1}'. Assuming the user does not have permission.", new object[] { this.UserLogin, elevatedSite.Url });
						spuserToken = null;
					}
					else
					{
						spuserToken = spuser.UserToken;
					}
				}
			}
			return spuserToken;
		}

		// Token: 0x06011CD3 RID: 72915 RVA: 0x006E2590 File Offset: 0x006E0790
		private void GetRemoteSiteInfo(Guid siteId, out SPSite remoteSite, out bool remoteSiteInLocalFarm)
		{
			using (new SPMonitoredScope("SPUserTrackedItemSyncHelper.GetRemoteSiteInfo"))
			{
				this.EnsureRemoteSiteCache(siteId);
				remoteSite = this.remoteSiteCache;
				remoteSiteInLocalFarm = this.cachedSiteInLocalFarm;
			}
		}

		// Token: 0x06011CD4 RID: 72916 RVA: 0x006E25DC File Offset: 0x006E07DC
		private void EnsureRemoteSiteCache(Guid siteId)
		{
			if (this.remoteSiteCache == null || this.remoteSiteCache.ID != siteId)
			{
				this.ClearSiteCache();
				this.remoteSiteCache = this.OpenSiteWithImpersonation(siteId, out this.cachedSiteInLocalFarm);
			}
		}

		// Token: 0x06011CD5 RID: 72917 RVA: 0x006E2614 File Offset: 0x006E0814
		private Collection<IRReference> GetReferences(int skip)
		{
			Collection<IRReference> collection;
			using (new SPMonitoredScope("SPUserTrackedItemSyncHelper.GetReferences"))
			{
				collection = this.storageManager.ReferenceReadAllItems(skip, (int)this.batchSize, "CompositeKey", true, false, true, true);
			}
			return collection;
		}

		// Token: 0x06011CD6 RID: 72918 RVA: 0x006E2668 File Offset: 0x006E0868
		private void ClearSiteCache()
		{
			if (this.remoteSiteCache != null)
			{
				this.remoteSiteCache.Dispose();
				this.remoteSiteCache = null;
			}
		}

		// Token: 0x06011CD7 RID: 72919 RVA: 0x006E2684 File Offset: 0x006E0884
		private void CheckUpdate(Guid remoteSiteId, List<IRReference> references, bool logOnly)
		{
			IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.Sharing_SharedWithMe_CheckUpdates, SPScenarioId.SharePoint, SPComponentId.Sharing, SPFeatureId.Sharing_SharedWithMe, SPPropertyId.SharePoint, null, true, null, default(Guid), default(Guid));
			try
			{
				SPSite spsite;
				bool flag;
				this.GetRemoteSiteInfo(remoteSiteId, out spsite, out flag);
				DateTime utcNow = DateTime.UtcNow;
				List<IRReference> list = new List<IRReference>();
				if (flag)
				{
					if (spsite != null)
					{
						SPSiteTrackedItemUpdateHelper updateHelper = this.GetUpdateHelper(spsite);
						list = updateHelper.GetUpdates(references, utcNow);
					}
					else
					{
						list = SPSiteTrackedItemUpdateHelper.CreateUpdatesForInaccessibleItems(references, utcNow);
					}
				}
				else
				{
					ULS.SendTraceTag(25473692U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Remote site is not in local farm.");
				}
				if (logOnly)
				{
					this.LogAllUpdates(list);
				}
				else
				{
					this.SaveAllUpdates(list, utcNow);
				}
				incomingRequestQosEvent.SetResult(QosErrorType.Success, "Successfully checked update.", 0, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25473694U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed to check update of items on site '{0}'. Error: {1}", new object[] { remoteSiteId, ex });
				incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Failed to check update.", 0, null);
			}
			finally
			{
				this.LogQosEvent(incomingRequestQosEvent);
			}
		}

		// Token: 0x06011CD8 RID: 72920 RVA: 0x006E27D4 File Offset: 0x006E09D4
		internal static Uri GetRequestUri(string sourceSiteUrl)
		{
			string text = SPUrlUtility.CombineUrl(sourceSiteUrl, "/_api/Microsoft.SharePoint.Internal.TrackedItemService.GetTrackedItemUpdatesForUser");
			return new Uri(text);
		}

		// Token: 0x06011CD9 RID: 72921 RVA: 0x006E27F4 File Offset: 0x006E09F4
		private Uri GetRequestUri(List<IRReference> references, out Guid remoteSiteTenantId)
		{
			IRReference irreference = null;
			foreach (IRReference irreference2 in references)
			{
				if (irreference == null || (irreference.LastSyncDateTime < irreference2.LastSyncDateTime && !string.IsNullOrEmpty(irreference2.RemoteItemSiteUrl)))
				{
					irreference = irreference2;
				}
			}
			if (irreference == null)
			{
				throw new InvalidOperationException("No reference can be found.");
			}
			if (string.IsNullOrEmpty(irreference.RemoteItemSiteUrl))
			{
				throw new InvalidOperationException("Cannot find remote site Url.");
			}
			remoteSiteTenantId = irreference.OwnerTenantId;
			return SPUserTrackedItemSyncHelper.GetRequestUri(irreference.RemoteItemSiteUrl);
		}

		// Token: 0x06011CDA RID: 72922 RVA: 0x006E28A0 File Offset: 0x006E0AA0
		private List<IRReference> GetUpdatesFromRemoteFarm(Guid targetTenantId, Uri requestUri, List<IRReference> references, DateTime syncDateTime, out Uri redirectUri)
		{
			HttpWebRequest httpWebRequest = this.CreateWebRequest(requestUri, targetTenantId, references, syncDateTime);
			List<IRReference> list;
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					using (Stream responseStream = httpWebResponse.GetResponseStream())
					{
						redirectUri = null;
						return SPUserTrackedItemSyncHelper.ParseResponseStream(responseStream);
					}
				}
				if (httpWebResponse.StatusCode != HttpStatusCode.MovedPermanently)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Unexpected status code {0} while getting tracked item updates from a remote site '{1}'", new object[] { httpWebResponse.StatusCode, requestUri });
					throw new InvalidOperationException(text);
				}
				redirectUri = new Uri(httpWebResponse.Headers[HttpResponseHeader.Location]);
				list = new List<IRReference>();
			}
			return list;
		}

		// Token: 0x06011CDB RID: 72923 RVA: 0x006E297C File Offset: 0x006E0B7C
		private List<IRReference> GetUpdatesFromRemoteFarm(List<IRReference> references, DateTime syncDateTime)
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(this.serviceContext, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_CheckUpdatesInRemoteFarm);
			List<IRReference> list;
			try
			{
				if (references.Count == 0)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.Success, "Item list is empty.", 0, null);
					list = new List<IRReference>();
				}
				else
				{
					List<IRReference> list2 = new List<IRReference>();
					Guid guid;
					Uri uri = this.GetRequestUri(references, out guid);
					try
					{
						int num = -1;
						Uri uri2 = null;
						do
						{
							list2 = this.GetUpdatesFromRemoteFarm(guid, uri, references, syncDateTime, out uri2);
							num++;
							uri = uri2;
						}
						while (num < 3 && uri2 != null);
						if (uri2 != null)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Cannot locate the remote site after {0} redirects.", new object[] { num });
							ULS.SendTraceTag(36545923U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
							throw new InvalidOperationException(text);
						}
						itemReferenceQosEvent.SetResult(QosErrorType.Success, "Updates are retrieved successfully. Redirect count: " + num, 0, null);
						list = list2;
					}
					catch (WebException ex)
					{
						HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
						if (httpWebResponse == null || httpWebResponse.StatusCode != HttpStatusCode.NotFound)
						{
							throw;
						}
						ULS.SendTraceTag(36545924U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find the remote site '{0}'.", new object[] { uri });
						list2 = SPSiteTrackedItemUpdateHelper.CreateUpdatesForInaccessibleItems(references, syncDateTime);
						itemReferenceQosEvent.SetResult(QosErrorType.Success, "User lost access to all items.", 0, null);
						list = list2;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36545925U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to get tracked item updates in remote farm. Error: {0}", new object[] { ex2 });
				itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Get unexpected failure.", 0, ex2.ToString());
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetUpdatesFromRemoteFarm", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncHelper.cs", 700);
			}
			return list;
		}

		// Token: 0x06011CDC RID: 72924 RVA: 0x006E2B70 File Offset: 0x006E0D70
		internal static List<IRReference> ParseResponseStream(Stream stream)
		{
			List<IRReference> list;
			using (TextReader textReader = new StreamReader(stream))
			{
				string text = textReader.ReadToEnd();
				Dictionary<string, Dictionary<string, string>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(text);
				list = JsonConvert.DeserializeObject<List<IRReference>>(dictionary["d"]["GetTrackedItemUpdatesForUser"]);
			}
			return list;
		}

		// Token: 0x06011CDD RID: 72925 RVA: 0x006E2BE4 File Offset: 0x006E0DE4
		private HttpWebRequest CreateWebRequest(Uri requestUri, Guid targetTenantId, List<IRReference> references, DateTime syncDateTime)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Accept = "application/json;odata=verbose";
			httpWebRequest.Method = "POST";
			httpWebRequest.AllowAutoRedirect = false;
			string requestPayload = this.GetRequestPayload(references, targetTenantId, syncDateTime);
			SPOAuth2BearerCredentials credentials = null;
			using (new SPServiceContextScope(this.serviceContext))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					credentials = SPOAuth2BearerCredentials.Create();
				});
			}
			credentials.CrossTenant = targetTenantId != this.CurrentTenantId;
			httpWebRequest.Credentials = credentials;
			httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Bearer";
			httpWebRequest.PreAuthenticate = true;
			using (Stream requestStream = httpWebRequest.GetRequestStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(requestStream))
				{
					streamWriter.Write(requestPayload);
				}
			}
			return httpWebRequest;
		}

		// Token: 0x06011CDE RID: 72926 RVA: 0x006E2D0C File Offset: 0x006E0F0C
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
			SPTrackedItemUpdatesRequest sptrackedItemUpdatesRequest = new SPTrackedItemUpdatesRequest
			{
				TrackedItemsAsJson = SPUserTrackedItemSyncHelper.ReferencesToJson(references),
				TimeStamp = syncDateTime
			};
			if (this.CurrentTenantId == targetTenantId)
			{
				sptrackedItemUpdatesRequest.UserLogin = this.UserLogin;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(this.UserEmail))
				{
					throw new InvalidOperationException("User email is missing.");
				}
				sptrackedItemUpdatesRequest.UserEmail = this.UserEmail;
			}
			return JsonConvert.SerializeObject(new Dictionary<string, SPTrackedItemUpdatesRequest> { { "request", sptrackedItemUpdatesRequest } });
		}

		// Token: 0x06011CDF RID: 72927 RVA: 0x006E2DB0 File Offset: 0x006E0FB0
		private static string ReferencesToJson(List<IRReference> references)
		{
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (IRReference irreference in references)
			{
				Dictionary<string, object> asDictionary = irreference.GetAsDictionary(false);
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{
						SPIRReference.IdField,
						asDictionary[SPIRReference.IdField]
					},
					{
						SPIRReference.RemoteItemUniqueIdField,
						asDictionary[SPIRReference.RemoteItemUniqueIdField]
					}
				};
				foreach (string text in SPIRReference.CompositeKeyFields)
				{
					dictionary.Add(text, asDictionary[text]);
				}
				foreach (string text2 in SPSiteTrackedItemUpdateHelper.FieldsToCheckUpdate)
				{
					if (asDictionary.ContainsKey(text2))
					{
						dictionary.Add(text2, asDictionary[text2]);
					}
				}
				list.Add(dictionary);
			}
			return JsonConvert.SerializeObject(list);
		}

		// Token: 0x06011CE0 RID: 72928 RVA: 0x006E2EC0 File Offset: 0x006E10C0
		private void LogAllUpdates(IList<IRReference> updates)
		{
			foreach (IRReference irreference in updates)
			{
				ULS.SendTraceTag(25473693U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Updating item [SiteId = '{0}', WebId = '{1}', ListId = '{2}', Id = '{3}']: Inaccessible = {4}", new object[] { irreference.RemoteItemSiteId, irreference.RemoteItemWebId, irreference.RemoteItemListId, irreference.RemoteItemItemId, irreference.Inaccessible });
			}
		}

		// Token: 0x06011CE1 RID: 72929 RVA: 0x006E2F68 File Offset: 0x006E1168
		private void SaveAllUpdates(IList<IRReference> updates, DateTime syncDateTime)
		{
			using (new SPMonitoredScope("SPUserTrackedItemSyncHelper.SaveAllUpdates"))
			{
				if (updates.Count > 0)
				{
					bool eventFiringDisabled = SPEventManager.EventFiringDisabled;
					if (!eventFiringDisabled)
					{
						SPEventManager.EventFiringDisabled = true;
					}
					try
					{
						foreach (IRReference irreference in updates)
						{
							if (SPSiteTrackedItemUpdateHelper.ShouldDeleteReference(irreference, syncDateTime))
							{
								if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncHelper.KillswitchHandleExternalItemInLocalFarm, "2/14/2018", "Handle external item in Sync Job"))
								{
									if (irreference.OwnerTenantId == this.CurrentTenantId)
									{
										this.storageManager.ReferenceDelete(irreference.ReferenceId);
									}
									else
									{
										ULS.SendTraceTag(36247450U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Skip deleting reference '{0}:{1}:{2}' since it is not in local tenant.", new object[] { irreference.OwnerTenantId, irreference.RemoteItemSiteId, irreference.RemoteItemItemUniqueId });
									}
								}
								else
								{
									this.storageManager.ReferenceDelete(irreference.ReferenceId);
								}
							}
							else
							{
								this.storageManager.ReferenceUpdate(irreference);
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
					ULS.SendTraceTag(34627847U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully updated {0} references.", new object[] { updates.Count });
				}
			}
		}

		// Token: 0x0400BA61 RID: 47713
		private const uint DefaultBatchSize = 100U;

		// Token: 0x0400BA62 RID: 47714
		private const uint MaxBatchSize = 5000U;

		// Token: 0x0400BA63 RID: 47715
		private const int MaxRedirectCount = 3;

		// Token: 0x0400BA64 RID: 47716
		internal static readonly Guid KillswitchHandleExternalItemInLocalFarm = new Guid("{EB287B1F-3328-4F2F-AE65-326A30558F64}");

		// Token: 0x0400BA65 RID: 47717
		internal static readonly Guid KillswitchAddServiceContextToConstructor = new Guid("{BA96EC6B-F174-47D7-8C9D-28B9788AFE9B}");

		// Token: 0x0400BA66 RID: 47718
		private SPSite remoteSiteCache;

		// Token: 0x0400BA67 RID: 47719
		private bool cachedSiteInLocalFarm;

		// Token: 0x0400BA68 RID: 47720
		private Guid mySiteId;

		// Token: 0x0400BA69 RID: 47721
		private readonly IIRStorageManager storageManager;

		// Token: 0x0400BA6A RID: 47722
		private readonly SPServiceContext serviceContext;

		// Token: 0x0400BA6B RID: 47723
		private readonly uint batchSize;

		// Token: 0x0400BA6C RID: 47724
		private static readonly Guid CheckSiteMoveKillswitch = new Guid("{045B983E-B31B-4743-9BA0-8D009A4B8B3F}");
	}
}
