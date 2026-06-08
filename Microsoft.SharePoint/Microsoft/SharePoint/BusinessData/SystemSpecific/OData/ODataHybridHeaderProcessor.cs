using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003785 RID: 14213
	internal static class ODataHybridHeaderProcessor
	{
		// Token: 0x06020EFE RID: 134910 RVA: 0x00B67D14 File Offset: 0x00B65F14
		public static void ValidateODataHeaders(NameValueCollection headers)
		{
			List<string> list = new List<string>(headers.AllKeys);
			foreach (string text in ODataHybridHeaderProcessor.mandatoryRequestHeaders)
			{
				if (!list.Contains(text, StringComparer.OrdinalIgnoreCase))
				{
					string @string = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_MissingHeaders");
					ULS.SendTraceTag(1337050U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, @string, new object[] { text });
					throw new ODataHybridException(@string);
				}
			}
		}

		// Token: 0x06020EFF RID: 134911 RVA: 0x00B67DB4 File Offset: 0x00B65FB4
		public static void SetODataResponseHeaders(WebHeaderCollection webHeaderCollection)
		{
			HttpResponse response = HttpContext.Current.Response;
			List<string> list = new List<string>(webHeaderCollection.AllKeys);
			foreach (string text in ODataHybridHeaderProcessor.allowedResponseHeaders)
			{
				if (list.Contains(text, StringComparer.OrdinalIgnoreCase))
				{
					string text2 = "BCSOData-" + text;
					response.Headers.Add(text2, webHeaderCollection[text]);
				}
			}
		}

		// Token: 0x06020F00 RID: 134912 RVA: 0x00B67E47 File Offset: 0x00B66047
		public static IDictionary<string, string> GetODataResponseHeaders(NameValueCollection responseHeaders)
		{
			return ODataHybridHeaderProcessor.GetODataHeaders(responseHeaders, "BCSOData-", (string val) => true);
		}

		// Token: 0x06020F01 RID: 134913 RVA: 0x00B67E74 File Offset: 0x00B66074
		public static IDictionary<string, string> FillODataRequestHeaders(string odataUrl, string httpMethod, string mimeType, string authenticationMode, string ssoApplicationId, string ssoProviderImplId, IDictionary<string, string> inputHeaders)
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["BCSOData-Url"] = odataUrl;
			dictionary["BCSOData-HttpMethod"] = httpMethod;
			dictionary["BCSOData-AuthenticationMode"] = authenticationMode;
			dictionary["BCSOData-SsoApplicationId"] = ssoApplicationId;
			dictionary["BCSOData-SsoProviderImplementation"] = ssoProviderImplId;
			dictionary["BCSOData-Accept"] = mimeType;
			dictionary["BCSOData-Content-Type"] = mimeType;
			if (inputHeaders != null)
			{
				foreach (string text in inputHeaders.Keys)
				{
					string text2 = inputHeaders[text];
					dictionary["BCSOData-" + text] = text2;
				}
			}
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			if (currentCulture != null)
			{
				dictionary["BCSOData-CultureInfo"] = currentCulture.Name;
			}
			return dictionary;
		}

		// Token: 0x06020F02 RID: 134914 RVA: 0x00B67F5B File Offset: 0x00B6615B
		public static IDictionary<string, string> GetODataExtensionProperties(NameValueCollection requestHeaders, string headerFilterPattern)
		{
			return ODataHybridHeaderProcessor.GetODataHeaders(requestHeaders, headerFilterPattern, (string val) => true);
		}

		// Token: 0x06020F03 RID: 134915 RVA: 0x00B67F96 File Offset: 0x00B66196
		public static IDictionary<string, string> GetODataRequestHeaders(NameValueCollection requestHeaders)
		{
			return ODataHybridHeaderProcessor.GetODataHeaders(requestHeaders, "BCSOData-", (string val) => !ODataHybridHeaderProcessor.mandatoryRequestHeaders.Contains(val, StringComparer.OrdinalIgnoreCase));
		}

		// Token: 0x06020F04 RID: 134916 RVA: 0x00B67FC0 File Offset: 0x00B661C0
		public static void GetODataServiceInfo(NameValueCollection requestHeaders, out string odataUrl, out string httpMethod, out ODataAuthenticationMode authMode, out string ssoApplId, out string ssoProviderImplId)
		{
			odataUrl = requestHeaders["BCSOData-Url"];
			httpMethod = requestHeaders["BCSOData-HttpMethod"];
			ODataAuthenticationMode odataAuthenticationMode = ODataAuthenticationMode.PassThrough;
			if (!Enum.TryParse<ODataAuthenticationMode>(requestHeaders["BCSOData-AuthenticationMode"], true, out odataAuthenticationMode))
			{
				string @string = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_IncorrectAuthMode");
				ULS.SendTraceTag(1337051U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, @string, new object[] { requestHeaders["BCSOData-AuthenticationMode"] });
				throw new ODataHybridException(@string);
			}
			authMode = odataAuthenticationMode;
			ssoApplId = requestHeaders["BCSOData-SsoApplicationId"];
			ssoProviderImplId = requestHeaders["BCSOData-SsoProviderImplementation"];
		}

		// Token: 0x06020F05 RID: 134917 RVA: 0x00B68060 File Offset: 0x00B66260
		public static string GetODataHeaderValue(NameValueCollection headers, string headerName)
		{
			string text = "BCSOData-" + headerName;
			string text2 = string.Empty;
			List<string> list = new List<string>(headers.AllKeys);
			if (list.Contains(text, StringComparer.OrdinalIgnoreCase))
			{
				text2 = headers[text];
			}
			return text2;
		}

		// Token: 0x06020F06 RID: 134918 RVA: 0x00B680A2 File Offset: 0x00B662A2
		public static void SetErrorCodeHeader(NameValueCollection headers, string errorCode)
		{
			headers["BCSOData-HttpStatusCode"] = errorCode;
		}

		// Token: 0x06020F07 RID: 134919 RVA: 0x00B680B0 File Offset: 0x00B662B0
		public static void SetCredentialsManagementUri(NameValueCollection headers, string credentialsUri)
		{
			headers["BCSOData-CredentialsManagementUri"] = credentialsUri;
		}

		// Token: 0x06020F08 RID: 134920 RVA: 0x00B680C0 File Offset: 0x00B662C0
		private static IDictionary<string, string> GetODataHeaders(NameValueCollection headers, string headerFilterPattern, Func<string, bool> filterHeaderDelegate)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			List<string> list = new List<string>(headers.AllKeys);
			int length = headerFilterPattern.Length;
			foreach (string text in list)
			{
				if (filterHeaderDelegate(text) && text.StartsWith(headerFilterPattern, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text.Substring(length);
					dictionary.Add(text2, headers[text]);
				}
			}
			return dictionary;
		}

		// Token: 0x0401AB7E RID: 109438
		private static List<string> mandatoryRequestHeaders = new List<string> { "BCSOData-Url", "BCSOData-AuthenticationMode", "BCSOData-HttpMethod", "BCSOData-SsoApplicationId", "BCSOData-SsoProviderImplementation" };

		// Token: 0x0401AB7F RID: 109439
		private static List<string> allowedResponseHeaders = new List<string> { "Content-Type", "DataServiceVersion", "MaxDataServiceVersion", "ETag", "Content-Encoding" };
	}
}
