using System;
using System.IO;
using System.Net;

namespace Microsoft.Office.Web.Common.BingApi;

public class BingApiInstrumentationRequest : AServerToServerRequest<IBingApiResponse>
{
	private readonly string _endpointUrl;

	protected override LogCategory LogCategory => (LogCategory)783;

	protected override string LogName => "BingApi_Instrumentation";

	protected override HttpRequestCaller HttpRequestCaller => HttpRequestCaller.BingApi;

	protected override string UserAgent => "MSWAC";

	protected override string HttpMethod => "GET";

	protected override string ContentType => "application/x-www-form-urlencoded";

	protected override int ResponseLength => -1;

	protected override int RequestTimeoutInMs => checked(Config.GetValue("BingApiTimeOutInSeconds", 10) * 1000);

	protected override PerfMeasurementId PerfMeasurementId => (PerfMeasurementId)37;

	protected override string EndpointUrl => _endpointUrl;

	public BingApiInstrumentationRequest(string endpointUrl)
		: base((Func<IWireSerializer>)PostFormSerializer.BuildSerializer)
	{
		_endpointUrl = endpointUrl;
	}

	protected override IBingApiResponse ParseResponse(HttpRequestAsyncResult httpRequestResult, Stream responseStream)
	{
		bool wasSuccessful = httpRequestResult != null && httpRequestResult.StatusCode == HttpStatusCode.OK;
		string responseText = null;
		if (httpRequestResult != null && responseStream != null)
		{
			if (responseStream.CanSeek)
			{
				responseStream.Seek(0L, SeekOrigin.Begin);
			}
			using StreamReader streamReader = new StreamReader(responseStream);
			responseText = streamReader.ReadToEnd();
		}
		return new BingApiResponse(wasSuccessful, httpRequestResult.StatusCode, responseText);
	}

	protected override IBingApiResponse CreateFailureResponse()
	{
		return new BingApiResponse(wasSuccessful: false, HttpStatusCode.ServiceUnavailable, null);
	}

	public override void Serialize(IWireSerializer serializer)
	{
	}
}
