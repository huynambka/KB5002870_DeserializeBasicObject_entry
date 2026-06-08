using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class VisioServerContext
{
	private const string VisioServerContextCacheKey = "Microsoft.Office.Visio.Server.ServerContext";

	private ConfigurationManagerContainer configurationManagerContainer;

	private VisioGraphicsServiceApplication currentServiceApplication;

	private VisioGraphicsService service;

	internal static VisioServerContext Default => new VisioServerContext();

	internal static bool IsAdmin => AdminCheck();

	internal ConfigurationManager ConfigurationManager
	{
		get
		{
			try
			{
				SetContextProperties();
			}
			catch (NullReferenceException ex)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send("Microsoft.Office.Visio.Server.ServerContext", ex.ToString());
				throw;
			}
			return configurationManagerContainer.ConfigurationManager[((SPPersistedObject)ServiceApplication).Id];
		}
	}

	internal VisioGraphicsServiceApplication ServiceApplication => currentServiceApplication;

	internal VisioServerContext()
	{
		service = RetrieveVisioGraphicsService();
		currentServiceApplication = RetrieveVisioGraphicsServiceApplication();
	}

	internal VisioServerContext(string applicationName)
	{
		service = RetrieveVisioGraphicsService();
		currentServiceApplication = RetrieveVisioGraphicsServiceApplication(applicationName);
	}

	internal static VisioServerContext Get(string applicationName)
	{
		return new VisioServerContext(applicationName);
	}

	internal static VisioGraphicsServiceApplication RetrieveVisioGraphicsServiceApplication()
	{
		return SPIisWebServiceApplication.Current as VisioGraphicsServiceApplication;
	}

	internal VisioGraphicsServiceApplication RetrieveVisioGraphicsServiceApplication(string applicationName)
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = null;
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)service).Applications)
		{
			ISharedServiceApplication val = (ISharedServiceApplication)(object)((item is ISharedServiceApplication) ? item : null);
			if (val != null && ((object)val).GetType().Equals(typeof(VisioGraphicsServiceApplication)))
			{
				visioGraphicsServiceApplication = (VisioGraphicsServiceApplication)(object)item;
				if (string.Compare(((SPPersistedObject)visioGraphicsServiceApplication).Name, applicationName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					break;
				}
				visioGraphicsServiceApplication = null;
			}
		}
		return visioGraphicsServiceApplication;
	}

	private static VisioGraphicsService RetrieveVisioGraphicsService()
	{
		return ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
	}

	private static bool AdminCheck()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			return val.IsCurrentUserGlobalAdmin() || val.IsCurrentUserMachineAdmin();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetContextProperties()
	{
		configurationManagerContainer = ConfigurationManagerContainer.Instance;
		if (configurationManagerContainer.ConfigurationManager[((SPPersistedObject)ServiceApplication).Id].LastConfigLoadTime == DateTime.MinValue || DateTime.Compare(configurationManagerContainer.ConfigurationManager[((SPPersistedObject)ServiceApplication).Id].LastConfigLoadTime, ServiceApplication.ConfigurationLastUpdateDateTime) < 0)
		{
			configurationManagerContainer.ReInitialize();
		}
	}
}
