namespace Microsoft.Office.Web.Common.BingApi;

public class BingApiProofingDataRequest : ABingApiRequest
{
	private const string BaseUrlSettingNameForV5 = "BingApiProofingEndpointV5";

	private const string TextKeyName = "text";

	private const string PreContextTextKeyName = "precontexttext";

	private const string PostContextTextKeyName = "postcontexttext";

	private const string UserActionTypeKeyName = "actiontype";

	private const string AppNameKeyName = "appname";

	private const string CorrelationIdKeyName = "correlationid";

	private const string SessionIdKeyName = "sessionid";

	private const string UserIdKeyName = "userid";

	private const string ExperimentIdKeyName = "experimentid";

	public string Text { get; private set; }

	public string PreContextText { get; set; }

	public string PostContextText { get; set; }

	public string UserActionType { get; set; }

	public string ApplicationName { get; set; }

	public string CorrelationId { get; set; }

	public string SessionId { get; set; }

	public string UserId { get; set; }

	public string ExperimentId { get; set; }

	public string RequestUrl => EndpointUrl;

	protected override PerfMeasurementId PerfMeasurementId => (PerfMeasurementId)36;

	protected override string LogName => "BingApi_Proofing";

	public BingApiProofingDataRequest(string text)
		: base("BingApiProofingEndpointV5")
	{
		Text = text;
	}

	public override void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("text", Text);
		if (!string.IsNullOrEmpty(PreContextText))
		{
			serializer.AddValue("precontexttext", PreContextText);
		}
		if (!string.IsNullOrEmpty(PostContextText))
		{
			serializer.AddValue("postcontexttext", PostContextText);
		}
		if (!string.IsNullOrEmpty(UserActionType))
		{
			serializer.AddValue("actiontype", UserActionType);
		}
		if (!string.IsNullOrEmpty(ApplicationName))
		{
			serializer.AddValue("appname", ApplicationName);
		}
		if (!string.IsNullOrEmpty(SessionId))
		{
			serializer.AddValue("sessionid", SessionId);
		}
		if (!string.IsNullOrEmpty(CorrelationId))
		{
			serializer.AddValue("correlationid", CorrelationId);
		}
		if (!string.IsNullOrEmpty(UserId))
		{
			serializer.AddValue("userid", UserId);
		}
		if (!string.IsNullOrEmpty(ExperimentId))
		{
			serializer.AddValue("experimentid", ExperimentId);
		}
	}
}
