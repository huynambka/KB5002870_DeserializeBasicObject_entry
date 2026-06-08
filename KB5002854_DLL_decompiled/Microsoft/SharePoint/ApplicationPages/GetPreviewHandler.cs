using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class GetPreviewHandler : IHttpHandler
{
	internal class RawStreamSupportedTypeInfo
	{
		internal int MaxSize { get; set; }

		internal string ContentType { get; set; }
	}

	internal class RawStreamThumbnailProvider
	{
		internal static readonly Dictionary<string, RawStreamSupportedTypeInfo> SupportedTypes = new Dictionary<string, RawStreamSupportedTypeInfo> { 
		{
			".svg",
			new RawStreamSupportedTypeInfo
			{
				MaxSize = 51200,
				ContentType = "image/svg+xml"
			}
		} };

		internal static RawStreamSupportedTypeInfo GetRawStreamTypeInfo(SPFile file)
		{
			FileInfo fileInfo = new FileInfo(file.Name);
			if (fileInfo == null || string.IsNullOrEmpty(fileInfo.Extension))
			{
				return null;
			}
			string text = fileInfo.Extension.ToLower();
			if (SupportedTypes.ContainsKey(text))
			{
				if (SupportedTypes[text].MaxSize < file.Length)
				{
					ULS.SendTraceTag(509155088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::RawStream preview thumbnail size exceeds MaxSize, ext={0}, size={1}", new object[2] { text, file.Length });
					return null;
				}
				ULS.SendTraceTag(509155087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::RawStream preview thumbnail gets supportedTypeInfo successfully, ext={0}", new object[1] { text });
				return SupportedTypes[text];
			}
			return null;
		}

		internal static void WritePreviewToResponse(HttpContext context, SPFile file, RawStreamSupportedTypeInfo typeInfo)
		{
			using Stream stream = file.OpenBinaryStream();
			stream.CopyTo(context.Response.OutputStream);
			context.Response.ContentType = typeInfo.ContentType;
		}
	}

	private enum UrlTokenType
	{
		Servername,
		ServerRelativeSiteUrl,
		SiteId,
		SiteCollectionRelativeWebUrl,
		WebId,
		ListId,
		ListRelativeFolderUrl,
		ItemId
	}

	private const string ULSPrefix = "GetPreviewHandler::";

	private const string applicationJson = "application/json";

	internal const int Days_ToCache_SupportedTypeResponse = 1;

	internal const int Hours_ToCache_PreviewImageResponse = 1;

	internal const string HttpResponseHeader_ImageSource = "SPDocVizImageSource";

	internal const string HttpResponseHeader_MetadataToken = "SPDocVizMetadataToken";

	private const string ParamMetadataToken = "metadataToken";

	private const string ParamDocId = "docId";

	private const string ParamGuidWeb = "guidWeb";

	private const string ParamGuidSite = "guidSite";

	private const string ParamGuidFile = "guidFile";

	private const string ParamIndex = "index";

	private const string ParamFilePath = "path";

	private const string ParamResolution = "resolution";

	private const string SecureSearchUrlToken = "sts4s://";

	private static string[] searchUrlTokens = new string[8] { "sts4://", "siteurl=", "siteid=", "weburl=", "webid=", "listid=", "folderurl=", "itemid=" };

	public bool IsReusable => true;

	private static void SetCacheHeaders(HttpContext context, HttpCacheability cacheability, DateTime expiry, string etag)
	{
		ULS.SendTraceTag(4571219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::setting cache headers. Expiration: {0} Etag: {1}", new object[2]
		{
			expiry,
			etag ?? string.Empty
		});
		context.Response.Cache.SetCacheability(cacheability);
		context.Response.Cache.SetExpires(expiry);
		if (cacheability == HttpCacheability.ServerAndPrivate && !string.IsNullOrEmpty(etag))
		{
			context.Response.Cache.SetETag(etag);
		}
	}

	public void ProcessRequest(HttpContext context)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("GetPreviewHandler.TopLevel", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ProcessRequestInternal(context);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(6324306u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::UnauthorizedAccessException when processing request: {0}", new object[1] { ex2.GetType() });
			SPUtilityInternal.Send403(context, false);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(6324307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::FileNotFoundException when processing request: {0}", new object[1] { ex3.GetType() });
			SPUtilityInternal.SendResponse(context, 404, (string)null, (string)null, (Dictionary<string, string>)null, false);
		}
		catch (ArgumentOutOfRangeException ex4)
		{
			ULS.SendTraceTag(6825433u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::ArgumentOutOfRangeException when processing request: {0}", new object[1] { ex4.GetType() });
			SPUtilityInternal.SendResponse(context, 400, (string)null, (string)null, (Dictionary<string, string>)null, false);
		}
		catch (ArgumentException ex5)
		{
			ULS.SendTraceTag(6825434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::ArgumentException when processing request: {0}", new object[1] { ex5.GetType() });
			SPUtilityInternal.SendResponse(context, 400, (string)null, (string)null, (Dictionary<string, string>)null, false);
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(4796440u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)20, "GetPreviewHandler::An exception happened in GetPreviewHandler. Details:{0}", new object[1] { ex6.GetType() });
			SPUtilityInternal.Send500Empty(context);
		}
	}

	private static T GetParameterValue<T>(HttpContext context, string name)
	{
		try
		{
			return SPRequestParameterUtility.GetValue<T>(context.Request, name);
		}
		catch (Exception)
		{
			SendSpecificHttpStatusCode(context, HttpStatusCode.BadRequest);
			throw;
		}
	}

	private static void ProcessRequestInternal(HttpContext context)
	{
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		ULS.SendTraceTag(4571220u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "GetPreviewHandler::Received request URL: {0}", new object[1] { "<PII SPAlternateUrl.ContextUri>" });
		SPContext context2 = SPContext.GetContext(context);
		if (!PreviewGenerationUtils.IsSearchDocVizFeatureEnabled(context2))
		{
			ULS.SendTraceTag(4544028u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::SearchDocViz feature is NOT enabled, returning access denied");
			SPUtilityInternal.Send403(context, false);
			return;
		}
		if (context2.Web.CurrentUser == null)
		{
			ULS.SendTraceTag(5330581u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Current user is null, annonymous users not supported. aborting.");
			SPUtilityInternal.Send403(context, false);
			return;
		}
		string parameterValue = GetParameterValue<string>(context, "clienttype");
		if (!string.IsNullOrEmpty(parameterValue))
		{
			ULS.SendTraceTag(5330582u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, string.Format("{0}clienttype={1}", "GetPreviewHandler::", parameterValue));
		}
		string parameterValue2 = GetParameterValue<string>(context, "action");
		if (!string.IsNullOrEmpty(parameterValue2))
		{
			ULS.SendTraceTag(4544030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Specified action in URL: {0}", new object[1] { parameterValue2 });
			if (parameterValue2.Equals("supportedtypes", StringComparison.OrdinalIgnoreCase))
			{
				WriteSupportedTypes(context, context2.Site.WebApplication);
				context.Response.StatusCode = 200;
				SetCacheHeaders(context, HttpCacheability.Private, context.Timestamp.AddDays(1.0), null);
			}
			else
			{
				ULS.SendTraceTag(4544031u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Unknown action parameter : {0}. aborting", new object[1] { parameterValue2 });
			}
			return;
		}
		Func<SPSite> func;
		Func<SPSite, SPWeb> func2;
		Func<SPWeb, SPFile> func3;
		if (SPRequestParameterUtility.HasParameter(context.Request, "guidFile"))
		{
			Guid fileGuid = GetParameterValue<Guid>(context, "guidFile");
			if (!SPRequestParameterUtility.HasParameter(context.Request, "guidSite") || !SPRequestParameterUtility.HasParameter(context.Request, "guidWeb"))
			{
				ULS.SendTraceTag(5825114u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Returning bad request, siteGuid or webGuid is not specified for file:{0}", new object[1] { fileGuid });
				SendSpecificHttpStatusCode(context, HttpStatusCode.BadRequest);
				return;
			}
			Guid webGuid = GetParameterValue<Guid>(context, "guidWeb");
			Guid siteGuid = GetParameterValue<Guid>(context, "guidSite");
			ULS.SendTraceTag(5825115u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Retrieving SPSite/SPWeb/SPFile using GUIDs:(site:{0},web:{1},file:{2})", new object[3] { siteGuid, webGuid, fileGuid });
			func = () => PreviewGenerationUtils.CreateSPSite(siteGuid);
			func2 = (SPSite site) => site.OpenWeb(webGuid);
			func3 = (SPWeb web) => web.GetFile(fileGuid);
		}
		else
		{
			string fileUrl = GetParameterValue<string>(context, "path");
			if (string.IsNullOrEmpty(fileUrl))
			{
				ULS.SendTraceTag(4544032u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Failed to extract document URI from context: {0}", new object[1] { "<PII SPAlternateUrl.ContextUri>" });
				SPUtilityInternal.SendResponse(context, 400, (string)null, (string)null, (Dictionary<string, string>)null, false);
				return;
			}
			ULS.SendTraceTag(5825116u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Retrieving SPSite/SPWeb/SPFile by document URI:{0}", new object[1] { "<PII fileUrl>" });
			if (Uri.IsWellFormedUriString(fileUrl, UriKind.Absolute))
			{
				Uri documentUri = new Uri(fileUrl);
				func = () => PreviewGenerationUtils.CreateSPSite(documentUri);
				func3 = (SPWeb web) => web.GetFile(documentUri.AbsolutePath);
			}
			else
			{
				func = () => SPControl.GetContextWeb(context).Site;
				func3 = (SPKillSwitch.IsActivated(new Guid("AA12E75B-6002-4532-97F9-2208146A5E75"), "09/05/2016", "Use SPResourcePath KillSwitch") ? ((Func<SPWeb, SPFile>)((SPWeb web) => web.GetFile(fileUrl))) : ((Func<SPWeb, SPFile>)((SPWeb web) => web.GetFile(SPResourcePath.FromDecodedUrl(fileUrl)))));
			}
			func2 = (SPSite site) => site.OpenWeb();
		}
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite val2 = func();
			try
			{
				if (context2.Site != null)
				{
					SPSiteSubscription.AreSubscriptionsCompatible(context2.Site, val2, true);
				}
				SPWeb val3 = func2(val2);
				try
				{
					SPFile file = func3(val3);
					ProcessRequestInternal(context, val3, file);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool TryEvaluate<T>(HttpContext context, SPFile spFile, Func<SPFile, T> func, out T result)
	{
		try
		{
			result = func(spFile);
			return true;
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(4544064u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::UnauthorizedAccessException when trying to read preview partition data from SPFile: {0}", new object[1] { ex.GetType() });
			SPUtilityInternal.Send403(context, false);
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(4544065u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::FileNotFoundException when trying to read preview partition: {0}", new object[1] { ex2.GetType() });
			SPUtilityInternal.SendResponse(context, 404, (string)null, (string)null, (Dictionary<string, string>)null, false);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4544066u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)20, "GetPreviewHandler::Unexpected exception when trying to read preview partition: {0}", new object[1] { ex3.GetType() });
			SPUtilityInternal.Send500Empty(context);
		}
		result = default(T);
		return false;
	}

	private static void ProcessRequestInternal(HttpContext context, SPWeb web, SPFile file)
	{
		ULS.SendTraceTag(4544034u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "GetPreviewHandler::Web: {0}", new object[1] { "<PII web.Url>" });
		if (file == null || !file.CheckExists())
		{
			ULS.SendTraceTag(4544035u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Requested preview for non-existing file");
			SPUtilityInternal.SendResponse(context, 404, (string)null, (string)null, (Dictionary<string, string>)null, false);
			return;
		}
		ULS.SendTraceTag(4796441u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::DocumentUrl: '{0}', Extension: {1}, Size (bytes): {2}, Total size (bytes): {3}", new object[4]
		{
			"<PII GetAbsoluteUri(file)>",
			GetExtensionOfFile(file),
			file.Length,
			file.TotalLength
		});
		bool flag = false;
		if (PreviewGenerationUtils.IsSearchDocVizForceParameterEnabled())
		{
			ULS.SendTraceTag(5248862u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "GetPreviewHandler::Reading force parameter");
			flag = GetParameterValue<bool>(context, "force");
		}
		ULS.SendTraceTag(5248863u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "GetPreviewHandler::Force is {0}", new object[1] { flag });
		string text = context.Request.Headers["If-None-Match"];
		if (!flag && !string.IsNullOrEmpty(text) && TryEvaluate(context, file, (SPFile f) => f.ETag, out var result))
		{
			bool flag2 = default(bool);
			if (SPFile.CompareETags(text, result, ref flag2) && flag2)
			{
				if (!GetClientMetadataToken(context, out var clientMetadataToken, out var _))
				{
					SendNotModified(context, file);
					return;
				}
				PreviewImageMetadataInfo[] array = default(PreviewImageMetadataInfo[]);
				if (clientMetadataToken == SPDocumentPreviewData.GetMetadataTokenFromFileProperties(file, ref array))
				{
					SendNotModified(context, file);
					return;
				}
				ULS.SendTraceTag(5248864u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::The client supplied correct ETag but stale metadataToken, or metadataToken is not in file's properties");
			}
			else
			{
				ULS.SendTraceTag(4571222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "GetPreviewHandler::Different eTags: req: {0} and file: {1}", new object[2] { text, result });
			}
		}
		try
		{
			WritePreviewToResponse(context, file, flag);
		}
		catch (InvalidDataException ex)
		{
			ULS.SendTraceTag(5248865u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)20, "GetPreviewHandler::Forcing regeneration for this file after catching InvalidDataException: {0}", new object[1] { ex.GetType() });
			try
			{
				WritePreviewToResponse(context, file, force: true);
			}
			catch (InvalidDataException ex2)
			{
				ULS.SendTraceTag(5248866u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)20, "GetPreviewHandler::Regeneration also failed with InvalidDataException: {0}", new object[1] { ex2.GetType() });
				SPUtilityInternal.Send500Empty(context);
			}
		}
	}

	private static void SendNotModified(HttpContext context, SPFile file)
	{
		ULS.SendTraceTag(4571221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Returning 304 Not Modified");
		SetCacheHeaders(context, HttpCacheability.ServerAndPrivate, context.Timestamp.AddHours(1.0), file.ETag);
		SPUtilityInternal.SendResponse(context, 304, (string)null, (string)null, (Dictionary<string, string>)null, false);
	}

	private static void WritePreviewToResponse(HttpContext context, SPFile file, bool force)
	{
		//IL_0200: Expected O, but got Unknown
		//IL_0290: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		RawStreamSupportedTypeInfo rawStreamTypeInfo = RawStreamThumbnailProvider.GetRawStreamTypeInfo(file);
		if (rawStreamTypeInfo != null)
		{
			RawStreamThumbnailProvider.WritePreviewToResponse(context, file, rawStreamTypeInfo);
			SetCacheHeaders(context, HttpCacheability.ServerAndPrivate, context.Timestamp.AddHours(1.0), file.ETag);
			context.Response.StatusCode = 200;
			ProcessMetadataIfNeeded(context, file, sendEmptyMetadata: false);
			return;
		}
		uint num = (SPRequestParameterUtility.HasParameter(context.Request, "index") ? GetParameterValue<uint>(context, "index") : 0u);
		PreviewImageResolution resolutionParameter = GetResolutionParameter(context);
		try
		{
			ULS.SendTraceTag(6825435u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Preview request, index: " + num);
			SPFileAlternateStreamStore val = SPFileAlternateStreamStore.Create(file);
			Stream stream = val.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), PreviewStreamConstants.GetPreviewStreamIndex(num, resolutionParameter), force, false);
			using (stream)
			{
				if (stream == null || stream.Length == 0)
				{
					ULS.SendTraceTag(5248867u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Alternate stream's length is 0. No Content");
					SendNoContent(context, file);
					return;
				}
				using BinaryReader binaryReader = new BinaryReader(stream);
				SPDocumentPreviewData val2 = new SPDocumentPreviewData(binaryReader);
				try
				{
					ProcessDocumentPreviewData(context, file, val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(5793552u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::NotSupportedException opening alternate stream:{0}", new object[1] { ex.GetType() });
			SendNotImplemented(context);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(5248898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::UnauthorizedAccessException opening alternate stream: {0}", new object[1] { ex2.GetType() });
			SPUtilityInternal.Send403(context, false);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(5248899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::FileNotFoundException opening alternate stream: {0}", new object[1] { ex3.GetType() });
			SPUtilityInternal.SendResponse(context, 404, (string)null, (string)null, (Dictionary<string, string>)null, false);
		}
		catch (RemotePreviewServiceBadGatewayException ex4)
		{
			RemotePreviewServiceBadGatewayException ex5 = ex4;
			ULS.SendTraceTag(7697306u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Bad gateway: {0}", new object[1] { ((Exception)(object)ex5).GetType() });
			SPUtilityInternal.SendResponse(context, 502, (string)null, (string)null, (Dictionary<string, string>)null, false);
		}
		catch (COMException ex6)
		{
			ULS.SendTraceTag(4796445u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "{0}COMException (hresult: {1}) opening alternate stream {2}", new object[3]
			{
				"GetPreviewHandler::",
				ex6.ErrorCode,
				ex6.GetType()
			});
			Send500(context, file);
		}
		catch (RemotePreviewServiceException ex7)
		{
			RemotePreviewServiceException ex8 = ex7;
			ULS.SendTraceTag(6324310u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "{0}Generic exception processing request {1}", new object[2]
			{
				"GetPreviewHandler::",
				((Exception)(object)ex8).GetType()
			});
			Send500(context, file);
		}
	}

	private static void ProcessDocumentPreviewData(HttpContext context, SPFile file, SPDocumentPreviewData previewData)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SPDocumentPreviewDataEntry previewEntry = SPDocumentPreviewData.GetPreviewEntry(previewData, (bool?)null);
		if (previewEntry == null)
		{
			ULS.SendTraceTag(5248896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)10, "GetPreviewHandler::Unable to get preview entry");
			SendNoContent(context, file);
			return;
		}
		previewEntry.WritePreviewBytes(context.Response.OutputStream);
		context.Response.ContentType = previewEntry.MimeType;
		context.Response.AddHeader("SPDocVizImageSource", Enum.Format(typeof(PreviewImageSource), previewEntry.Source, "G"));
		SetCacheHeaders(context, HttpCacheability.ServerAndPrivate, context.Timestamp.AddHours(1.0), file.ETag);
		context.Response.StatusCode = 200;
		ULS.SendTraceTag(5248897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "{0} Succesfully wrote {1} bytes to the response, mimeType: {2}", new object[3] { "GetPreviewHandler::", previewEntry.PreviewByteLength, previewEntry.MimeType });
		ProcessMetadataIfNeeded(context, file, sendEmptyMetadata: false);
	}

	private static void Send500(HttpContext context, SPFile file)
	{
		ProcessMetadataIfNeeded(context, file, sendEmptyMetadata: true);
		SPUtilityInternal.Send500Empty(context);
	}

	private static void SendNoContent(HttpContext context, SPFile file)
	{
		ProcessMetadataIfNeeded(context, file, sendEmptyMetadata: false);
		SendSpecificHttpStatusCode(context, HttpStatusCode.NoContent);
	}

	private static void SendNotImplemented(HttpContext context)
	{
		SendSpecificHttpStatusCode(context, HttpStatusCode.NotImplemented);
	}

	private static void SendSpecificHttpStatusCode(HttpContext context, HttpStatusCode statusCode)
	{
		SPUtilityInternal.SendResponse(context, (int)statusCode, (string)null, (string)null, (Dictionary<string, string>)null, false);
	}

	private static void ProcessMetadataIfNeeded(HttpContext context, SPFile file, bool sendEmptyMetadata)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		if (!GetClientMetadataToken(context, out var clientMetadataToken, out var docId))
		{
			return;
		}
		try
		{
			if ((int)GetResolutionParameter(context) != 0)
			{
				return;
			}
		}
		catch (ArgumentException)
		{
			return;
		}
		PreviewImageMetadataInfo[] array = default(PreviewImageMetadataInfo[]);
		string text;
		if (sendEmptyMetadata)
		{
			array = (PreviewImageMetadataInfo[])(object)new PreviewImageMetadataInfo[1] { PreviewImageMetadataInfo.NoPreviewMetadata };
			text = PreviewImageMetadataInfo.GetNoPreviewMetadataToken();
		}
		else
		{
			text = SPDocumentPreviewData.GetMetadataTokenFromFileProperties(file, ref array);
		}
		ULS.SendTraceTag(5838690u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::The client specified the following metadata token:{0}, the current one:{1}", new object[2] { clientMetadataToken, text });
		if (text == null)
		{
			ULS.SendTraceTag(6407489u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)20, "GetPreviewHandler::Could not reconstruct metadata token from SPFile.Properties. File ID:{0}", new object[1] { file.UniqueId });
		}
		else if (clientMetadataToken != text)
		{
			ULS.SendTraceTag(4796443u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Client supplied a stale metadata token '{0}' (the correct one is: '{1}'), will process metadata", new object[2] { clientMetadataToken, text });
			context.Response.AddHeader("SPDocVizMetadataToken", text);
			Guid guid = ((file.Web.Site.SiteSubscription == null) ? Guid.Empty : SPSiteSubscriptionIdentifier.op_Implicit(file.Web.Site.SiteSubscription.Id));
			Guid iD = file.Web.ID;
			Guid iD2 = file.Web.Site.ID;
			Guid guid2 = ((file.DocumentLibrary == null) ? Guid.Empty : ((SPList)file.DocumentLibrary).ID);
			string text2 = string.Empty;
			try
			{
				text2 = GetCrawlUrl(file);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19445218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Failed to get the crawl url: " + ex2.Message);
			}
			SPServiceContext context2 = SPServiceContext.GetContext(context);
			PreviewMetadataInfo val = new PreviewMetadataInfo(array, text);
			PreviewImageMetadataSink.OnPreviewAvailable(context2, file.UniqueId, guid, iD, iD2, guid2, text2, docId, val);
		}
		else
		{
			ULS.SendTraceTag(4796444u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)50, "GetPreviewHandler::Client supplied the correct metadata token, not processing metadata");
		}
	}

	private static bool GetClientMetadataToken(HttpContext context, out string clientMetadataToken, out long docId)
	{
		if (!SPRequestParameterUtility.HasParameter(context.Request, "metadataToken") || !SPRequestParameterUtility.HasParameter(context.Request, "docId"))
		{
			ULS.SendTraceTag(4796442u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "GetPreviewHandler::Client did not specify flag to process metadata");
			clientMetadataToken = null;
			docId = -1L;
			return false;
		}
		clientMetadataToken = GetParameterValue<string>(context, "metadataToken");
		docId = GetParameterValue<long>(context, "docId");
		return true;
	}

	public static string GetCrawlUrl(SPFile file)
	{
		SPListItem val = null;
		try
		{
			val = file.Item;
		}
		catch
		{
			return string.Empty;
		}
		if (val == null)
		{
			return string.Empty;
		}
		bool flag = false;
		try
		{
			Uri uri = new Uri(val.ParentList.ParentWeb.Site.Url);
			if (string.Compare(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
			}
		}
		catch
		{
		}
		StringBuilder stringBuilder = new StringBuilder(val.Url.Length);
		for (int i = 0; i < searchUrlTokens.Length; i++)
		{
			if (i == 0 && flag)
			{
				stringBuilder.Append("sts4s://");
			}
			else
			{
				stringBuilder.Append(searchUrlTokens[i]);
			}
			string stringForCurrentToken = GetStringForCurrentToken((UrlTokenType)i, val);
			stringBuilder.Append(stringForCurrentToken);
			if (i < searchUrlTokens.Length - 1)
			{
				stringBuilder.Append("/");
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetStringForCurrentToken(UrlTokenType tokenType, SPListItem listItem)
	{
		string result = string.Empty;
		switch (tokenType)
		{
		case UrlTokenType.Servername:
			result = GetHostNameWithPort(listItem);
			break;
		case UrlTokenType.ServerRelativeSiteUrl:
			result = listItem.Web.Site.ServerRelativeUrl.TrimStart('/');
			break;
		case UrlTokenType.SiteId:
			result = listItem.Web.Site.ID.ToString("B");
			break;
		case UrlTokenType.SiteCollectionRelativeWebUrl:
			result = GetSiteCollectionRelativeWebUrl(listItem.Web);
			break;
		case UrlTokenType.WebId:
			result = listItem.Web.ID.ToString("B");
			break;
		case UrlTokenType.ListId:
			result = listItem.ParentList.ID.ToString("B");
			break;
		case UrlTokenType.ListRelativeFolderUrl:
			result = GetListRelativeFolderUrl(listItem.File.ParentFolder);
			break;
		case UrlTokenType.ItemId:
			result = ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture);
			break;
		}
		return result;
	}

	private static string GetHostNameWithPort(SPListItem item)
	{
		string empty = string.Empty;
		string url = item.Web.Site.Url;
		Uri uri = new Uri(url);
		return uri.Authority;
	}

	private static string GetSiteCollectionRelativeWebUrl(SPWeb web)
	{
		Uri uri = new Uri(ConcatUrls(web.Site.Url, "/"));
		Uri uri2 = new Uri(ConcatUrls(web.Url, "/"));
		Uri uri3 = uri.MakeRelativeUri(uri2);
		return uri3.ToString().TrimEnd('/');
	}

	private static string GetListRelativeFolderUrl(SPFolder folder)
	{
		string firstPart = ConcatUrls(folder.ParentWeb.Url, ((SPList)folder.DocumentLibrary).RootFolder.Url);
		firstPart = ConcatUrls(firstPart, "/");
		Uri uri = new Uri(firstPart);
		string firstPart2 = ConcatUrls(folder.ParentWeb.Url, folder.Url);
		firstPart2 = ConcatUrls(firstPart2, "/");
		Uri uri2 = new Uri(firstPart2);
		Uri uri3 = uri.MakeRelativeUri(uri2);
		return uri3.ToString().TrimEnd('/');
	}

	internal static string ConcatUrls(string firstPart, string secondPart)
	{
		return ConcatUrlsOrFileSystemPaths(firstPart, secondPart, "/");
	}

	private static string ConcatUrls(params string[] parts)
	{
		if (parts == null || parts.Length == 0)
		{
			return string.Empty;
		}
		string text = parts[0];
		for (int i = 1; i < parts.Length; i++)
		{
			text = ConcatUrlsOrFileSystemPaths(text, parts[i], "/");
		}
		return text;
	}

	private static string ConcatUrlsOrFileSystemPaths(string firstPart, string secondPart, string separatorString)
	{
		if (firstPart.EndsWith(separatorString, StringComparison.OrdinalIgnoreCase))
		{
			if (secondPart.StartsWith(separatorString, StringComparison.OrdinalIgnoreCase))
			{
				firstPart = firstPart.TrimEnd(separatorString.ToCharArray());
			}
			return firstPart + secondPart;
		}
		if (secondPart.StartsWith(separatorString, StringComparison.OrdinalIgnoreCase))
		{
			return firstPart + secondPart;
		}
		return firstPart + separatorString + secondPart;
	}

	private static void WriteSupportedTypes(HttpContext context, SPWebApplication webApp)
	{
		SupportedTypes supportedTypes = SupportedTypesRegistry.GetSupportedTypes(webApp);
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SupportedTypes));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, supportedTypes);
		context.Response.Write(Encoding.UTF8.GetString(memoryStream.ToArray()));
		context.Response.ContentType = "application/json";
	}

	internal static string GetExtensionOfFile(SPFile file)
	{
		string url = file.Url;
		int num = url.LastIndexOf('.');
		if (num < 0)
		{
			return null;
		}
		return url.Substring(num);
	}

	internal static Uri GetAbsoluteUri(SPFile file)
	{
		return new Uri(SPUtility.ConcatUrls(file.Web.Url, file.Url));
	}

	internal static PreviewImageResolution GetResolutionParameter(HttpContext context)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (SPRequestParameterUtility.HasParameter(context.Request, "resolution"))
		{
			return (PreviewImageResolution)Enum.Parse(typeof(PreviewImageResolution), GetParameterValue<string>(context, "resolution"), ignoreCase: true);
		}
		return (PreviewImageResolution)0;
	}
}
