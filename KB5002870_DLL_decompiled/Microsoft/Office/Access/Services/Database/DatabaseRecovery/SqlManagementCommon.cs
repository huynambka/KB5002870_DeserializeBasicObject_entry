using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

internal class SqlManagementCommon
{
	private const int MaximumRetryCount = 4;

	private const int SleepBetweenConnectionRetries = 5000;

	private HttpWebRequest httpRequest;

	private string baseUri;

	private X509Certificate2 managementCertificate;

	public string BaseUri => baseUri;

	public X509Certificate2 ManagementCertificate => managementCertificate;

	public string SubscriptionId { get; private set; }

	public SqlManagementCommon(string subscriptionId, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		baseUri = string.Format(CultureInfo.InvariantCulture, "https://management.{0}:8443/{1}", new object[2] { managementEndpoint, subscriptionId });
		this.managementCertificate = managementCertificate;
		SubscriptionId = subscriptionId;
		httpRequest = null;
	}

	public HttpWebResponse CreateHttpRequest(Uri requestUri, string method)
	{
		HttpWebResponse result = null;
		ULS.SendTraceTag(8390301u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlManagementCommon.CreateHttpRequest: Method [{0}], RequestUri:[{1}]", method, requestUri);
		try
		{
			GenerateHttpRequest(requestUri, method);
			result = GetHttpResponse();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8390302u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlManagementCommon.CreateHttpRequest: Failed to get response: Method [{0}], RequestUri:[{1}]", method, requestUri);
			ULS.SendExceptionTag(7630881u, ULSCat.msoulscat_ACCSRV_Database, ex, "Http request couldn't be created and threw an exception");
		}
		return result;
	}

	public HttpWebResponse CreateHttpRequest(Uri requestUri, string method, string requestBody)
	{
		HttpWebResponse result = null;
		ULS.SendTraceTag(8390303u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlManagementCommon.CreateHttpRequest: Method [{0}], RequestUri:[{1}], RequestBody:[{2}]", method, requestUri, requestBody);
		try
		{
			GenerateHttpRequest(requestUri, method);
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			byte[] bytes = aSCIIEncoding.GetBytes(requestBody);
			httpRequest.ContentType = "application/xml";
			httpRequest.ContentLength = bytes.Length;
			using (Stream stream = httpRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			result = GetHttpResponse();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8390304u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlManagementCommon.CreateHttpRequest: Failed to get response: Method [{0}], RequestUri:[{1}], RequestBody:[{2}]", method, requestUri, requestBody);
			ULS.SendExceptionTag(7630882u, ULSCat.msoulscat_ACCSRV_Database, ex, "Http request couldnt be created and threw an exception");
		}
		return result;
	}

	private void GenerateHttpRequest(Uri requestUri, string method)
	{
		httpRequest = (HttpWebRequest)WebRequest.Create(requestUri);
		httpRequest.ClientCertificates.Add(managementCertificate);
		ULS.SendTraceTag(7630883u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovery.CreatehttpRequest: The count of certificates is {0}", httpRequest.ClientCertificates.Count);
		httpRequest.Method = method;
		httpRequest.Timeout = 1800000;
		httpRequest.Headers.Add("x-ms-version", "2012-03-01");
		httpRequest.ReadWriteTimeout = 1800000;
	}

	private HttpWebResponse GetHttpResponse()
	{
		HttpWebResponse httpWebResponse = null;
		for (int i = 0; i < 4; i++)
		{
			try
			{
				httpWebResponse = (HttpWebResponse)httpRequest.GetResponse();
				if (httpWebResponse != null)
				{
					break;
				}
			}
			catch (WebException ex)
			{
				if ((HttpWebResponse)ex.Response != null)
				{
					HttpStatusCode httpStatusCode = ((HttpWebResponse)ex.Response)?.StatusCode ?? ((HttpStatusCode)0);
					WebExceptionStatus status = ex.Status;
					if (status != WebExceptionStatus.CacheEntryNotFound && status != WebExceptionStatus.ConnectFailure && status != WebExceptionStatus.Timeout && status != WebExceptionStatus.NameResolutionFailure && (status != WebExceptionStatus.ProtocolError || httpStatusCode != HttpStatusCode.ServiceUnavailable) && status != WebExceptionStatus.ProxyNameResolutionFailure)
					{
						throw;
					}
					ULS.SendTraceTag(8945810u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "DatabaseRecovery.GetHttpResponse: An exception was thrown while trying to get web response. Retry Attempt#{0}.", i + 1);
				}
				else
				{
					ULS.SendTraceTag(8945811u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "DatabaseRecovery.GetHttpResponse: An exception was thrown while trying to get web response. Probably timed out. Retry Attempt#{0}.", i + 1);
				}
			}
			if (i == 4)
			{
				ULS.SendTraceTag(8945812u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.GetHttpResponse: All retry attempts failed  while trying to get web response.");
				throw new WebException("DatabaseRecovery.GetHttpResponse: Failed to get response.");
			}
			int num = (i + 1) * 5000;
			ULS.SendTraceTag(8945813u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseRecovery.GetHttpResponse: Sleeping for {0} milliseconds and Retrying. Attempt#{1}", num, i + 1);
			Thread.Sleep(num);
		}
		return httpWebResponse;
	}
}
