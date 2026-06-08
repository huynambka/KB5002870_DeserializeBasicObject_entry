using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003771 RID: 14193
	internal abstract class ODataConnection : IDisposable
	{
		// Token: 0x06020DF1 RID: 134641 RVA: 0x00B628C8 File Offset: 0x00B60AC8
		public ODataConnection(ILoadController loadController, ODataConnectionSettings settings, ILobSystem ls, ILobSystemInstance lsi, Uri metadataUri, string serviceVersion)
		{
			this.loadController = loadController;
			this.lobSystem = ls;
			this.lobSystemInstance = lsi;
			this.odataMetadataUri = metadataUri;
			this.connectionSettings = settings;
			this.dataServicesVersion = serviceVersion;
			this.SetThrottleTimeOut();
		}

		// Token: 0x06020DF2 RID: 134642 RVA: 0x00B62903 File Offset: 0x00B60B03
		public ODataConnection(ODataConnectionSettings settings, ILobSystemStruct ls, INamedPropertyDictionary lobSystemProperties, ILoadController loadController)
		{
			this.connectionSettings = settings;
			this.lobSystemStruct = ls;
			this.lobSystemProperties = lobSystemProperties;
			this.loadController = loadController;
		}

		// Token: 0x1700A73C RID: 42812
		// (get) Token: 0x06020DF3 RID: 134643 RVA: 0x00B62928 File Offset: 0x00B60B28
		public IEdmModel ODataMetadata
		{
			get
			{
				if (this.metadata == null)
				{
					this.metadata = ODataMetadataCache.Instance.GetODataMetadata(this.odataMetadataUri, this.lobSystem);
				}
				return this.metadata;
			}
		}

		// Token: 0x1700A73D RID: 42813
		// (get) Token: 0x06020DF4 RID: 134644 RVA: 0x00B62954 File Offset: 0x00B60B54
		protected Uri TargetUri
		{
			get
			{
				return this.connectionSettings.TargetUri;
			}
		}

		// Token: 0x1700A73E RID: 42814
		// (get) Token: 0x06020DF5 RID: 134645 RVA: 0x00B62961 File Offset: 0x00B60B61
		protected ODataAuthenticationMode AuthenticationMode
		{
			get
			{
				return this.connectionSettings.AuthenticationMode;
			}
		}

		// Token: 0x1700A73F RID: 42815
		// (get) Token: 0x06020DF6 RID: 134646 RVA: 0x00B6296E File Offset: 0x00B60B6E
		protected SecureStoreCredentialCollection ServiceCredentials
		{
			get
			{
				return this.connectionSettings.ServiceCredentials;
			}
		}

		// Token: 0x1700A740 RID: 42816
		// (get) Token: 0x06020DF7 RID: 134647 RVA: 0x00B6297B File Offset: 0x00B60B7B
		protected WebProxy WebProxy
		{
			get
			{
				return this.connectionSettings.WebProxy;
			}
		}

		// Token: 0x1700A741 RID: 42817
		// (get) Token: 0x06020DF8 RID: 134648 RVA: 0x00B62988 File Offset: 0x00B60B88
		protected Uri ProxyUri
		{
			get
			{
				return this.connectionSettings.ProxyUri;
			}
		}

		// Token: 0x1700A742 RID: 42818
		// (get) Token: 0x06020DF9 RID: 134649 RVA: 0x00B62995 File Offset: 0x00B60B95
		protected string SsoApplicationId
		{
			get
			{
				return this.connectionSettings.SsoApplicationId;
			}
		}

		// Token: 0x1700A743 RID: 42819
		// (get) Token: 0x06020DFA RID: 134650 RVA: 0x00B629A2 File Offset: 0x00B60BA2
		protected string SsoProviderImplementationId
		{
			get
			{
				return this.connectionSettings.SsoProviderImplementationId;
			}
		}

		// Token: 0x1700A744 RID: 42820
		// (get) Token: 0x06020DFB RID: 134651 RVA: 0x00B629AF File Offset: 0x00B60BAF
		protected string ExtensionProvider
		{
			get
			{
				return this.connectionSettings.ExtensionProvider;
			}
		}

		// Token: 0x1700A745 RID: 42821
		// (get) Token: 0x06020DFC RID: 134652 RVA: 0x00B629BC File Offset: 0x00B60BBC
		protected INamedPropertyDictionary LobSystemProperties
		{
			get
			{
				return (this.lobSystem != null) ? this.lobSystem.GetProperties() : this.lobSystemProperties;
			}
		}

		// Token: 0x1700A746 RID: 42822
		// (get) Token: 0x06020DFD RID: 134653 RVA: 0x00B629E6 File Offset: 0x00B60BE6
		protected INamedPropertyDictionary LobSystemInstanceProperties
		{
			get
			{
				if (this.lobSystemInstance == null)
				{
					return null;
				}
				return this.lobSystemInstance.GetProperties();
			}
		}

		// Token: 0x1700A747 RID: 42823
		// (get) Token: 0x06020DFE RID: 134654 RVA: 0x00B629FD File Offset: 0x00B60BFD
		public ILobSystemStruct LobSystemStruct
		{
			get
			{
				return this.lobSystem;
			}
		}

		// Token: 0x06020DFF RID: 134655 RVA: 0x00B62A05 File Offset: 0x00B60C05
		public void Dispose()
		{
			if (this.connectionSettings != null)
			{
				this.connectionSettings.Dispose();
				this.connectionSettings = null;
			}
		}

		// Token: 0x06020E00 RID: 134656 RVA: 0x00B62A24 File Offset: 0x00B60C24
		public IBCSODataResponse ExecuteODataServiceRequest(string odataUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, bool encodeRequest = false, IList<ParameterInputValue> inputValues = null)
		{
			IBCSODataResponse ibcsodataResponse2;
			using (new SPMonitoredScope(true, "ODataConnection.ExecuteODataServiceRequest - Executing OData Service Request for the Url : " + odataUrl, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				ULS.SendTraceTag(1442333U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Executing OData Service Request for Url : {0} and HttpMethod : {1}", new object[] { odataUrl, httpMethod });
				requestHeaders["DataServiceVersion"] = this.dataServicesVersion;
				if (httpMethod == "MERGE")
				{
					httpMethod = "POST";
					requestHeaders["X-HTTP-Method"] = "MERGE";
				}
				IBCSODataRequest ibcsodataRequest = this.CreateWebRequest(odataUrl, httpMethod, mimeType, requestHeaders, this.throttleTimeout, this.GetLsiId(), ODataOperation.Service);
				if (encodeRequest)
				{
					ODataLibHelper.WriteRequestMessage(ibcsodataRequest, this.dataServicesVersion, this.TargetUri, mimeType, inputValues);
				}
				else if (httpMethod == "POST")
				{
					ODataConnectionHelper.WriteEmpyRequestBody(ibcsodataRequest);
				}
				this.maxResponseSize = this.GetMaxResponseSize(ThrottleType.Size);
				IBCSODataResponse ibcsodataResponse = this.ExecuteRequest(ibcsodataRequest);
				ibcsodataResponse2 = ibcsodataResponse;
			}
			return ibcsodataResponse2;
		}

		// Token: 0x06020E01 RID: 134657 RVA: 0x00B62B3C File Offset: 0x00B60D3C
		public IBCSODataResponse ExecuteODataMetadataRequest()
		{
			IBCSODataResponse ibcsodataResponse2;
			using (new SPMonitoredScope(true, "ODataConnection.ExecuteODataMetadataRequest - Executing OData Metadata Request ", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				this.ValidateMetadataIntranetCallChecks();
				string originalString = this.TargetUri.OriginalString;
				ULS.SendTraceTag(1442334U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Executing OData Metadata Request for Url : {0} ", new object[] { originalString });
				IDictionary<string, string> dictionary = new Dictionary<string, string>();
				IBCSODataRequest ibcsodataRequest = this.CreateWebRequest(originalString, "GET", "application/xml", dictionary, this.throttleTimeout, this.GetLobId(), ODataOperation.Metadata);
				this.maxResponseSize = this.GetMaxResponseSize(ThrottleType.MetadataSize);
				IBCSODataResponse ibcsodataResponse = this.ExecuteRequest(ibcsodataRequest);
				ibcsodataResponse2 = ibcsodataResponse;
			}
			return ibcsodataResponse2;
		}

		// Token: 0x06020E02 RID: 134658 RVA: 0x00B62C08 File Offset: 0x00B60E08
		protected void LogSqmData()
		{
			try
			{
				uint num = ((SPAppRequestContext.Current != null) ? 1U : 2U);
				uint num2 = (SPAppAdministrationSecurityContext.CheckIfInClientRequest() ? 1U : 2U);
				uint num3 = 0U;
				uint num4 = ((this.connectionSettings != null && this.connectionSettings.ConnectThroughHybridProxy) ? 2U : 1U);
				SqmConstants.SqmLobAuthenticationMode sqmLobAuthenticationMode;
				if (Enum.TryParse<SqmConstants.SqmLobAuthenticationMode>(this.connectionSettings.AuthenticationMode.ToString(), true, out sqmLobAuthenticationMode))
				{
					num3 = (uint)sqmLobAuthenticationMode;
				}
				ULS.SendTraceTag(2446879U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Sqm Data Type: Hybrid - AuthenticationMode: {0}, CallerType: {1}, EctScope: {2}, ConnectionType: {3}.", new object[] { num3, num2, num, num4 });
				uint[] array = new uint[] { num3, num2, num, num4 };
				SQM.AddToStream(SQMDP.DATAID_BDCHYBRIDCALLS, ref array);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2446880U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occured while logging Sqm data. Exception message: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06020E03 RID: 134659 RVA: 0x00B62D20 File Offset: 0x00B60F20
		public string GetAbsoluteODataUrl(string entityUrl)
		{
			string originalString = this.TargetUri.OriginalString;
			return originalString.TrimEnd(new char[] { '/' }) + '/' + entityUrl.TrimStart(new char[] { '/' });
		}

		// Token: 0x06020E04 RID: 134660
		protected abstract IBCSODataRequest CreateWebRequest(string odataEntityUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, int reqTimeout, string uniqueId, ODataOperation operation);

		// Token: 0x06020E05 RID: 134661
		protected abstract ICredentials GetAuthenticationCredentials();

		// Token: 0x06020E06 RID: 134662 RVA: 0x00B62D70 File Offset: 0x00B60F70
		protected virtual void ProcessResponseHeaders(IBCSODataResponse odataResponseMsg)
		{
			WebHeaderCollection originalHeaders = odataResponseMsg.OriginalHeaders;
			IEnumerable<string> enumerable = new List<string>(originalHeaders.AllKeys);
			foreach (string text in enumerable)
			{
				odataResponseMsg.SetHeader(text, originalHeaders[text]);
			}
		}

		// Token: 0x06020E07 RID: 134663
		protected abstract string GetErrorMessage(WebException webException);

		// Token: 0x06020E08 RID: 134664 RVA: 0x00B62DD4 File Offset: 0x00B60FD4
		protected X509Certificate2 GetProxyCertificate()
		{
			X509Certificate2 x509Certificate = null;
			if (this.connectionSettings.ProxyCredentials != null)
			{
				ODataSsoHelper.GetCertificateCredentialDetails(this.connectionSettings.ProxyCredentials, out x509Certificate);
			}
			if (!string.IsNullOrWhiteSpace(this.connectionSettings.ProxySsoApplicationId) && x509Certificate == null)
			{
				string @string = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataMissingCertificateCredential");
				throw new CannotConnectException(@string);
			}
			return x509Certificate;
		}

		// Token: 0x06020E09 RID: 134665 RVA: 0x00B62E30 File Offset: 0x00B61030
		protected virtual IBCSODataResponse ExecuteRequest(IBCSODataRequest requestMsg)
		{
			IBCSODataResponse ibcsodataResponse = null;
			int num = 0;
			int num2 = -1;
			this.LogSqmData();
			using (SPBandwidthUsageMonitoredScope spbandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.ODATA, requestMsg.Url.ToString()))
			{
				spbandwidthUsageMonitoredScope.RequestContentLen = (int)((requestMsg.ContentLength < 0L) ? 0L : requestMsg.ContentLength);
				ODataConnectionHelper.AddConnectionGroup(requestMsg.OriginalRequest);
				try
				{
					ibcsodataResponse = requestMsg.GetResponse();
					num2 = (int)ibcsodataResponse.ContentLength;
					num = ibcsodataResponse.StatusCode;
					ibcsodataResponse.MaxResponseSize = this.maxResponseSize;
				}
				catch (ProtocolViolationException ex)
				{
					num = ((ibcsodataResponse != null) ? ibcsodataResponse.StatusCode : num);
					ULS.SendTraceTag(1376904U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Protocol Violation Exception : {0}", new object[] { ex });
					throw new CannotConnectException(ex.Message, ex);
				}
				catch (WebException ex2)
				{
					HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse;
					num = (int)((httpWebResponse != null) ? httpWebResponse.StatusCode : ((HttpStatusCode)num));
					ULS.SendTraceTag(1853196U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception : {0}", new object[] { ex2 });
					this.ThrowBCSException(ex2);
				}
				catch (InvalidOperationException ex3)
				{
					num = ((ibcsodataResponse != null) ? ibcsodataResponse.StatusCode : num);
					ULS.SendTraceTag(1376908U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Invalid Operation Exception : {0}", new object[] { ex3 });
					throw new CannotConnectException(ex3.Message, ex3);
				}
				spbandwidthUsageMonitoredScope.ResponseContentLen = num2;
				spbandwidthUsageMonitoredScope.Result = num;
			}
			this.ProcessResponseHeaders(ibcsodataResponse);
			return ibcsodataResponse;
		}

		// Token: 0x06020E0A RID: 134666 RVA: 0x00B63008 File Offset: 0x00B61208
		protected virtual void ThrowBCSException(WebException webException)
		{
			HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
			if (httpWebResponse == null)
			{
				CannotConnectException ex = new CannotConnectException(webException.Message, webException);
				throw ex;
			}
			ULS.SendTraceTag(1853197U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception Status : {0}", new object[] { httpWebResponse.StatusCode });
			ULS.SendTraceTag(1853198U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception Description : {0}", new object[] { httpWebResponse.StatusDescription });
			if (httpWebResponse.StatusCode < HttpStatusCode.MultipleChoices)
			{
				return;
			}
			ULS.SendTraceTag(1853199U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Executing Http Request to OData Service failed with the HttpStatusCode: {0}", new object[] { httpWebResponse.StatusCode });
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			string errorMessage = this.GetErrorMessage(webException);
			ULS.SendTraceTag(2119684U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, errorMessage);
			if (statusCode == HttpStatusCode.NotFound)
			{
				throw new ObjectNotFoundException(errorMessage);
			}
			if (statusCode == HttpStatusCode.Unauthorized)
			{
				throw new global::System.Security.Authentication.AuthenticationException(errorMessage);
			}
			if (statusCode == HttpStatusCode.RequestTimeout || statusCode == HttpStatusCode.GatewayTimeout || statusCode == (HttpStatusCode)429)
			{
				throw new RuntimeException(errorMessage, webException)
				{
					IsRetriable = true
				};
			}
			CannotConnectException ex2 = new CannotConnectException(errorMessage, webException);
			throw ex2;
		}

		// Token: 0x06020E0B RID: 134667 RVA: 0x00B63144 File Offset: 0x00B61344
		private int GetMaxResponseSize(ThrottleType throttleType)
		{
			int num = 0;
			if (throttleType == ThrottleType.MetadataSize)
			{
				if (SPServiceContext.Current != null)
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
					if (settings.TryGetAdminProperty(throttleType.ToString(), out num))
					{
						return num;
					}
				}
				string text = (string)SPFarm.Local.Properties[throttleType.ToString()];
				if (!string.IsNullOrEmpty(text) && !int.TryParse(text, out num))
				{
					num = int.MaxValue;
				}
			}
			else
			{
				bool flag = this.loadController.IsThrottleRuleEnabled(ThrottleScope.OData, throttleType);
				if (flag)
				{
					num = this.loadController.GetThrottleRuleDefault(ThrottleScope.OData, throttleType);
				}
				ULS.SendTraceTag(1953922U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "MaxResponsesize is : {0}", new object[] { num });
			}
			ULS.SendTraceTag(1953923U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Max Response size is : {0}", new object[] { num });
			return num;
		}

		// Token: 0x06020E0C RID: 134668 RVA: 0x00B63234 File Offset: 0x00B61434
		protected void SetAcceptLanguage(IDictionary<string, string> requestHeaders)
		{
			if (this.lobSystemInstance != null)
			{
				bool boolean = ODataSystemPropertyParser.GetBoolean(this.lobSystemInstance.GetProperties(), "HttpHeaderSetAcceptLanguage", false);
				if (boolean)
				{
					CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
					if (currentUICulture != null)
					{
						requestHeaders["Accept-Language"] = currentUICulture.Name;
					}
				}
			}
		}

		// Token: 0x06020E0D RID: 134669 RVA: 0x00B63280 File Offset: 0x00B61480
		private void SetThrottleTimeOut()
		{
			bool flag = this.loadController.IsThrottleRuleEnabled(ThrottleScope.OData, ThrottleType.Timeout);
			this.throttleTimeout = 0;
			if (flag)
			{
				this.throttleTimeout = this.loadController.GetThrottleRuleDefault(ThrottleScope.OData, ThrottleType.Timeout);
			}
		}

		// Token: 0x06020E0E RID: 134670 RVA: 0x00B632B8 File Offset: 0x00B614B8
		private void ValidateMetadataIntranetCallChecks()
		{
			Uri uri = this.TargetUri;
			if (this.connectionSettings.ConnectThroughHybridProxy)
			{
				uri = this.ProxyUri;
			}
			if (SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool? == true)
			{
				bool flag = CommonUtility.IsIntranetAddress(uri);
				if (flag)
				{
					ULS.SendTraceTag(2171224U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Intranet calls are not allowed in the Farm level setting. Blocking the intranet calls");
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ProxyGeneration_IntranetAddressBlocked"));
				}
				ULS.SendTraceTag(2171225U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "It is an internet OData metadata request. Allowing the server to make the call.");
			}
		}

		// Token: 0x06020E0F RID: 134671 RVA: 0x00B63364 File Offset: 0x00B61564
		internal string GetLobId()
		{
			string text = string.Empty;
			ILobSystem lobSystem = this.lobSystemStruct as ILobSystem;
			bool flag = false;
			if (lobSystem != null)
			{
				flag = ODataConnection.IsFileBackedCatalog(lobSystem, lobSystem.Name, out text);
			}
			if (!flag)
			{
				text = this.lobSystemStruct.Id.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x06020E10 RID: 134672 RVA: 0x00B633B4 File Offset: 0x00B615B4
		internal string GetLsiId()
		{
			string text = string.Empty;
			bool flag = false;
			if (this.lobSystemInstance != null)
			{
				flag = ODataConnection.IsFileBackedCatalog(this.lobSystem, this.lobSystemInstance.Name, out text);
			}
			if (!flag)
			{
				text = this.lobSystemInstance.Id.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x06020E11 RID: 134673 RVA: 0x00B63408 File Offset: 0x00B61608
		private static bool IsFileBackedCatalog(ILobSystem ls, string name, out string uniqueId)
		{
			uniqueId = string.Empty;
			bool flag = false;
			if (ls != null)
			{
				FileBackedMetadataCatalog fileBackedMetadataCatalog = ls.Catalog as FileBackedMetadataCatalog;
				string empty = string.Empty;
				bool flag2 = BdcClientUtil.IsAppScopedRequestContext(ls.Catalog, out empty);
				if (flag2)
				{
					if (fileBackedMetadataCatalog != null)
					{
						uniqueId = fileBackedMetadataCatalog.AppInstance.Id + name;
						flag = true;
					}
				}
				else if (fileBackedMetadataCatalog != null)
				{
					uniqueId = name;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0401AB3F RID: 109375
		private ILoadController loadController;

		// Token: 0x0401AB40 RID: 109376
		private int throttleTimeout;

		// Token: 0x0401AB41 RID: 109377
		private int maxResponseSize;

		// Token: 0x0401AB42 RID: 109378
		private ILobSystemStruct lobSystemStruct;

		// Token: 0x0401AB43 RID: 109379
		private INamedPropertyDictionary lobSystemProperties;

		// Token: 0x0401AB44 RID: 109380
		private ILobSystem lobSystem;

		// Token: 0x0401AB45 RID: 109381
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401AB46 RID: 109382
		private Uri odataMetadataUri;

		// Token: 0x0401AB47 RID: 109383
		private string dataServicesVersion;

		// Token: 0x0401AB48 RID: 109384
		private ODataConnectionSettings connectionSettings;

		// Token: 0x0401AB49 RID: 109385
		private IEdmModel metadata;
	}
}
