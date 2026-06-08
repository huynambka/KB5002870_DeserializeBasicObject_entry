using System;
using System.Linq;
using System.Net.Http;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class OlsDebuggingInfo
{
	internal static readonly string OlsCorrelationIdTag = "request-id";

	internal static readonly string OlsMachineNameTag = "X-CalculatedBETarget";

	internal Guid OlsCorrelationId { get; set; }

	internal string OlsMachineName { get; set; }

	internal OlsCustomErrorCode OlsErrorCode { get; set; }

	internal bool OlsFlightedForOfficeGraphApi { get; set; }

	internal bool OlsFlightedForOfficeGraphStore { get; set; }

	public OlsDebuggingInfo()
		: this(Guid.Empty, string.Empty, OlsCustomErrorCode.Undefined, flightedForOfficeGraphApi: false, flightedForOfficeGraphStore: true)
	{
	}

	public OlsDebuggingInfo(Guid correlationId, string machineName, OlsCustomErrorCode olsCustomErrorCode, bool flightedForOfficeGraphApi, bool flightedForOfficeGraphStore)
	{
		OlsCorrelationId = correlationId;
		OlsMachineName = machineName;
		OlsErrorCode = olsCustomErrorCode;
		OlsFlightedForOfficeGraphApi = flightedForOfficeGraphApi;
		OlsFlightedForOfficeGraphStore = flightedForOfficeGraphStore;
	}

	public override string ToString()
	{
		if (OlsCorrelationId == Guid.Empty && string.IsNullOrEmpty(OlsMachineName))
		{
			return "<N/A>";
		}
		return $"<CorrelationId={OlsCorrelationId}, Machine={OlsMachineName}, OlsErrorCode={OlsErrorCode}> ";
	}

	internal static OlsDebuggingInfo GetDebuggingInfoFromHttpResponse(HttpResponseMessage responseMessage)
	{
		OlsDebuggingInfo olsDebuggingInfo = new OlsDebuggingInfo();
		if (responseMessage == null)
		{
			throw new ArgumentNullException("responseMessage");
		}
		if (responseMessage.Content != null)
		{
			string result = responseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();
			if (!string.IsNullOrEmpty(result))
			{
				if (result.IndexOf(OlsCustomErrorCode.FeatureDisabled.ToString(), StringComparison.OrdinalIgnoreCase) != -1)
				{
					olsDebuggingInfo.OlsFlightedForOfficeGraphStore = false;
				}
				else if (result.IndexOf(OlsCustomErrorCode.ProxyAddressNotFound.ToString(), StringComparison.InvariantCultureIgnoreCase) != -1)
				{
					olsDebuggingInfo.OlsErrorCode = OlsCustomErrorCode.ProxyAddressNotFound;
				}
				else if (result.IndexOf(OlsCustomErrorCode.SpoLogicalFileIdNotResolved.ToString(), StringComparison.InvariantCultureIgnoreCase) != -1)
				{
					olsDebuggingInfo.OlsErrorCode = OlsCustomErrorCode.SpoLogicalFileIdNotResolved;
				}
				else if (result.IndexOf(OlsCustomErrorCode.EntityPostThrottled.ToString(), StringComparison.InvariantCultureIgnoreCase) != -1)
				{
					olsDebuggingInfo.OlsErrorCode = OlsCustomErrorCode.EntityPostThrottled;
				}
				else if (result.IndexOf(OlsCustomErrorCode.SpoFileNotFound.ToString(), StringComparison.InvariantCultureIgnoreCase) != -1)
				{
					olsDebuggingInfo.OlsErrorCode = OlsCustomErrorCode.SpoFileNotFound;
				}
			}
		}
		if (responseMessage.Headers != null)
		{
			if (responseMessage.Headers.TryGetValues(OlsCorrelationIdTag, out var values) && Guid.TryParse(values.FirstOrDefault(), out var result2))
			{
				olsDebuggingInfo.OlsCorrelationId = result2;
			}
			if (responseMessage.Headers.TryGetValues(OlsMachineNameTag, out values))
			{
				string text = values.FirstOrDefault();
				if (!string.IsNullOrEmpty(text))
				{
					olsDebuggingInfo.OlsMachineName = text;
				}
			}
			if (responseMessage.Headers.TryGetValues("Preference-Applied", out values))
			{
				string text2 = values.FirstOrDefault();
				if (!string.IsNullOrEmpty(text2) && (text2.IndexOf("OfficeGraphActions", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("OfficeGraphActionsv2", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					olsDebuggingInfo.OlsFlightedForOfficeGraphApi = true;
				}
			}
		}
		return olsDebuggingInfo;
	}
}
