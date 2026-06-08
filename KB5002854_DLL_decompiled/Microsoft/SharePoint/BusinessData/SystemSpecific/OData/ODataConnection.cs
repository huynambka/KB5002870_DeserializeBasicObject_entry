using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal abstract class ODataConnection : IDisposable
{
	private ILoadController loadController;

	private int throttleTimeout;

	private int maxResponseSize;

	private ILobSystemStruct lobSystemStruct;

	private INamedPropertyDictionary lobSystemProperties;

	private ILobSystem lobSystem;

	private ILobSystemInstance lobSystemInstance;

	private Uri odataMetadataUri;

	private string dataServicesVersion;

	private ODataConnectionSettings connectionSettings;

	private IEdmModel metadata;

	public IEdmModel ODataMetadata
	{
		get
		{
			if (metadata == null)
			{
				metadata = ODataMetadataCache.Instance.GetODataMetadata(odataMetadataUri, lobSystem);
			}
			return metadata;
		}
	}

	protected Uri TargetUri => connectionSettings.TargetUri;

	protected ODataAuthenticationMode AuthenticationMode => connectionSettings.AuthenticationMode;

	protected SecureStoreCredentialCollection ServiceCredentials => connectionSettings.ServiceCredentials;

	protected WebProxy WebProxy => connectionSettings.WebProxy;

	protected Uri ProxyUri => connectionSettings.ProxyUri;

	protected string SsoApplicationId => connectionSettings.SsoApplicationId;

	protected string SsoProviderImplementationId => connectionSettings.SsoProviderImplementationId;

	protected string ExtensionProvider => connectionSettings.ExtensionProvider;

	protected INamedPropertyDictionary LobSystemProperties => (lobSystem != null) ? ((IMetadataObject)lobSystem).GetProperties() : lobSystemProperties;

	protected INamedPropertyDictionary LobSystemInstanceProperties
	{
		get
		{
			if (lobSystemInstance == null)
			{
				return null;
			}
			return ((IMetadataObject)lobSystemInstance).GetProperties();
		}
	}

	public ILobSystemStruct LobSystemStruct => (ILobSystemStruct)(object)lobSystem;

	public ODataConnection(ILoadController loadController, ODataConnectionSettings settings, ILobSystem ls, ILobSystemInstance lsi, Uri metadataUri, string serviceVersion)
	{
		this.loadController = loadController;
		lobSystem = ls;
		lobSystemInstance = lsi;
		odataMetadataUri = metadataUri;
		connectionSettings = settings;
		dataServicesVersion = serviceVersion;
		SetThrottleTimeOut();
	}

	public ODataConnection(ODataConnectionSettings settings, ILobSystemStruct ls, INamedPropertyDictionary lobSystemProperties, ILoadController loadController)
	{
		connectionSettings = settings;
		lobSystemStruct = ls;
		this.lobSystemProperties = lobSystemProperties;
		this.loadController = loadController;
	}

	public void Dispose()
	{
		if (connectionSettings != null)
		{
			connectionSettings.Dispose();
			connectionSettings = null;
		}
	}

	public IBCSODataResponse ExecuteODataServiceRequest(string odataUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, bool encodeRequest = false, IList<ParameterInputValue> inputValues = null)
	{
		using (new SPMonitoredScope(true, "ODataConnection.ExecuteODataServiceRequest - Executing OData Service Request for the Url : " + odataUrl, TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			ULS.SendTraceTag(1442333u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Executing OData Service Request for Url : {0} and HttpMethod : {1}", odataUrl, httpMethod);
			requestHeaders["DataServiceVersion"] = dataServicesVersion;
			if (httpMethod == "MERGE")
			{
				httpMethod = "POST";
				requestHeaders["X-HTTP-Method"] = "MERGE";
			}
			IBCSODataResponse iBCSODataResponse = null;
			IBCSODataRequest iBCSODataRequest = CreateWebRequest(odataUrl, httpMethod, mimeType, requestHeaders, throttleTimeout, GetLsiId(), ODataOperation.Service);
			if (encodeRequest)
			{
				ODataLibHelper.WriteRequestMessage((IODataRequestMessage)iBCSODataRequest, dataServicesVersion, TargetUri, mimeType, inputValues);
			}
			else if (httpMethod == "POST")
			{
				ODataConnectionHelper.WriteEmpyRequestBody(iBCSODataRequest);
			}
			maxResponseSize = GetMaxResponseSize((ThrottleType)2);
			return ExecuteRequest(iBCSODataRequest);
		}
	}

	public IBCSODataResponse ExecuteODataMetadataRequest()
	{
		using (new SPMonitoredScope(true, "ODataConnection.ExecuteODataMetadataRequest - Executing OData Metadata Request ", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			ValidateMetadataIntranetCallChecks();
			string originalString = TargetUri.OriginalString;
			ULS.SendTraceTag(1442334u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Executing OData Metadata Request for Url : {0} ", originalString);
			IDictionary<string, string> requestHeaders = new Dictionary<string, string>();
			IBCSODataResponse iBCSODataResponse = null;
			IBCSODataRequest requestMsg = CreateWebRequest(originalString, "GET", "application/xml", requestHeaders, throttleTimeout, GetLobId(), ODataOperation.Metadata);
			maxResponseSize = GetMaxResponseSize((ThrottleType)5);
			return ExecuteRequest(requestMsg);
		}
	}

	protected void LogSqmData()
	{
		try
		{
			uint num = ((SPAppRequestContext.Current != null) ? 1u : 2u);
			uint num2 = (SPAppAdministrationSecurityContext.CheckIfInClientRequest() ? 1u : 2u);
			uint num3 = 0u;
			uint num4 = ((connectionSettings == null || !connectionSettings.ConnectThroughHybridProxy) ? 1u : 2u);
			if (Enum.TryParse<SqmConstants.SqmLobAuthenticationMode>(connectionSettings.AuthenticationMode.ToString(), ignoreCase: true, out var result))
			{
				num3 = (uint)result;
			}
			ULS.SendTraceTag(2446879u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Sqm Data Type: Hybrid - AuthenticationMode: {0}, CallerType: {1}, EctScope: {2}, ConnectionType: {3}.", num3, num2, num, num4);
			uint[] values = new uint[4] { num3, num2, num, num4 };
			SQM.AddToStream(SQMDP.DATAID_BDCHYBRIDCALLS, ref values);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2446880u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occured while logging Sqm data. Exception message: {0}", ex.Message);
		}
	}

	public string GetAbsoluteODataUrl(string entityUrl)
	{
		string originalString = TargetUri.OriginalString;
		return originalString.TrimEnd('/') + '/' + entityUrl.TrimStart('/');
	}

	protected abstract IBCSODataRequest CreateWebRequest(string odataEntityUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, int reqTimeout, string uniqueId, ODataOperation operation);

	protected abstract ICredentials GetAuthenticationCredentials();

	protected virtual void ProcessResponseHeaders(IBCSODataResponse odataResponseMsg)
	{
		WebHeaderCollection originalHeaders = odataResponseMsg.OriginalHeaders;
		IEnumerable<string> enumerable = new List<string>(originalHeaders.AllKeys);
		foreach (string item in enumerable)
		{
			((IODataResponseMessage)odataResponseMsg).SetHeader(item, originalHeaders[item]);
		}
	}

	protected abstract string GetErrorMessage(WebException webException);

	protected X509Certificate2 GetProxyCertificate()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		X509Certificate2 certificate = null;
		if (connectionSettings.ProxyCredentials != null)
		{
			ODataSsoHelper.GetCertificateCredentialDetails(connectionSettings.ProxyCredentials, out certificate);
		}
		if (!string.IsNullOrWhiteSpace(connectionSettings.ProxySsoApplicationId) && certificate == null)
		{
			string text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataMissingCertificateCredential");
			throw new CannotConnectException(text);
		}
		return certificate;
	}

	protected virtual IBCSODataResponse ExecuteRequest(IBCSODataRequest requestMsg)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		IBCSODataResponse iBCSODataResponse = null;
		int num = 0;
		int responseContentLen = -1;
		LogSqmData();
		using (SPBandwidthUsageMonitoredScope sPBandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.ODATA, ((IODataRequestMessage)requestMsg).Url.ToString()))
		{
			sPBandwidthUsageMonitoredScope.RequestContentLen = (int)((requestMsg.ContentLength < 0) ? 0 : requestMsg.ContentLength);
			ODataConnectionHelper.AddConnectionGroup(requestMsg.OriginalRequest);
			try
			{
				iBCSODataResponse = requestMsg.GetResponse();
				responseContentLen = (int)iBCSODataResponse.ContentLength;
				num = ((IODataResponseMessage)iBCSODataResponse).StatusCode;
				iBCSODataResponse.MaxResponseSize = maxResponseSize;
			}
			catch (ProtocolViolationException ex)
			{
				num = ((iBCSODataResponse != null) ? ((IODataResponseMessage)iBCSODataResponse).StatusCode : num);
				ULS.SendTraceTag(1376904u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Protocol Violation Exception : {0}", ex);
				throw new CannotConnectException(ex.Message, (Exception)ex);
			}
			catch (WebException ex2)
			{
				num = ((ex2.Response is HttpWebResponse httpWebResponse) ? ((int)httpWebResponse.StatusCode) : num);
				ULS.SendTraceTag(1853196u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception : {0}", ex2);
				ThrowBCSException(ex2);
			}
			catch (InvalidOperationException ex3)
			{
				num = ((iBCSODataResponse != null) ? ((IODataResponseMessage)iBCSODataResponse).StatusCode : num);
				ULS.SendTraceTag(1376908u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Invalid Operation Exception : {0}", ex3);
				throw new CannotConnectException(ex3.Message, (Exception)ex3);
			}
			sPBandwidthUsageMonitoredScope.ResponseContentLen = responseContentLen;
			sPBandwidthUsageMonitoredScope.Result = num;
		}
		ProcessResponseHeaders(iBCSODataResponse);
		return iBCSODataResponse;
	}

	protected virtual void ThrowBCSException(WebException webException)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		if (!(webException.Response is HttpWebResponse httpWebResponse))
		{
			CannotConnectException ex = new CannotConnectException(webException.Message, (Exception)webException);
			throw ex;
		}
		ULS.SendTraceTag(1853197u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception Status : {0}", httpWebResponse.StatusCode);
		ULS.SendTraceTag(1853198u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception Description : {0}", httpWebResponse.StatusDescription);
		if (httpWebResponse.StatusCode >= HttpStatusCode.MultipleChoices)
		{
			ULS.SendTraceTag(1853199u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Executing Http Request to OData Service failed with the HttpStatusCode: {0}", httpWebResponse.StatusCode);
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			string errorMessage = GetErrorMessage(webException);
			ULS.SendTraceTag(2119684u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, errorMessage);
			switch (statusCode)
			{
			case HttpStatusCode.NotFound:
				throw new ObjectNotFoundException(errorMessage);
			case HttpStatusCode.Unauthorized:
				throw new AuthenticationException(errorMessage);
			case HttpStatusCode.RequestTimeout:
			case (HttpStatusCode)429:
			case HttpStatusCode.GatewayTimeout:
			{
				RuntimeException ex3 = new RuntimeException(errorMessage, (Exception)webException);
				((BdcException)ex3).IsRetriable = true;
				throw ex3;
			}
			default:
			{
				CannotConnectException ex2 = new CannotConnectException(errorMessage, (Exception)webException);
				throw ex2;
			}
			}
		}
	}

	private int GetMaxResponseSize(ThrottleType throttleType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int value = 0;
		if ((int)throttleType == 5)
		{
			if (SPServiceContext.Current != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
				if (settings.TryGetAdminProperty(((object)throttleType).ToString(), out value))
				{
					return value;
				}
			}
			string text = (string)SPFarm.Local.Properties[((object)throttleType).ToString()];
			if (!string.IsNullOrEmpty(text) && !int.TryParse(text, out value))
			{
				value = int.MaxValue;
			}
		}
		else
		{
			if (loadController.IsThrottleRuleEnabled((ThrottleScope)5, throttleType))
			{
				value = loadController.GetThrottleRuleDefault((ThrottleScope)5, throttleType);
			}
			ULS.SendTraceTag(1953922u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "MaxResponsesize is : {0}", value);
		}
		ULS.SendTraceTag(1953923u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Max Response size is : {0}", value);
		return value;
	}

	protected void SetAcceptLanguage(IDictionary<string, string> requestHeaders)
	{
		if (lobSystemInstance != null && ODataSystemPropertyParser.GetBoolean(((IMetadataObject)lobSystemInstance).GetProperties(), "HttpHeaderSetAcceptLanguage", defaultValue: false))
		{
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			if (currentUICulture != null)
			{
				requestHeaders["Accept-Language"] = currentUICulture.Name;
			}
		}
	}

	private void SetThrottleTimeOut()
	{
		bool flag = loadController.IsThrottleRuleEnabled((ThrottleScope)5, (ThrottleType)4);
		throttleTimeout = 0;
		if (flag)
		{
			throttleTimeout = loadController.GetThrottleRuleDefault((ThrottleScope)5, (ThrottleType)4);
		}
	}

	private void ValidateMetadataIntranetCallChecks()
	{
		Uri serverUrl = TargetUri;
		if (connectionSettings.ConnectThroughHybridProxy)
		{
			serverUrl = ProxyUri;
		}
		if (SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool? == true)
		{
			bool flag = true;
			if (CommonUtility.IsIntranetAddress(serverUrl))
			{
				ULS.SendTraceTag(2171224u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Intranet calls are not allowed in the Farm level setting. Blocking the intranet calls");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ProxyGeneration_IntranetAddressBlocked"));
			}
			ULS.SendTraceTag(2171225u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "It is an internet OData metadata request. Allowing the server to make the call.");
		}
	}

	internal string GetLobId()
	{
		string uniqueId = string.Empty;
		ILobSystemStruct obj = lobSystemStruct;
		ILobSystem val = (ILobSystem)(object)((obj is ILobSystem) ? obj : null);
		bool flag = false;
		if (val != null)
		{
			flag = IsFileBackedCatalog(val, ((IMetadataStruct)val).Name, out uniqueId);
		}
		if (!flag)
		{
			uniqueId = ((IMetadataStruct)lobSystemStruct).Id.ToString(CultureInfo.InvariantCulture);
		}
		return uniqueId;
	}

	internal string GetLsiId()
	{
		string uniqueId = string.Empty;
		bool flag = false;
		if (lobSystemInstance != null)
		{
			flag = IsFileBackedCatalog(lobSystem, ((IMetadataStruct)lobSystemInstance).Name, out uniqueId);
		}
		if (!flag)
		{
			uniqueId = ((IMetadataStruct)lobSystemInstance).Id.ToString(CultureInfo.InvariantCulture);
		}
		return uniqueId;
	}

	private static bool IsFileBackedCatalog(ILobSystem ls, string name, out string uniqueId)
	{
		uniqueId = string.Empty;
		bool result = false;
		if (ls != null)
		{
			FileBackedMetadataCatalog fileBackedMetadataCatalog = ls.Catalog as FileBackedMetadataCatalog;
			bool flag = false;
			string appIdentifier = string.Empty;
			if (BdcClientUtil.IsAppScopedRequestContext(ls.Catalog, out appIdentifier))
			{
				if (fileBackedMetadataCatalog != null)
				{
					uniqueId = string.Concat(fileBackedMetadataCatalog.AppInstance.Id, name);
					result = true;
				}
			}
			else if (fileBackedMetadataCatalog != null)
			{
				uniqueId = name;
				result = true;
			}
		}
		return result;
	}
}
