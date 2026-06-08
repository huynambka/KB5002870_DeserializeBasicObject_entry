using System;
using System.Configuration;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

[AccessServicesWebServiceApplicationProxyBackup]
[Guid("46BE4CA7-E1CC-4c9c-9200-6F9C0F6C33E2")]
[SupportedServiceApplication("93E231CB-8DCB-4df6-9671-654B64392377", "1.0.0.0", typeof(AccessServicesWebServiceProxy))]
internal sealed class AccessServicesWebServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	private static Configuration s_clientConfiguration;

	private static LockInfo s_clientConfigurationLock = new LockInfo();

	[Persisted]
	private AccessServicesWebServiceApplication m_application;

	public override string TypeName => StringManager.GetString(StringManager.StringId.Administration_Services_ApplicationProxy_TypeName);

	internal static string ClientConfigurationPath => SPUtility.GetCurrentGenericSetupPath("WebClients\\AccessServices");

	internal static Configuration OnlyClientConfiguration => s_clientConfiguration;

	internal static Configuration ClientConfiguration
	{
		get
		{
			ULS.SendTraceTag(566163u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.VerboseEx, "AccessServicesWebServiceApplicationProxy.ClientConfiguration: Entry.");
			if (s_clientConfiguration == null)
			{
				using (new ExcelServerLock(s_clientConfigurationLock))
				{
					if (s_clientConfiguration == null)
					{
						ULS.SendTraceTag(566164u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplicationProxy.ClientConfiguration: First time initialization.");
						string clientConfigurationPath = ClientConfigurationPath;
						ULS.SendTraceTag(566165u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplicationProxy.ClientConfiguration: Client configuration path = {0}.", clientConfigurationPath);
						s_clientConfiguration = ((SPServiceApplicationProxy)GetLocal()).OpenClientConfiguration(clientConfigurationPath);
					}
				}
			}
			ULS.SendTraceTag(566166u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.VerboseEx, "AccessServicesWebServiceApplicationProxy.ClientConfiguration: Exit.");
			return s_clientConfiguration;
		}
	}

	internal AccessServicesWebServiceApplication Application
	{
		get
		{
			if (!((SPPersistedObject)(object)m_application == (SPPersistedObject)null))
			{
				return AccessServicesWebService.Local.GetWebApplicationByName(((SPPersistedObject)m_application).Name);
			}
			return null;
		}
		set
		{
			m_application = value;
		}
	}

	public AccessServicesWebServiceApplicationProxy()
	{
	}

	internal AccessServicesWebServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
	}

	internal AccessServicesWebServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, AccessServicesWebServiceApplication serviceApplication)
		: base(name, serviceProxy, ((SPIisWebServiceApplication)serviceApplication).Uri)
	{
		m_application = serviceApplication;
	}

	internal static AccessServicesWebServiceApplicationProxy GetLocal()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			ULS.SendTraceTag(566167u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplicationProxy.Local: Could not retrieve the application for the current context because the context could not be retrieved.");
			ULSEvent.eventAccSrvWfeNoServiceContext.Send();
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_NoServiceContext));
		}
		AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)current.GetDefaultProxy(typeof(AccessServicesWebServiceApplicationProxy));
		if ((SPPersistedObject)(object)accessServicesWebServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(566168u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplicationProxy.GetLocal: There is no default AccessServicesWebServiceApplicationProxy.");
			ULSEvent.eventAccSrvWfeNoDefaultAccessWebServiceApplicationProxy.Send();
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_NoDefaultAccessWebServiceApplicationProxy));
		}
		return accessServicesWebServiceApplicationProxy;
	}
}
