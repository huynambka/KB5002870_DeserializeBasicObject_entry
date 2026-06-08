using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using Microsoft.Office.Web.Common.ExchangeApi;

namespace Microsoft.Office.Web.Common.SafeLinks;

public class SafeLinksGetPolicyRequest : ASafeLinksServiceRequest
{
	internal const string SetCookieHeaderValue = "Set-Cookie";

	internal const string PolicyCookieHeaderV1ParamValue = "Policy";

	internal const string PolicyCookieHeaderV2Format = "SafeLinks=";

	protected override string LogRequestName => "GetPolicy";

	protected override PerfMeasurementId PerfMeasurementId => (PerfMeasurementId)244;

	protected override HttpMethod HttpMethod => HttpMethod.Get;

	protected override string ContentType => string.Empty;

	public SafeLinksGetPolicyRequest(IExchangeAuthHelper exchangeAuthHelper, X509Certificate2 certificate, string endpointUrl, string tenantId, string userEmailAddress, bool isSafeLinksDebugRequest)
		: base(exchangeAuthHelper, certificate, endpointUrl, tenantId, userEmailAddress, isSafeLinksDebugRequest)
	{
	}

	protected override ISafeLinksServiceResponse ParseResponse(HttpRequestAsyncResult result, NameValueCollection responseHeaders, MemoryStream responseStream)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		SafeLinksGetPolicyResponse safeLinksGetPolicyResponse = null;
		if (responseStream.Length > 0)
		{
			safeLinksGetPolicyResponse = DeserializeResponse<SafeLinksGetPolicyResponse>(responseStream);
		}
		if (result.StatusCode != HttpStatusCode.OK)
		{
			Log.TraceTag(23189403u, logCategory, Log.Level.Error, "GetPolicy request failed with status code {0}", result.StatusCode);
			if (safeLinksGetPolicyResponse != null)
			{
				string arg = $"CorrelationId: {safeLinksGetPolicyResponse.safeLinksDiagnostics.CorrelationId}, " + $"ServerName: {safeLinksGetPolicyResponse.safeLinksDiagnostics.ServerName}, " + $"ServerVersion: {safeLinksGetPolicyResponse.safeLinksDiagnostics.ServerVersion}, " + $"ServerLatency: {safeLinksGetPolicyResponse.safeLinksDiagnostics.ServerLatency}";
				Log.TraceTag(24118793u, logCategory, Log.Level.Error, $"Diagnostics info from Safelinks API response: {arg}");
			}
			LogFailureResponse(result, responseStream);
			return CreateFailureResponse(SafeLinksServiceErrorText.GenericErrorText, result.StatusCode);
		}
		if (safeLinksGetPolicyResponse == null)
		{
			Log.TraceTag(23189404u, logCategory, Log.Level.Error, "Deserialized response for {0} request is null.", LogRequestName);
			LogFailureResponse(result, responseStream);
			return CreateFailureResponse("Unable to deserialize response into a SafeLinksGetPolicyResponse object.", HttpStatusCode.InternalServerError);
		}
		if (responseHeaders != null && responseHeaders.HasKeys() && !string.IsNullOrEmpty(responseHeaders["Set-Cookie"]))
		{
			string policyCookieFromHeader = GetPolicyCookieFromHeader(responseHeaders["Set-Cookie"]);
			safeLinksGetPolicyResponse.PolicyCookie = policyCookieFromHeader;
		}
		if (string.IsNullOrEmpty(safeLinksGetPolicyResponse.WebAffinitizedUrl))
		{
			Log.TraceTag(23189405u, logCategory, Log.Level.Error, "Response for {0} request is missing the WebAffinitizedUrl", LogRequestName);
			LogFailureResponse(result, responseStream);
			return CreateFailureResponse("WebAffinitizedUrl value is missing from the response.", HttpStatusCode.InternalServerError);
		}
		safeLinksGetPolicyResponse.WasSuccessful = true;
		safeLinksGetPolicyResponse.StatusCode = result.StatusCode;
		return safeLinksGetPolicyResponse;
	}

	protected override ISafeLinksServiceResponse CreateRedirectResponse(HttpStatusCode statusCode)
	{
		return new SafeLinksGetPolicyResponse(success: false, statusCode);
	}

	protected override ISafeLinksServiceResponse CreateFailureResponse(string errorText, HttpStatusCode statusCode)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(23189406u, logCategory, Log.Level.Error, "Creating failure response for {0}.", LogRequestName);
		return new SafeLinksGetPolicyResponse(success: false, statusCode, errorText);
	}

	private string GetPolicyCookieFromHeader(string setCookieValue)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(setCookieValue))
			{
				string[] array = setCookieValue.Split(';');
				if (array.Length == 0)
				{
					return string.Empty;
				}
				string text = array[0];
				if (string.IsNullOrEmpty(text))
				{
					return string.Empty;
				}
				if (!IsGetPolicyResponseV1(text))
				{
					result = ((!IsGetPolicyResponseV2(text)) ? string.Empty : HttpUtility.UrlEncode(text));
				}
				else
				{
					string[] array2 = text.Split('=');
					if (array2.Length > 1 && string.Compare(array2[0], "Policy", StringComparison.OrdinalIgnoreCase) == 0)
					{
						result = HttpUtility.UrlDecode(array2[1]);
					}
				}
			}
			return result;
		}
		catch (ArgumentNullException ex)
		{
			ExceptionReporting.ReportExceptionTag(23725329u, logCategory, ex, "{0} Argument null exception processing SafeLinks request with error {1} ", LogRequestName, ex.ToString());
			return string.Empty;
		}
		catch (ArgumentOutOfRangeException ex2)
		{
			ExceptionReporting.ReportExceptionTag(23725330u, logCategory, ex2, "{0} Argument out of range exception processing Cookie header {1} with error {2} ", LogRequestName, setCookieValue, ex2.ToString());
			return string.Empty;
		}
	}

	private bool IsGetPolicyResponseV1(string policyCookieString)
	{
		if (!string.IsNullOrEmpty(policyCookieString))
		{
			return policyCookieString.StartsWith("Policy");
		}
		return false;
	}

	private bool IsGetPolicyResponseV2(string policyCookieString)
	{
		if (!string.IsNullOrEmpty(policyCookieString))
		{
			return policyCookieString.StartsWith("SafeLinks=");
		}
		return false;
	}
}
