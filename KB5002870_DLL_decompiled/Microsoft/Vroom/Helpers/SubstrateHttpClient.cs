using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using Microsoft.OneDrive.ServiceLocation;

namespace Microsoft.Vroom.Helpers;

public class SubstrateHttpClient : GenericAnalyticsHttpClient, IAnalyticsHttpClient
{
	private static readonly Regex PreferenceAppliedHeaderVersionExtractRegex = new Regex("outlook.diagnostics=\"versions:microsoft.exchange.odata=(.*?)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex PreferenceAppliedHeaderVersionExtractRegexKilled = new Regex("outlook.diagnostics=\"versions:microsoft.exchange.odata=(.*?)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly object Locker = new object();

	private static HttpClient substrateClient;

	private IHttpErrorHandler errorHandler;

	public override string WorkloadName => "Substrate";

	protected override IHttpErrorHandler ErrorHandler => errorHandler ?? (errorHandler = new SubstrateHttpErrorHandler());

	public SubstrateHttpClient(ProviderAuthenticationData providerAuthenticationData)
		: base(providerAuthenticationData)
	{
	}

	public override IDictionary<string, string> GetMonitoringProperties(HttpResponseMessage response)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(base.GetMonitoringProperties(response));
		dictionary.Add("CalculatedFETarget", response.GetHeaderValue("X-CalculatedFETarget"));
		dictionary.Add("BackendStatus", response.GetHeaderValue("X-BackEndHttpStatus"));
		dictionary.Add("FeProxyInfo", response.GetHeaderValue("X-FEProxyInfo"));
		dictionary.Add("DiagInfo", response.GetHeaderValue("X-DiagInfo"));
		dictionary.Add("FEServer", response.GetHeaderValue("X-FEServer"));
		dictionary.Add("BEServer", response.GetHeaderValue("X-BEServer"));
		IDictionary<string, string> dictionary2 = dictionary;
		string headerValue = response.GetHeaderValue("Preference-Applied");
		if (!string.IsNullOrEmpty(headerValue))
		{
			Match match = Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", PreferenceAppliedHeaderVersionExtractRegex, PreferenceAppliedHeaderVersionExtractRegexKilled).Match(headerValue);
			if (match.Success && match.Groups.Count > 1)
			{
				dictionary2.Add("BeVersion", match.Groups[1].Value);
			}
		}
		return dictionary2;
	}

	protected override HttpClient GetHttpClient(Request request)
	{
		if (substrateClient == null)
		{
			lock (Locker)
			{
				if (substrateClient == null)
				{
					HttpMessageHandler handler = GenericAnalyticsHttpClient.CreateHttpMessageHandler();
					substrateClient = CreateHttpClient(request, handler);
				}
			}
		}
		return substrateClient;
	}
}
