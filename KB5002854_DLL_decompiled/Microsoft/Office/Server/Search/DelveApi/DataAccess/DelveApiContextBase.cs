using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal abstract class DelveApiContextBase : IDelveApiContext
{
	private static readonly Regex ClientVersionPattern = new Regex("^\\d+\\.\\d+\\.\\d+\\.\\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private readonly int originalRequestThreadId;

	private readonly WeakReference<IDataAccessFactory> dataAccessFactoryWeakReference;

	private string rawClientType;

	private ClientPlatform? clientPlatform;

	private IServiceDiscoveryProvider serviceDiscovery;

	private IDictionary<string, ServiceDiscoveryProvider.ServiceEndpoint> serviceEndpoints;

	private HashSet<string> requestOverrideFlags;

	private string clientVersion;

	public HttpContext RequestContext { get; private set; }

	public NameValueCollection RequestHttpHeaders => RequestContext.Request.Headers;

	public bool IsOriginalRequestThread => Thread.CurrentThread.ManagedThreadId == originalRequestThreadId;

	public abstract IFlightConfiguration FlightConfiguration { get; }

	public string ClientType
	{
		get
		{
			string text = (ClientPlatform.IsWebClient() ? ClientPlatform.ToString() : RawClientType);
			if (!string.IsNullOrEmpty(ClientTypeScenario))
			{
				return text + ClientTypeScenario;
			}
			return text;
		}
	}

	public string ClientTypeScenario { get; set; }

	public string RawClientType => rawClientType ?? (rawClientType = RequestContext.CreateDelveClientTypeString());

	public HashSet<string> RequestOverrideFlags
	{
		get
		{
			if (requestOverrideFlags == null)
			{
				string text = RequestContext.Request.QueryString["overrides"];
				requestOverrideFlags = (string.IsNullOrEmpty(text) ? new HashSet<string>() : new HashSet<string>(text.ToLower().Split(',')));
			}
			return requestOverrideFlags;
		}
	}

	public string ClientVersion
	{
		get
		{
			if (string.IsNullOrEmpty(clientVersion))
			{
				clientVersion = RequestContext.GetDelveClientVersionString();
			}
			return clientVersion;
		}
	}

	public string LatestKnownClientVersion { get; private set; }

	public ClientPlatform ClientPlatform
	{
		get
		{
			if (!clientPlatform.HasValue)
			{
				clientPlatform = RequestContext.GetDelveClientPlatform();
			}
			return clientPlatform.Value;
		}
	}

	public bool EdogFwdOverride => RequestOverrideFlags.Contains("edogfwd");

	public bool ForceProdDiscoveryOverride => RequestOverrideFlags.Contains("forceprod");

	protected virtual bool NoDiscoveryOverride => RequestOverrideFlags.Contains("nodiscovery");

	public bool LegacyExoPreviewAddressOverride => RequestOverrideFlags.Contains("legacyexopreviews");

	public virtual TargetPlatform ProfileImagesTargetPlatformOverride
	{
		get
		{
			if (RequestOverrideFlags.Contains("exoprofileimages"))
			{
				return TargetPlatform.Ews;
			}
			if (RequestOverrideFlags.Contains("officegraphprofileimages"))
			{
				return TargetPlatform.OfficeGraph;
			}
			return TargetPlatform.Spo;
		}
	}

	public bool NoQueryThreadsOverride => RequestOverrideFlags.Contains("noquerythreads");

	public virtual bool OlsModifiedBoardOverride => RequestOverrideFlags.Contains("olsmodified");

	public virtual bool OlsRelatedPeopleOverride => RequestOverrideFlags.Contains("olsrelatedpeople");

	public virtual bool OlsLocalhostOverride => false;

	protected virtual IServiceDiscoveryProvider ServiceDiscovery
	{
		get
		{
			if (serviceDiscovery != null)
			{
				return serviceDiscovery;
			}
			BaseHttpClient baseHttpClient = new BaseHttpClient(this, TracingHttpMessageHandlerFactory.GetHttpMessageHandler(new LoggingHttpClientHandler(), "OfficeDiscovery"));
			baseHttpClient.SetAuthorizationToken(DiscoveryServiceAccessToken);
			return serviceDiscovery = new ServiceDiscoveryProvider(this, baseHttpClient);
		}
	}

	public abstract Uri SharePointServerUrl { get; protected set; }

	public abstract Uri ExchangeServerUrl { get; }

	public abstract Uri YammerApiUrl { get; }

	public virtual Uri AzureActiveDirectoryServerUrl
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public abstract string UserDisplayName { get; }

	public abstract string UserName { get; }

	public abstract Guid SiteSubscriptionId { get; }

	public abstract Guid UserAadObjectId { get; }

	public abstract string UserPrincipalName { get; }

	public abstract Uri ApiRootUrl { get; }

	public string DiscoveryServiceAccessToken => RequestHttpHeaders.Get("X-Delve-DiscoveryToken") ?? string.Empty;

	public string EwsAccessToken => RequestHttpHeaders.Get("X-Delve-EwsToken") ?? string.Empty;

	public virtual string ExoAccessS2SToken => string.Empty;

	public string AzureActiveDirectoryAccessToken => RequestHttpHeaders.Get("X-Delve-AadToken") ?? string.Empty;

	public IDataAccessFactory DataAccessFactory
	{
		get
		{
			if (dataAccessFactoryWeakReference.TryGetTarget(out var target))
			{
				return target;
			}
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Unable to return data access factory.");
		}
	}

	public virtual string DelveOfficeGraphBasicAuthHeader => RequestHttpHeaders.Get("X-OfficeGraphBasicAuthHeader");

	public virtual HostFabric Fabric => HostFabric.Unknown;

	protected DelveApiContextBase(HttpContext httpContext, IDataAccessFactory dataAccessFactory)
	{
		RequestContext = httpContext;
		originalRequestThreadId = Thread.CurrentThread.ManagedThreadId;
		dataAccessFactoryWeakReference = new WeakReference<IDataAccessFactory>(dataAccessFactory);
	}

	protected Uri GetExchangeMailHostUrl()
	{
		return GetServiceEndpoint("Mail@O365_EXCHANGE").ServiceResourceId;
	}

	protected Uri GetSharePointRootUrlAsync()
	{
		return GetServiceEndpoint("RootSite@O365_SHAREPOINT").ServiceResourceId;
	}

	protected Uri GetSharePointMySiteUrl()
	{
		return GetServiceEndpoint("MyFiles@O365_SHAREPOINT").ServiceResourceId;
	}

	protected Uri GetAzureActiveDirectoryUrl()
	{
		return GetServiceEndpoint("Directory@AZURE").ServiceEndpointUri;
	}

	public void ValidateHeader(HttpRequestMessage request, bool throwIfPlatformHeaderMissing)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			clientVersion = RequestContext.GetDelveClientVersionString();
			this.clientPlatform = RequestContext.GetDelveClientPlatform(throwIfPlatformHeaderMissing);
			if (!string.IsNullOrEmpty(clientVersion))
			{
				ClientPlatform? clientPlatform = this.clientPlatform;
				if (clientPlatform.GetValueOrDefault() != ClientPlatform.Unknown || !clientPlatform.HasValue)
				{
					CheckClientVersion(request, throwIfPlatformHeaderMissing);
				}
			}
		}
		catch (MiddleTierBadRequestException ex)
		{
			if (ex.ErrorCode == DelveApiErrorCode.IncorrectClientVersionFormat)
			{
				ULS.SendTraceTag(8754569u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to parse client version header - {0}", clientVersion);
			}
			else if (ex.ErrorCode == DelveApiErrorCode.MissingRequiredRequestHeader)
			{
				ULS.SendTraceTag(8754570u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Missing client platform header");
			}
			HttpResponseMessage httpResponseMessage = request.CreateExceptionResponseMessage(ex);
			throw new HttpResponseException(httpResponseMessage);
		}
	}

	private void CheckClientVersion(HttpRequestMessage request, bool throwIfPlatformHeaderMissing)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		Match match = ClientVersionPattern.Match(clientVersion);
		if (!match.Success)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.IncorrectClientVersionFormat, "Invalid client version format");
		}
		string[] source;
		if (clientPlatform == ClientPlatform.iOS)
		{
			LatestKnownClientVersion = "16.0.2014.1208";
			source = DelveConstants.BlockedIosClientVersions;
		}
		else
		{
			if (clientPlatform != ClientPlatform.Android)
			{
				if (throwIfPlatformHeaderMissing)
				{
					throw new MiddleTierBadRequestException(DelveApiErrorCode.UnknownClientPlatform, string.Format(CultureInfo.InvariantCulture, "Unknown client platform: {0}", new object[1] { clientPlatform }));
				}
				return;
			}
			LatestKnownClientVersion = "16.0.2014.1208";
			source = DelveConstants.BlockedAndroidClientVersions;
		}
		if (source.Contains(match.Value))
		{
			HttpResponseMessage httpResponseMessage = request.CreateExceptionResponseMessage(HttpStatusCode.NotAcceptable, "Unsupported client version", DelveApiErrorCode.UnsupportedVersionRequested);
			httpResponseMessage.Headers.Add("X-Delve-LatestClientVersion", LatestKnownClientVersion.ToString(CultureInfo.InvariantCulture));
			ULS.SendTraceTag(8754571u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Client is running an unsupported version - {0} : {1}.", clientPlatform, clientVersion);
			throw new HttpResponseException(httpResponseMessage);
		}
	}

	private ServiceDiscoveryProvider.ServiceEndpoint GetServiceEndpoint(string serviceEnityKey)
	{
		if (serviceEndpoints == null)
		{
			try
			{
				serviceEndpoints = ServiceDiscovery.GetServiceEndpoints().Result;
			}
			catch (AggregateException ex)
			{
				throw ex.InnerException;
			}
		}
		if (!serviceEndpoints.TryGetValue(serviceEnityKey, out var value))
		{
			return null;
		}
		return value;
	}
}
