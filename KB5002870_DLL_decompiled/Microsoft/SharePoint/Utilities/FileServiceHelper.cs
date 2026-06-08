using System;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal static class FileServiceHelper
{
	internal const string DrivesUrlPart = "drives";

	internal const string EntityTag_CTagPrefix = "\"c:";

	internal static readonly Guid TokenFromSharesIdKillswitch = Guid.Parse("1F845A6F-9A0A-435A-BE4B-40B30510CC70");

	internal static readonly Guid ClientSvcCountsAsVroomKillswitch = Guid.Parse("43748695-887E-4DD1-BE49-8E6A10DEA426");

	private static Func<Exception, HttpResponseMessage> s_GetErrorResponseFromException;

	private static readonly Regex UrlEncodedShareIdRegex = new Regex("/shares/u!(?<encodedUrl>[^/]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	internal static Guid DecodeId(string id, Guid expectedSiteId, Guid expectedWebId)
	{
		try
		{
			if (string.IsNullOrEmpty(id) || id.Length != 34)
			{
				ULS.SendTraceTag(37001312u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileServiceHelper.DecodeId has input either is empty or incorrect length: id={0}.", id);
				return Guid.Empty;
			}
			string text = id.Substring(2, 32);
			byte[] sourceArray = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray();
			byte[] array = new byte[4];
			Array.Copy(sourceArray, 0, array, 0, 4);
			byte[] array2 = new byte[16];
			Array.Copy(sourceArray, 4, array2, 0, 16);
			byte[] first = ComputeHashFromSiteIdWebId(expectedSiteId, expectedWebId);
			if (!first.SequenceEqual(array))
			{
				ULS.SendTraceTag(37001313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileServiceHelper.DecodeId input targetId={0} because either siteId or webIdis not as expected: siteId={1}, webId={2}.", id, expectedSiteId, expectedWebId);
				return Guid.Empty;
			}
			Guid guid = new Guid(array2);
			ULS.SendTraceTag(37001314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "FileServiceHelper.DecodeId: id={0} : return docId={1}.", id, guid);
			return guid;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(37001315u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FileServiceHelper.DecodeId threw exception on input id={0} : \n{1}", id, ex);
			throw;
		}
	}

	internal static string EncodeId(Guid siteId, Guid webId, Guid docId)
	{
		byte[] array = ComputeHashFromSiteIdWebId(siteId, webId);
		byte[] array2 = new byte[20];
		array.CopyTo(array2, 0);
		docId.ToByteArray().CopyTo(array2, 4);
		ULS.SendTraceTag(9246158u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "FileServiceHelper.EncodeId: siteId={0}, webId={1}, docId={2}.", siteId, webId, docId);
		return "01" + Base32Encoding.ConvertToBase32(array2);
	}

	internal static string GenerateFileAccessUrl(string spHostUrl, Guid siteId, Guid webId, Guid listId, Guid? uniqueItemId, bool version21 = false)
	{
		string fileId = string.Empty;
		if (uniqueItemId.HasValue)
		{
			fileId = EncodeId(siteId, webId, uniqueItemId.Value);
		}
		string text = DriveIdHelper.Encode(siteId, webId, listId);
		string driveUrl = "drives/" + text;
		return GenerateFileItemUrl(spHostUrl, driveUrl, fileId, version21);
	}

	internal static string GenerateFileItemUrl(string hostUrl, string driveUrl, string fileId = null, bool version21 = false)
	{
		string text = (version21 ? "/_api/v2.1/" : "/_api/v2.0/");
		if (string.IsNullOrWhiteSpace(fileId))
		{
			return SPUrlUtility.CombineUrl(hostUrl, text, driveUrl);
		}
		return SPUrlUtility.CombineUrl(hostUrl, text, driveUrl, "items", fileId);
	}

	internal static string GetUrlForSyncRecord(string itemUrl, string rootFolderUrl)
	{
		if (itemUrl.StartsWith("RootFolder", StringComparison.OrdinalIgnoreCase))
		{
			itemUrl = itemUrl.Substring(10);
		}
		return SPUrlUtility.CombineUrl(rootFolderUrl, itemUrl);
	}

	internal static HttpResponseMessage GetErrorResponseFromException(Exception exceptionToConvert)
	{
		if (s_GetErrorResponseFromException == null)
		{
			ULS.SendTraceTag(36475202u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "GetErrorResponseFromException: No converter is set, skipping conversion");
		}
		else
		{
			try
			{
				return s_GetErrorResponseFromException(exceptionToConvert);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36475203u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "GetErrorResponseFromException: Conversion failed with a '{0}' ({1})", ex.GetType().Name, ex.Message);
			}
		}
		return null;
	}

	internal static bool IsCurrentRequestVroomCall(HttpContext context)
	{
		if (context == null || context.Request == null || context.Request.Url == null)
		{
			ULS.SendTraceTag(21549069u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsCurrentRequestVroomCall: Context URL is null. Returning false.");
			return false;
		}
		return IsCurrentRequestVroomCall(context.Request);
	}

	internal static bool IsCurrentRequestVroomCall(HttpRequest request)
	{
		bool result = false;
		if (request == null || request.Url == null)
		{
			ULS.SendTraceTag(24479493u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsCurrentRequestVroomCall: Request URL is null. Returning false.");
			result = false;
		}
		else if (request.Url.AbsolutePath.Contains("/_api/v2.0/"))
		{
			result = true;
		}
		else if (request.Url.AbsolutePath.Contains("/_api/v2.1/"))
		{
			result = true;
		}
		else if (!SPKillSwitch.IsActivated(ClientSvcCountsAsVroomKillswitch, "12/1/2017", "ClientSvcCountsAsVroomKillswitch"))
		{
			if (request.Url.AbsolutePath.Contains("/_vti_bin/client.svc/v2.0/"))
			{
				result = true;
			}
			else if (request.Url.AbsolutePath.Contains("/_vti_bin/client.svc/v2.1/"))
			{
				result = true;
			}
		}
		return result;
	}

	internal static void RegisterVroomExceptionConverter(Func<Exception, HttpResponseMessage> getErrorResponseFromException)
	{
		if (getErrorResponseFromException == null)
		{
			throw new ArgumentNullException("getErrorResponseFromException");
		}
		s_GetErrorResponseFromException = getErrorResponseFromException;
	}

	internal static bool TryGetTokenFromVroomSharesId(HttpRequest request, out string proofToken, out string url)
	{
		proofToken = null;
		url = null;
		if (request == null || request.Url == null)
		{
			ULS.SendTraceTag(24479494u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetTokenFromVroomSharesId: Request is null. Returning false.");
			return false;
		}
		Match match = (SPKillSwitch.IsActivated(TokenFromSharesIdKillswitch, "9/20/2017", "TokenFromSharesIdKillswitch") ? UrlEncodedShareIdRegex.Match(request.Url.ToString()) : UrlEncodedShareIdRegex.Match(request.Url.AbsolutePath));
		if (match != null && match.Success)
		{
			string value = match.Groups["encodedUrl"].Value;
			Uri uri = null;
			try
			{
				string uriString = SPHttpUtility.Base64UrlDecode(value);
				uri = new Uri(uriString);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24945921u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "TryGetTokenFromVroomSharesId: Could not parse shareId. Returning false. Ex: {0}", ex);
				return false;
			}
			url = uri.GetLeftPart(UriPartial.Path);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			string text = nameValueCollection["tempauth"];
			if (!string.IsNullOrEmpty(text))
			{
				proofToken = text;
				return true;
			}
		}
		return false;
	}

	private static uint ComputeHash(byte[] bytes)
	{
		uint num = 0u;
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(bytes);
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= array[i];
		}
		return num;
	}

	private static byte[] ComputeHashFromSiteIdWebId(Guid siteId, Guid webId)
	{
		byte[] array = new byte[32];
		siteId.ToByteArray().CopyTo(array, 0);
		webId.ToByteArray().CopyTo(array, 16);
		uint value = ComputeHash(array);
		return BitConverter.GetBytes(value);
	}
}
