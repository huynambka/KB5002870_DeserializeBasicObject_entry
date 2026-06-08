using System;
using System.Threading;
using System.Xml;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal class ApplicationDesignRequestHandler : IDisposable
{
	private readonly IApplicationContext applicationContext;

	private readonly IDesignTimeApplication application;

	private ApplicationDesignRequestHandler(CommandParameter parameter, WebMethodType type)
	{
		applicationContext = new ApplicationContext(parameter, type);
		application = ApplicationFactory.OpenForDesigning(applicationContext);
	}

	public static ApplicationDesignRequestHandler Create(CommandParameter parameter, string protocolVersion, WebMethodType type)
	{
		if (parameter == null)
		{
			throw new ArgumentException("Invalid command parameter.", "parameter");
		}
		if (protocolVersion != null)
		{
			ProtocolVersionManager.EnsureApplicationSupportsVersion(protocolVersion);
		}
		return new ApplicationDesignRequestHandler(parameter, type);
	}

	public void SetNavBarSettings(NavBarSettings navBarSettings)
	{
		XmlNode xmlNode = AccessObjectSprocHelper.SerializeNavBarSettings(navBarSettings);
		if (navBarSettings.ID < 0)
		{
			NavBarSettingsObject navBarSettingsObject = new NavBarSettingsObject();
			navBarSettingsObject.Name = "AlchemyNavBarSettings";
			navBarSettingsObject.ObjectType = AccessObjectType.NavBarSettings;
			navBarSettingsObject.Description = string.Empty;
			navBarSettingsObject.Definition = xmlNode.OuterXml;
			NavBarSettingsObject obj = navBarSettingsObject;
			application.Create(obj);
		}
		else
		{
			NavBarSettingsObject navBarSettingsObject2 = application.GetObject<NavBarSettingsObject>(navBarSettings.ID);
			navBarSettingsObject2.Description = string.Empty;
			navBarSettingsObject2.DefinitionNode = xmlNode;
			application.Update(navBarSettingsObject2);
		}
	}

	public void Dispose()
	{
		LogRequest();
		application.Dispose();
		applicationContext.Dispose();
	}

	private void LogRequest()
	{
		applicationContext.LogUsageNote("CurrentUICulture", Thread.CurrentThread.CurrentUICulture.Name);
		applicationContext.LogUsageNote("CurrentCulture", Thread.CurrentThread.CurrentCulture.Name);
		ULS.PerfmonIncrement(PCID.AsAdsActiveRequests, 1L);
		ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
		ULS.SendTraceTag(7128970u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "ThreadPool: Available Threads: Worker: {0:D}, Completion: {1:D}.", workerThreads, completionPortThreads);
		ULSUtilities.LogCurrentUserName();
	}
}
