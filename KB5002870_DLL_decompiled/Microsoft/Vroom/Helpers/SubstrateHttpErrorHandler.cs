using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.OneDrive.ServiceLocation;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

public class SubstrateHttpErrorHandler : IHttpErrorHandler
{
	private static readonly Regex DiagnosticRegex = new Regex("error_category=\"([\\w_]+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex DiagnosticRegexKilled = new Regex("error_category=\"([\\w_]+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly ISet<string> SubstrateExpectedErrors = new HashSet<string> { "ActivitySharingDisabled", "ErrorMailboxMoveInProgress", "MailboxInfoStale", "JitProvisioningSuccess", "ErrorInvalidUser", "invalid_user" };

	public async Task<AnalyticsWebRequestException> CreateAnalyticsException(HttpResponseMessage responseMessage, Request request, IDictionary<string, string> monitoringProperties)
	{
		HttpStatusCode statusCode = responseMessage.StatusCode;
		string externalErrorCode = null;
		string errorResponseString = await responseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (!string.IsNullOrEmpty(errorResponseString))
		{
			try
			{
				JObject val = JObject.Parse(errorResponseString);
				JToken val2 = ((JToken)val).SelectToken("error");
				externalErrorCode = ((object)val2.SelectToken("code")).ToString();
			}
			catch (Exception ex)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Unable to parse error response from Substrate Api: {0}", new object[1] { ex.Message });
				AnalyticsWebRequestException ex2 = new AnalyticsWebRequestException(message, statusCode, errorResponseString);
				ex2.ExpectedError = true;
				ex2.ErrorCode = "ParsingError_" + ex.GetType().Name;
				ex2.MonitoringProperties = monitoringProperties;
				return ex2;
			}
		}
		if (request.QosErrorMapper != null)
		{
			string qosErrorCode = await request.QosErrorMapper(request, responseMessage, externalErrorCode).ConfigureAwait(continueOnCapturedContext: false);
			if (!string.IsNullOrEmpty(qosErrorCode))
			{
				return CreateException(statusCode, qosErrorCode, errorResponseString, monitoringProperties, isExpected: true);
			}
		}
		if (statusCode == HttpStatusCode.NotFound)
		{
			monitoringProperties.Add("TargetUserRecipientType", request.TargetUserRecipientType);
			string errorCode = ((string.Equals(request.TargetUserRecipientType, "User") || string.Equals(request.TargetUserRecipientType, "MailUser")) ? "NotFound_Eham" : "NotFound");
			return CreateException(statusCode, errorCode, errorResponseString, monitoringProperties, isExpected: true);
		}
		string diagnosticHeader = responseMessage.GetHeaderValue("X-MS-Diagnostics");
		if (!string.IsNullOrWhiteSpace(diagnosticHeader))
		{
			Match match = Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", DiagnosticRegex, DiagnosticRegexKilled).Match(diagnosticHeader);
			if (match.Success && match.Groups.Count > 0 && !string.IsNullOrWhiteSpace(match.Groups[1].Value))
			{
				externalErrorCode = match.Groups[1].Value;
			}
			string[] array = diagnosticHeader.Split(';');
			if (int.TryParse(array[0], out var result))
			{
				monitoringProperties.Add("XMSDiagnosticsHeaderCode", result.ToString());
			}
		}
		if (!string.IsNullOrEmpty(externalErrorCode))
		{
			bool isExpected = SubstrateExpectedErrors.Contains(externalErrorCode);
			return CreateException(statusCode, externalErrorCode, errorResponseString, monitoringProperties, isExpected);
		}
		return null;
	}

	private static AnalyticsWebRequestException CreateException(HttpStatusCode statusCode, string errorCode, string errorResponse, IDictionary<string, string> monitoringProperties, bool isExpected)
	{
		monitoringProperties = monitoringProperties ?? new Dictionary<string, string>(1);
		monitoringProperties.Add("ExternalError", errorCode);
		AnalyticsWebRequestException ex = new AnalyticsWebRequestException("Request to Substrate failed.", statusCode, errorResponse);
		ex.ExpectedError = isExpected;
		ex.ErrorCode = errorCode;
		ex.MonitoringProperties = monitoringProperties;
		return ex;
	}
}
