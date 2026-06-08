using System;
using System.IO;
using System.Net;
using System.Xml.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn.Connectors;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Connectors;

[Serializable]
internal class OpenSearchReaderConnector : IUrlConnector
{
	private static string componentName;

	public string Language { get; set; }

	public WebProxy Proxy { get; set; }

	public int? ConnectionTimeout { get; set; }

	public int? MaximumResponseLength { get; set; }

	public ICredentials Credentials { get; set; }

	public CookieCollection Cookies { get; set; }

	public string ErrorUrl { get; set; }

	static OpenSearchReaderConnector()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		componentName = typeof(OpenSearchReaderConnector).FullName;
		AuthenticationManager.Register((IAuthenticationModule)new FormsAuth());
		AuthenticationManager.Register((IAuthenticationModule)new CookieAuth());
	}

	public static XDocument GetXmlFromUrl(string url, string language, WebProxy proxy, int? connectionTimeout, int? maximumResponseLength, ICredentials credentials, CookieCollection cookies, string errorUrl)
	{
		OpenSearchReaderConnector openSearchReaderConnector = new OpenSearchReaderConnector();
		openSearchReaderConnector.Language = language;
		openSearchReaderConnector.Proxy = proxy;
		openSearchReaderConnector.ConnectionTimeout = connectionTimeout;
		openSearchReaderConnector.MaximumResponseLength = maximumResponseLength;
		openSearchReaderConnector.Credentials = credentials;
		openSearchReaderConnector.Cookies = cookies;
		openSearchReaderConnector.ErrorUrl = errorUrl;
		return openSearchReaderConnector.GetXmlFromUrl(url);
	}

	public XDocument GetXmlFromUrl(string url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		if (Credentials != null)
		{
			httpWebRequest.UseDefaultCredentials = false;
			httpWebRequest.Credentials = Credentials;
			httpWebRequest.PreAuthenticate = true;
		}
		else
		{
			httpWebRequest.UseDefaultCredentials = false;
			httpWebRequest.Credentials = null;
		}
		if (Cookies != null)
		{
			httpWebRequest.CookieContainer = new CookieContainer();
			httpWebRequest.CookieContainer.Add(Cookies);
		}
		if (Proxy != null)
		{
			httpWebRequest.Proxy = Proxy;
		}
		if (!string.IsNullOrWhiteSpace(Language))
		{
			httpWebRequest.Headers.Add("Accept-Language", Language);
		}
		if (ConnectionTimeout.HasValue)
		{
			httpWebRequest.Timeout = ConnectionTimeout.Value;
		}
		if (MaximumResponseLength.HasValue)
		{
			httpWebRequest.MaximumResponseHeadersLength = MaximumResponseLength.Value;
		}
		HttpWebResponse httpWebResponse = null;
		try
		{
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string text = httpWebResponse.ResponseUri.ToString();
			if (!string.IsNullOrWhiteSpace(ErrorUrl) && text.Contains(ErrorUrl))
			{
				httpWebResponse?.Close();
				Authorization authorization = AuthenticationManager.Authenticate("FormsAuth", httpWebRequest, httpWebRequest.Credentials);
				if (authorization != null)
				{
					HttpWebRequest httpWebRequest2 = (HttpWebRequest)WebRequest.Create(httpWebRequest.RequestUri);
					httpWebRequest2.Credentials = httpWebRequest.Credentials;
					httpWebRequest2.CookieContainer = httpWebRequest.CookieContainer;
					httpWebRequest2.Proxy = httpWebRequest.Proxy;
					httpWebResponse = (HttpWebResponse)httpWebRequest2.GetResponse();
				}
			}
			if (MaximumResponseLength.HasValue && httpWebResponse.ContentLength > 1024 * MaximumResponseLength.Value)
			{
				throw new WebException($"Response length exceeded maximum length: [url={url}], [MaximumResponseLength={httpWebRequest.MaximumResponseHeadersLength}], [ReceivedResponseLength={httpWebResponse.ContentLength} bytes]", WebExceptionStatus.MessageLengthLimitExceeded);
			}
			using Stream stream = httpWebResponse.GetResponseStream();
			XDocument result = XDocument.Load(stream);
			stream.Close();
			return result;
		}
		catch (WebException ex)
		{
			switch (ex.Status)
			{
			case WebExceptionStatus.Timeout:
				ULS.SendTraceTag(2199880u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + $"Request timed out: [url=<name>{url}</name>], [ConnectionTimeout={httpWebRequest.Timeout}]" + " " + ex);
				break;
			case WebExceptionStatus.MessageLengthLimitExceeded:
				ULS.SendTraceTag(2199881u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + $"Response length exceeded maximum length: [url=<name>{url}</name>], [MaximumResponseLength={httpWebRequest.MaximumResponseHeadersLength}]" + " " + ex);
				break;
			default:
				ULS.SendTraceTag(2199882u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + $"WebException: [status={ex.Status}]" + " " + Logs.ExceptionInfo((Exception)ex));
				break;
			}
			throw ex;
		}
		finally
		{
			httpWebResponse?.Close();
		}
	}
}
