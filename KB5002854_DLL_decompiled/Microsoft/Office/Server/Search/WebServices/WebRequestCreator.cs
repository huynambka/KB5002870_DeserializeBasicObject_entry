using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.WebServices;

public abstract class WebRequestCreator : IWebRequestProcessor
{
	private readonly string ConnectionGroupName;

	public WebRequestCreator(string connectionGroupName)
	{
		ConnectionGroupName = connectionGroupName;
	}

	public virtual HttpWebRequest CreateWebRequest(SPServiceContext context, Uri uri, string method, int timeout)
	{
		Guid realmFromContext = ChameleonTools.GetRealmFromContext(SPServiceContext.Current);
		string text = $"{uri}/{method}/{realmFromContext}";
		if (!(WebRequest.Create(text) is HttpWebRequest httpWebRequest))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "The web request to {0} is not a HTTP request", new object[1] { text });
			throw new InvalidOperationException(message);
		}
		ConfigureCommonRequestSettings(httpWebRequest, timeout);
		if (!SPKillSwitch.IsActivated(Constants.KillSwitches.HttpClientConnectionGroupName, "24/1/2018", "HttpClientConnectionGroupName"))
		{
			httpWebRequest.ConnectionGroupName = ConnectionGroupName;
		}
		httpWebRequest.Headers.Add("Query-Serialization", "datacontract");
		httpWebRequest.Headers.Add("SPResponseGuid", ULS.CorrelationGet().ToString());
		ChameleonCredentialHelper.AddCredentials(httpWebRequest, realmFromContext);
		return httpWebRequest;
	}

	internal static void ConfigureCommonRequestSettings(HttpWebRequest webRequest, int timeout)
	{
		webRequest.Timeout = timeout;
		webRequest.Method = "POST";
		webRequest.AllowAutoRedirect = false;
		if (webRequest.Proxy != null)
		{
			ULS.SendTraceTag(36991650u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HttpImsClient: Proxy is not null. Overriding Proxy to null.");
			webRequest.Proxy = null;
		}
		webRequest.ServicePoint.MaxIdleTime = 50000;
		webRequest.ServicePoint.ConnectionLeaseTimeout = 60000;
		if (!SPKillSwitch.IsActivated(Constants.KillSwitches.HttpClientDnsRefreshTimeout, "5/3/2018", "HttpClientDNSRefreshTimeout"))
		{
			ServicePointManager.DnsRefreshTimeout = 60000;
		}
		webRequest.ServicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
		webRequest.ServicePoint.Expect100Continue = false;
		webRequest.ServicePoint.UseNagleAlgorithm = false;
		webRequest.KeepAlive = false;
		webRequest.ContentType = "application/soap+xml";
	}

	public void SerializeChameleonRequest(HttpWebRequest webRequest, ChameleonRequest request)
	{
		byte[] array = ChameleonTools.DataContractSerialize(request, GetKnownTypes(request.Method));
		webRequest.ContentLength = array.Length;
		using Stream stream = webRequest.GetRequestStream();
		stream.Write(array, 0, array.Length);
	}

	public ChameleonResponse DeserializeResponse(ChameleonRequest request, HttpWebResponse response)
	{
		byte[] array = null;
		try
		{
			array = ChameleonTools.GetResponseData(response);
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException($"Chameleon: Failed to get response data for status code [{(int)response.StatusCode}]", innerException);
		}
		try
		{
			return ChameleonTools.DataContractDeserialize<ChameleonResponse>(array, GetKnownTypes(request.Method));
		}
		catch (Exception innerException2)
		{
			string arg = Encoding.Default.GetString(array, 0, array.Length);
			throw new InvalidOperationException($"Chameleon: Unable to deserialize data: [{arg}]", innerException2);
		}
	}

	protected abstract Type[] GetKnownTypes(string method);
}
