using System;
using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.MicroService.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200210C RID: 8460
	internal class SPUnifiedAppsDistributedCacheUtils
	{
		// Token: 0x170063A1 RID: 25505
		// (get) Token: 0x06014C3A RID: 85050 RVA: 0x0080155F File Offset: 0x007FF75F
		internal static bool EnablePrefetchAndCacheSSRForPowerPoint
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnablePrefetchAndCacheSSRForPowerPoint);
			}
		}

		// Token: 0x170063A2 RID: 25506
		// (get) Token: 0x06014C3B RID: 85051 RVA: 0x0080156B File Offset: 0x007FF76B
		internal static bool EnablePrefetchAndCacheSSRForVisio
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnablePrefetchAndCacheSSRForVisio);
			}
		}

		// Token: 0x170063A3 RID: 25507
		// (get) Token: 0x06014C3C RID: 85052 RVA: 0x00801577 File Offset: 0x007FF777
		internal static bool EnablePrefetchAndCacheSSRForExcel
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnablePrefetchAndCacheSSRForExcel);
			}
		}

		// Token: 0x170063A4 RID: 25508
		// (get) Token: 0x06014C3D RID: 85053 RVA: 0x00801583 File Offset: 0x007FF783
		internal static bool RecordBundleGenerationReason
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPUnifiedAppsDistributedCacheUtils.RecordBundleGenerationReasonKillSwitch, "03/15/2018", "RecordBundleGenerationReason");
			}
		}

		// Token: 0x170063A5 RID: 25509
		// (get) Token: 0x06014C3E RID: 85054 RVA: 0x0080159C File Offset: 0x007FF79C
		internal static bool ForceRegenerateBundle
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPUnifiedAppsDistributedCacheUtils.ForceRegenerateBundleKillSwitch, "03/17/2018", "ForceRegenerateBundle");
			}
		}

		// Token: 0x170063A6 RID: 25510
		// (get) Token: 0x06014C3F RID: 85055 RVA: 0x008015B5 File Offset: 0x007FF7B5
		internal static bool MakePrefetchCapableForAllDocTypes
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypesKillSwitch, "03/19/2018", "MakePrefetchCapableForAllDocTypes");
			}
		}

		// Token: 0x170063A7 RID: 25511
		// (get) Token: 0x06014C40 RID: 85056 RVA: 0x008015CE File Offset: 0x007FF7CE
		internal static bool SendCAndETagsForForceRegenerateBundle
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPUnifiedAppsDistributedCacheUtils.SendCAndETagsForForceRegenerateBundleKillSwitch, "04/12/2018", "SendCAndETagsForForceRegenerateBundle");
			}
		}

		// Token: 0x06014C41 RID: 85057 RVA: 0x008015E8 File Offset: 0x007FF7E8
		internal static Guid GetStreamIdGuidByDocType(string docType)
		{
			string text;
			switch (text = docType.ToUpperInvariant())
			{
			case ".DOCX":
				return SPConstants.StreamIdGuidForWordSSR;
			case ".ODP":
			case ".POT":
			case ".POTM":
			case ".POTX":
			case ".PPS":
			case ".PPSX":
			case ".PPT":
			case ".PPTM":
			case ".PPTX":
				return SPConstants.StreamIdGuidForPowerPointSSR;
			case ".VSDX":
			case ".VSD":
			case ".VSDM":
				return SPConstants.StreamIdGuidForVisioSSR;
			case ".XLSX":
			case ".XLSM":
			case ".XLSB":
				return SPConstants.StreamIdGuidForExcelSSR;
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not support type: {0}", new object[] { docType }));
		}

		// Token: 0x06014C42 RID: 85058 RVA: 0x00801774 File Offset: 0x007FF974
		internal static uint GetStreamIdIndexByDocType(string docType)
		{
			string text;
			switch (text = docType.ToUpperInvariant())
			{
			case ".DOCX":
				return 0U;
			case ".ODP":
			case ".POT":
			case ".POTM":
			case ".POTX":
			case ".PPS":
			case ".PPSX":
			case ".PPT":
			case ".PPTM":
			case ".PPTX":
				return 0U;
			case ".VSDX":
			case ".VSD":
			case ".VSDM":
				return 0U;
			case ".XLSX":
			case ".XLSM":
			case ".XLSB":
				return 1U;
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not support type: {0}", new object[] { docType }));
		}

		// Token: 0x06014C43 RID: 85059 RVA: 0x008018F0 File Offset: 0x007FFAF0
		internal static bool IsPrefetchSupportedStreamGuid(Guid streamIdGuid)
		{
			return SPConstants.StreamIdGuidForWordSSR.Equals(streamIdGuid) || (SPConstants.StreamIdGuidForPowerPointSSR.Equals(streamIdGuid) && SPUnifiedAppsDistributedCacheUtils.EnablePrefetchAndCacheSSRForPowerPoint) || (SPConstants.StreamIdGuidForVisioSSR.Equals(streamIdGuid) && SPUnifiedAppsDistributedCacheUtils.EnablePrefetchAndCacheSSRForVisio) || (SPConstants.StreamIdGuidForExcelSSR.Equals(streamIdGuid) && SPUnifiedAppsDistributedCacheUtils.EnablePrefetchAndCacheSSRForExcel);
		}

		// Token: 0x06014C44 RID: 85060 RVA: 0x00801954 File Offset: 0x007FFB54
		internal static bool IsPrefetchSupportedDocType(string docType)
		{
			string text;
			switch (text = docType.ToUpperInvariant())
			{
			case ".DOCX":
				return true;
			case ".ODP":
			case ".POT":
			case ".POTM":
			case ".POTX":
			case ".PPS":
			case ".PPSX":
			case ".PPT":
			case ".PPTM":
			case ".PPTX":
				return SPUnifiedAppsDistributedCacheUtils.EnablePrefetchAndCacheSSRForPowerPoint;
			case ".VSDX":
			case ".VSD":
			case ".VSDM":
				return SPUnifiedAppsDistributedCacheUtils.EnablePrefetchAndCacheSSRForVisio;
			case ".XLSX":
			case ".XLSM":
			case ".XLSB":
				return SPUnifiedAppsDistributedCacheUtils.EnablePrefetchAndCacheSSRForExcel;
			}
			return false;
		}

		// Token: 0x06014C45 RID: 85061 RVA: 0x00801AC0 File Offset: 0x007FFCC0
		internal static bool ShouldLookupCacheSSRForUnifiedApps(Guid streamIdGuid)
		{
			try
			{
				if (SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypes)
				{
					if (!SPUnifiedAppsDistributedCacheUtils.IsPrefetchSupportedStreamGuid(streamIdGuid))
					{
						return false;
					}
				}
				else if (!SPConstants.StreamIdGuidForWordSSR.Equals(streamIdGuid))
				{
					return false;
				}
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.Request != null)
				{
					HttpRequest request = httpContext.Request;
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.Url.Query);
					return string.Equals(nameValueCollection["usecachedssr"], "1", StringComparison.OrdinalIgnoreCase);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24261957U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ShouldLookupCacheSSRForUnifiedApps: failed with error:{0}", new object[] { ex });
			}
			return false;
		}

		// Token: 0x06014C46 RID: 85062 RVA: 0x00801B7C File Offset: 0x007FFD7C
		internal static string GetPrefetchAndCacheSSRCorrelationId()
		{
			try
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.Request != null)
				{
					HttpRequest request = httpContext.Request;
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.Url.Query);
					return nameValueCollection["prefetchSSRCorrelationId"];
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24462923U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetPrefetchAndCacheSSRCorrelationId: failed with error:{0}", new object[] { ex });
			}
			return string.Empty;
		}

		// Token: 0x06014C47 RID: 85063 RVA: 0x00801C04 File Offset: 0x007FFE04
		internal static void AddWopiDiagnosticsHeader(HttpContext httpCtx)
		{
			try
			{
				if (httpCtx != null && httpCtx.Items.Contains("WOPIDiagnosticsDataKey"))
				{
					ConcurrentDictionary<string, object> concurrentDictionary = httpCtx.Items["WOPIDiagnosticsDataKey"] as ConcurrentDictionary<string, object>;
					string text = JsonConvert.SerializeObject(concurrentDictionary);
					httpCtx.Response.Headers["X-WOPI-Diagnostics"] = text;
					ULS.SendTraceTag(24437519U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AddWopiDiagnosticsHeader: Successfully added WopiDiagnostics headers");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24437520U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AddWopiDiagnosticsHeader: failed with error:{0}", new object[] { ex });
			}
		}

		// Token: 0x06014C48 RID: 85064 RVA: 0x00801CA8 File Offset: 0x007FFEA8
		internal static void AddWopiDiagnosticsData(string key, object value)
		{
			try
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					ConcurrentDictionary<string, object> concurrentDictionary;
					if (httpContext.Items.Contains("WOPIDiagnosticsDataKey"))
					{
						concurrentDictionary = httpContext.Items["WOPIDiagnosticsDataKey"] as ConcurrentDictionary<string, object>;
					}
					else
					{
						concurrentDictionary = new ConcurrentDictionary<string, object>();
					}
					concurrentDictionary[key] = value;
					httpContext.Items["WOPIDiagnosticsDataKey"] = concurrentDictionary;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24437521U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AddWopiDiagnosticsData: failed with error:{0}", new object[] { ex });
			}
		}

		// Token: 0x06014C49 RID: 85065 RVA: 0x00801D40 File Offset: 0x007FFF40
		internal static bool TryPrefetchAndCacheSSRForUnifiedApps(string webUrl, Guid fileUniqueId, Guid streamIdGuid, uint streamIdIndex, string prefetchAndCacheSSRCorrelationId, Guid listId, Guid itemId, string fileType, SPFileLevel itemLevel, string mediaTAGenerateSSRUrl)
		{
			SPUnifiedAppsSSRFetchQosEvent spunifiedAppsSSRFetchQosEvent = null;
			try
			{
				ULS.SendTraceTag(24261958U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Starting... (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
				if (string.IsNullOrWhiteSpace(webUrl))
				{
					throw new ArgumentException("webUrl");
				}
				if (fileUniqueId == Guid.Empty)
				{
					throw new ArgumentException("fileUniqueId");
				}
				if (streamIdGuid == Guid.Empty)
				{
					throw new ArgumentException("streamIdGuid");
				}
				using (SPSite spsite = new SPSite(webUrl))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						SPFile file = spweb.GetFile(fileUniqueId);
						if (file == null)
						{
							ULS.SendTraceTag(24261959U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "PrefetchAndCacheSSRForUnifiedApps: Unable to fetch SPFile object.(prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
							return false;
						}
						ULS.SendTraceTag(24261960U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Starting SSR fetch...(prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
						Stream stream = file.GetStream(new SPFileLevel?(file.Level), "/preview/", streamIdGuid, streamIdIndex);
						spunifiedAppsSSRFetchQosEvent = new SPUnifiedAppsSSRFetchQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsPrefetchSSRStatus);
						spunifiedAppsSSRFetchQosEvent.UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
						spunifiedAppsSSRFetchQosEvent.DocId = fileUniqueId.ToString();
						spunifiedAppsSSRFetchQosEvent.DocExt = Path.GetExtension(file.Name);
						spunifiedAppsSSRFetchQosEvent.DocLevel = file.Level.ToString();
						DateTime timeCreated = file.TimeCreated;
						spunifiedAppsSSRFetchQosEvent.DocCreatedTimeUTC = file.TimeCreated.ToString("o", CultureInfo.InvariantCulture);
						DateTime timeLastModified = file.TimeLastModified;
						spunifiedAppsSSRFetchQosEvent.DocLastModifiedTimeUTC = file.TimeLastModified.ToString("o", CultureInfo.InvariantCulture);
						if (stream == Stream.Null || stream.Length <= 0L)
						{
							uint num = TaggingUtilities.ReserveTag(24261961U);
							ULS.SendTraceTag(num, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "PrefetchAndCacheSSRForUnifiedApps: SSR stream is empty or null. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}), (DocId = {4}), (DocExtn = {5})", new object[]
							{
								prefetchAndCacheSSRCorrelationId,
								file.TimeCreated,
								file.TimeLastModified,
								file.Level,
								fileUniqueId,
								Path.GetExtension(file.Name)
							});
							spunifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRNotFoundInStore";
							SPLogger.LogEvent(spunifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 456);
							SPUnifiedAppsDistributedCacheUtils.GenerateSSROnDemand(webUrl, mediaTAGenerateSSRUrl, prefetchAndCacheSSRCorrelationId);
							return false;
						}
						if (stream.Length >= 2097152L)
						{
							ULS.SendTraceTag(24261962U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "PrefetchAndCacheSSRForUnifiedApps: SSR stream is too big! size {0} bytes. Skipping caching! (prefetchAndCacheSSRCorrelationId = {1})", new object[] { stream.Length, prefetchAndCacheSSRCorrelationId });
							spunifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream.Length;
							spunifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRFoundInStore";
							SPLogger.LogEvent(spunifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 475);
							return false;
						}
						ULS.SendTraceTag(24261963U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Successfully fetched SSR of size {0} bytes.  (prefetchAndCacheSSRCorrelationId = {1})", new object[] { stream.Length, prefetchAndCacheSSRCorrelationId });
						spunifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream.Length;
						spunifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRFoundInStore";
						SPLogger.LogEvent(spunifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 488);
						ULS.SendTraceTag(24261964U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Caching SSR...(prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
						byte[] array = SPUnifiedAppsDistributedCacheUtils.ConvertSSRStreamToByteArray(stream);
						string text = SPUnifiedAppsDistributedCacheUtils.GenerateCacheKey(file, streamIdGuid);
						ULS.SendTraceTag(24641747U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: (prefetchAndCacheSSRCorrelationId = {0}) , (CacheKey = {1})", new object[] { prefetchAndCacheSSRCorrelationId, text });
						bool flag = SPUnifiedAppsDistributedCache.TryPut(text, array, prefetchAndCacheSSRCorrelationId, 2);
						if (flag)
						{
							ULS.SendTraceTag(24261965U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Successfully cached SSR. (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
							return true;
						}
						ULS.SendTraceTag(24261966U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "PrefetchAndCacheSSRForUnifiedApps: failed to cache SSR. (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24261967U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "PrefetchAndCacheSSRForUnifiedApps: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", new object[] { prefetchAndCacheSSRCorrelationId, ex });
				spunifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRUnknown";
				SPLogger.LogEvent(spunifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 546);
			}
			return false;
		}

		// Token: 0x06014C4A RID: 85066 RVA: 0x00802200 File Offset: 0x00800400
		internal static Stream GetSSRForUnifiedAppsFromCache(SPFile spFile, Guid streamIdGuid)
		{
			string text = string.Empty;
			try
			{
				if (spFile == null)
				{
					throw new ArgumentException("spFile");
				}
				text = SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId();
				ULS.SendTraceTag(24261968U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetSSRForUnifiedAppsFromCache: Getting SSR from cache...(prefetchAndCacheSSRCorrelationId = {0})", new object[] { text });
				string text2 = SPUnifiedAppsDistributedCacheUtils.GenerateCacheKey(spFile, streamIdGuid);
				ULS.SendTraceTag(24641748U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: (prefetchAndCacheSSRCorrelationId = {0}) , (CacheKey = {1})", new object[] { text, text2 });
				byte[] cacheObject = SPUnifiedAppsDistributedCache.GetCacheObject(text2, text);
				if (cacheObject == null)
				{
					ULS.SendTraceTag(24261969U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetSSRForUnifiedAppsFromCache: SSR is not present in cache. (prefetchAndCacheSSRCorrelationId = {0})", new object[] { text });
					return null;
				}
				ULS.SendTraceTag(24261970U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetSSRForUnifiedAppsFromCache: Successfully found SSR from cache. (prefetchAndCacheSSRCorrelationId = {0})", new object[] { text });
				return new MemoryStream(cacheObject);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24261971U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetSSRForUnifiedAppsFromCache: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", new object[] { text, ex });
			}
			return null;
		}

		// Token: 0x06014C4B RID: 85067 RVA: 0x0080232C File Offset: 0x0080052C
		private static byte[] ConvertSSRStreamToByteArray(Stream s)
		{
			if (s == Stream.Null || s.Length <= 0L)
			{
				return null;
			}
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				s.CopyTo(memoryStream);
				memoryStream.Flush();
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06014C4C RID: 85068 RVA: 0x00802384 File Offset: 0x00800584
		private static string GenerateCacheKey(SPFile file, Guid streamIdGuid)
		{
			if (file == null)
			{
				throw new ArgumentException("file");
			}
			return string.Concat(new string[]
			{
				file.UniqueId.ToString(),
				"_",
				file.SiteId.ToString(),
				"_",
				streamIdGuid.ToString(),
				"_",
				file.ContentTag
			});
		}

		// Token: 0x06014C4D RID: 85069 RVA: 0x0080240C File Offset: 0x0080060C
		internal static void SignalToGenerateSSR(string webUrl, Guid fileUniqueId, string prefetchAndCacheSSRCorrelationId)
		{
			try
			{
				ULS.SendTraceTag(24687318U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR: Starting... (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
				if (string.IsNullOrWhiteSpace(webUrl))
				{
					throw new ArgumentException("webUrl");
				}
				if (fileUniqueId == Guid.Empty)
				{
					throw new ArgumentException("fileUniqueId");
				}
				using (SPSite spsite = new SPSite(webUrl))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						SPFile file = spweb.GetFile(fileUniqueId);
						if (file == null)
						{
							ULS.SendTraceTag(24687319U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "SignalToGenerateSSR: Unable to fetch SPFile object.(prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
						}
						else
						{
							string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
							{
								new Uri(webUrl).GetLeftPart(UriPartial.Authority),
								file.ServerRelativeUrl.TrimStart(new char[] { '/' })
							});
							SPMediaAnalysisDataContract spmediaAnalysisDataContract = new SPMediaAnalysisDataContract(file.WebId, file.SiteId, file.DocumentLibraryId, file.UniqueId, webUrl, text, SPFilePostProcessorWorkItemSourceAction.OnDemandForUnifiedApps, file.Level, 1033U);
							Guid guid = spsite.SiteSubscription.Id;
							ULS.SendTraceTag(24687320U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR:: Getting S2S OAuth2BearerCredential (prefetchAndCacheSSRCorrelationId = {0}) for realm {1}", new object[] { prefetchAndCacheSSRCorrelationId, guid });
							ICredentials spcredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(spsite.WebApplication, guid);
							ULS.SendTraceTag(24687321U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR:: sending signal (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
							MediaTAServiceManager.SendAnalysisRequest(spmediaAnalysisDataContract, spcredentialForAppOnly, 3);
							ULS.SendTraceTag(24687322U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR:: successfully sent signal (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24687323U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SignalToGenerateSSR: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", new object[] { prefetchAndCacheSSRCorrelationId, ex });
			}
		}

		// Token: 0x06014C4E RID: 85070 RVA: 0x0080265C File Offset: 0x0080085C
		internal static void GenerateSSROnDemand(string webUrl, string mediaTAGenerateSSRUrl, string prefetchAndCacheSSRCorrelationId)
		{
			SPUnifiedAppsSSRGenerationQosEvent spunifiedAppsSSRGenerationQosEvent = new SPUnifiedAppsSSRGenerationQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsSSRGenerationStatus);
			try
			{
				ULS.SendTraceTag(26023498U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand: Starting... (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
				if (string.IsNullOrWhiteSpace(webUrl))
				{
					throw new ArgumentException("webUrl");
				}
				if (string.IsNullOrWhiteSpace(mediaTAGenerateSSRUrl))
				{
					throw new ArgumentException("mediaTAGenerateSSRUrl");
				}
				using (SPSite spsite = new SPSite(webUrl))
				{
					Guid guid = spsite.SiteSubscription.Id;
					ULS.SendTraceTag(26023499U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand:: Getting S2S OAuth2BearerCredential (prefetchAndCacheSSRCorrelationId = {0}) for (realm = {1})", new object[] { prefetchAndCacheSSRCorrelationId, guid });
					ICredentials spcredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(spsite.WebApplication, guid);
					ULS.SendTraceTag(26023500U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand:: making request to meTA service (prefetchAndCacheSSRCorrelationId = {0}) (officeBundleGenerateUrl = {1})", new object[] { prefetchAndCacheSSRCorrelationId, mediaTAGenerateSSRUrl });
					HttpWebRequest httpWebRequest = (HttpWebRequest)MicroServiceUtilities.CreateWebRequestToMicroservice(mediaTAGenerateSSRUrl, MicroServiceUtilities.RequestType.GET, null, spcredentialForAppOnly, 600000, "application/json;odata=verbose", false);
					if (httpWebRequest != null)
					{
						httpWebRequest.UserAgent = "SP-GenerateSSROnDemand";
					}
					spunifiedAppsSSRGenerationQosEvent.UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
					using (WebResponse response = httpWebRequest.GetResponse())
					{
						HttpStatusCode statusCode = ((HttpWebResponse)response).StatusCode;
						if (statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NoContent)
						{
							ULS.SendTraceTag(26023501U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand:: request to meTa service is successful with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", new object[]
							{
								statusCode.ToString(),
								prefetchAndCacheSSRCorrelationId
							});
							spunifiedAppsSSRGenerationQosEvent.Status = "OnDemandSyncSuccess";
						}
						else
						{
							ULS.SendTraceTag(26023502U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GenerateSSROnDemand:: request to meTa service failed with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", new object[]
							{
								statusCode.ToString(),
								prefetchAndCacheSSRCorrelationId
							});
							spunifiedAppsSSRGenerationQosEvent.Status = "OnDemandSyncFailure";
						}
						spunifiedAppsSSRGenerationQosEvent.HttpStatus = statusCode.ToString();
						SPLogger.LogEvent(spunifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "GenerateSSROnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 839);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(26023503U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GenerateSSROnDemand: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", new object[] { prefetchAndCacheSSRCorrelationId, ex });
				spunifiedAppsSSRGenerationQosEvent.Status = "OnDemandSyncUnknown";
				SPLogger.LogEvent(spunifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "GenerateSSROnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 852);
			}
		}

		// Token: 0x06014C4F RID: 85071 RVA: 0x00802900 File Offset: 0x00800B00
		internal static void ExtendSSRExpiryOnDemand(string webUrl, string mediaTAGenerateSSRUrl, string prefetchAndCacheSSRCorrelationId)
		{
			SPUnifiedAppsSSRGenerationQosEvent spunifiedAppsSSRGenerationQosEvent = new SPUnifiedAppsSSRGenerationQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsExtendExpiryStatus);
			try
			{
				ULS.SendTraceTag(35143837U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand: Starting... (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
				if (string.IsNullOrWhiteSpace(webUrl))
				{
					throw new ArgumentException("webUrl");
				}
				if (string.IsNullOrWhiteSpace(mediaTAGenerateSSRUrl))
				{
					throw new ArgumentException("mediaTAGenerateSSRUrl");
				}
				using (SPSite spsite = new SPSite(webUrl))
				{
					Guid guid = spsite.SiteSubscription.Id;
					ULS.SendTraceTag(35143838U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand:: Getting S2S OAuth2BearerCredential (prefetchAndCacheSSRCorrelationId = {0}) for (realm = {1})", new object[] { prefetchAndCacheSSRCorrelationId, guid });
					ICredentials spcredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(spsite.WebApplication, guid);
					ULS.SendTraceTag(35143839U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand:: making request to meTA service (prefetchAndCacheSSRCorrelationId = {0}) (officeBundleGenerateUrl = {1})", new object[] { prefetchAndCacheSSRCorrelationId, mediaTAGenerateSSRUrl });
					HttpWebRequest httpWebRequest = (HttpWebRequest)MicroServiceUtilities.CreateWebRequestToMicroservice(mediaTAGenerateSSRUrl, MicroServiceUtilities.RequestType.GET, null, spcredentialForAppOnly, 600000, "application/json;odata=verbose", false);
					if (httpWebRequest != null)
					{
						httpWebRequest.UserAgent = "SP-ExtendSSRExpiryOnDemand";
					}
					spunifiedAppsSSRGenerationQosEvent.UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
					using (WebResponse response = httpWebRequest.GetResponse())
					{
						HttpStatusCode statusCode = ((HttpWebResponse)response).StatusCode;
						if (statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NoContent)
						{
							ULS.SendTraceTag(35143840U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand:: request to meTa service is successful with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", new object[]
							{
								statusCode.ToString(),
								prefetchAndCacheSSRCorrelationId
							});
							spunifiedAppsSSRGenerationQosEvent.Status = "OnDemandExtendExpirySuccess";
						}
						else
						{
							ULS.SendTraceTag(35143841U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ExtendSSRExpiryOnDemand:: request to meTa service failed with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", new object[]
							{
								statusCode.ToString(),
								prefetchAndCacheSSRCorrelationId
							});
							spunifiedAppsSSRGenerationQosEvent.Status = "OnDemandExtendExpiryFailure";
						}
						spunifiedAppsSSRGenerationQosEvent.HttpStatus = statusCode.ToString();
						SPLogger.LogEvent(spunifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "ExtendSSRExpiryOnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 948);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35143842U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ExtendSSRExpiryOnDemand: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", new object[] { prefetchAndCacheSSRCorrelationId, ex });
				spunifiedAppsSSRGenerationQosEvent.Status = "OnDemandExtendExpiryUnknown";
				SPLogger.LogEvent(spunifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "ExtendSSRExpiryOnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 961);
			}
		}

		// Token: 0x0400D808 RID: 55304
		internal const string GenerateSSROnDemandUserAgent = "SP-GenerateSSROnDemand";

		// Token: 0x0400D809 RID: 55305
		internal const int GenerateSSROnDemandRequestTimeOutInMs = 600000;

		// Token: 0x0400D80A RID: 55306
		private const int ExtendSSRExpiryOnDemandRequestTimeOutInMs = 600000;

		// Token: 0x0400D80B RID: 55307
		private const string ExtendSSRExpiryOnDemandUserAgent = "SP-ExtendSSRExpiryOnDemand";

		// Token: 0x0400D80C RID: 55308
		private static readonly Guid RecordBundleGenerationReasonKillSwitch = new Guid("e08b5684-bc00-47d4-bc06-c3c92232f9fc");

		// Token: 0x0400D80D RID: 55309
		private static readonly Guid ForceRegenerateBundleKillSwitch = new Guid("e386ae6a-cc0e-405f-9b7d-ad9a6e8a9fda");

		// Token: 0x0400D80E RID: 55310
		private static readonly Guid MakePrefetchCapableForAllDocTypesKillSwitch = new Guid("9a797589-c97f-48fa-8cd1-1e8f151cd1b6");

		// Token: 0x0400D80F RID: 55311
		private static readonly Guid SendCAndETagsForForceRegenerateBundleKillSwitch = new Guid("efd94dde-2450-4532-a846-622b83463395");
	}
}
