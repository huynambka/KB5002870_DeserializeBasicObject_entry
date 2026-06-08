using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.FormsServiceProxy;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal static class WebServiceHelper
{
	internal class ExecWebRequestExceptionState
	{
		private DataAdapter _adapter;

		internal XPathNavigator InputSubDOM;

		internal bool[] InputUseDataset;

		internal XPathNavigator ResultsSubDOM;

		internal bool ResultUseDataset;

		internal XPathNavigator ErrorsSubDOM;

		internal Uri ServiceUrl;

		internal Uri SoapAction;

		internal long TimeOutMillisec;

		internal XmlDocument SoapErrorsDoc;

		internal XmlDocument SoapResults;

		internal bool ExternalWebServiceFailure;

		internal Stopwatch Timer;

		internal DataAdapterCredentials Credentials;

		internal DataAdapter Adapter => _adapter;

		internal string Name => _adapter.Name;

		internal bool IsQuery => _adapter.Kind == DataAdapterKind.Query;

		internal Solution Solution => _adapter.Solution;

		internal ExecWebRequestExceptionState(DataAdapter adapter, XPathNavigator inputSubDOM, bool[] inputUseDataset, XPathNavigator resultsSubDOM, bool resultUseDataset, XPathNavigator errorsSubDOM, Uri serviceUrl, Uri soapAction, long timeOutMillisec, DataAdapterCredentials credentials)
		{
			InputSubDOM = inputSubDOM;
			InputUseDataset = inputUseDataset;
			ResultsSubDOM = resultsSubDOM;
			ResultUseDataset = resultUseDataset;
			ErrorsSubDOM = errorsSubDOM;
			ServiceUrl = serviceUrl;
			SoapAction = soapAction;
			TimeOutMillisec = timeOutMillisec;
			Credentials = credentials;
			_adapter = adapter;
		}
	}

	[Serializable]
	internal struct WebRequestParams
	{
		internal Uri ServiceUrl;

		internal Uri SoapAction;

		internal string SoapActionOriginalString;

		internal long TimeOutMillisec;

		internal string Name;

		internal bool UseProxy;

		internal bool IsQuery;

		internal WebRequestParams(Uri serviceUrl, Uri soapAction, long timeout, string name, bool useProxy, bool isQuery)
		{
			ServiceUrl = serviceUrl;
			SoapAction = soapAction;
			if (soapAction != null)
			{
				SoapActionOriginalString = soapAction.OriginalString;
			}
			else
			{
				SoapActionOriginalString = string.Empty;
			}
			TimeOutMillisec = timeout;
			Name = name;
			UseProxy = useProxy;
			IsQuery = isQuery;
		}
	}

	private const string SoapTemplateXml = "<SOAP-ENV:Envelope xmlns:SOAPSDK1=\"http://www.w3.org/2001/XMLSchema\" xmlns:SOAPSDK2=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:SOAPSDK3=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"><SOAP-ENV:Body/></SOAP-ENV:Envelope>";

	private const string SoapBodyXPath = "/SOAP-ENV:Envelope/SOAP-ENV:Body";

	internal static readonly XmlNamespaceManager DfsNamespaceManager = CreateNamespaceManager("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");

	private static readonly XmlNamespaceManager SoapNamespaceManager = CreateNamespaceManager("SOAP-ENV", "http://schemas.xmlsoap.org/soap/envelope/");

	private static readonly XmlNamespaceManager DataSetNamespaceManager = CreateNamespaceManager("msdata", "urn:schemas-microsoft-com:xml-msdata", "diffgr", "urn:schemas-microsoft-com:xml-diffgram-v1");

	private static XmlDocument GetNewEmptySoapDocument()
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.PreserveWhitespace = true;
		safeXmlDocument.SafeLoadXml("<SOAP-ENV:Envelope xmlns:SOAPSDK1=\"http://www.w3.org/2001/XMLSchema\" xmlns:SOAPSDK2=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:SOAPSDK3=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"><SOAP-ENV:Body/></SOAP-ENV:Envelope>");
		return safeXmlDocument;
	}

	internal static string FixSoapAction(string soapAction)
	{
		StringBuilder stringBuilder = new StringBuilder(soapAction.Length + 2);
		stringBuilder.Append('"');
		foreach (char c in soapAction)
		{
			if (c == '"')
			{
				stringBuilder.Append("\"\"");
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	internal static WebRequest CreateSoapRequestSync(string soapRequest, Uri serviceUrl, Uri soapAction, long timeOutMillisec, DataAdapterCredentials credentials)
	{
		return CreateSoapRequestSyncInternal(null, soapRequest, serviceUrl, soapAction.OriginalString, timeOutMillisec, credentials);
	}

	internal static WebRequest CreateSoapRequestSync(XmlDocument soapRequest, Uri serviceUrl, Uri soapAction, long timeOutMillisec, DataAdapterCredentials credentials)
	{
		return CreateSoapRequestSyncInternal(soapRequest, null, serviceUrl, soapAction.OriginalString, timeOutMillisec, credentials);
	}

	internal static WebRequest CreateSoapRequestSync(XmlDocument soapRequest, Uri serviceUrl, string soapActionOriginalString, long timeOutMillisec, DataAdapterCredentials credentials)
	{
		return CreateSoapRequestSyncInternal(soapRequest, null, serviceUrl, soapActionOriginalString, timeOutMillisec, credentials);
	}

	private static WebRequest SetupSoapRequest(Uri serviceUrl, string soapActionOriginalString, long timeOutMillisec, DataAdapterCredentials credentials)
	{
		WebRequest webRequest = DataAdapter.CreateWebRequestHelper(serviceUrl);
		webRequest.Method = "POST";
		webRequest.ContentType = "text/xml; charset=\"UTF-8\"";
		webRequest.Headers["SOAPAction"] = FixSoapAction(soapActionOriginalString);
		webRequest.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] = "f";
		webRequest.Timeout = (int)((timeOutMillisec > int.MaxValue) ? int.MaxValue : timeOutMillisec);
		webRequest.CachePolicy = new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);
		CredentialCache credentialCache = null;
		credentialCache = DataAdapter.CreateCredentialCache(serviceUrl, credentials);
		webRequest.Credentials = credentialCache;
		return webRequest;
	}

	private static WebRequest CreateSoapRequestSyncInternal(XmlDocument soapRequestXml, string soapRequestString, Uri serviceUrl, string soapActionOriginalString, long timeOutMillisec, DataAdapterCredentials credentials)
	{
		WebRequest webRequest = SetupSoapRequest(serviceUrl, soapActionOriginalString, timeOutMillisec, credentials);
		ULS.SendTraceTag(1831952951u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  Writing request stream");
		using (Stream stream = webRequest.GetRequestStream())
		{
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			CheckForRequestCookieAuthentication(httpWebRequest);
			if (httpWebRequest != null && httpWebRequest.HaveResponse)
			{
				httpWebRequest.GetResponse();
			}
			StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			try
			{
				if (soapRequestXml != null)
				{
					soapRequestXml.Save(streamWriter);
				}
				else
				{
					streamWriter.Write(soapRequestString);
				}
			}
			finally
			{
				streamWriter.Close();
			}
		}
		return webRequest;
	}

	internal static void WriteWebRequestStreamSync(WebRequest request, XmlDocument soapRequestXml, string soapRequestString)
	{
		using Stream stream = request.GetRequestStream();
		HttpWebRequest httpWebRequest = request as HttpWebRequest;
		CheckForRequestCookieAuthentication(httpWebRequest);
		if (httpWebRequest != null && httpWebRequest.HaveResponse)
		{
			httpWebRequest.GetResponse();
		}
		StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		try
		{
			if (soapRequestXml != null)
			{
				soapRequestXml.Save(streamWriter);
			}
			else
			{
				streamWriter.Write(soapRequestString);
			}
		}
		finally
		{
			streamWriter.Close();
		}
	}

	private static XPathNavigator CopyToSoapRequestBody(XPathNavigator sourceSubDOM, XmlDocument soapRequest)
	{
		return CopyToSoapRequestBody(sourceSubDOM, soapRequest, useSelf: false);
	}

	private static XPathNavigator CopyToSoapRequestBody(XPathNavigator sourceSubDOM, XmlDocument soapRequest, bool useSelf)
	{
		XPathNavigator xPathNavigator = soapRequest.CreateNavigator();
		XPathNavigator other = xPathNavigator.SelectSingleNode("/SOAP-ENV:Envelope/SOAP-ENV:Body", SoapNamespaceManager);
		XPathNavigator xPathNavigator2 = soapRequest.CreateNavigator();
		xPathNavigator2.MoveTo(other);
		XPathNodeIterator xPathNodeIterator = ((!useSelf) ? sourceSubDOM.SelectChildren(System.Xml.XPath.XPathNodeType.All) : sourceSubDOM.Select("."));
		XmlWriter xmlWriter = xPathNavigator2.AppendChild();
		while (xPathNodeIterator.MoveNext())
		{
			GenericUtils.WriteNode(xmlWriter, xPathNodeIterator.Current);
		}
		xmlWriter.Close();
		xPathNavigator2.MoveToFirstChild();
		return xPathNavigator2;
	}

	private static void ReplaceFromSoapResponseBody(XmlDocument soapResponse, XPathNavigator targetSubDOM, Document document)
	{
		XPathNavigator parentOfNewChildren = null;
		if (soapResponse != null)
		{
			parentOfNewChildren = soapResponse.CreateNavigator().SelectSingleNode("/SOAP-ENV:Envelope/SOAP-ENV:Body", SoapNamespaceManager);
		}
		ReplaceChildren(parentOfNewChildren, targetSubDOM, document);
	}

	internal static void ReplaceChildren(XPathNavigator parentOfNewChildren, XPathNavigator targetSubDOM, Document document)
	{
		XPathNavigator xPathNavigator = null;
		bool flag = targetSubDOM.NodeType == System.Xml.XPath.XPathNodeType.Root;
		InfoPathXmlDocument infoPathXmlDocument = new InfoPathXmlDocument();
		xPathNavigator = infoPathXmlDocument.CreateNavigator();
		if (!flag)
		{
			xPathNavigator.AppendChildElement(targetSubDOM.Prefix, targetSubDOM.LocalName, targetSubDOM.NamespaceURI, null);
			xPathNavigator.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
		}
		if (parentOfNewChildren != null && parentOfNewChildren.HasChildren)
		{
			PartFragmentHelper.CopyChildNodes(parentOfNewChildren, xPathNavigator);
		}
		using (document.BlockOnInitCalculations())
		{
			if (!flag)
			{
				targetSubDOM.ReplaceSelf(xPathNavigator.ReadSubtree());
				return;
			}
			XPathNavigator xPathNavigator2 = targetSubDOM.CreateNavigator();
			if (xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element))
			{
				if (xPathNavigator.MoveToChild(System.Xml.XPath.XPathNodeType.Element))
				{
					xPathNavigator2.ReplaceSelf(xPathNavigator.ReadSubtree());
				}
				else
				{
					xPathNavigator2.DeleteSelf();
				}
			}
			else if (xPathNavigator.Clone().MoveToChild(System.Xml.XPath.XPathNodeType.Element))
			{
				targetSubDOM.AppendChild(xPathNavigator.ReadSubtree());
			}
		}
	}

	internal static void MakeXmlNodeEmpty(XPathNavigator elementToEmpty)
	{
		XPathNavigator xPathNavigator = elementToEmpty.CreateNavigator();
		while (xPathNavigator.MoveToFirstChild())
		{
			xPathNavigator.DeleteSelf();
			xPathNavigator.MoveTo(elementToEmpty);
		}
	}

	internal static void ExecWebRequestSync(XPathNavigator inputSubDOM, bool[] inputUseDataset, XPathNavigator resultsSubDOM, bool resultUseDataset, XPathNavigator errorsSubDOM, Uri serviceUrl, Uri soapAction, long timeOutMillisec, DataAdapter adapter, Document document, DataAdapterCredentials credentials, bool useDcl, bool useProxy, bool useSelf)
	{
		Solution solution = adapter.Solution;
		WebRequest webRequest = null;
		ULS.SendTraceTag(1831952952u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request: Begins url={0} action={1}", serviceUrl.ToString(), soapAction.ToString());
		try
		{
			XmlDocument xmlDocument = null;
			Stopwatch stopwatch = null;
			if (timeOutMillisec <= 0)
			{
				timeOutMillisec = DatabaseHelper.GetAdminOMTimeout();
			}
			else if (timeOutMillisec > DatabaseHelper.GetAdminOMMaxTimeout())
			{
				timeOutMillisec = DatabaseHelper.GetAdminOMMaxTimeout();
			}
			ExecWebRequestExceptionState execWebRequestExceptionState = new ExecWebRequestExceptionState(adapter, inputSubDOM, inputUseDataset, resultsSubDOM, resultUseDataset, errorsSubDOM, serviceUrl, soapAction, timeOutMillisec, credentials);
			serviceUrl = DataAdapterUtil.GetDomainSafeUri(adapter, document, serviceUrl, useDcl);
			adapter.CheckUdcDataRequireSsl(serviceUrl, credentials);
			xmlDocument = PrepareSoapRequest(adapter, inputSubDOM, inputUseDataset, useSelf);
			ULS.SendTraceTag(1831952953u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  Preparing WebRequest");
			byte[] exceptionResponseData = null;
			try
			{
				SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
				if (IsWebServiceRequestInternal(site, serviceUrl))
				{
					try
					{
						execWebRequestExceptionState.SoapResults = HandleInternalWebService(site, serviceUrl, GetSoapMethodName(soapAction), inputSubDOM);
					}
					catch (Exception innerException)
					{
						throw new WebException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericExecuteFailure), innerException);
					}
				}
				if (execWebRequestExceptionState.SoapResults != null)
				{
					ULS.SendTraceTag(6051671u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web service call to '{0}' was handled internally.", serviceUrl);
				}
				else if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
				{
					ULS.SendTraceTag(6051672u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web service call to '{0}' will be made using SOAP.", serviceUrl);
					if (useProxy)
					{
						Proxy.InsertWSSecurityHeader(xmlDocument, ((SPPrincipal)UserHost.GetCurrentUser()).Name);
					}
					if (!ProxyExecutorHelper.InvokeWebServiceHelper(new DataAdapterInformation(adapter.Name, adapter.Kind, (adapter.Kind == DataAdapterKind.Submit) ? Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType.WebServiceSubmit : Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType.WebServiceQuery), credentials, xmlDocument, new WebRequestParams(serviceUrl, soapAction, timeOutMillisec, adapter.Name, useProxy, adapter.Kind == DataAdapterKind.Query), out var responseStream, out var proxyException, out exceptionResponseData))
					{
						Exception ex = ((proxyException.InnerException != null) ? proxyException.InnerException : proxyException);
						if (ex is WebException)
						{
							throw ex;
						}
						throw new WebException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericExecuteFailure), ex);
					}
					DataAdapter.LogSsoAttempted(credentials);
					XmlDocument xmlDocument2 = null;
					using (Stream input = new DataAdapterCheckSizeStream(responseStream, adapter.Name, adapter.Kind == DataAdapterKind.Query, execWebRequestExceptionState))
					{
						xmlDocument2 = new InfoPathXmlDocument();
						xmlDocument2.XmlResolver = null;
						try
						{
							XmlReaderSettings settings = SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput);
							xmlDocument2.Load(XmlReader.Create(input, settings));
						}
						catch (XmlException exception)
						{
							if (execWebRequestExceptionState == null)
							{
								throw;
							}
							HandleXmlException(exception, execWebRequestExceptionState);
						}
					}
					execWebRequestExceptionState.SoapResults = xmlDocument2;
				}
				else
				{
					if (useProxy)
					{
						Proxy.InsertWSSecurityHeader(xmlDocument, HttpContext.Current.User.Identity.Name);
					}
					stopwatch = Stopwatch.StartNew();
					webRequest = CreateSoapRequestSync(xmlDocument, serviceUrl, soapAction, timeOutMillisec, credentials);
					ULS.SendTraceTag(1831952993u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  Getting response");
					if (useProxy)
					{
						execWebRequestExceptionState.SoapResults = Proxy.HandleRequest(credentials, webRequest, HttpContext.Current, solution.Information.SolutionId.Model, adapter.Name, adapter.Kind == DataAdapterKind.Query);
					}
					else
					{
						execWebRequestExceptionState.SoapResults = GetResponseHelper(webRequest, credentials, stopwatch, execWebRequestExceptionState, adapter.Name, adapter.Kind == DataAdapterKind.Query);
					}
				}
				webRequest = null;
			}
			catch (WebException ex2)
			{
				if (ex2.Status == WebExceptionStatus.Timeout)
				{
					HandleExecWebRequestException(document, ex2, execWebRequestExceptionState, exceptionResponseData, InfoPathResourceManager.Ids.DataAdapterWebServiceGenericQuery);
				}
				else if (ex2.Status == WebExceptionStatus.TrustFailure || ex2.Status == WebExceptionStatus.SecureChannelFailure)
				{
					HandleExecWebRequestException(document, ex2, execWebRequestExceptionState, exceptionResponseData, InfoPathResourceManager.Ids.DataConnectionWebServiceAccessDenied);
				}
				else
				{
					HandleExecWebRequestException(document, ex2, execWebRequestExceptionState, exceptionResponseData, InfoPathResourceManager.Ids.DataConnectionWebServiceGenericError);
				}
				webRequest = null;
			}
			finally
			{
				if (webRequest != null)
				{
					DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
					webRequest.Abort();
					webRequest = null;
				}
				CopyResultsToDoms(execWebRequestExceptionState.Adapter, resultsSubDOM, resultUseDataset, errorsSubDOM, execWebRequestExceptionState.SoapResults, execWebRequestExceptionState.SoapErrorsDoc, execWebRequestExceptionState.ExternalWebServiceFailure, document);
			}
		}
		finally
		{
			ULS.SendTraceTag(1831952994u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request: Ends url={0} action={1}", serviceUrl.ToString(), soapAction.ToString());
		}
	}

	private static string GetSoapMethodName(Uri soapAction)
	{
		int num = soapAction.OriginalString.LastIndexOf('/');
		if (num >= 0)
		{
			return soapAction.OriginalString.Substring(num + 1);
		}
		return soapAction.OriginalString;
	}

	private static bool IsWebServiceRequestInternal(SPSite site, Uri destination)
	{
		try
		{
			return SiteAndWebCache.VerifyCrossSiteCollection(site, destination);
		}
		catch
		{
			return false;
		}
	}

	private static XmlDocument HandleInternalWebService(SPSite site, Uri destination, string name, XPathNavigator inputSubDOM)
	{
		XmlDocument result = null;
		WebServiceRedirectionBase webServiceRedirectionBase = null;
		ULS.SendTraceTag(6051674u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Will attempt internal routing of web service call to '{0}'. Web service name is '{1}'.", destination, name);
		switch (name)
		{
		case "GetUserProfileByName":
			if (UserProfileWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051675u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetUserProfileByNameWebServiceRedirection(inputSubDOM);
			}
			break;
		case "GetUserPropertyByAccountName":
			if (UserProfileWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051676u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetUserPropertyByAccountNameWebServiceRedirection(inputSubDOM);
			}
			break;
		case "CheckInFile":
			if (ListsWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051677u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new CheckInFileWebServiceRedirection(site, inputSubDOM);
			}
			break;
		case "CheckOutFile":
			if (ListsWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051678u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new CheckOutFileWebServiceRedirection(site, inputSubDOM);
			}
			break;
		case "GetUserCollectionFromGroup":
			if (UserGroupWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051679u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetUserCollectionFromGroupWebServiceRedirection(inputSubDOM);
			}
			break;
		case "GetUserCollectionFromSite":
			if (UserGroupWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051680u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetUserCollectionFromSiteWebServiceRedirection();
			}
			break;
		case "GetGroupCollectionFromWeb":
			if (UserGroupWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051681u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetGroupCollectionFromWebWebServiceRedirection();
			}
			break;
		case "GetCommonManager":
			if (UserProfileWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051682u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetCommonManagerWebServiceRedirection(inputSubDOM);
			}
			break;
		case "GetUserMemberships":
			if (UserProfileWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051683u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetUserMembershipsWebServiceRedirection(inputSubDOM);
			}
			break;
		case "GetCommonMemberships":
			if (UserProfileWebServiceRedirectionBase.ValidateRequestType(destination))
			{
				ULS.SendTraceTag(6051712u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Using redirection for {0}.", name);
				webServiceRedirectionBase = new GetCommonMembershipsWebServiceRedirection(inputSubDOM);
			}
			break;
		}
		if (webServiceRedirectionBase != null)
		{
			ULS.SendTraceTag(6051713u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Redirection for web service call to {0} found. Executing.", name);
			result = webServiceRedirectionBase.Execute();
			ULS.SendTraceTag(6051714u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Redirection execution completed.");
		}
		return result;
	}

	private static void CopyResultsToDoms(DataAdapter adapter, XPathNavigator resultsSubDOM, bool resultUseDataset, XPathNavigator errorsSubDOM, XmlDocument soapResults, XmlDocument soapErrorsDoc, bool externalWebServiceFailure, Document document)
	{
		ULS.SendTraceTag(1831952995u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  Copying response to DOMs");
		if (!externalWebServiceFailure && resultsSubDOM != null)
		{
			try
			{
				if (resultUseDataset)
				{
					HandleQueryDataSetResult(adapter, soapResults, resultsSubDOM, document);
				}
				else
				{
					ReplaceFromSoapResponseBody(soapResults, resultsSubDOM, document);
				}
			}
			catch (ArgumentException ex)
			{
				DataAdapterException ex2 = new DataAdapterException(adapter, DataAdapterExceptionType.Internal, ex, InfoPathResourceManager.Ids.DataAdapterWebServiceInvalidResponseError, ex.Message);
				throw ex2;
			}
		}
		if (errorsSubDOM != null)
		{
			ReplaceFromSoapResponseBody(soapErrorsDoc, errorsSubDOM, document);
		}
	}

	private static XmlDocument PrepareSoapRequest(DataAdapter adapter, XPathNavigator inputSubDOM, bool[] inputUseDataset, bool useSelf)
	{
		XmlDocument newEmptySoapDocument = GetNewEmptySoapDocument();
		ULS.SendTraceTag(1831952997u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  Preparing SOAP message");
		bool flag = false;
		if (inputUseDataset != null)
		{
			for (int i = 0; i < inputUseDataset.Length; i++)
			{
				if (inputUseDataset[i])
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			HandleSubmitDataSetInput(adapter, inputSubDOM, inputUseDataset, newEmptySoapDocument);
		}
		else
		{
			CopyToSoapRequestBody(inputSubDOM, newEmptySoapDocument, useSelf);
		}
		return newEmptySoapDocument;
	}

	private static void HandleExecWebRequestException(Document document, Exception exception, ExecWebRequestExceptionState state, byte[] exceptionResponse, InfoPathResourceManager.Ids errorId)
	{
		ULS.SendExceptionTag(6051715u, ULSCat.msoulscat_formservices_runtime_dataconnections, exception);
		if (exception is WebException ex)
		{
			ULSEvent uLSEvent = null;
			ULS.SendTraceTag(1831952998u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  WebException Caught");
			state.ExternalWebServiceFailure = true;
			Stream stream = null;
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				if (exceptionResponse != null)
				{
					stream = new MemoryStream(exceptionResponse);
				}
			}
			else if (ex.Response != null)
			{
				stream = ex.Response.GetResponseStream();
			}
			if (stream != null)
			{
				try
				{
					state.SoapErrorsDoc = new InfoPathXmlDocument();
					state.SoapErrorsDoc.XmlResolver = null;
					XmlTextReader xmlTextReader = new XmlTextReader(stream);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					state.SoapErrorsDoc.Load(xmlTextReader);
				}
				catch (XmlException)
				{
					state.SoapErrorsDoc = new InfoPathXmlDocument();
				}
				finally
				{
					stream.Dispose();
				}
			}
			string text = exception.Message;
			if (state.SoapErrorsDoc != null)
			{
				XPathNavigator xPathNavigator = state.SoapErrorsDoc.CreateNavigator().SelectSingleNode("//faultstring");
				if (xPathNavigator != null)
				{
					text = text + "\r\n" + xPathNavigator.Value;
					XPathNavigator xPathNavigator2 = state.SoapErrorsDoc.CreateNavigator().SelectSingleNode("//detail");
					if (xPathNavigator2 != null)
					{
						string value = xPathNavigator2.Value;
						if (!string.IsNullOrEmpty(value))
						{
							text = text + "\r\n" + value;
						}
					}
				}
			}
			uLSEvent = GetEventType(ex, state);
			CopyResultsToDoms(state.Adapter, state.ResultsSubDOM, state.ResultUseDataset, state.ErrorsSubDOM, state.SoapResults, state.SoapErrorsDoc, state.ExternalWebServiceFailure, document);
			DataAdapterException ex3 = null;
			if (uLSEvent != null)
			{
				ex3 = new DataAdapterException(state.Adapter, DataAdapterExceptionType.Internal, exception, text, uLSEvent);
			}
			else
			{
				ex3 = new DataAdapterException(state.Adapter, DataAdapterExceptionType.Internal, exception, text);
				if (!state.IsQuery)
				{
					ex3.Type = DataAdapterExceptionType.UseSubmitErrorMessage;
				}
			}
			ex3.SafeUserMessage = InfoPathResourceManager.GetString(errorId);
			throw ex3;
		}
		throw exception;
	}

	private static ULSEvent GetEventType(WebException webException, ExecWebRequestExceptionState state)
	{
		WebExceptionStatus status = webException.Status;
		if (status == WebExceptionStatus.Timeout)
		{
			return ULSEvent.eventIpfsDataConnectionTimeout;
		}
		if (state.IsQuery)
		{
			return ULSEvent.eventIpfsDataAdapterQueryFailure;
		}
		return ULSEvent.eventIpfsDataAdapterSubmitFailure;
	}

	private static void HandleXmlException(XmlException exception, ExecWebRequestExceptionState state)
	{
		ULSEvent uLSEvent = null;
		ULS.SendTraceTag(1831952999u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  XmlException Caught during response parsing");
		state.ExternalWebServiceFailure = true;
		string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterInvalidWebResponse);
		uLSEvent = ((!state.IsQuery) ? ((ULSEvent)ULSEvent.eventIpfsDataAdapterSubmitFailure) : ((ULSEvent)ULSEvent.eventIpfsDataAdapterQueryFailure));
		if (uLSEvent != null)
		{
			throw new DataAdapterException(state.Adapter, DataAdapterExceptionType.Internal, exception, message, uLSEvent);
		}
		DataAdapterException ex = new DataAdapterException(state.Adapter, DataAdapterExceptionType.Internal, exception, message);
		if (!state.IsQuery)
		{
			ex.Type = DataAdapterExceptionType.UseSubmitErrorMessage;
		}
		throw ex;
	}

	internal static void ParseServerConfig(XPathNavigator serverConfigNode, string nameToLookFor, XmlNamespaceManager solutionNamespaceManager, Solution solution, out string serviceUrl, out string replaceUrl)
	{
		serviceUrl = null;
		replaceUrl = null;
		if (serverConfigNode == null)
		{
			return;
		}
		XPathNavigator xPathNavigator = serverConfigNode.CreateNavigator().SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "*[local-name(.) = 'webServiceAdapterExtension'][@ref={0}]", new object[1] { XPathPrintVisitor.EscapeQuotesForXPath(nameToLookFor) }), solutionNamespaceManager);
		if (xPathNavigator == null)
		{
			return;
		}
		if (string.Compare(xPathNavigator.GetAttribute("trackDataSetChanges", string.Empty), "yes", StringComparison.OrdinalIgnoreCase) == 0)
		{
			solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorUseDataSetNotSupported, ConverterLogLocation.Manifest(xPathNavigator));
		}
		serviceUrl = xPathNavigator.GetAttribute("serviceUrl", string.Empty);
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("xsf2:relativeQuery", solutionNamespaceManager);
		if (xPathNavigator2 == null)
		{
			return;
		}
		bool flag = false;
		replaceUrl = xPathNavigator2.GetAttribute("replace", string.Empty);
		try
		{
			Uri uri = new Uri(replaceUrl, UriKind.Absolute);
			if (uri.IsAbsoluteUri && !uri.IsUnc && !uri.IsFile)
			{
				flag = true;
			}
		}
		catch (UriFormatException)
		{
		}
		if (!flag)
		{
			solution.ConverterLog.Add(ConverterLogId.RelativeQueryReplaceUriMustBeAbsolute, ConverterLogLocation.Manifest(xPathNavigator2));
		}
	}

	internal static Uri ConstructRelativeQueryServiceUrlIfNeeded(DataAdapter adapter, Uri originalServiceUri, string urlToReplace, Uri dataConnectionBaseUri)
	{
		Uri result = originalServiceUri;
		if (!string.IsNullOrEmpty(urlToReplace) && dataConnectionBaseUri != null)
		{
			string absoluteUri = originalServiceUri.AbsoluteUri;
			string absoluteUri2 = dataConnectionBaseUri.AbsoluteUri;
			urlToReplace = adapter.CreateUriForDataConnection(null, urlToReplace, UriKind.Absolute).AbsoluteUri;
			if (!absoluteUri.StartsWith(urlToReplace, StringComparison.OrdinalIgnoreCase))
			{
				DataAdapterException ex = new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.RelativeQueryInvalidReplace, adapter.Name, urlToReplace, absoluteUri);
				throw ex;
			}
			int num = urlToReplace.Length;
			if (num < absoluteUri.Length && absoluteUri[num] == '/')
			{
				num++;
			}
			absoluteUri2 = UrlUtils.EnsureTrailingSlash(absoluteUri2);
			result = new Uri(new Uri(absoluteUri2), absoluteUri.Substring(num));
		}
		return result;
	}

	private static void HandleQueryDataSetResult(DataAdapter adapter, XmlDocument soapResponse, XPathNavigator resultsSubDOM, Document document)
	{
		XPathNavigator xPathNavigator = soapResponse.CreateNavigator();
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("descendant-or-self::*[local-name(.) = 'diffgram' and namespace-uri(.) = 'urn:schemas-microsoft-com:xml-diffgram-v1']");
		XPathNavigator xPathNavigator2 = resultsSubDOM.Clone();
		xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
		xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
		switch (xPathNodeIterator.Count)
		{
		case 0:
			DeleteOldData(xPathNavigator2);
			break;
		case 1:
			xPathNodeIterator.MoveNext();
			HandleOneDiffgramAnswer(adapter, xPathNodeIterator.Current, xPathNavigator2, document);
			break;
		default:
			throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterWebServiceMultipleDataSet, ULSEvent.eventIpfsDataAdapterQueryFailure);
		}
	}

	private static void HandleOneDiffgramAnswer(DataAdapter adapter, XPathNavigator soapDiffgram, XPathNavigator resultsDataField, Document document)
	{
		if (soapDiffgram.HasChildren)
		{
			soapDiffgram.MoveToFirstChild();
			XPathNavigator xPathNavigator = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput).CreateNavigator();
			xPathNavigator.AppendChild(soapDiffgram);
			try
			{
				RemoveExternalReferences(xPathNavigator);
			}
			catch (ConstraintException)
			{
				throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataSetQueryError);
			}
			if (resultsDataField.HasChildren)
			{
				XPathNodeIterator xPathNodeIterator = resultsDataField.SelectDescendants(soapDiffgram.LocalName, soapDiffgram.NamespaceURI, matchSelf: true);
				if (xPathNodeIterator.Count != 1)
				{
					throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterWebServiceInterfaceChangeError, ULSEvent.eventIpfsDataAdapterQueryFailure);
				}
				xPathNodeIterator.MoveNext();
				XPathNavigator current = xPathNodeIterator.Current;
				current.MoveToParent();
				ReplaceChildren(xPathNavigator, current, document);
			}
			else
			{
				PartFragmentHelper.CopyChildNodes(xPathNavigator, resultsDataField);
			}
		}
		else
		{
			DeleteOldData(resultsDataField);
		}
	}

	private static void DeleteOldData(XPathNavigator resultsDataField)
	{
		XPathNavigator xPathNavigator = resultsDataField.Clone();
		xPathNavigator.MoveToFirstChild();
		if (xPathNavigator == null)
		{
			return;
		}
		do
		{
			XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
			while (xPathNavigator2.MoveToFirstChild())
			{
				xPathNavigator2.DeleteSelf();
				xPathNavigator2.MoveTo(xPathNavigator);
			}
		}
		while (xPathNavigator.MoveToNext());
	}

	private static void HandleSubmitDataSetInput(DataAdapter adapter, XPathNavigator inputSubDOM, bool[] useDataSets, XmlDocument soapRequest)
	{
		XPathNavigator xPathNavigator = CopyToSoapRequestBody(inputSubDOM, soapRequest);
		XPathNodeIterator xPathNodeIterator = xPathNavigator.SelectChildren(System.Xml.XPath.XPathNodeType.All);
		int num = 0;
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (useDataSets[num])
			{
				XPathNavigator xPathNavigator2 = FindDataSetElement(item, adapter.Solution);
				XPathNavigator xPathNavigator3;
				try
				{
					xPathNavigator3 = GenerateDataSetDiffGram(xPathNavigator2, adapter.Solution, fGenerateSchema: true);
				}
				catch (ConstraintException)
				{
					DataAdapterException ex2 = new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataSetSubmitError);
					throw ex2;
				}
				xPathNavigator2.MoveToParent();
				MakeXmlNodeEmpty(xPathNavigator2);
				XPathNodeIterator xPathNodeIterator2 = xPathNavigator3.SelectChildren(System.Xml.XPath.XPathNodeType.All);
				while (xPathNodeIterator2.MoveNext())
				{
					xPathNavigator2.AppendChild(xPathNodeIterator2.Current);
				}
			}
			num++;
		}
	}

	private static XPathNavigator FindDataSetElement(XPathNavigator xmlNode, Solution solution)
	{
		XPathNavigator xPathNavigator = xmlNode.CreateNavigator();
		Dictionary<string, StringDictionary> dictionary = new Dictionary<string, StringDictionary>(StringComparer.Ordinal);
		do
		{
			if (!dictionary.TryGetValue(xPathNavigator.NamespaceURI, out var value))
			{
				DatabaseHelper.GetSchemaXml(xPathNavigator.NamespaceURI, solution, "", out var originalSchema, out var _);
				if (originalSchema != null)
				{
					XPathNodeIterator xPathNodeIterator = originalSchema.Select("//*[local-name(.) = 'element'][@msdata:IsDataSet = 'true']", DataSetNamespaceManager);
					foreach (XPathNavigator item in xPathNodeIterator)
					{
						if (value == null)
						{
							value = new StringDictionary();
						}
						value.Add(item.GetAttribute("name", string.Empty), string.Empty);
					}
				}
				dictionary.Add(xPathNavigator.NamespaceURI, value);
			}
			if (value != null && value.ContainsKey(xPathNavigator.LocalName))
			{
				return xPathNavigator;
			}
		}
		while (xPathNavigator.MoveToFirstChild());
		return null;
	}

	internal static XPathNavigator GenerateDataSetDiffGram(XPathNavigator input, Solution solution, bool fGenerateSchema)
	{
		StringWriter stringWriter = null;
		XPathNavigator xPathNavigator = FindDataSetElement(input, solution);
		if (xPathNavigator == null)
		{
			throw new InvalidOperationException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterGenerateDiffGramNoDataSetError));
		}
		DatabaseHelper.GetSchemaXml(xPathNavigator.NamespaceURI, solution, "", out var originalSchema, out var _);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		if (originalSchema != null)
		{
			using StringReader reader = new StringReader(originalSchema.OuterXml);
			dataSet.ReadXml(reader, XmlReadMode.ReadSchema);
		}
		using (StringReader reader2 = new StringReader(xPathNavigator.OuterXml))
		{
			dataSet.ReadXml(reader2);
		}
		StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter writer = new XmlTextWriter(stringWriter2);
		dataSet.WriteXml(writer, XmlWriteMode.DiffGram);
		if (fGenerateSchema)
		{
			stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter writer2 = new XmlTextWriter(stringWriter);
			dataSet.WriteXmlSchema(writer2);
		}
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		XPathNavigator xPathNavigator2 = xmlDocument.CreateNavigator();
		XmlElement xmlElement = xmlDocument.CreateElement(xPathNavigator.Prefix, xPathNavigator.LocalName, xPathNavigator.NamespaceURI);
		xPathNavigator2.AppendChild(xmlElement.CreateNavigator());
		xPathNavigator2.MoveToFirstChild();
		if (fGenerateSchema)
		{
			XmlReader newChild = XmlReader.Create(new StringReader(stringWriter.ToString()), SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
			xPathNavigator2.AppendChild(newChild);
		}
		XmlReader newChild2 = XmlReader.Create(new StringReader(stringWriter2.ToString()), SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
		xPathNavigator2.AppendChild(newChild2);
		XPathNodeIterator xPathNodeIterator = xPathNavigator2.Select("//*[@diffgr:hasChanges]", DataSetNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator xPathNavigator3 = xPathNodeIterator.Current.CreateNavigator();
			if (xPathNavigator3.MoveToAttribute("hasChanges", "urn:schemas-microsoft-com:xml-diffgram-v1"))
			{
				xPathNavigator3.DeleteSelf();
			}
		}
		return xPathNavigator2.CreateNavigator();
	}

	internal static XmlDocument GetResponseHelper(WebRequest request, string adapterName, bool isQuery)
	{
		XmlDocument xmlDocument = null;
		using DataAdapterCredentials credentials = new DataAdapterCredentials();
		return GetResponseHelper(request, credentials, null, null, adapterName, isQuery);
	}

	private static XmlDocument GetResponseHelper(WebRequest request, DataAdapterCredentials credentials, Stopwatch timer, ExecWebRequestExceptionState state, string adapterName, bool isQuery)
	{
		XmlDocument xmlDocument = null;
		using (WebResponse webResponse = request.GetResponse())
		{
			using Stream innerStream = webResponse.GetResponseStream();
			if (!(webResponse is HttpWebResponse { StatusCode: HttpStatusCode.Accepted } httpWebResponse) || httpWebResponse.ContentLength != 0)
			{
				if (timer != null)
				{
					DataAdapterTimer.ReportExecutionTime(timer.ElapsedMilliseconds);
				}
				DataAdapter.LogSsoAttempted(credentials);
				using Stream input = new DataAdapterCheckSizeStream(innerStream, adapterName, isQuery, state);
				xmlDocument = new InfoPathXmlDocument();
				xmlDocument.XmlResolver = null;
				try
				{
					XmlReaderSettings settings = SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput);
					xmlDocument.Load(XmlReader.Create(input, settings));
				}
				catch (XmlException exception)
				{
					if (state == null)
					{
						throw;
					}
					HandleXmlException(exception, state);
				}
			}
		}
		return xmlDocument;
	}

	private static void RemoveExternalReferences(XPathNavigator node)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("xsd", "http://www.w3.org/2001/XMLSchema");
		xmlNamespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
		XPathNodeIterator xPathNodeIterator = node.Select("//xsd:import|//xsd:include|//@xsi:schemaLocation", xmlNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			item.Clone().DeleteSelf();
		}
	}

	private static void CheckForRequestCookieAuthentication(HttpWebRequest request)
	{
		if (request == null)
		{
			ULS.SendTraceTag(1831953002u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Unexpected, "DataAdapaterUtilWebService.CheckForCookieRequestAuthentication had a null HttpWebRequest object");
		}
		else
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			if (SPSecurity.AuthenticationMode == AuthenticationMode.Forms)
			{
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies[".ASPXAUTH"];
				if (httpCookie != null)
				{
					CreateNewRequestCookie(httpCookie, request);
				}
			}
			else if ("WebSSO" == HttpContext.Current.User.Identity.AuthenticationType)
			{
				HttpCookie httpCookie2 = HttpContext.Current.Request.Cookies["_WebSsoAuth"];
				HttpCookie httpCookie3 = HttpContext.Current.Request.Cookies["_WebSsoAuth0"];
				if (httpCookie2 != null)
				{
					CreateNewRequestCookie(httpCookie2, request);
				}
				if (httpCookie3 != null)
				{
					CreateNewRequestCookie(httpCookie3, request);
				}
			}
		}
	}

	private static void CreateNewRequestCookie(HttpCookie httpCookie, HttpWebRequest request)
	{
		Cookie cookie = new Cookie(httpCookie.Name, httpCookie.Value, httpCookie.Path, string.IsNullOrEmpty(httpCookie.Domain) ? "localhost" : httpCookie.Domain);
		if (request.CookieContainer == null)
		{
			request.CookieContainer = new CookieContainer();
		}
		request.CookieContainer.Add(cookie);
	}

	internal static XmlNamespaceManager CreateNamespaceManager(string namespacePrefix, string namespaceValue)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace(namespacePrefix, namespaceValue);
		return xmlNamespaceManager;
	}

	private static XmlNamespaceManager CreateNamespaceManager(string namespacePrefix, string namespaceValue, string namespacePrefix2, string namespaceValue2)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace(namespacePrefix, namespaceValue);
		xmlNamespaceManager.AddNamespace(namespacePrefix2, namespaceValue2);
		return xmlNamespaceManager;
	}

	internal static Stream GetWebRequestStream(string soapRequestXml, WebRequestParams requestParams, DataAdapterCredentials credentials)
	{
		XmlDocument newEmptySoapDocument = GetNewEmptySoapDocument();
		newEmptySoapDocument.InnerXml = soapRequestXml;
		Stopwatch stopwatch = Stopwatch.StartNew();
		WebRequestParams webRequestParams = requestParams;
		WebRequest webRequest = CreateSoapRequestSync(newEmptySoapDocument, webRequestParams.ServiceUrl, webRequestParams.SoapActionOriginalString, webRequestParams.TimeOutMillisec, credentials);
		ULS.SendTraceTag(1831953003u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Web Request:  Getting response");
		if (webRequestParams.UseProxy)
		{
			XmlDocument xmlDocument = Proxy.HandleRequest(credentials, webRequest, null, SolutionDeploymentModel.IW, webRequestParams.Name, webRequestParams.IsQuery);
			MemoryStream memoryStream = new MemoryStream();
			xmlDocument.Save(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
		WebResponse response = webRequest.GetResponse();
		if ((!(response is HttpWebResponse { StatusCode: HttpStatusCode.Accepted } httpWebResponse) || httpWebResponse.ContentLength != 0) && stopwatch != null)
		{
			DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
		}
		return response?.GetResponseStream();
	}
}
