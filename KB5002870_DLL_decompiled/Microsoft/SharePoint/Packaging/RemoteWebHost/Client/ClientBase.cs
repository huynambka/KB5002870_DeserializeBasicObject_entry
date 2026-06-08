using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class ClientBase
{
	private const string GetVerb = "GET";

	private const string PostVerb = "POST";

	private const string PutVerb = "PUT";

	private const string DeleteVerb = "DELETE";

	private const string XmContentType = "application/xml";

	private const string RequestIdHeader = "x-ms-request-id";

	private static ConcurrentDictionary<Type, DataContractSerializer> xmlSerializers = new ConcurrentDictionary<Type, DataContractSerializer>();

	private static readonly ULSCatBase ULSCategory = ULSCat.msoulscat_WSS_AppDeployment;

	protected Uri ServiceAddress { get; private set; }

	protected X509Certificate2 ServiceCertificate { get; private set; }

	protected string UserName { get; private set; }

	protected string Password { get; private set; }

	protected string VersionHeader { get; set; }

	public ClientBase(Uri serviceAddress, X509Certificate2 cert)
	{
		ServiceAddress = serviceAddress;
		ServiceCertificate = cert;
	}

	public ClientBase(Uri serviceAddress, string username, string password)
	{
		ServiceAddress = serviceAddress;
		UserName = username;
		Password = password;
	}

	protected T Get<T>(string pathAndQueryString)
	{
		ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase.Get(): Sending GET request to {0}", pathAndQueryString);
		HttpWebRequest request = CreateRequest(pathAndQueryString, "GET");
		return ProcessResponse<T>(request);
	}

	protected T Post<T>(string pathAndQueryString, T data)
	{
		ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase.Post<T>(): Sending POST request to {0}", pathAndQueryString);
		HttpWebRequest request = CreateRequest(pathAndQueryString, "POST");
		WriteRequestStream(request, data);
		return ProcessResponse<T>(request);
	}

	protected U Post<T, U>(string pathAndQueryString, T data)
	{
		ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase.Post<T, U>(): Sending POST request to {0}", pathAndQueryString);
		HttpWebRequest request = CreateRequest(pathAndQueryString, "POST");
		WriteRequestStream(request, data);
		return ProcessResponse<U>(request);
	}

	private T ProcessResponse<T>(HttpWebRequest request)
	{
		HttpWebResponse httpWebResponse = null;
		try
		{
			if (request.GetResponse() is HttpWebResponse httpWebResponse2)
			{
				using (httpWebResponse2)
				{
					return ReadResponseStream<T>(httpWebResponse2);
				}
			}
		}
		catch (WebException ex)
		{
			string responseMessage = LogException(ex);
			if (ex.Response != null)
			{
				ThrowOnUnExpectedStatusCode(ex.Response as HttpWebResponse, responseMessage, HttpStatusCode.OK);
			}
		}
		return default(T);
	}

	protected void Put<T>(string pathAndQueryString, T data)
	{
		ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase.Put(): Sending PUT request to {0}", pathAndQueryString);
		HttpWebRequest httpWebRequest = CreateRequest(pathAndQueryString, "PUT");
		WriteRequestStream(httpWebRequest, data);
		try
		{
			using (httpWebRequest.GetResponse())
			{
				ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase: Put request successfully sent with query string {0}", pathAndQueryString);
			}
		}
		catch (WebException ex)
		{
			string responseMessage = LogException(ex);
			if (ex.Response != null)
			{
				ThrowOnUnExpectedStatusCode(ex.Response as HttpWebResponse, responseMessage, HttpStatusCode.OK);
			}
		}
	}

	protected void Delete(string pathAndQueryString)
	{
		ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase.Dekete(): Sending Delete request to {0}", pathAndQueryString);
		HttpWebRequest httpWebRequest = CreateRequest(pathAndQueryString, "DELETE");
		try
		{
			using (httpWebRequest.GetResponse())
			{
				ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.Medium, "ClientBase: Deleted web site with query string {0}", pathAndQueryString);
			}
		}
		catch (WebException ex)
		{
			string responseMessage = LogException(ex);
			if (ex.Response != null)
			{
				ThrowOnUnExpectedStatusCode(ex.Response as HttpWebResponse, responseMessage, HttpStatusCode.OK);
			}
		}
	}

	private HttpWebRequest CreateRequest(string pathAndQuery, string verb)
	{
		ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, (RemoteCertificateValidationCallback)((object param0, X509Certificate param1, X509Chain param2, SslPolicyErrors param3) => true));
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(ServiceAddress.ToString() + pathAndQuery);
		httpWebRequest.ContentType = "application/xml";
		httpWebRequest.Accept = "application/xml";
		httpWebRequest.Headers.Add("x-ms-request-id", ULS.CorrelationGetVisibleID().ToString());
		if (!string.IsNullOrEmpty(VersionHeader))
		{
			httpWebRequest.Headers.Add(VersionHeader);
		}
		if (ServiceCertificate != null)
		{
			httpWebRequest.ClientCertificates.Add(ServiceCertificate);
		}
		else
		{
			httpWebRequest.Credentials = new NetworkCredential(UserName, Password);
		}
		httpWebRequest.Method = verb;
		return httpWebRequest;
	}

	private static void ThrowOnUnExpectedStatusCode(HttpWebResponse response, string responseMessage, HttpStatusCode expectedStatusCode)
	{
		if (response == null || response.StatusCode == expectedStatusCode)
		{
			return;
		}
		ULS.SendTraceTag(2412941u, ULSCategory, ULSTraceLevel.High, "Encountered unexpected status code: {0}, was expecting : {1}", response.StatusCode, expectedStatusCode);
		if (responseMessage == null)
		{
			Stream responseStream = response.GetResponseStream();
			if (responseStream.CanRead)
			{
				using StreamReader streamReader = new StreamReader(responseStream);
				responseMessage = streamReader.ReadToEnd();
			}
		}
		AntaresDeploymentException ex = new AntaresDeploymentException($"Received Status Code {response.StatusCode} Status Message {((responseMessage == null) ? string.Empty : responseMessage)}");
		ex.Recoverable = response.StatusCode != HttpStatusCode.Conflict && response.StatusCode != HttpStatusCode.BadRequest && response.StatusCode != HttpStatusCode.NotFound;
		AntaresDeploymentException ex2 = ex;
		if (!string.IsNullOrEmpty(responseMessage))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(responseMessage));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.ReadToDescendant("ExtendedCode"))
			{
				string text = xmlTextReader.ReadString();
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
				{
					ex2.ExtendedErrorCode = result;
				}
			}
		}
		throw ex2;
	}

	private static T ReadResponseStream<T>(HttpWebResponse response)
	{
		Stream responseStream;
		if (response.ContentLength == 0 || (responseStream = response.GetResponseStream()) == null)
		{
			return default(T);
		}
		using (responseStream)
		{
			Type typeFromHandle = typeof(T);
			if (!xmlSerializers.TryGetValue(typeFromHandle, out var value))
			{
				value = new DataContractSerializer(typeFromHandle);
				xmlSerializers.TryAdd(typeFromHandle, value);
			}
			return (T)value.ReadObject(responseStream);
		}
	}

	private static void WriteRequestStream<T>(WebRequest request, T content)
	{
		if (content != null)
		{
			Type typeFromHandle = typeof(T);
			using Stream stream = request.GetRequestStream();
			if (!xmlSerializers.TryGetValue(typeFromHandle, out var value))
			{
				value = new DataContractSerializer(typeFromHandle);
				xmlSerializers.TryAdd(typeFromHandle, value);
			}
			value.WriteObject(stream, content);
			return;
		}
		request.ContentLength = 0L;
	}

	internal static string LogException(Exception e)
	{
		string text = string.Empty;
		try
		{
			while (e != null)
			{
				if (e is WebException { Response: not null } ex)
				{
					using Stream stream = ex.Response.GetResponseStream();
					if (stream != null)
					{
						using StreamReader streamReader = new StreamReader(stream);
						text = streamReader.ReadToEnd();
						ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.High, "ClientBase: WebException Caught:  {0}, {1}", text, ex);
					}
				}
				e = e.InnerException;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(0u, ULSCategory, ULSTraceLevel.High, "ClientBase: Exception caught trying to log WebException: {0}", ex2.ToString());
		}
		return text;
	}
}
