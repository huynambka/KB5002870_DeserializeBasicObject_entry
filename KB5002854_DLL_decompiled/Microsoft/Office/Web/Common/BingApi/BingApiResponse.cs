using System.Net;

namespace Microsoft.Office.Web.Common.BingApi;

public class BingApiResponse : IBingApiResponse
{
	private readonly bool _wasSuccessful;

	private readonly HttpStatusCode _httpStatusCode;

	private readonly string _responseText;

	public HttpStatusCode HttpStatusCode => _httpStatusCode;

	public string ResponseText => _responseText;

	public bool WasSuccessful => _wasSuccessful;

	public BingApiResponse(bool wasSuccessful, HttpStatusCode httpStatusCode, string responseText)
	{
		_wasSuccessful = wasSuccessful;
		_httpStatusCode = httpStatusCode;
		_responseText = responseText;
	}
}
