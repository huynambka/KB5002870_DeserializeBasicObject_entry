using System;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.AnalysisServices.Xmla;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class RestClient
{
	private const string c_activityIdHeader = "X-AS-ActivityID";

	private const string c_requestIdHeader = "X-AS-RequestID";

	private const string c_currentActivityIdHeader = "X-AS-CurrentActivityID";

	private const string c_asDatabaseAccessTokenHeader = "X-SAAS-DatabaseAccessToken";

	private const int c_numberOfRetries = 3;

	private const int c_sleepBetweenRetriesInMilliseconds = 500;

	private const int c_continueTimeout = 30000;

	private const string LogicalActivityContextClient = "AnalysisServices.ClientActivityId";

	private const string LogicalActivityContextCurrent = "AnalysisServices.CurrentActivityId";

	private X509Certificate2 m_certificate;

	private string m_asdbAccessToken;

	private Guid ClientActivityID
	{
		get
		{
			Guid clientActivityIDInThreadContext = ClientActivityIDInThreadContext;
			if (clientActivityIDInThreadContext != Guid.Empty)
			{
				return clientActivityIDInThreadContext;
			}
			return CurrentActivityID;
		}
	}

	private Guid CurrentActivityID
	{
		get
		{
			Guid currentActivityIDInThreadContext = CurrentActivityIDInThreadContext;
			if (currentActivityIDInThreadContext != Guid.Empty)
			{
				return currentActivityIDInThreadContext;
			}
			return ActivityIDInThreadContext;
		}
	}

	private Guid ClientActivityIDInThreadContext
	{
		get
		{
			try
			{
				object obj = CallContext.LogicalGetData("AnalysisServices.ClientActivityId");
				if (obj != null)
				{
					return (Guid)obj;
				}
			}
			catch
			{
			}
			return Guid.Empty;
		}
	}

	private Guid CurrentActivityIDInThreadContext
	{
		get
		{
			try
			{
				object obj = CallContext.LogicalGetData("AnalysisServices.CurrentActivityId");
				if (obj != null)
				{
					return (Guid)obj;
				}
			}
			catch
			{
			}
			return Guid.Empty;
		}
	}

	private Guid ActivityIDInThreadContext
	{
		get
		{
			if (Trace.CorrelationManager.ActivityId != Guid.Empty)
			{
				return Trace.CorrelationManager.ActivityId;
			}
			return Guid.Empty;
		}
	}

	static RestClient()
	{
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
	}

	public RestClient(string clientCertificateThumbprint)
		: this(clientCertificateThumbprint, null)
	{
	}

	public RestClient(string clientCertificateThumbprint, string asdbAccessToken)
	{
		if (!string.IsNullOrWhiteSpace(clientCertificateThumbprint))
		{
			m_certificate = CertUtils.LoadCertificateByThumbprint(clientCertificateThumbprint, true);
		}
		else
		{
			m_certificate = null;
		}
		m_asdbAccessToken = asdbAccessToken;
	}

	public HttpWebRequest CreatePutRequest(Uri uri)
	{
		return CreateRequest(uri, "PUT");
	}

	public HttpWebRequest CreateGetRequest(Uri uri)
	{
		return CreateRequest(uri, "GET");
	}

	public HttpWebRequest CreatePostRequest(Uri uri)
	{
		return CreateRequest(uri, "POST");
	}

	public HttpWebRequest CreateDeleteRequest(Uri uri)
	{
		return CreateRequest(uri, "DELETE");
	}

	public T HandleRequest<T>(Func<Uri, T> func, Uri uri, string errorMessage, bool ignoreBadRequest = true, Func<WebException, bool> retryPredicate = null)
	{
		if (retryPredicate == null)
		{
			retryPredicate = DefaultRetryPredicate;
		}
		for (int i = 1; i <= 3; i++)
		{
			try
			{
				return func(uri);
			}
			catch (WebException ex)
			{
				if (i < 3 && retryPredicate(ex))
				{
					ServerPool.Diagnostics.LogInformation("RestClient: Caught retriable exception: {0}, Status {1}, Retrying {2}/{3}...", ex.Message, ex.Status, i, 3);
					Thread.Sleep(i * 500);
					continue;
				}
				if (ShouldIgnoreBadRequest(ignoreBadRequest, ex))
				{
					ServerPool.Diagnostics.LogInformation("RestClient: Caught exception: {0}. Ignoring Bad Request.", ex.Message);
					return default(T);
				}
				if (i == 3)
				{
					ServerPool.Diagnostics.LogError("RestClient: Caught exception: {0}, Status {1}. Exhausted all retry attempts {2}/{2}. TLS Protocols enabled {3}", ex.Message, ex.Status, 3, ServicePointManager.SecurityProtocol);
					throw new BIAzureOperationException(errorMessage, ex, retryExceeded: true, 3);
				}
				ServerPool.Diagnostics.LogError("RestClient: Caught non-retriable exception: {0}, Status {1}.", ex.Message, ex.Status);
				throw new BIAzureOperationException(errorMessage, ex, retryExceeded: false, 0);
			}
		}
		return default(T);
	}

	private HttpWebRequest CreateRequest(Uri uri, string method)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		httpWebRequest.Method = method;
		httpWebRequest.ContentLength = 0L;
		Guid clientActivityID = ClientActivityID;
		if (!object.Equals(clientActivityID, Guid.Empty))
		{
			httpWebRequest.Headers.Add("X-AS-ActivityID", clientActivityID.ToString());
		}
		httpWebRequest.Headers.Add("X-AS-RequestID", Guid.NewGuid().ToString());
		clientActivityID = CurrentActivityID;
		if (!object.Equals(clientActivityID, Guid.Empty))
		{
			httpWebRequest.Headers.Add("X-AS-CurrentActivityID", clientActivityID.ToString());
		}
		if (m_certificate != null)
		{
			SetContinueTimeout(httpWebRequest);
			httpWebRequest.ClientCertificates.Add(m_certificate);
		}
		if (!string.IsNullOrWhiteSpace(m_asdbAccessToken))
		{
			httpWebRequest.Headers.Add("X-SAAS-DatabaseAccessToken", m_asdbAccessToken);
		}
		return httpWebRequest;
	}

	private void SetContinueTimeout(HttpWebRequest webRequest)
	{
		Type type = webRequest.GetType();
		PropertyInfo property = type.GetProperty("ContinueTimeout");
		if (!(property == null))
		{
			property.SetValue(webRequest, 30000, null);
		}
	}

	private bool DefaultRetryPredicate(WebException ex)
	{
		if (ex == null)
		{
			return false;
		}
		if (ex.Status == WebExceptionStatus.ConnectFailure || ex.Status == WebExceptionStatus.SendFailure || ex.Status == WebExceptionStatus.ReceiveFailure || ex.Status == WebExceptionStatus.Timeout || ex.Status == WebExceptionStatus.SecureChannelFailure || ex.Status == WebExceptionStatus.PipelineFailure || ex.Status == WebExceptionStatus.RequestCanceled || ex.Status == WebExceptionStatus.KeepAliveFailure || ex.Status == WebExceptionStatus.ConnectionClosed || ex.Status == WebExceptionStatus.UnknownError)
		{
			return true;
		}
		if (ex.Response is HttpWebResponse httpWebResponse && (httpWebResponse.StatusCode == HttpStatusCode.ServiceUnavailable || httpWebResponse.StatusCode == HttpStatusCode.InternalServerError))
		{
			return true;
		}
		return false;
	}

	private bool ShouldIgnoreBadRequest(bool ignoreBadRequest, WebException ex)
	{
		if (ex != null && ignoreBadRequest && ex.Response is HttpWebResponse { StatusCode: HttpStatusCode.BadRequest })
		{
			return true;
		}
		return false;
	}

	private static bool TryParseGuid(string strGuid, out Guid guid)
	{
		try
		{
			guid = new Guid(strGuid);
			return true;
		}
		catch
		{
			guid = Guid.Empty;
			return false;
		}
	}
}
