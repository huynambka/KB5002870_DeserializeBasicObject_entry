using System;
using System.Globalization;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.FormsServiceProxy;

[WebService(Namespace = "http://schemas.microsoft.com/office/infopath/2007/formsServicesProxy", Description = "Forms Service Proxy")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class Proxy : WebService
{
	private const string _responseTemplate = "<SOAP-ENV:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"><SOAP-ENV:Body><ForwardSoapRequestResponse xmlns=\"http://schemas.microsoft.com/office/infopath/2007/formsServicesProxy\"><ForwardSoapRequestResult></ForwardSoapRequestResult></ForwardSoapRequestResponse></SOAP-ENV:Body></SOAP-ENV:Envelope>";

	private const string _wssTemplate = "<wsse:Security xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\"><wsse:UsernameToken><wsse:Username>{0}</wsse:Username></wsse:UsernameToken></wsse:Security>";

	private const string _soapNamespaceUri = "http://schemas.xmlsoap.org/soap/envelope/";

	private const string _soap12NamespaceUri = "http://www.w3.org/2003/05/soap-envelope";

	[WebMethod]
	public XmlDocument ForwardSoapRequest(XmlDocument xmlContent, string version, string url, string adapterName)
	{
		using (new GlobalStorageSingleContext())
		{
			try
			{
				if (string.IsNullOrEmpty(url))
				{
					SendTrace("Empty url: {0}", url);
					throw CreateException();
				}
				if (string.IsNullOrEmpty(adapterName))
				{
					SendTrace("Empty adapterName: {0}", adapterName);
					throw CreateException();
				}
				if (HttpContext.Current == null)
				{
					SendTrace("No Http Context.");
					throw CreateException();
				}
				SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
				SPSite val = siteAndWebCache.EnsureRequestSite();
				SPWebApplication webApplication = val.WebApplication;
				if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
				{
					SendTrace("No web application");
					throw CreateException();
				}
				SolutionIdentity solutionIdentity = GetSolutionIdentity(val, url, version);
				SPServiceContext serviceContext = SPServiceContext.GetContext(val);
				if (solutionIdentity.Model != SolutionDeploymentModel.Admin && !FormsService.IsFormsServiceProxyForIWEnabled(webApplication, serviceContext, val.SiteSubscription))
				{
					SendTrace("Proxy not enabled for IW forms for web application");
					throw CreateException();
				}
				Solution solutionById = SolutionCache.GetSolutionById(val, solutionIdentity);
				if (solutionById == null)
				{
					SendTrace("Solution object not found on the server");
					throw CreateException();
				}
				Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter dataAdapter = FindWebServiceAdapterWithName(solutionById, adapterName);
				if (dataAdapter == null)
				{
					SendTrace("No web service adapter found with specified name: {0}", adapterName);
					throw CreateException();
				}
				return ExecuteRequest(xmlContent, dataAdapter);
			}
			catch (InfoPathException ex)
			{
				SendTrace("Proxy fails with Forms Service exception: {0}", ex.Message);
				throw CreateException();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

	private static WebException CreateException()
	{
		return new WebException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsServiceProxyGenericError), WebExceptionStatus.UnknownError);
	}

	private static WebException CreateException(InfoPathException exception)
	{
		if (exception.InnerException is WebException ex)
		{
			return new WebException(exception.Message, ex.Status);
		}
		return CreateException();
	}

	private static void SendTrace(string detail, params object[] data)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832018288u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Forms Services Proxy: " + detail, data);
		}
	}

	internal static XmlDocument HandleRequest(DataAdapterCredentials credentials, WebRequest webRequest, HttpContext context, SolutionDeploymentModel solutionDeploymentModel, string adapterName, bool isQuery)
	{
		XmlDocument xmlResponse = null;
		SPSite val = ((context != null) ? SPControl.GetContextSite(context) : SiteAndWebCache.Fetch().EnsureRequestSite());
		if (val == null)
		{
			SendTrace("No site collection.");
			throw CreateException();
		}
		SPWebApplication webApplication = val.WebApplication;
		if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
		{
			SendTrace("No web application");
			throw CreateException();
		}
		if (val != null && val.SiteSubscription != null && !SiteSubscriptionUtils.HasWebProxyConfigDelegated(val.SiteSubscription))
		{
			ThrowProxyCreateExeption("Proxy not enabled for tenant admin application");
		}
		else if (val.SiteSubscription == null && !FormsService.IsFormsServiceProxyEnabled(webApplication))
		{
			ThrowProxyCreateExeption("Proxy not enabled for web application");
		}
		SPServiceContext serviceContext = SPServiceContext.GetContext(val);
		if (solutionDeploymentModel != SolutionDeploymentModel.Admin && !FormsService.IsFormsServiceProxyForIWEnabled(webApplication, serviceContext, val.SiteSubscription))
		{
			SendTrace("Proxy not enabled for IW forms for web application");
			throw CreateException();
		}
		if (string.Compare(webRequest.Headers["SOAPAction"], "\"http://schemas.microsoft.com/office/infopath/2007/formsServicesProxy/ForwardSoapRequest\"", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SendTrace("Proxy calling itself or a proxy on another site");
			throw CreateException();
		}
		try
		{
			CredentialCache credentialCache = new CredentialCache();
			if (credentials != null)
			{
				credentialCache.Add(webRequest.RequestUri, credentials.CredentialType, Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.CreateNetwordCredential(credentials));
				webRequest.Credentials = credentialCache;
				xmlResponse = WebServiceHelper.GetResponseHelper(webRequest, adapterName, isQuery);
			}
			else
			{
				credentialCache.Add(webRequest.RequestUri, "NTLM", (NetworkCredential)CredentialCache.DefaultCredentials);
				webRequest.Credentials = credentialCache;
				SecurityContext.RunAsProcess(delegate
				{
					xmlResponse = WebServiceHelper.GetResponseHelper(webRequest, adapterName, isQuery);
				});
			}
			webRequest = null;
		}
		finally
		{
			if (webRequest != null)
			{
				webRequest.Abort();
				webRequest = null;
			}
		}
		return xmlResponse;
	}

	private static void ThrowProxyCreateExeption(string traceString)
	{
		SendTrace(traceString);
		throw CreateException();
	}

	internal static void InsertWSSecurityHeader(XmlDocument xmlRequest, string userName)
	{
		XPathNavigator xPathNavigator = xmlRequest.CreateNavigator().SelectSingleNode("/*[namespace-uri(.)='http://schemas.xmlsoap.org/soap/envelope/' and local-name(.)='Envelope']");
		if (xPathNavigator == null)
		{
			xPathNavigator = xmlRequest.CreateNavigator().SelectSingleNode("/*[namespace-uri(.)='http://www.w3.org/2003/05/soap-envelope' and local-name(.)='Envelope']");
			if (xPathNavigator == null)
			{
				SendTrace("Soap Envelope not found.");
				throw CreateException();
			}
		}
		string namespaceURI = xPathNavigator.NamespaceURI;
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("*[namespace-uri(.)='" + namespaceURI + "' and local-name(.)='Header']");
		if (xPathNavigator2 == null)
		{
			string prefix = xPathNavigator.Prefix;
			string text = (string.IsNullOrEmpty(prefix) ? "" : ":");
			string newChild = "<" + prefix + text + "Header xmlns" + text + prefix + "=\"" + namespaceURI + "\"/>";
			xPathNavigator.PrependChild(newChild);
			xPathNavigator2 = xPathNavigator.Clone();
			xPathNavigator2.MoveToFirstChild();
		}
		string newChild2 = string.Format(CultureInfo.InvariantCulture, "<wsse:Security xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\"><wsse:UsernameToken><wsse:Username>{0}</wsse:Username></wsse:UsernameToken></wsse:Security>", new object[1] { userName });
		xPathNavigator2.AppendChild(newChild2);
	}

	private static SolutionIdentity GetSolutionIdentity(SPSite spSite, string url, string version)
	{
		SolutionIdentity solutionIdentity = null;
		SolutionMetaInformation solutionMetaInformation = null;
		string absoluteSolutionLocation = null;
		InfoPathException error = null;
		if (!string.IsNullOrEmpty(url))
		{
			FormInvocation formInvocation = new FormInvocation();
			bool isClientOnlyCrossServer = false;
			formInvocation.TryCreateSolutionMetaInformationByUrl(spSite, url, out solutionMetaInformation, out absoluteSolutionLocation, out error, out isClientOnlyCrossServer);
			if (isClientOnlyCrossServer)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
			}
		}
		if (solutionMetaInformation == null)
		{
			SendTrace("Solution at version: '{0}', and url: '{1}' not found.", version, url);
			throw CreateException();
		}
		solutionIdentity = solutionMetaInformation.SolutionId;
		if (solutionIdentity.Model == SolutionDeploymentModel.Admin)
		{
			if (string.IsNullOrEmpty(version))
			{
				SendTrace("version: '{0}' is needed for Admin solutions", version);
				throw CreateException();
			}
			if (solutionIdentity.Version != version)
			{
				FormsService formsService = FormsService.TryGetLocal();
				if ((SPPersistedObject)(object)formsService == (SPPersistedObject)null)
				{
					SendTrace("Forms Service not found.");
					throw CreateException();
				}
				FormTemplate template = formsService.FormTemplates.Item(solutionIdentity.Id);
				solutionIdentity = SolutionIdentity.CreateAdminDeployed(template, version);
			}
		}
		return solutionIdentity;
	}

	private static Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter FindWebServiceAdapterWithName(Solution solution, string adapterName)
	{
		Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter result = null;
		if (solution.DataAdapters != null)
		{
			foreach (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter dataAdapter in solution.DataAdapters)
			{
				if (dataAdapter.Name == adapterName && (dataAdapter is Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceQuery || dataAdapter is Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceSubmit))
				{
					result = dataAdapter;
					break;
				}
			}
		}
		return result;
	}

	private static XmlDocument ExecuteRequest(XmlDocument xmlContent, Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter wsDataAdapter)
	{
		string parameter = null;
		string parameter2 = null;
		string parameter3 = null;
		bool flag = wsDataAdapter.Kind == DataAdapterKind.Query;
		string name = wsDataAdapter.Name;
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter dataAdapter;
		string xPath;
		string xPath2;
		string xPath3;
		if (flag)
		{
			dataAdapter = new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterWebServiceQuery((Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceQuery)wsDataAdapter, null);
			xPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:SoapAction";
			xPath2 = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ServiceUrl";
			xPath3 = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ServiceUrl/@UseFormsServiceProxy";
		}
		else
		{
			dataAdapter = new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterWebServiceSubmit((Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceSubmit)wsDataAdapter, null);
			xPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:SoapAction";
			xPath2 = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl";
			xPath3 = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl/@UseFormsServiceProxy";
		}
		if (!dataAdapter.EnsureUdcInfo(wsDataAdapter, "WebService", ref parameter, xPath, ref parameter2, xPath2, ref parameter3, xPath3, optionalParameter3: true, followAltDataSource: false))
		{
			SendTrace("Specified WS adapter: '{0}' in solution does not use DCL.", name);
			throw CreateException();
		}
		if (!string.Equals(parameter3, bool.TrueString, StringComparison.OrdinalIgnoreCase))
		{
			SendTrace("Specified UDC file in WS adapter: '{0}' does not use proxy.", name);
			throw CreateException();
		}
		Uri soapAction;
		Uri serviceUrl;
		try
		{
			soapAction = new Uri(parameter, UriKind.RelativeOrAbsolute);
			serviceUrl = new Uri(parameter2);
		}
		catch (UriFormatException)
		{
			SendTrace("Specified UDC file in WS adapter: '{0}' contains invalid soapAction: '{1}' or serviceUrl: '{2}'.", name, parameter, parameter2);
			throw CreateException();
		}
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		XmlDocument xmlDocument2 = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		using DataAdapterCredentials credentials = dataAdapter.GetUdcCredentials();
		try
		{
			WebServiceHelper.ExecWebRequestSync(xmlContent.CreateNavigator(), null, xmlDocument.CreateNavigator(), resultUseDataset: false, xmlDocument2.CreateNavigator(), serviceUrl, soapAction, 0L, wsDataAdapter, null, credentials, useDcl: true, useProxy: true, useSelf: false);
			return xmlDocument;
		}
		catch (DataAdapterException ex2)
		{
			SendTrace("Web request fails for serviceUrl: '{0}' and soapAction: '{1}' with detail: '{2}'", parameter, parameter2, ex2.Message);
			throw CreateException(ex2);
		}
	}
}
