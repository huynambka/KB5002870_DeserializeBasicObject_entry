using System;
using System.Data;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

public sealed class ProxyExecutorHelper : SPProxyOperation
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override object Execute(SPProxyOperationArgs args)
	{
		PartialTrustExecutorHelper.IsProxyAppDomain = true;
		ULS.SendTraceTag(1831941732u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - Proxy operation started");
		ProxyOperationArgs proxyOperationArgs = args as ProxyOperationArgs;
		ProxyOperationResult proxyOperationResult = null;
		ProxyDatabaseOperationArgs proxyDatabaseOperationArgs = args as ProxyDatabaseOperationArgs;
		ProxyOperationWebRequestArgs proxyOperationWebRequestArgs = args as ProxyOperationWebRequestArgs;
		if (proxyOperationArgs != null)
		{
			string fullName = proxyOperationArgs.ProxyType.FullName;
			try
			{
				SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
				siteAndWebCache.InitializeFromPTCContext(proxyOperationArgs.RequestSiteLocation);
				BuildSSOCredentialsForPTC(proxyOperationArgs);
				if (string.Equals(fullName, typeof(DataAdapterXmlFile).FullName, StringComparison.OrdinalIgnoreCase))
				{
					proxyOperationResult = new ProxyOperationWebRequestResult();
					if (proxyOperationWebRequestArgs == null)
					{
						ULS.ShipAssertTag(1831941733u, ULSCat.msoulscat_formservices_runtime, false, "FormServer Partial Trust - invalid proxy arguments for web request.");
						throw new InvalidOperationException();
					}
					((ProxyOperationWebRequestResult)proxyOperationResult).AdapterResponseStream = DataAdapterXmlFile.GetXmlFileStreamThroughHttpRequest(proxyOperationWebRequestArgs.RequestParams.ServiceUrl, proxyOperationArgs.Credentials);
				}
				else if (string.Equals(fullName, typeof(WebServiceHelper).FullName, StringComparison.OrdinalIgnoreCase))
				{
					proxyOperationResult = new ProxyOperationWebRequestResult();
					if (proxyOperationWebRequestArgs == null)
					{
						ULS.ShipAssertTag(1831941734u, ULSCat.msoulscat_formservices_runtime, false, "FormServer Partial Trust - invalid proxy arguments for web request.");
						throw new InvalidOperationException();
					}
					((ProxyOperationWebRequestResult)proxyOperationResult).AdapterResponseStream = WebServiceHelper.GetWebRequestStream(proxyOperationWebRequestArgs.RequestXml, proxyOperationWebRequestArgs.RequestParams, proxyOperationArgs.Credentials);
				}
				else if (string.Equals(fullName, typeof(DataAdapterDatabaseQuery).FullName, StringComparison.OrdinalIgnoreCase))
				{
					proxyOperationResult = new ProxyDatabaseOperationResults();
					if (proxyDatabaseOperationArgs == null)
					{
						ULS.ShipAssertTag(1831941735u, ULSCat.msoulscat_formservices_runtime, false, "FormServer Partial Trust - invalid proxy arguments for database adapter.");
						throw new InvalidOperationException();
					}
					((ProxyDatabaseOperationResults)proxyOperationResult).AdapterDataSet = DataAdapterDatabaseQuery.RunDataBaseQuery(null, proxyDatabaseOperationArgs);
				}
				else
				{
					if (!string.Equals(fullName, typeof(SqlParserCallbackStructure).FullName, StringComparison.OrdinalIgnoreCase))
					{
						ULS.ShipAssertTag(1831941737u, ULSCat.msoulscat_formservices_runtime, false, "FormServer Partial Trust - invalid proxy operation {0} for site {1}", proxyOperationArgs.ProxyType.FullName, proxyOperationArgs.RequestSiteLocation);
						throw new InvalidOperationException();
					}
					proxyOperationResult = new ProxyDatabaseOperationResults();
					if (proxyDatabaseOperationArgs == null)
					{
						ULS.ShipAssertTag(1831941736u, ULSCat.msoulscat_formservices_runtime, false, "FormServer Partial Trust - invalid proxy arguments for database adapter.");
						throw new InvalidOperationException();
					}
					DataTable literals = null;
					DataTable dataSourceInformation = null;
					DbLiteralInfo.InitDatabaseInfo(proxyDatabaseOperationArgs, out literals, out dataSourceInformation);
					ProxyDatabaseOperationResults proxyDatabaseOperationResults = proxyOperationResult as ProxyDatabaseOperationResults;
					proxyDatabaseOperationResults.Literals = literals;
					proxyDatabaseOperationResults.DataSourceInformation = dataSourceInformation;
				}
			}
			catch (Exception ex)
			{
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1831941738u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "FormServer Partial Trust - proxy operation for type {0} failed with exception {1} for site {2}", proxyOperationArgs.ProxyType.FullName, ex.Message, proxyOperationArgs.RequestSiteLocation);
				if (proxyOperationResult == null)
				{
					ULS.SendTraceTag(1831941739u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "FormServer Partial Trust - proxy operation with no result object created.");
					throw new InvalidOperationException();
				}
				proxyOperationResult.LocalException = ex;
				if (ex is WebException { Response: not null } ex2 && string.Equals(fullName, typeof(WebServiceHelper).FullName, StringComparison.OrdinalIgnoreCase))
				{
					Stream responseStream = ex2.Response.GetResponseStream();
					byte[] array = new byte[responseStream.Length];
					responseStream.Read(array, 0, array.Length);
					((ProxyOperationWebRequestResult)proxyOperationResult).ExceptionResponse = array;
				}
			}
			finally
			{
				SiteAndWebCache.Clear();
			}
		}
		else
		{
			ULS.ShipAssertTag(1831941740u, ULSCat.msoulscat_formservices_runtime, false, "FormServer Partial Trust - invalid proxy arguments");
			proxyOperationResult.LocalException = new InvalidOperationException();
		}
		return proxyOperationResult;
	}

	internal static void BuildSSOCredentialsForPTC(ProxyOperationArgs operationArgs)
	{
		DataAdapterCredentials credentials = null;
		if (!string.IsNullOrEmpty(operationArgs.Credentials.SsoAppId))
		{
			Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.BuildSSOCredentials(operationArgs.AdapterInfo, operationArgs.Credentials.SsoAppId, operationArgs.Credentials.CredentialType, operationArgs.Credentials.CredentialTypeEnum, out credentials);
			operationArgs.Credentials = credentials;
		}
	}

	internal static bool InvokeXmlAdapterHelper(DataAdapterInformation adapterInformation, DataAdapterCredentials credentials, string fileUrl, out Stream responseStream, out Exception proxyException)
	{
		proxyException = null;
		responseStream = null;
		ProxyOperationWebRequestArgs args = new ProxyOperationWebRequestArgs(typeof(DataAdapterXmlFile), adapterInformation, credentials, string.Empty, new WebServiceHelper.WebRequestParams(new Uri(fileUrl), null, 0L, string.Empty, useProxy: false, isQuery: true));
		try
		{
			ProxyOperationWebRequestResult proxyOperationWebRequestResult = ExecuteProxyOperation(args) as ProxyOperationWebRequestResult;
			proxyException = proxyOperationWebRequestResult.LocalException;
			responseStream = proxyOperationWebRequestResult.AdapterResponseStream;
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1831941742u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "FormServer Partial Trust - Invoking proxy operation for XmlAdapetr failed with exception {0} for Url={1}", ex.Message, fileUrl);
			proxyException = ex;
		}
		return proxyException == null;
	}

	internal static bool InvokeWebServiceHelper(DataAdapterInformation adapterInformation, DataAdapterCredentials credentials, XmlDocument soapRequest, WebServiceHelper.WebRequestParams requestParams, out Stream responseStream, out Exception proxyException, out byte[] exceptionResponseData)
	{
		proxyException = null;
		responseStream = null;
		exceptionResponseData = null;
		ProxyOperationWebRequestArgs args = new ProxyOperationWebRequestArgs(typeof(WebServiceHelper), adapterInformation, credentials, soapRequest.InnerXml, requestParams);
		try
		{
			ProxyOperationWebRequestResult proxyOperationWebRequestResult = ExecuteProxyOperation(args) as ProxyOperationWebRequestResult;
			proxyException = proxyOperationWebRequestResult.LocalException;
			exceptionResponseData = proxyOperationWebRequestResult.ExceptionResponse;
			responseStream = proxyOperationWebRequestResult.AdapterResponseStream;
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1831941744u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "FormServer Partial Trust - Invoking proxy operation for Web service adapter failed with exception {0} for Url={1}", ex.Message, requestParams.ServiceUrl);
			proxyException = ex;
		}
		return proxyException == null;
	}

	internal static DataSet InvokeDatabaseAdapterQuery(ProxyDatabaseOperationArgs databaseArgs)
	{
		ProxyDatabaseOperationResults proxyDatabaseOperationResults = ExecuteProxyOperation(databaseArgs) as ProxyDatabaseOperationResults;
		if (proxyDatabaseOperationResults.LocalException != null)
		{
			throw proxyDatabaseOperationResults.LocalException;
		}
		return proxyDatabaseOperationResults.AdapterDataSet;
	}

	internal static void InvokeDatabaseAdapterInfo(ProxyDatabaseOperationArgs databaseArgs, out DataTable literals, out DataTable dataSourceInformation)
	{
		ProxyDatabaseOperationResults proxyDatabaseOperationResults = ExecuteProxyOperation(databaseArgs) as ProxyDatabaseOperationResults;
		literals = null;
		dataSourceInformation = null;
		if (proxyDatabaseOperationResults.LocalException != null)
		{
			throw proxyDatabaseOperationResults.LocalException;
		}
		literals = proxyDatabaseOperationResults.Literals;
		dataSourceInformation = proxyDatabaseOperationResults.DataSourceInformation;
	}

	private static ProxyOperationResult ExecuteProxyOperation(ProxyOperationArgs args)
	{
		ULS.SendTraceTag(1831941746u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - Proxy operation invoked in the SHIM process.");
		return (ProxyOperationResult)SPUtility.ExecuteProxyOperation(Assembly.GetExecutingAssembly().FullName, "Microsoft.Office.InfoPath.Server.SolutionLifetime.ProxyExecutorHelper", (SPProxyOperationArgs)(object)args);
	}
}
