namespace Microsoft.SharePoint.SoapServer;

internal class CommonRequestData
{
	public WopiRequest Request { get; set; }

	public string AccessToken { get; set; }

	public string SessionContext { get; set; }

	public string Id { get; set; }

	public string ClientVersion { get; set; }

	public string MachineName { get; set; }

	public string CorrelationID { get; set; }

	public string RelativeTarget { get; set; }

	public string AppContext { get; set; }

	public WopiType Type { get; set; }

	public string RestrictedUseScenario { get; set; }

	public bool PerfTraceRequested { get; set; }

	public bool InUseSPUserTokenFallback { get; set; }

	public CommonRequestData()
	{
		Request = WopiRequest.None;
		AccessToken = string.Empty;
		SessionContext = string.Empty;
		Id = string.Empty;
		ClientVersion = string.Empty;
		MachineName = string.Empty;
		CorrelationID = string.Empty;
		RelativeTarget = string.Empty;
		AppContext = string.Empty;
		Type = WopiType.Invalid;
		RestrictedUseScenario = string.Empty;
		PerfTraceRequested = false;
		InUseSPUserTokenFallback = false;
	}
}
