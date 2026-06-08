using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.Analytics;

internal class PostHttpResult : HttpResult
{
	private static readonly string OlsCorrelationIdTag = "request-id";

	private static readonly string OlsMachineNameTag = "X-CalculatedBETarget";

	private static readonly string OlsPreferenceTag = "Preference-Applied";

	private static readonly string OlsPreferenceTagValue = "exchange.behavior=\"OfficeGraphActions\"";

	private static readonly List<string> ExpectedErrorCodes = new List<string>
	{
		HttpResult.EntityPostThrottled,
		"ProxyAddressNotFound",
		"FeatureDisabled",
		"ErrorInvalidLicense",
		"ErrorJitProvisioning",
		"JitProvisioningSuccess",
		"JitProvisioningWarning",
		"JitProvisioningNotFlighted",
		"JitProvisioningOfficeGraphRestApiNotFlighted",
		"EhamJitProvisioningNotFlighted",
		"ErrorNonExistentMailbox",
		"MarkedAsGuest",
		"SpoLogicalFileIdNotResolved_Attachment",
		"ErrorOrganizationAccessBlocked",
		"QuotaExceededException",
		"ErrorMessagePerFolderCountReceiveQuotaExceeded",
		"RemoteShardErrorMessagePerFolderCountReceiveQuotaExceeded",
		"RemoteShardQuotaExceededException"
	};

	internal Guid OlsCorrelationId { get; set; }

	internal string OlsMachineName { get; set; }

	internal bool FlightedForOfficeGraphApi { get; set; }

	internal bool FlightedForOfficeGraphStore { get; set; }

	internal PostHttpResult()
	{
		base.Error = new ErrorInfo();
	}

	internal PostHttpResult(HttpResponseHeaders httpResponseHeaders, string responseBody, bool isSuccessStatusCode, HttpStatusCode statusCode)
	{
		GetGraphresponseErrorInfo(httpResponseHeaders, responseBody, out var errorCode, out var olsCorrelationId, out var olsMachineName, out var olsFlightedForOfficeGraphStore, out var olsFlightedForOfficeGraphApi);
		base.Error = new ErrorInfo
		{
			HttpCode = statusCode,
			ErrorCode = (string.IsNullOrEmpty(errorCode) ? string.Empty : errorCode)
		};
		base.Succeeded = isSuccessStatusCode || (base.Error != null && base.Error.HttpCode == (HttpStatusCode)429 && base.Error.ErrorCode == HttpResult.EntityPostThrottled);
		OlsCorrelationId = olsCorrelationId;
		OlsMachineName = olsMachineName;
		FlightedForOfficeGraphStore = olsFlightedForOfficeGraphStore;
		FlightedForOfficeGraphApi = olsFlightedForOfficeGraphApi;
	}

	internal bool IsExpectedError()
	{
		return ExpectedErrorCodes.Contains(base.Error.ErrorCode);
	}

	internal bool Is15MinThrottling()
	{
		if (base.Error != null && base.Error.HttpCode == (HttpStatusCode)429)
		{
			return base.Error.ErrorCode == HttpResult.EntityPostThrottled;
		}
		return false;
	}

	private static void GetGraphresponseErrorInfo(HttpResponseHeaders httpResponseHeaders, string responseBody, out string errorCode, out Guid olsCorrelationId, out string olsMachineName, out bool olsFlightedForOfficeGraphStore, out bool olsFlightedForOfficeGraphApi)
	{
		errorCode = string.Empty;
		olsCorrelationId = Guid.Empty;
		olsMachineName = string.Empty;
		olsFlightedForOfficeGraphStore = true;
		olsFlightedForOfficeGraphApi = false;
		if (!string.IsNullOrEmpty(responseBody))
		{
			try
			{
				dynamic val = JsonConvert.DeserializeObject<object>(responseBody);
				if (val != null && val["error"] != null && val["error"]["code"] != null)
				{
					errorCode = (string)val["error"]["code"];
				}
			}
			catch (JsonReaderException)
			{
			}
			catch (Exception)
			{
			}
			if (responseBody.IndexOf(OlsCustomErrorCode.FeatureDisabled.ToString(), StringComparison.OrdinalIgnoreCase) != -1)
			{
				olsFlightedForOfficeGraphStore = false;
			}
		}
		if (httpResponseHeaders == null)
		{
			return;
		}
		if (httpResponseHeaders.TryGetValues(OlsCorrelationIdTag, out var values) && Guid.TryParse(values.FirstOrDefault(), out var result))
		{
			olsCorrelationId = result;
		}
		if (httpResponseHeaders.TryGetValues(OlsMachineNameTag, out values))
		{
			string text = values.FirstOrDefault();
			if (!string.IsNullOrEmpty(text))
			{
				olsMachineName = text;
			}
		}
		if (httpResponseHeaders.TryGetValues(OlsPreferenceTag, out values))
		{
			string text2 = values.FirstOrDefault();
			if (!string.IsNullOrEmpty(text2) && text2.Equals(OlsPreferenceTagValue, StringComparison.OrdinalIgnoreCase))
			{
				olsFlightedForOfficeGraphApi = true;
			}
		}
	}

	public override string ToString()
	{
		return string.Format("{0} HttpCode:'{1}' ErrorCode:'{2}', RetryAfter (seconds):'{3}'", base.Succeeded ? "PostToOlsSucceeded" : "PostToOlsFailed", (base.Error == null) ? string.Empty : base.Error.HttpCode.ToString(), (base.Error == null) ? string.Empty : base.Error.ErrorCode, base.RetryAfter.HasValue ? base.RetryAfter.Value.Seconds.ToString() : "n/a");
	}
}
