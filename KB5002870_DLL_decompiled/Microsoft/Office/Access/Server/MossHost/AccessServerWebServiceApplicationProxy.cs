using System;
using System.Configuration;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.MossHost;

[AccessServerWebServiceApplicationProxyBackup]
[Guid("018D2BEB-B67D-4027-94E4-38A13316747F")]
[SupportedServiceApplication("15CE6DFE-9527-44cd-9DF1-3C6EA551308A", "1.0.0.0", typeof(AccessServerWebServiceProxy))]
internal sealed class AccessServerWebServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	private static Configuration s_clientConfiguration;

	private static LockInfo s_clientConfigurationLock = new LockInfo();

	[Persisted]
	private AccessServerWebServiceApplication m_application;

	public override string TypeName => StringManager.GetString(StringManager.StringId.Administration_Services_ApplicationProxy_TypeName, false, StringManager.EncodingType.NoEncoding);

	internal static string ClientConfigurationPath => SPUtility.GetCurrentGenericSetupPath("WebClients\\AccessServer");

	internal static Configuration OnlyClientConfiguration => s_clientConfiguration;

	internal static Configuration ClientConfiguration
	{
		get
		{
			ULS.SendTraceTag(1700946745u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.VerboseEx, "AccessServerWebServiceApplicationProxy.ClientConfiguration: Entry.");
			if (s_clientConfiguration == null)
			{
				using (new ExcelServerLock(s_clientConfigurationLock))
				{
					if (s_clientConfiguration == null)
					{
						ULS.SendTraceTag(1700946992u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServerWebServiceApplicationProxy.ClientConfiguration: First time initialization.");
						string clientConfigurationPath = ClientConfigurationPath;
						ULS.SendTraceTag(1700946993u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServerWebServiceApplicationProxy.ClientConfiguration: Client configuration path = {0}.", clientConfigurationPath);
						s_clientConfiguration = ((SPServiceApplicationProxy)GetLocal(null)).OpenClientConfiguration(clientConfigurationPath);
					}
				}
			}
			ULS.SendTraceTag(1700946994u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.VerboseEx, "AccessServerWebServiceApplicationProxy.ClientConfiguration: Exit.");
			return s_clientConfiguration;
		}
	}

	internal AccessServerWebServiceApplication Application
	{
		get
		{
			if (!((SPPersistedObject)(object)m_application == (SPPersistedObject)null))
			{
				return AccessServerWebService.Local.GetWebApplicationByName(((SPPersistedObject)m_application).Name);
			}
			return null;
		}
		set
		{
			m_application = value;
		}
	}

	public AccessServerWebServiceApplicationProxy()
	{
	}

	internal AccessServerWebServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
	}

	internal AccessServerWebServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, AccessServerWebServiceApplication serviceApplication)
		: base(name, serviceProxy, ((SPIisWebServiceApplication)serviceApplication).Uri)
	{
		m_application = serviceApplication;
	}

	internal static AccessServerWebServiceApplicationProxy GetLocal(SPSite siteOrNull)
	{
		SPServiceContext val = SPServiceContext.Current;
		if (val == (SPServiceContext)null)
		{
			val = SPServiceContext.GetContext(siteOrNull);
		}
		if (val == (SPServiceContext)null)
		{
			ULS.SendTraceTag(1651126371u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplicationProxy.Local: Could not retrieve the application for the current context because the context could not be retrieved.");
			ULSEvent.eventAccSrv14WfeNoServiceContext.Send();
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_NoServiceContext, false, StringManager.EncodingType.NoEncoding));
		}
		AccessServerWebServiceApplicationProxy accessServerWebServiceApplicationProxy = (AccessServerWebServiceApplicationProxy)(object)val.GetDefaultProxy(typeof(AccessServerWebServiceApplicationProxy));
		if ((SPPersistedObject)(object)accessServerWebServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684287592u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplicationProxy.GetLocal: There is no default AccessServerWebServiceApplicationProxy.");
			ULSEvent.eventAccSrv14WfeNoDefaultAccessWebServiceApplicationProxy.Send();
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_NoDefaultAccessWebServiceApplicationProxy, false, StringManager.EncodingType.NoEncoding));
		}
		return accessServerWebServiceApplicationProxy;
	}
}
