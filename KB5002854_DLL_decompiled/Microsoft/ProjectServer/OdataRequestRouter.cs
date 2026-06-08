using System;
using System.Collections.Generic;
using System.Data.Services;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Odata;
using Microsoft.Office.Project.Server.Router;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.ProjectServer;

internal class OdataRequestRouter
{
	private const string SERVICE_NAME_END_MARKER = ".svc";

	private const string SERVICE_SHORT_NAME_MARKER = "_api";

	private const string SERVICE_METHOD_NAME_END_MARKER = "projectdata";

	private const string SERVICE_NAME_MARKER = "_vti_bin/client.svc/projectdata";

	private const string SERVICE_ALT_NAME_MARKER = "_api/projectdata";

	private const string DEFAULT_VERSION = "v1";

	private static List<string> versions = new List<string> { "v1" };

	private static string OPEN_BRACKET = HttpUtility.UrlEncode("[").ToLower(CultureInfo.InvariantCulture);

	private static string CLOSE_BRACKET = HttpUtility.UrlEncode("]").ToLower(CultureInfo.InvariantCulture);

	private static XName xnError = "error";

	private static XName xnErrorsRoot = "errors";

	internal OdataRequestRouter()
	{
	}

	[OperationBehavior(Impersonation = ImpersonationOption.Allowed)]
	internal Stream ProcessAnyOdataRequest2(Stream inputStream)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		OperationContext current = OperationContext.Current;
		string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
		Message message = null;
		Message message2 = null;
		XmlDictionaryReader xmlDictionaryReader = null;
		Guid trackingGuid = GetTrackingGuid();
		string text = "ODATA_UNHANDLED_EXCEPTION_DURING_CREATING_ODATA_PLATFORMCONTEXT";
		CultureInfo language = CultureInfo.CurrentUICulture;
		SPMonitoredScope val = new SPMonitoredScope("Processing OData request with Url: " + absoluteUri + trackingGuid.ToString(string.Empty, CultureInfo.InvariantCulture), (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ULS.SendTraceTag(4847240u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Processing OData Request with Url {0}.", absoluteUri);
			try
			{
				IIdentity identity = Thread.CurrentPrincipal.Identity;
				using IPlatformContext platformContext = ContextFactory.CreatePlatformContextForIdentity(identity, absoluteUri);
				language = platformContext.LanguageCulture;
				string serviceUrl = "";
				string requestUrl = "";
				IODataContext iODataContext = null;
				OdataCustomHost odataCustomHost = null;
				OdataService odataService = null;
				EnsureProjectServerDataAccessPermission(platformContext);
				text = "ODATA_UNHANDLED_EXCEPTION_DURING_CREATING_ODATA_SERVICE";
				iODataContext = CreateODataContext(platformContext, absoluteUri, trackingGuid, out serviceUrl, out requestUrl);
				odataCustomHost = CreateODataCustomHost(current, iODataContext, serviceUrl, requestUrl, trackingGuid);
				odataService = ODataServiceFactory.GetServiceInstanceForRequestedLanguage(iODataContext);
				text = "ODATA_UNHANDLED_EXCEPTION_DURING_PROCESSING_ODATA_MESSAGE";
				message = GetODataResponseMessage(odataCustomHost, odataService, inputStream, trackingGuid);
				TransferHeaderValues(odataCustomHost, trackingGuid);
				xmlDictionaryReader = ((message2 != null) ? message2.GetReaderAtBodyContents() : message.GetReaderAtBodyContents());
				return new OdataStream(xmlDictionaryReader);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6070300u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Error in Processing OData Request with Url {0}. Error Message {1}. Exception {2}.", absoluteUri, text, ex);
				message2 = AbortWithFaultMessage(text, ex, language);
				xmlDictionaryReader = message2.GetReaderAtBodyContents();
				return new OdataStream(xmlDictionaryReader);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void EnsureProjectServerDataAccessPermission(IPlatformContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (!context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.AccessProjectDataService))
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		LicenseSecurity licenseSecurity = new LicenseSecurity();
		if (!licenseSecurity.CheckLicense(context, "OData"))
		{
			throw new UserUnlicensedException();
		}
	}

	private static IODataContext CreateODataContext(IPlatformContext context, string originalRequestFullUrl, Guid trackingGuid, out string serviceUrl, out string requestUrl)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(originalRequestFullUrl))
		{
			throw new ArgumentNullException("originalRequestFullUrl");
		}
		Uri uri = new Uri(originalRequestFullUrl);
		serviceUrl = GetServiceUrlWithLogging(uri, trackingGuid, out var version, out var requestLanguage);
		requestUrl = EnsureEndingSlashIfSvcRequested(uri.AbsoluteUri, serviceUrl);
		requestLanguage = requestLanguage ?? context.LanguageCulture.Name;
		version = (string.IsNullOrWhiteSpace(version) ? "v1" : version);
		ULS.SendTraceTag(4847241u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating ODATA context. TrackingUID={0}", trackingGuid);
		return ODataContext.GetInstance(context, version, requestLanguage);
	}

	private static OdataCustomHost CreateODataCustomHost(OperationContext currentContext, IODataContext context, string serviceUrl, string requestUrl, Guid trackingGuid)
	{
		if (currentContext == null)
		{
			throw new ArgumentNullException("currentContext");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(serviceUrl))
		{
			throw new ArgumentNullException("serviceUrl");
		}
		if (string.IsNullOrEmpty(requestUrl))
		{
			throw new ArgumentNullException("serviceUrl");
		}
		string requestMethodWithLogging = GetRequestMethodWithLogging(currentContext, trackingGuid);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("accept", WebOperationContext.Current.IncomingRequest.Headers["accept"]);
		Dictionary<string, string> requestHeaders = dictionary;
		ULS.SendTraceTag(4847242u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating ODATA custom host. TrackingUID={0}", trackingGuid);
		return OdataCustomHost.GetInstance(new Uri(serviceUrl), new Uri(requestUrl), requestHeaders, requestMethodWithLogging, context);
	}

	private Message GetODataResponseMessage(OdataCustomHost host, OdataService service, Stream inputStream, Guid trackingGuid)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (host == null)
		{
			throw new ArgumentNullException("host");
		}
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		ULS.SendTraceTag(4847243u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Processing ODATA request. TrackingUID={0}", trackingGuid);
		Message message;
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Processing OData request " + trackingGuid.ToString(string.Empty, CultureInfo.InvariantCulture));
			try
			{
				((DataService<object>)service).AttachHost((IDataServiceHost)(object)host);
				message = ((DataService<object>)service).ProcessRequestForMessage(inputStream);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (message.IsFault)
			{
				HandleFaultMessage(message);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4847244u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Monitorable, "Exception encountered while processing ODATA request. TrackingUID={0}, exception: {1}", trackingGuid, ex);
			throw;
		}
		ULS.SendTraceTag(4847245u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully processed ODATA response. TrackingUID={0}", trackingGuid);
		return message;
	}

	private void TransferHeaderValues(OdataCustomHost customHost, Guid trackingGuid)
	{
		if (customHost == null)
		{
			throw new ArgumentNullException("customHost");
		}
		OutgoingWebResponseContext outgoingResponse = WebOperationContext.Current.OutgoingResponse;
		ULS.SendTraceTag(4847246u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Transferring OData response message headers. TrackingUID={0}", trackingGuid);
		try
		{
			outgoingResponse.StatusCode = (HttpStatusCode)customHost.ResponseStatusCode;
			outgoingResponse.Headers[HttpResponseHeader.CacheControl] = customHost.ResponseCacheControl;
			outgoingResponse.Headers[HttpResponseHeader.Location] = customHost.ResponseLocation;
			outgoingResponse.Headers[HttpResponseHeader.ETag] = customHost.ResponseETag;
			outgoingResponse.Headers[HttpResponseHeader.ContentType] = customHost.ResponseContentType;
			outgoingResponse.Headers["ResponseVersion"] = customHost.ResponseVersion;
			if (string.IsNullOrWhiteSpace(outgoingResponse.Headers[HttpResponseHeader.ContentType]))
			{
				outgoingResponse.Headers[HttpResponseHeader.ContentType] = "application/atom+xml;charset=utf-8";
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4847247u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Exception encountered when tranferring headers from App Server response to the HTTP response of the router. TrackingUID={0}, exception: {1}", trackingGuid, ex);
			throw;
		}
	}

	private static Guid GetTrackingGuid()
	{
		return ULS.CorrelationGetVisibleID();
	}

	private static Message AbortWithFaultMessage(string messageResourceId, Exception ex, CultureInfo language)
	{
		WebOperationContext.Current.OutgoingResponse.Headers[HttpResponseHeader.ContentType] = "application/atom+xml;charset=utf-8";
		return OdataExceptionHandler.BuildFaultMessage(messageResourceId, language, ex);
	}

	private static string GetRequestMethodWithLogging(OperationContext operationContext, Guid trackingGuid)
	{
		ULS.SendTraceTag(903386u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Setting the HTTP method for. TrackingUID={0}", trackingGuid);
		if (!(operationContext.IncomingMessageProperties[HttpRequestMessageProperty.Name] is HttpRequestMessageProperty { Method: var method }))
		{
			ULS.SendTraceTag(903387u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Failed to retreive the HttpRequestMessageProperty from the OperationContext. TrackingUID={0}", trackingGuid);
			throw new InvalidOperationException("Could not retreive the request property");
		}
		ULS.SendTraceTag(903388u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully set the HTTP method ({0}). TrackingUID={1}", method, trackingGuid);
		return method;
	}

	private static string EnsureEndingSlash(string url)
	{
		if (!url.EndsWith("/"))
		{
			return url + "/";
		}
		return url;
	}

	internal static string EnsureEndingSlashIfSvcRequested(string url, string serviceUrl)
	{
		if (serviceUrl.Length <= url.Length)
		{
			return url;
		}
		return EnsureEndingSlash(url);
	}

	internal static string GetServiceUrlWithLogging(Uri originalRequestFullUri, Guid trackingGuid, out string version, out string requestLanguage)
	{
		int length = originalRequestFullUri.AbsoluteUri.IndexOf(originalRequestFullUri.AbsolutePath);
		string text = originalRequestFullUri.AbsoluteUri.Substring(0, length);
		string serviceUrlSegment = GetServiceUrlSegment(originalRequestFullUri.AbsolutePath, trackingGuid, out version, out requestLanguage);
		text += serviceUrlSegment;
		ULS.SendTraceTag(903389u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Full request url = {0}, Service request url = {1}. TrackingUID={2}", originalRequestFullUri.AbsoluteUri, text, trackingGuid);
		return EnsureEndingSlash(text);
	}

	private static string GetServiceUrlSegment(string originalRequestFullUri, Guid trackingGuid, out string version, out string requestLanguage)
	{
		requestLanguage = null;
		version = "";
		string text = "";
		int num = originalRequestFullUri.LastIndexOf("_vti_bin/client.svc/projectdata", StringComparison.OrdinalIgnoreCase);
		int num2 = originalRequestFullUri.LastIndexOf("_api/projectdata", StringComparison.OrdinalIgnoreCase);
		if (num == -1 && num2 == -1)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "The full request URL appears to be invalid (there is no _vti_bin/client.svc/projectdata or _api/projectdata in the path): {0}", new object[1] { originalRequestFullUri });
			ULS.SendTraceTag(905216u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "{0}. TrackingUID={1}", text2, trackingGuid);
			throw new ArgumentException(text2);
		}
		int num3 = ((num > num2) ? num : num2);
		string text3 = ((num > num2) ? "_vti_bin/client.svc/projectdata" : "_api/projectdata");
		string text4 = originalRequestFullUri.Substring(num3 + text3.Length);
		text = originalRequestFullUri.Substring(0, originalRequestFullUri.Length - text4.Length);
		string[] array = text4.Split('/');
		int num4 = 1;
		if (array.Length > num4 && TryParseSegmentForOptionValue(array[num4], out version) && versions.Contains(version.ToLower(CultureInfo.InvariantCulture)))
		{
			text = text + "/" + array[num4];
			num4++;
			ULS.SendTraceTag(905219u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Version requested:{0}. TrackingUID = {1}", version, trackingGuid);
		}
		if (array.Length > num4 && TryParseSegmentForOptionValue(array[num4], out var segmentValue))
		{
			try
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(segmentValue);
				requestLanguage = cultureInfo.Name;
				text = text + "/" + array[num4];
				ULS.SendTraceTag(905220u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Culture requested: {0}. TrackingUID = {1}", segmentValue, trackingGuid);
			}
			catch (CultureNotFoundException)
			{
				string text5 = string.Format(CultureInfo.InvariantCulture, "Invalid Version/Culture requested: {0}", new object[1] { segmentValue });
				ULS.SendTraceTag(1079048u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "{0}. TrackingUID={1}", text5, trackingGuid);
				throw new ArgumentException(text5);
			}
		}
		return text;
	}

	private static bool TryParseSegmentForOptionValue(string segment, out string segmentValue)
	{
		segmentValue = "";
		string text = segment.ToLower(CultureInfo.InvariantCulture);
		if (text.StartsWith(OPEN_BRACKET))
		{
			int num = text.IndexOf(CLOSE_BRACKET);
			if (num != -1)
			{
				segmentValue = segment.Substring(OPEN_BRACKET.Length, num - OPEN_BRACKET.Length);
				return true;
			}
		}
		return false;
	}

	private static void HandleFaultMessage(Message odataResponse)
	{
		int lastError;
		string faultCode;
		XElement faultInformation = MessageUtilities.GetFaultInformation(odataResponse, odataResponse.Version, isRoutedCall: false, out lastError, out faultCode);
		if (lastError == 20010)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		XElement xElement = ParseErrors(faultInformation);
		throw new FaultException(xElement.ToString());
	}

	private static XElement ParseErrors(XElement errorXml)
	{
		IEnumerable<XElement> content = errorXml.DescendantsAndSelf(xnError);
		return new XElement(xnErrorsRoot, content);
	}
}
