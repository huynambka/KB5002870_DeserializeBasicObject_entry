using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.Data.WebService;

[CLSCompliant(false)]
[WebService(Namespace = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServer/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class AccessServer : System.Web.Services.WebService
{
	[WebMethod]
	public UpdateListsResultInfo UpdateLists([XmlElement("u")] Collection<Update> updates, [XmlElement("par")] bool allowPartialUpdates, [XmlElement("mit", IsNullable = true)] string macroToken)
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.UpdateLists);
		using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
		{
			try
			{
				UpdateListsOptions updateListsOptions = UpdateListsOptions.ReturnFieldsInResponse | UpdateListsOptions.TrackMacroState;
				if (allowPartialUpdates)
				{
					updateListsOptions |= UpdateListsOptions.AllowPartialUpdates;
				}
				UpdateListsImpl updateListsImpl = new UpdateListsImpl();
				return updateListsImpl.UpdateLists(updates, updateListsOptions, macroToken);
			}
			catch (Exception ex)
			{
				requestMonitoredScope.SetErrorDetails(ex);
				ULS.SendTraceTag(1635072304u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServer.UpdateLists: Failed for url {0}, exception: {1}.", SPControl.GetContextWeb(HttpContext.Current).Url, ex);
				throw CreateWebServiceSafeException(ex);
			}
		}
	}

	[WebMethod]
	public DataMacroInstanceState GetDataMacroState(string macroToken)
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.GetDataMacroState);
		using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
		{
			try
			{
				return UpdateListsImpl.GetDataMacroState(macroToken);
			}
			catch (Exception ex)
			{
				requestMonitoredScope.SetErrorDetails(ex);
				ULS.SendTraceTag(1667985721u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServer.GetDataMacroStatus: Failed for url {0}, exception: {1}.", SPControl.GetContextWeb(HttpContext.Current).Url, ex);
				throw CreateWebServiceSafeException(ex);
			}
		}
	}

	[WebMethod]
	public string RunDataMacro(string macroName, KeyValuePair[] parameters)
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.RunDataMacro);
		using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
		{
			try
			{
				return UpdateListsImpl.RunDataMacro(macroName, parameters);
			}
			catch (Exception ex)
			{
				requestMonitoredScope.SetErrorDetails(ex);
				ULS.SendTraceTag(1667985968u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServer.RunDataMacro: Failed for url {0}, exception: {1}.", SPControl.GetContextWeb(HttpContext.Current).Url, ex);
				throw CreateWebServiceSafeException(ex);
			}
		}
	}

	[WebMethod]
	public XmlNode GetCurrentUserInfo()
	{
		using (new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.GetCurrentUserInfo))
		{
			using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
			{
				try
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					string value = "<GetCurrentUserInfo xmlns=\"http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServer/\">";
					string value2 = "</GetCurrentUserInfo>";
					stringBuilder.Append(value);
					stringBuilder.Append(SPContext.Current.Web.CurrentUser.Xml);
					stringBuilder.Append(SPContext.Current.Web.CurrentUser.Groups.Xml);
					stringBuilder.Append(value2);
					XmlDocument xmlDocument = new XmlDocument();
					using (StringReader input = new StringReader(stringBuilder.ToString()))
					{
						using XmlReader reader = XmlReader.Create(input);
						xmlDocument.Load(reader);
					}
					return xmlDocument.DocumentElement;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1667985970u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServer.GetCurrentUserInfo: Failed for url {0}, exception: {1}.", SPControl.GetContextWeb(HttpContext.Current).Url, ex);
					throw CreateWebServiceSafeException(ex);
				}
			}
		}
	}

	[WebMethod]
	public AccessServerInformation GetServerInformation()
	{
		using (new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.GetServerInformation))
		{
			using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
			{
				try
				{
					return VersioningUtilities.GetServerInformation(SPContext.Current.Web);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1714958957u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServer.GetServerInformation failed, possibly because the Access Server service is not properly registered or provisioned.");
					throw CreateWebServiceSafeException(ex);
				}
			}
		}
	}

	[WebMethod]
	public AccessServicesVersion GetAccessServicesVersion()
	{
		using (new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.GetAccessServicesVersion))
		{
			using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
			{
				try
				{
					return VersioningUtilities.GetAccessServicesVersion(SPContext.Current.Web);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1700883507u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServer.GetAccessServicesVersion: Failed to get AccessServicesVersion for {0}.", SPContext.Current.Web);
					throw CreateWebServiceSafeException(ex);
				}
			}
		}
	}

	[WebMethod]
	public void SetAccessServicesVersion(AccessServicesVersion version)
	{
		using (new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.SetAccessServicesVersion))
		{
			using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
			{
				try
				{
					VersioningUtilities.SetAccessServicesVersion(SPContext.Current.Web, version);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1700883508u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServer.GetAccessServicesVersion: Failed to set AccessServicesVersionfor {0}: {1}.", SPContext.Current.Web, version);
					throw CreateWebServiceSafeException(ex);
				}
			}
		}
	}

	[WebMethod]
	public void StartCompilation()
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.WebService, WebServiceMethod.StartCompilation);
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb != null)
		{
			using (new AutoThreadCulture(contextWeb))
			{
				try
				{
					ULS.SendTraceTag(1701276981u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "AccessServer.StartCompilation: Received job on site '{0}' by user '{1}'.", contextWeb.Url, StringUtilities.ToScrubUserName(((SPPrincipal)contextWeb.CurrentUser).Name));
					ObjectCompilationEngine.CompileObjects(contextWeb);
					return;
				}
				catch (Exception ex)
				{
					requestMonitoredScope.SetErrorDetails(ex);
					ULS.SendTraceTag(1701276982u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "AccessServer.StartCompilation: Failed to start job on site '{0}' by user '{1}', exception: {2}.", contextWeb.Url, StringUtilities.ToScrubUserName(((SPPrincipal)contextWeb.CurrentUser).Name), ex);
					throw CreateWebServiceSafeException(ex);
				}
			}
		}
		ULS.SendTraceTag(1731555893u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "AccessServer.StartCompilation: No web for compilation.");
	}

	private static Exception CreateWebServiceSafeException(Exception ex)
	{
		if (ex is OutOfMemoryException || ex is AccessServerMessageIdException)
		{
			return ex;
		}
		return new AccessWebServiceException();
	}
}
