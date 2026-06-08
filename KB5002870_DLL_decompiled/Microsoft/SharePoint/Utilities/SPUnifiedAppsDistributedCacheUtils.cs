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

namespace Microsoft.SharePoint.Utilities;

internal class SPUnifiedAppsDistributedCacheUtils
{
	internal const string GenerateSSROnDemandUserAgent = "SP-GenerateSSROnDemand";

	internal const int GenerateSSROnDemandRequestTimeOutInMs = 600000;

	private const int ExtendSSRExpiryOnDemandRequestTimeOutInMs = 600000;

	private const string ExtendSSRExpiryOnDemandUserAgent = "SP-ExtendSSRExpiryOnDemand";

	private static readonly Guid RecordBundleGenerationReasonKillSwitch = new Guid("e08b5684-bc00-47d4-bc06-c3c92232f9fc");

	private static readonly Guid ForceRegenerateBundleKillSwitch = new Guid("e386ae6a-cc0e-405f-9b7d-ad9a6e8a9fda");

	private static readonly Guid MakePrefetchCapableForAllDocTypesKillSwitch = new Guid("9a797589-c97f-48fa-8cd1-1e8f151cd1b6");

	private static readonly Guid SendCAndETagsForForceRegenerateBundleKillSwitch = new Guid("efd94dde-2450-4532-a846-622b83463395");

	internal static bool EnablePrefetchAndCacheSSRForPowerPoint => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnablePrefetchAndCacheSSRForPowerPoint);

	internal static bool EnablePrefetchAndCacheSSRForVisio => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnablePrefetchAndCacheSSRForVisio);

	internal static bool EnablePrefetchAndCacheSSRForExcel => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnablePrefetchAndCacheSSRForExcel);

	internal static bool RecordBundleGenerationReason => !SPKillSwitch.IsActivated(RecordBundleGenerationReasonKillSwitch, "03/15/2018", "RecordBundleGenerationReason");

	internal static bool ForceRegenerateBundle => !SPKillSwitch.IsActivated(ForceRegenerateBundleKillSwitch, "03/17/2018", "ForceRegenerateBundle");

	internal static bool MakePrefetchCapableForAllDocTypes => !SPKillSwitch.IsActivated(MakePrefetchCapableForAllDocTypesKillSwitch, "03/19/2018", "MakePrefetchCapableForAllDocTypes");

	internal static bool SendCAndETagsForForceRegenerateBundle => !SPKillSwitch.IsActivated(SendCAndETagsForForceRegenerateBundleKillSwitch, "04/12/2018", "SendCAndETagsForForceRegenerateBundle");

	internal static Guid GetStreamIdGuidByDocType(string docType)
	{
		switch (docType.ToUpperInvariant())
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
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not support type: {0}", new object[1] { docType }));
		}
	}

	internal static uint GetStreamIdIndexByDocType(string docType)
	{
		switch (docType.ToUpperInvariant())
		{
		case ".DOCX":
			return 0u;
		case ".ODP":
		case ".POT":
		case ".POTM":
		case ".POTX":
		case ".PPS":
		case ".PPSX":
		case ".PPT":
		case ".PPTM":
		case ".PPTX":
			return 0u;
		case ".VSDX":
		case ".VSD":
		case ".VSDM":
			return 0u;
		case ".XLSX":
		case ".XLSM":
		case ".XLSB":
			return 1u;
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not support type: {0}", new object[1] { docType }));
		}
	}

	internal static bool IsPrefetchSupportedStreamGuid(Guid streamIdGuid)
	{
		if (!SPConstants.StreamIdGuidForWordSSR.Equals(streamIdGuid) && (!SPConstants.StreamIdGuidForPowerPointSSR.Equals(streamIdGuid) || !EnablePrefetchAndCacheSSRForPowerPoint) && (!SPConstants.StreamIdGuidForVisioSSR.Equals(streamIdGuid) || !EnablePrefetchAndCacheSSRForVisio))
		{
			if (SPConstants.StreamIdGuidForExcelSSR.Equals(streamIdGuid))
			{
				return EnablePrefetchAndCacheSSRForExcel;
			}
			return false;
		}
		return true;
	}

	internal static bool IsPrefetchSupportedDocType(string docType)
	{
		switch (docType.ToUpperInvariant())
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
			return EnablePrefetchAndCacheSSRForPowerPoint;
		case ".VSDX":
		case ".VSD":
		case ".VSDM":
			return EnablePrefetchAndCacheSSRForVisio;
		case ".XLSX":
		case ".XLSM":
		case ".XLSB":
			return EnablePrefetchAndCacheSSRForExcel;
		default:
			return false;
		}
	}

	internal static bool ShouldLookupCacheSSRForUnifiedApps(Guid streamIdGuid)
	{
		try
		{
			if (MakePrefetchCapableForAllDocTypes)
			{
				if (!IsPrefetchSupportedStreamGuid(streamIdGuid))
				{
					return false;
				}
			}
			else if (!SPConstants.StreamIdGuidForWordSSR.Equals(streamIdGuid))
			{
				return false;
			}
			HttpContext current = HttpContext.Current;
			if (current != null && current.Request != null)
			{
				HttpRequest request = current.Request;
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.Url.Query);
				return string.Equals(nameValueCollection["usecachedssr"], "1", StringComparison.OrdinalIgnoreCase);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24261957u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ShouldLookupCacheSSRForUnifiedApps: failed with error:{0}", ex);
		}
		return false;
	}

	internal static string GetPrefetchAndCacheSSRCorrelationId()
	{
		try
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.Request != null)
			{
				HttpRequest request = current.Request;
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.Url.Query);
				return nameValueCollection["prefetchSSRCorrelationId"];
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24462923u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetPrefetchAndCacheSSRCorrelationId: failed with error:{0}", ex);
		}
		return string.Empty;
	}

	internal static void AddWopiDiagnosticsHeader(HttpContext httpCtx)
	{
		try
		{
			if (httpCtx != null && httpCtx.Items.Contains("WOPIDiagnosticsDataKey"))
			{
				ConcurrentDictionary<string, object> concurrentDictionary = httpCtx.Items["WOPIDiagnosticsDataKey"] as ConcurrentDictionary<string, object>;
				string value = JsonConvert.SerializeObject((object)concurrentDictionary);
				httpCtx.Response.Headers["X-WOPI-Diagnostics"] = value;
				ULS.SendTraceTag(24437519u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AddWopiDiagnosticsHeader: Successfully added WopiDiagnostics headers");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24437520u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AddWopiDiagnosticsHeader: failed with error:{0}", ex);
		}
	}

	internal static void AddWopiDiagnosticsData(string key, object value)
	{
		try
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				ConcurrentDictionary<string, object> concurrentDictionary = null;
				concurrentDictionary = ((!current.Items.Contains("WOPIDiagnosticsDataKey")) ? new ConcurrentDictionary<string, object>() : (current.Items["WOPIDiagnosticsDataKey"] as ConcurrentDictionary<string, object>));
				concurrentDictionary[key] = value;
				current.Items["WOPIDiagnosticsDataKey"] = concurrentDictionary;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24437521u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AddWopiDiagnosticsData: failed with error:{0}", ex);
		}
	}

	internal static bool TryPrefetchAndCacheSSRForUnifiedApps(string webUrl, Guid fileUniqueId, Guid streamIdGuid, uint streamIdIndex, string prefetchAndCacheSSRCorrelationId, Guid listId, Guid itemId, string fileType, SPFileLevel itemLevel, string mediaTAGenerateSSRUrl)
	{
		SPUnifiedAppsSSRFetchQosEvent sPUnifiedAppsSSRFetchQosEvent = null;
		try
		{
			ULS.SendTraceTag(24261958u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Starting... (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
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
			using SPSite sPSite = new SPSite(webUrl);
			using SPWeb sPWeb = sPSite.OpenWeb();
			SPFile file = sPWeb.GetFile(fileUniqueId);
			if (file == null)
			{
				ULS.SendTraceTag(24261959u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "PrefetchAndCacheSSRForUnifiedApps: Unable to fetch SPFile object.(prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
				return false;
			}
			ULS.SendTraceTag(24261960u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Starting SSR fetch...(prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			Stream stream = file.GetStream(file.Level, "/preview/", streamIdGuid, streamIdIndex);
			sPUnifiedAppsSSRFetchQosEvent = new SPUnifiedAppsSSRFetchQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsPrefetchSSRStatus);
			sPUnifiedAppsSSRFetchQosEvent.UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
			sPUnifiedAppsSSRFetchQosEvent.DocId = fileUniqueId.ToString();
			sPUnifiedAppsSSRFetchQosEvent.DocExt = Path.GetExtension(file.Name);
			sPUnifiedAppsSSRFetchQosEvent.DocLevel = file.Level.ToString();
			_ = file.TimeCreated;
			sPUnifiedAppsSSRFetchQosEvent.DocCreatedTimeUTC = file.TimeCreated.ToString("o", CultureInfo.InvariantCulture);
			_ = file.TimeLastModified;
			sPUnifiedAppsSSRFetchQosEvent.DocLastModifiedTimeUTC = file.TimeLastModified.ToString("o", CultureInfo.InvariantCulture);
			if (stream == Stream.Null || stream.Length <= 0)
			{
				uint tagID = TaggingUtilities.ReserveTag(24261961u);
				ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "PrefetchAndCacheSSRForUnifiedApps: SSR stream is empty or null. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}), (DocId = {4}), (DocExtn = {5})", prefetchAndCacheSSRCorrelationId, file.TimeCreated, file.TimeLastModified, file.Level, fileUniqueId, Path.GetExtension(file.Name));
				sPUnifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRNotFoundInStore";
				SPLogger.LogEvent(sPUnifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 456);
				GenerateSSROnDemand(webUrl, mediaTAGenerateSSRUrl, prefetchAndCacheSSRCorrelationId);
				return false;
			}
			if (stream.Length >= 2097152)
			{
				ULS.SendTraceTag(24261962u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "PrefetchAndCacheSSRForUnifiedApps: SSR stream is too big! size {0} bytes. Skipping caching! (prefetchAndCacheSSRCorrelationId = {1})", stream.Length, prefetchAndCacheSSRCorrelationId);
				sPUnifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream.Length;
				sPUnifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRFoundInStore";
				SPLogger.LogEvent(sPUnifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 475);
				return false;
			}
			ULS.SendTraceTag(24261963u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Successfully fetched SSR of size {0} bytes.  (prefetchAndCacheSSRCorrelationId = {1})", stream.Length, prefetchAndCacheSSRCorrelationId);
			sPUnifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream.Length;
			sPUnifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRFoundInStore";
			SPLogger.LogEvent(sPUnifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 488);
			ULS.SendTraceTag(24261964u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Caching SSR...(prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			byte[] value = ConvertSSRStreamToByteArray(stream);
			string text = GenerateCacheKey(file, streamIdGuid);
			ULS.SendTraceTag(24641747u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: (prefetchAndCacheSSRCorrelationId = {0}) , (CacheKey = {1})", prefetchAndCacheSSRCorrelationId, text);
			bool flag = false;
			if (SPUnifiedAppsDistributedCache.TryPut(text, value, prefetchAndCacheSSRCorrelationId, 2))
			{
				ULS.SendTraceTag(24261965u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: Successfully cached SSR. (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
				return true;
			}
			ULS.SendTraceTag(24261966u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "PrefetchAndCacheSSRForUnifiedApps: failed to cache SSR. (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24261967u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "PrefetchAndCacheSSRForUnifiedApps: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", prefetchAndCacheSSRCorrelationId, ex);
			sPUnifiedAppsSSRFetchQosEvent.Status = "PrefetchSSRUnknown";
			SPLogger.LogEvent(sPUnifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "TryPrefetchAndCacheSSRForUnifiedApps", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 546);
		}
		return false;
	}

	internal static Stream GetSSRForUnifiedAppsFromCache(SPFile spFile, Guid streamIdGuid)
	{
		string text = string.Empty;
		try
		{
			if (spFile == null)
			{
				throw new ArgumentException("spFile");
			}
			byte[] array = null;
			text = GetPrefetchAndCacheSSRCorrelationId();
			ULS.SendTraceTag(24261968u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetSSRForUnifiedAppsFromCache: Getting SSR from cache...(prefetchAndCacheSSRCorrelationId = {0})", text);
			string text2 = GenerateCacheKey(spFile, streamIdGuid);
			ULS.SendTraceTag(24641748u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "PrefetchAndCacheSSRForUnifiedApps: (prefetchAndCacheSSRCorrelationId = {0}) , (CacheKey = {1})", text, text2);
			array = SPUnifiedAppsDistributedCache.GetCacheObject(text2, text);
			if (array == null)
			{
				ULS.SendTraceTag(24261969u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetSSRForUnifiedAppsFromCache: SSR is not present in cache. (prefetchAndCacheSSRCorrelationId = {0})", text);
				return null;
			}
			ULS.SendTraceTag(24261970u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetSSRForUnifiedAppsFromCache: Successfully found SSR from cache. (prefetchAndCacheSSRCorrelationId = {0})", text);
			return new MemoryStream(array);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24261971u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetSSRForUnifiedAppsFromCache: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", text, ex);
		}
		return null;
	}

	private static byte[] ConvertSSRStreamToByteArray(Stream s)
	{
		if (s == Stream.Null || s.Length <= 0)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		s.CopyTo(memoryStream);
		memoryStream.Flush();
		return memoryStream.ToArray();
	}

	private static string GenerateCacheKey(SPFile file, Guid streamIdGuid)
	{
		if (file == null)
		{
			throw new ArgumentException("file");
		}
		return file.UniqueId.ToString() + "_" + file.SiteId.ToString() + "_" + streamIdGuid.ToString() + "_" + file.ContentTag;
	}

	internal static void SignalToGenerateSSR(string webUrl, Guid fileUniqueId, string prefetchAndCacheSSRCorrelationId)
	{
		try
		{
			ULS.SendTraceTag(24687318u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR: Starting... (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			if (string.IsNullOrWhiteSpace(webUrl))
			{
				throw new ArgumentException("webUrl");
			}
			if (fileUniqueId == Guid.Empty)
			{
				throw new ArgumentException("fileUniqueId");
			}
			using SPSite sPSite = new SPSite(webUrl);
			using SPWeb sPWeb = sPSite.OpenWeb();
			SPFile file = sPWeb.GetFile(fileUniqueId);
			if (file == null)
			{
				ULS.SendTraceTag(24687319u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "SignalToGenerateSSR: Unable to fetch SPFile object.(prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
				return;
			}
			string originalUrl = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
			{
				new Uri(webUrl).GetLeftPart(UriPartial.Authority),
				file.ServerRelativeUrl.TrimStart('/')
			});
			SPMediaAnalysisDataContract dataContract = new SPMediaAnalysisDataContract(file.WebId, file.SiteId, file.DocumentLibraryId, file.UniqueId, webUrl, originalUrl, SPFilePostProcessorWorkItemSourceAction.OnDemandForUnifiedApps, file.Level);
			Guid guid = sPSite.SiteSubscription.Id;
			ULS.SendTraceTag(24687320u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR:: Getting S2S OAuth2BearerCredential (prefetchAndCacheSSRCorrelationId = {0}) for realm {1}", prefetchAndCacheSSRCorrelationId, guid);
			ICredentials sPCredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(sPSite.WebApplication, guid);
			ULS.SendTraceTag(24687321u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR:: sending signal (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			MediaTAServiceManager.SendAnalysisRequest(dataContract, sPCredentialForAppOnly);
			ULS.SendTraceTag(24687322u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SignalToGenerateSSR:: successfully sent signal (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24687323u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SignalToGenerateSSR: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", prefetchAndCacheSSRCorrelationId, ex);
		}
	}

	internal static void GenerateSSROnDemand(string webUrl, string mediaTAGenerateSSRUrl, string prefetchAndCacheSSRCorrelationId)
	{
		SPUnifiedAppsSSRGenerationQosEvent sPUnifiedAppsSSRGenerationQosEvent = new SPUnifiedAppsSSRGenerationQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsSSRGenerationStatus);
		try
		{
			ULS.SendTraceTag(26023498u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand: Starting... (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			if (string.IsNullOrWhiteSpace(webUrl))
			{
				throw new ArgumentException("webUrl");
			}
			if (string.IsNullOrWhiteSpace(mediaTAGenerateSSRUrl))
			{
				throw new ArgumentException("mediaTAGenerateSSRUrl");
			}
			using SPSite sPSite = new SPSite(webUrl);
			Guid guid = sPSite.SiteSubscription.Id;
			ULS.SendTraceTag(26023499u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand:: Getting S2S OAuth2BearerCredential (prefetchAndCacheSSRCorrelationId = {0}) for (realm = {1})", prefetchAndCacheSSRCorrelationId, guid);
			ICredentials sPCredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(sPSite.WebApplication, guid);
			ULS.SendTraceTag(26023500u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand:: making request to meTA service (prefetchAndCacheSSRCorrelationId = {0}) (officeBundleGenerateUrl = {1})", prefetchAndCacheSSRCorrelationId, mediaTAGenerateSSRUrl);
			HttpWebRequest httpWebRequest = null;
			httpWebRequest = (HttpWebRequest)MicroServiceUtilities.CreateWebRequestToMicroservice(mediaTAGenerateSSRUrl, MicroServiceUtilities.RequestType.GET, null, sPCredentialForAppOnly, 600000);
			if (httpWebRequest != null)
			{
				httpWebRequest.UserAgent = "SP-GenerateSSROnDemand";
			}
			sPUnifiedAppsSSRGenerationQosEvent.UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
			using WebResponse webResponse = httpWebRequest.GetResponse();
			HttpStatusCode statusCode = ((HttpWebResponse)webResponse).StatusCode;
			if (statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NoContent)
			{
				ULS.SendTraceTag(26023501u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GenerateSSROnDemand:: request to meTa service is successful with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", statusCode.ToString(), prefetchAndCacheSSRCorrelationId);
				sPUnifiedAppsSSRGenerationQosEvent.Status = "OnDemandSyncSuccess";
			}
			else
			{
				ULS.SendTraceTag(26023502u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GenerateSSROnDemand:: request to meTa service failed with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", statusCode.ToString(), prefetchAndCacheSSRCorrelationId);
				sPUnifiedAppsSSRGenerationQosEvent.Status = "OnDemandSyncFailure";
			}
			sPUnifiedAppsSSRGenerationQosEvent.HttpStatus = statusCode.ToString();
			SPLogger.LogEvent(sPUnifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "GenerateSSROnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 839);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(26023503u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GenerateSSROnDemand: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", prefetchAndCacheSSRCorrelationId, ex);
			sPUnifiedAppsSSRGenerationQosEvent.Status = "OnDemandSyncUnknown";
			SPLogger.LogEvent(sPUnifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "GenerateSSROnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 852);
		}
	}

	internal static void ExtendSSRExpiryOnDemand(string webUrl, string mediaTAGenerateSSRUrl, string prefetchAndCacheSSRCorrelationId)
	{
		SPUnifiedAppsSSRGenerationQosEvent sPUnifiedAppsSSRGenerationQosEvent = new SPUnifiedAppsSSRGenerationQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsExtendExpiryStatus);
		try
		{
			ULS.SendTraceTag(35143837u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand: Starting... (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			if (string.IsNullOrWhiteSpace(webUrl))
			{
				throw new ArgumentException("webUrl");
			}
			if (string.IsNullOrWhiteSpace(mediaTAGenerateSSRUrl))
			{
				throw new ArgumentException("mediaTAGenerateSSRUrl");
			}
			using SPSite sPSite = new SPSite(webUrl);
			Guid guid = sPSite.SiteSubscription.Id;
			ULS.SendTraceTag(35143838u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand:: Getting S2S OAuth2BearerCredential (prefetchAndCacheSSRCorrelationId = {0}) for (realm = {1})", prefetchAndCacheSSRCorrelationId, guid);
			ICredentials sPCredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(sPSite.WebApplication, guid);
			ULS.SendTraceTag(35143839u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand:: making request to meTA service (prefetchAndCacheSSRCorrelationId = {0}) (officeBundleGenerateUrl = {1})", prefetchAndCacheSSRCorrelationId, mediaTAGenerateSSRUrl);
			HttpWebRequest httpWebRequest = null;
			httpWebRequest = (HttpWebRequest)MicroServiceUtilities.CreateWebRequestToMicroservice(mediaTAGenerateSSRUrl, MicroServiceUtilities.RequestType.GET, null, sPCredentialForAppOnly, 600000);
			if (httpWebRequest != null)
			{
				httpWebRequest.UserAgent = "SP-ExtendSSRExpiryOnDemand";
			}
			sPUnifiedAppsSSRGenerationQosEvent.UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
			using WebResponse webResponse = httpWebRequest.GetResponse();
			HttpStatusCode statusCode = ((HttpWebResponse)webResponse).StatusCode;
			if (statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NoContent)
			{
				ULS.SendTraceTag(35143840u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ExtendSSRExpiryOnDemand:: request to meTa service is successful with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", statusCode.ToString(), prefetchAndCacheSSRCorrelationId);
				sPUnifiedAppsSSRGenerationQosEvent.Status = "OnDemandExtendExpirySuccess";
			}
			else
			{
				ULS.SendTraceTag(35143841u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ExtendSSRExpiryOnDemand:: request to meTa service failed with (StatusCode = {0}) (prefetchAndCacheSSRCorrelationId = {1})", statusCode.ToString(), prefetchAndCacheSSRCorrelationId);
				sPUnifiedAppsSSRGenerationQosEvent.Status = "OnDemandExtendExpiryFailure";
			}
			sPUnifiedAppsSSRGenerationQosEvent.HttpStatus = statusCode.ToString();
			SPLogger.LogEvent(sPUnifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "ExtendSSRExpiryOnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 948);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35143842u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ExtendSSRExpiryOnDemand: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", prefetchAndCacheSSRCorrelationId, ex);
			sPUnifiedAppsSSRGenerationQosEvent.Status = "OnDemandExtendExpiryUnknown";
			SPLogger.LogEvent(sPUnifiedAppsSSRGenerationQosEvent, SPLogLevel.Information, "ExtendSSRExpiryOnDemand", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPUnifiedAppsDistributedCacheUtils.cs", 961);
		}
	}
}
