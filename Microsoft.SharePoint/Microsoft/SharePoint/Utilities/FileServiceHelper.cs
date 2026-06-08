using System;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FBF RID: 8127
	internal static class FileServiceHelper
	{
		// Token: 0x060140D1 RID: 82129 RVA: 0x007C41D0 File Offset: 0x007C23D0
		internal static Guid DecodeId(string id, Guid expectedSiteId, Guid expectedWebId)
		{
			Guid guid;
			try
			{
				if (string.IsNullOrEmpty(id) || id.Length != 34)
				{
					ULS.SendTraceTag(37001312U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileServiceHelper.DecodeId has input either is empty or incorrect length: id={0}.", new object[] { id });
					guid = Guid.Empty;
				}
				else
				{
					string text = id.Substring(2, 32);
					byte[] array = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray<byte>();
					byte[] array2 = new byte[4];
					Array.Copy(array, 0, array2, 0, 4);
					byte[] array3 = new byte[16];
					Array.Copy(array, 4, array3, 0, 16);
					byte[] array4 = FileServiceHelper.ComputeHashFromSiteIdWebId(expectedSiteId, expectedWebId);
					if (!array4.SequenceEqual<byte>(array2))
					{
						ULS.SendTraceTag(37001313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileServiceHelper.DecodeId input targetId={0} because either siteId or webIdis not as expected: siteId={1}, webId={2}.", new object[] { id, expectedSiteId, expectedWebId });
						guid = Guid.Empty;
					}
					else
					{
						Guid guid2 = new Guid(array3);
						ULS.SendTraceTag(37001314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "FileServiceHelper.DecodeId: id={0} : return docId={1}.", new object[] { id, guid2 });
						guid = guid2;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(37001315U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FileServiceHelper.DecodeId threw exception on input id={0} : \n{1}", new object[] { id, ex });
				throw;
			}
			return guid;
		}

		// Token: 0x060140D2 RID: 82130 RVA: 0x007C4340 File Offset: 0x007C2540
		internal static string EncodeId(Guid siteId, Guid webId, Guid docId)
		{
			byte[] array = FileServiceHelper.ComputeHashFromSiteIdWebId(siteId, webId);
			byte[] array2 = new byte[20];
			array.CopyTo(array2, 0);
			docId.ToByteArray().CopyTo(array2, 4);
			ULS.SendTraceTag(9246158U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "FileServiceHelper.EncodeId: siteId={0}, webId={1}, docId={2}.", new object[] { siteId, webId, docId });
			return "01" + Base32Encoding.ConvertToBase32(array2);
		}

		// Token: 0x060140D3 RID: 82131 RVA: 0x007C43BC File Offset: 0x007C25BC
		internal static string GenerateFileAccessUrl(string spHostUrl, Guid siteId, Guid webId, Guid listId, Guid? uniqueItemId, bool version21 = false)
		{
			string text = string.Empty;
			if (uniqueItemId != null)
			{
				text = FileServiceHelper.EncodeId(siteId, webId, uniqueItemId.Value);
			}
			string text2 = DriveIdHelper.Encode(siteId, webId, listId);
			string text3 = "drives/" + text2;
			return FileServiceHelper.GenerateFileItemUrl(spHostUrl, text3, text, version21);
		}

		// Token: 0x060140D4 RID: 82132 RVA: 0x007C4408 File Offset: 0x007C2608
		internal static string GenerateFileItemUrl(string hostUrl, string driveUrl, string fileId = null, bool version21 = false)
		{
			string text = (version21 ? "/_api/v2.1/" : "/_api/v2.0/");
			if (string.IsNullOrWhiteSpace(fileId))
			{
				return SPUrlUtility.CombineUrl(new string[] { hostUrl, text, driveUrl });
			}
			return SPUrlUtility.CombineUrl(new string[] { hostUrl, text, driveUrl, "items", fileId });
		}

		// Token: 0x060140D5 RID: 82133 RVA: 0x007C446C File Offset: 0x007C266C
		internal static string GetUrlForSyncRecord(string itemUrl, string rootFolderUrl)
		{
			if (itemUrl.StartsWith("RootFolder", StringComparison.OrdinalIgnoreCase))
			{
				itemUrl = itemUrl.Substring(10);
			}
			return SPUrlUtility.CombineUrl(rootFolderUrl, itemUrl);
		}

		// Token: 0x060140D6 RID: 82134 RVA: 0x007C4490 File Offset: 0x007C2690
		internal static HttpResponseMessage GetErrorResponseFromException(Exception exceptionToConvert)
		{
			if (FileServiceHelper.s_GetErrorResponseFromException == null)
			{
				ULS.SendTraceTag(36475202U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "GetErrorResponseFromException: No converter is set, skipping conversion");
			}
			else
			{
				try
				{
					return FileServiceHelper.s_GetErrorResponseFromException(exceptionToConvert);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36475203U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "GetErrorResponseFromException: Conversion failed with a '{0}' ({1})", new object[]
					{
						ex.GetType().Name,
						ex.Message
					});
				}
			}
			return null;
		}

		// Token: 0x060140D7 RID: 82135 RVA: 0x007C4518 File Offset: 0x007C2718
		internal static bool IsCurrentRequestVroomCall(HttpContext context)
		{
			if (context == null || context.Request == null || context.Request.Url == null)
			{
				ULS.SendTraceTag(21549069U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsCurrentRequestVroomCall: Context URL is null. Returning false.");
				return false;
			}
			return FileServiceHelper.IsCurrentRequestVroomCall(context.Request);
		}

		// Token: 0x060140D8 RID: 82136 RVA: 0x007C4568 File Offset: 0x007C2768
		internal static bool IsCurrentRequestVroomCall(HttpRequest request)
		{
			bool flag = false;
			if (request == null || request.Url == null)
			{
				ULS.SendTraceTag(24479493U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsCurrentRequestVroomCall: Request URL is null. Returning false.");
				flag = false;
			}
			else if (request.Url.AbsolutePath.Contains("/_api/v2.0/"))
			{
				flag = true;
			}
			else if (request.Url.AbsolutePath.Contains("/_api/v2.1/"))
			{
				flag = true;
			}
			else if (!SPKillSwitch.IsActivated(FileServiceHelper.ClientSvcCountsAsVroomKillswitch, "12/1/2017", "ClientSvcCountsAsVroomKillswitch"))
			{
				if (request.Url.AbsolutePath.Contains("/_vti_bin/client.svc/v2.0/"))
				{
					flag = true;
				}
				else if (request.Url.AbsolutePath.Contains("/_vti_bin/client.svc/v2.1/"))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060140D9 RID: 82137 RVA: 0x007C4626 File Offset: 0x007C2826
		internal static void RegisterVroomExceptionConverter(Func<Exception, HttpResponseMessage> getErrorResponseFromException)
		{
			if (getErrorResponseFromException == null)
			{
				throw new ArgumentNullException("getErrorResponseFromException");
			}
			FileServiceHelper.s_GetErrorResponseFromException = getErrorResponseFromException;
		}

		// Token: 0x060140DA RID: 82138 RVA: 0x007C463C File Offset: 0x007C283C
		internal static bool TryGetTokenFromVroomSharesId(HttpRequest request, out string proofToken, out string url)
		{
			proofToken = null;
			url = null;
			if (request == null || request.Url == null)
			{
				ULS.SendTraceTag(24479494U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetTokenFromVroomSharesId: Request is null. Returning false.");
				return false;
			}
			Match match;
			if (!SPKillSwitch.IsActivated(FileServiceHelper.TokenFromSharesIdKillswitch, "9/20/2017", "TokenFromSharesIdKillswitch"))
			{
				match = FileServiceHelper.UrlEncodedShareIdRegex.Match(request.Url.AbsolutePath);
			}
			else
			{
				match = FileServiceHelper.UrlEncodedShareIdRegex.Match(request.Url.ToString());
			}
			if (match != null && match.Success)
			{
				string value = match.Groups["encodedUrl"].Value;
				Uri uri = null;
				try
				{
					string text = SPHttpUtility.Base64UrlDecode(value);
					uri = new Uri(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24945921U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "TryGetTokenFromVroomSharesId: Could not parse shareId. Returning false. Ex: {0}", new object[] { ex });
					return false;
				}
				url = uri.GetLeftPart(UriPartial.Path);
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
				string text2 = nameValueCollection["tempauth"];
				if (!string.IsNullOrEmpty(text2))
				{
					proofToken = text2;
					return true;
				}
				return false;
			}
			return false;
		}

		// Token: 0x060140DB RID: 82139 RVA: 0x007C476C File Offset: 0x007C296C
		private static uint ComputeHash(byte[] bytes)
		{
			uint num = 0U;
			using (SHA256 sha = SHA256.Create())
			{
				byte[] array = sha.ComputeHash(bytes);
				for (int i = 0; i < 4; i++)
				{
					num <<= 8;
					num |= (uint)array[i];
				}
			}
			return num;
		}

		// Token: 0x060140DC RID: 82140 RVA: 0x007C47BC File Offset: 0x007C29BC
		private static byte[] ComputeHashFromSiteIdWebId(Guid siteId, Guid webId)
		{
			byte[] array = new byte[32];
			siteId.ToByteArray().CopyTo(array, 0);
			webId.ToByteArray().CopyTo(array, 16);
			uint num = FileServiceHelper.ComputeHash(array);
			return BitConverter.GetBytes(num);
		}

		// Token: 0x0400D219 RID: 53785
		internal const string DrivesUrlPart = "drives";

		// Token: 0x0400D21A RID: 53786
		internal const string EntityTag_CTagPrefix = "\"c:";

		// Token: 0x0400D21B RID: 53787
		internal static readonly Guid TokenFromSharesIdKillswitch = Guid.Parse("1F845A6F-9A0A-435A-BE4B-40B30510CC70");

		// Token: 0x0400D21C RID: 53788
		internal static readonly Guid ClientSvcCountsAsVroomKillswitch = Guid.Parse("43748695-887E-4DD1-BE49-8E6A10DEA426");

		// Token: 0x0400D21D RID: 53789
		private static Func<Exception, HttpResponseMessage> s_GetErrorResponseFromException;

		// Token: 0x0400D21E RID: 53790
		private static readonly Regex UrlEncodedShareIdRegex = new Regex("/shares/u!(?<encodedUrl>[^/]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}
}
