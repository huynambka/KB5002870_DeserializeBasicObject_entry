using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.Xmla.MsoID;

namespace Microsoft.AnalysisServices.Xmla;

internal class HttpStream : TransportCapabilitiesAwareXmlaStream
{
	private sealed class RoutingTokenAccessor
	{
		private readonly ConnectionInfo connectionInfo;

		public string Value
		{
			get
			{
				return connectionInfo.RoutingToken;
			}
			set
			{
				connectionInfo.RoutingToken = value;
			}
		}

		public RoutingTokenAccessor(ConnectionInfo connectionInfo)
		{
			this.connectionInfo = connectionInfo;
		}
	}

	private const string TransportCapabilitiesNegotiationHeader = "X-Transport-Caps-Negotiation-Flags";

	private const string ApplicationNameHeader = "SspropInitAppName";

	private const string ActivityIDHeader = "X-AS-ActivityID";

	private const string RequestIDHeader = "X-AS-RequestID";

	private const string CurrentActivityIDHeader = "X-AS-CurrentActivityID";

	private const string OutdatedVersionHeader = "OutdatedVersion";

	private const string SessionIDHeader = "X-AS-SessionID";

	private const string ContentEncodingHeader = "Content-Encoding";

	private const string XASRouting = "X-AS-Routing";

	private const string HttpAuthorizationHeaderName = "Authorization";

	private const string HttpAuthenticationMsoIDSchemeName = "MsoID";

	private const string HttpAuthenticationBearerSchemeName = "Bearer";

	private const string SessionTokenRequestHeader = "X-AS-GetSessionToken";

	private const string ASAzureServerHeaderName = "x-ms-xmlaserver";

	private const string ASAzureCapsNegotiationFlagsHeaderName = "x-ms-xmlacaps-negotiation-flags";

	private const string ASAzureSessionIdHeaderName = "x-ms-xmlasession-id";

	private const string ASAzureAppGeneralInfoHeaderName = "x-ms-xmlaapp-general-info";

	private const string ASAzureParentActivityIdHeaderName = "x-ms-parent-activity-id";

	private const string ASAzureRootActivityIdHeaderName = "x-ms-root-activity-id";

	private const string RootActivityIdCallContextKey = "x-ms-root-activity-id";

	private const string ParentActivityIdCallContextKey = "x-ms-parent-activity-id";

	private const string AuthUserNameHeader = "X-AS-AuthorizedUserName";

	private const string AuthUserIDHeader = "X-AS-AuthorizedUserID";

	private const string AuthUserTenantHeader = "X-AS-AuthorizedUserTenant";

	private const string ASDatabaseAccessTokenHeader = "X-SAAS-DatabaseAccessToken";

	private const int TCP_KEEP_ALIVE_TIME_IN_MS = 30000;

	private const int TCP_KEEP_ALIVE_INTERVAL_IN_MS = 30000;

	private const string contentTypeParam = "content_type";

	private HttpWebRequest httpRequest;

	private Stream httpRequestStream;

	private HttpWebResponse httpResponse;

	private Stream httpResponseStream;

	private Uri webSite;

	private ICredentials credentials;

	private string soapAction;

	private bool acceptCompressedResponses;

	private string applicationName;

	private CookieContainer cookieContainer;

	private bool outdatedVersion;

	private WindowsIdentity logonWindowsIdentity;

	private string connectionSecureGroupName;

	private int timeoutMs;

	private string authorizationHeader;

	private string xmlaServerHeader;

	private X509Certificate2 clientCertificate;

	private bool allowAutoRedirect;

	private readonly RoutingTokenAccessor routingTokenAccessor;

	private string authorizedUserName;

	private string authorizedUserID;

	private string authorizedUserTenant;

	private string asdbAccessToken;

	private static readonly string recognizedContentTypes = "(" + "text/xml".Replace("+", "\\+") + ")|(" + "application/xml+xpress".Replace("+", "\\+") + ")|(" + "application/sx".Replace("+", "\\+") + " )|(" + "application/sx+xpress".Replace("+", "\\+") + ")";

	private static readonly string contentRegExpr = "^(\\s*)(?<content_type>(" + recognizedContentTypes + "))(\\s*)((;(.*))|)(\\s*)\\z";

	private static readonly Regex contentTypeRegex = new Regex(contentRegExpr, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private XmlaStreamException streamException;

	private bool hasASAzureHeaders;

	private bool IsInternalASAzure
	{
		get
		{
			if (hasASAzureHeaders)
			{
				return string.IsNullOrEmpty(xmlaServerHeader);
			}
			return false;
		}
	}

	private Guid RootActivityID
	{
		get
		{
			try
			{
				object obj = CallContext.LogicalGetData("x-ms-root-activity-id");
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

	private Guid ParentActivityID
	{
		get
		{
			try
			{
				object obj = CallContext.LogicalGetData("x-ms-parent-activity-id");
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

	internal XmlaStreamException StreamException => streamException;

	internal string RoutingToken
	{
		get
		{
			return routingTokenAccessor.Value;
		}
		set
		{
			routingTokenAccessor.Value = value;
		}
	}

	public string AuthorizationHeader
	{
		get
		{
			return authorizationHeader;
		}
		internal set
		{
			authorizationHeader = value;
		}
	}

	public override bool CanTimeout => true;

	public override int ReadTimeout
	{
		get
		{
			return timeoutMs;
		}
		set
		{
			timeoutMs = value;
		}
	}

	internal HttpWebRequest HttpStreamRequest => httpRequest;

	internal HttpWebResponse HttpStreamResponse => httpResponse;

	internal HttpStream(Uri dataSourceUri, bool acceptCompressedResponses, DataType desiredRequestType, DataType desiredResponseType, CookieContainer cookieContainer, int timeoutMs, ConnectionInfo connectionInfo)
		: base(desiredRequestType, desiredResponseType)
	{
		try
		{
			webSite = dataSourceUri;
			hasASAzureHeaders = false;
			if (connectionInfo.IsInternalASAzure)
			{
				hasASAzureHeaders = true;
			}
			if (connectionInfo.IsAsAzure)
			{
				authorizationHeader = "Bearer " + connectionInfo.BearerAuthToken;
				xmlaServerHeader = connectionInfo.AsAzureServerName;
				hasASAzureHeaders = true;
			}
			else if (connectionInfo.IntegratedSecurity == IntegratedSecurity.Federated)
			{
				if (string.IsNullOrEmpty(connectionInfo.IdentityProvider) || string.Compare(connectionInfo.IdentityProvider, "MsoID", CultureInfo.InvariantCulture, CompareOptions.OrdinalIgnoreCase) != 0)
				{
					throw new NotSupportedException(XmlaSR.ConnectionString_InvalidIdentityProviderForIntegratedSecurityFederated);
				}
				authorizationHeader = "MsoID " + MsoIDAuthenticationProvider.Instance.Authenticate(connectionInfo.UserID, connectionInfo.Password);
			}
			else if (connectionInfo.UserID == null)
			{
				logonWindowsIdentity = WindowsIdentity.GetCurrent();
				credentials = CredentialCache.DefaultCredentials;
				connectionSecureGroupName = logonWindowsIdentity.User.ToString();
			}
			else
			{
				credentials = new NetworkCredential(connectionInfo.UserID, connectionInfo.Password);
				SHA1Managed sHA1Managed = new SHA1Managed();
				byte[] bytes = sHA1Managed.ComputeHash(Encoding.UTF8.GetBytes(connectionInfo.Password));
				connectionSecureGroupName = connectionInfo.UserID.Replace(";", ";;") + ";:" + Encoding.Default.GetString(bytes).Replace(";", ";;");
			}
			if (!string.IsNullOrEmpty(connectionInfo.ClientCertificateThumbprint))
			{
				clientCertificate = CertUtils.LoadCertificateByThumbprint(connectionInfo.ClientCertificateThumbprint, requirePrivateKey: true);
			}
			this.acceptCompressedResponses = acceptCompressedResponses;
			applicationName = connectionInfo.ApplicationName;
			this.cookieContainer = cookieContainer;
			this.timeoutMs = timeoutMs;
			routingTokenAccessor = new RoutingTokenAccessor(connectionInfo);
			allowAutoRedirect = connectionInfo.AllowAutoRedirect;
			authorizedUserName = connectionInfo.AuthorizedUserName;
			authorizedUserID = connectionInfo.AuthorizedUserID;
			authorizedUserTenant = connectionInfo.AuthorizedUserTenant;
			asdbAccessToken = connectionInfo.ASDatabaseAccessToken;
		}
		catch (UriFormatException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Close()
	{
	}

	public override void Dispose()
	{
		try
		{
			if (httpRequest != null)
			{
				httpRequest.Abort();
				httpRequest = null;
			}
			if (httpRequestStream != null)
			{
				httpRequestStream.Close();
				httpRequestStream = null;
			}
			try
			{
				if (httpResponse != null)
				{
					httpResponse.Close();
					httpResponse = null;
				}
			}
			catch (IOException)
			{
			}
			catch (WebException)
			{
			}
			catch (ProtocolViolationException)
			{
			}
			catch (SecurityException)
			{
			}
			if (httpResponseStream != null)
			{
				httpResponseStream.Close();
				httpResponseStream = null;
			}
			if (logonWindowsIdentity != null)
			{
				logonWindowsIdentity.Dispose();
				logonWindowsIdentity = null;
				connectionSecureGroupName = null;
			}
			disposed = true;
		}
		finally
		{
			base.Dispose(disposing: true);
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		try
		{
			int num = 0;
			GetResponseStream();
			return httpResponseStream.Read(buffer, offset, size);
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (WebException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (ProtocolViolationException innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			GetRequestStream();
			httpRequestStream.Write(buffer, offset, size);
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (WebException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (SecurityException innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
		catch (ProtocolViolationException innerException4)
		{
			throw new XmlaStreamException(innerException4);
		}
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (httpRequestStream != null)
			{
				httpRequestStream.Flush();
				httpRequestStream.Close();
			}
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void WriteSoapActionHeader(string action)
	{
		soapAction = action;
	}

	public override void Skip()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			streamException = null;
			if (httpResponse != null)
			{
				httpResponse.Close();
				httpResponse = null;
				httpResponseStream = null;
			}
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Flush()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
	}

	public override DataType GetResponseDataType()
	{
		try
		{
			GetResponseStream();
			Match match = contentTypeRegex.Match(httpResponse.ContentType);
			if (!match.Success)
			{
				throw new ResponseFormatException(XmlaSR.UnsupportedDataFormat(httpResponse.ContentType), "");
			}
			DataType dataTypeFromString = DataTypes.GetDataTypeFromString(match.Groups["content_type"].Value);
			if (dataTypeFromString == DataType.Undetermined || dataTypeFromString == DataType.Unknown)
			{
				throw new ResponseFormatException(XmlaSR.UnsupportedDataFormat(httpResponse.ContentType), "");
			}
			return dataTypeFromString;
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (WebException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (ProtocolViolationException innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	private void GetResponseStream()
	{
		if (outdatedVersion)
		{
			throw new ConnectionException(XmlaSR.Connection_WorkbookIsOutdated);
		}
		if (httpResponseStream != null)
		{
			return;
		}
		try
		{
			if (logonWindowsIdentity != null)
			{
				using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
				if (logonWindowsIdentity.User != windowsIdentity.User)
				{
					using (logonWindowsIdentity.Impersonate())
					{
						httpResponse = (HttpWebResponse)httpRequest.GetResponse();
					}
				}
				else
				{
					httpResponse = (HttpWebResponse)httpRequest.GetResponse();
				}
			}
			else
			{
				httpResponse = (HttpWebResponse)httpRequest.GetResponse();
			}
			int statusCode = (int)httpResponse.StatusCode;
			if (statusCode >= 300 && statusCode <= 399)
			{
				ASAzureUtility.ClustersCache.Invalidate();
				throw new ConnectionException(XmlaSR.Connection_AnalysisServicesInstanceWasMoved);
			}
			if (!hasASAzureHeaders)
			{
				string value = httpResponse.Headers["OutdatedVersion"];
				if (!string.IsNullOrEmpty(value))
				{
					outdatedVersion = true;
					throw new ConnectionException(XmlaSR.Connection_WorkbookIsOutdated);
				}
			}
			if (!hasASAzureHeaders)
			{
				RoutingToken = httpResponse.Headers["X-AS-Routing"];
			}
			DetermineNegotiatedOptions();
		}
		catch (WebException ex)
		{
			if (ex.Response == null)
			{
				throw;
			}
			HttpStatusCode statusCode2 = ((HttpWebResponse)ex.Response).StatusCode;
			if (HttpStatusCode.InternalServerError != statusCode2)
			{
				if (ex.Status == WebExceptionStatus.ProtocolError && statusCode2 == HttpStatusCode.Unauthorized)
				{
					throw new XmlaStreamException(ex, ConnectionExceptionCause.AuthenticationFailed);
				}
				throw;
			}
			httpResponse = (HttpWebResponse)ex.Response;
			DetermineNegotiatedOptions();
			Match match = contentTypeRegex.Match(httpResponse.ContentType);
			if (!match.Success)
			{
				throw;
			}
			streamException = new XmlaStreamException(ex);
		}
		finally
		{
			httpRequestStream = null;
		}
		httpResponseStream = new BufferedStream(httpResponse.GetResponseStream(), XmlaClient.HttpStreamBufferSize);
	}

	private void GetRequestStream()
	{
		if (httpRequestStream != null)
		{
			return;
		}
		httpRequest = (HttpWebRequest)WebRequest.Create(webSite);
		httpRequest.ServicePoint.SetTcpKeepAlive(enabled: true, 30000, 30000);
		httpRequest.Method = "POST";
		httpRequest.Credentials = credentials;
		httpRequest.AllowAutoRedirect = allowAutoRedirect;
		httpRequest.UserAgent = "XmlaClient";
		httpRequest.ContentType = DataTypes.GetDataTypeFromEnum(GetRequestDataType());
		httpRequest.SendChunked = true;
		httpRequest.KeepAlive = true;
		httpRequest.UnsafeAuthenticatedConnectionSharing = true;
		httpRequest.ConnectionGroupName = connectionSecureGroupName;
		httpRequest.AutomaticDecompression = (acceptCompressedResponses ? DecompressionMethods.GZip : DecompressionMethods.None);
		httpRequest.Timeout = timeoutMs;
		httpRequest.CookieContainer = cookieContainer;
		httpRequest.AllowWriteStreamBuffering = false;
		if (clientCertificate != null)
		{
			SetContinueTimeout(httpRequest);
			httpRequest.ClientCertificates.Add(clientCertificate);
		}
		if (!hasASAzureHeaders && soapAction != null)
		{
			httpRequest.Headers.Add(soapAction);
		}
		httpRequest.Headers.Add(hasASAzureHeaders ? "x-ms-xmlacaps-negotiation-flags" : "X-Transport-Caps-Negotiation-Flags", GetTransportCapabilitiesString());
		if (!hasASAzureHeaders && !string.IsNullOrEmpty(applicationName))
		{
			httpRequest.Headers.Add("SspropInitAppName", applicationName);
		}
		if (!string.IsNullOrEmpty(base.SessionID))
		{
			httpRequest.Headers.Add(hasASAzureHeaders ? "x-ms-xmlasession-id" : "X-AS-SessionID", base.SessionID);
		}
		if (!hasASAzureHeaders && base.IsSessionTokenNeeded)
		{
			httpRequest.Headers.Add("X-AS-GetSessionToken", true.ToString());
		}
		else
		{
			httpRequest.Headers.Remove("X-AS-GetSessionToken");
		}
		if (!IsInternalASAzure && !object.Equals(ActivityID, Guid.Empty))
		{
			httpRequest.Headers.Add(hasASAzureHeaders ? "x-ms-parent-activity-id" : "X-AS-ActivityID", ActivityID.ToString());
		}
		if (!hasASAzureHeaders && !object.Equals(RequestID, Guid.Empty))
		{
			httpRequest.Headers.Add("X-AS-RequestID", RequestID.ToString());
		}
		if (!hasASAzureHeaders && !object.Equals(CurrentActivityID, Guid.Empty))
		{
			httpRequest.Headers.Add("X-AS-CurrentActivityID", CurrentActivityID.ToString());
		}
		if (!string.IsNullOrEmpty(authorizationHeader))
		{
			httpRequest.Headers.Add("Authorization", authorizationHeader);
		}
		if (!string.IsNullOrEmpty(xmlaServerHeader))
		{
			if (!hasASAzureHeaders)
			{
				throw new ArgumentOutOfRangeException("hasASAzureHeaders");
			}
			httpRequest.Headers.Add("x-ms-xmlaserver", xmlaServerHeader);
		}
		if (IsInternalASAzure)
		{
			if (ParentActivityID == Guid.Empty)
			{
				throw new ArgumentNullException(string.Format("{0} not set on call context for internal AS Azure usage.", "x-ms-parent-activity-id"));
			}
			if (RootActivityID == Guid.Empty)
			{
				throw new ArgumentNullException(string.Format("{0} not set on call context for internal AS Azure usage.", "x-ms-root-activity-id"));
			}
			httpRequest.Headers.Add("x-ms-root-activity-id", RootActivityID.ToString());
			httpRequest.Headers.Add("x-ms-parent-activity-id", ParentActivityID.ToString());
		}
		if (!hasASAzureHeaders && !string.IsNullOrEmpty(authorizedUserName))
		{
			httpRequest.Headers.Add("X-AS-AuthorizedUserName", authorizedUserName);
		}
		if (!hasASAzureHeaders && !string.IsNullOrEmpty(authorizedUserID))
		{
			httpRequest.Headers.Add("X-AS-AuthorizedUserID", authorizedUserID);
		}
		if (!hasASAzureHeaders && !string.IsNullOrEmpty(authorizedUserTenant))
		{
			httpRequest.Headers.Add("X-AS-AuthorizedUserTenant", authorizedUserTenant);
		}
		if (!hasASAzureHeaders && !string.IsNullOrEmpty(asdbAccessToken))
		{
			httpRequest.Headers.Add("X-SAAS-DatabaseAccessToken", asdbAccessToken);
		}
		if (!hasASAzureHeaders && !string.IsNullOrEmpty(RoutingToken))
		{
			httpRequest.Headers.Add("X-AS-Routing", RoutingToken);
		}
		if (IsCompressionEnabled)
		{
			httpRequest.Headers.Add("Content-Encoding", "deflate");
			DeflateStreamEx stream = new DeflateStreamEx(httpRequest.GetRequestStream());
			httpRequestStream = new BufferedStream(stream, Convert.ToInt32((double)XmlaClient.HttpStreamBufferSize * 1.6));
		}
		else
		{
			httpRequestStream = new BufferedStream(httpRequest.GetRequestStream(), XmlaClient.HttpStreamBufferSize);
		}
	}

	private void SetContinueTimeout(HttpWebRequest webRequest)
	{
		Type type = webRequest.GetType();
		type.GetProperty("ContinueTimeout")?.SetValue(webRequest, 30000, null);
	}

	protected override void DetermineNegotiatedOptions()
	{
		if (!base.NegotiatedOptions)
		{
			TransportCapabilities transportCapabilities = new TransportCapabilities();
			string text = httpResponse.Headers.Get(hasASAzureHeaders ? "x-ms-xmlacaps-negotiation-flags" : "X-Transport-Caps-Negotiation-Flags");
			if (!string.IsNullOrEmpty(text))
			{
				transportCapabilities.FromString(text);
			}
			else if (hasASAzureHeaders && httpResponse.StatusCode == HttpStatusCode.OK)
			{
				throw new ArgumentOutOfRangeException("x-ms-xmlacaps-negotiation-flags");
			}
			transportCapabilities.ContentTypeNegotiated = true;
			SetTransportCapabilities(transportCapabilities);
		}
	}
}
