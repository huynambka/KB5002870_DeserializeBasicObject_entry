using System.Net;
using System.Runtime.Serialization.Json;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class AzureHttpUtility
{
	public static T GetResponse<T>(HttpWebRequest request)
	{
		WebResponse webResponse = null;
		webResponse = HandleWebRequest(request);
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		return (T)dataContractJsonSerializer.ReadObject(webResponse.GetResponseStream());
	}

	public static HttpWebResponse GetResponse(HttpWebRequest request)
	{
		WebResponse webResponse = null;
		webResponse = HandleWebRequest(request);
		return (HttpWebResponse)webResponse;
	}

	public static bool ValidateResponse(HttpWebRequest request)
	{
		WebResponse webResponse = null;
		webResponse = HandleWebRequest(request);
		if (!(webResponse is HttpWebResponse { StatusCode: HttpStatusCode.OK }))
		{
			return false;
		}
		return true;
	}

	private static WebResponse HandleWebRequest(HttpWebRequest request, SSPMHttpTracer tracer = null)
	{
		WebResponse webResponse = null;
		webResponse = request.GetResponse();
		HttpWebResponse httpWebResponse = (HttpWebResponse)webResponse;
		ServerPool.Diagnostics.LogVerbose("AzureHttpUtility.HandleWebRequest: Got response, RequestMethod={0}, Response {1} {2}", request.Method, (httpWebResponse != null) ? httpWebResponse.StatusCode.ToString() : "---", (httpWebResponse != null) ? httpWebResponse.StatusDescription : "---");
		return webResponse;
	}
}
