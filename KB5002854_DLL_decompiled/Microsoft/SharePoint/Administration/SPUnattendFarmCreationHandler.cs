using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPUnattendFarmCreationHandler : SPUnattendHandler
{
	private static List<SPUnattendFarmCreationHandler> s_Handlers = new List<SPUnattendFarmCreationHandler>
	{
		new SetSPORoamingAppsHandler(),
		new SetInitUserDiagnosticsManagerHandler(),
		new InstallSPOSmartMonitors()
	};

	public static void Initialize()
	{
		SPFarm.FarmCreating += OnCreating;
		SPFarm.FarmCreated += OnCreated;
	}

	private static void OnCreating(object sender, SPFarmCreationEventArgs e)
	{
		if (e == null || !(e.Farm != null))
		{
			return;
		}
		foreach (SPUnattendFarmCreationHandler s_Handler in s_Handlers)
		{
			if (s_Handler.ShouldRun(e.Farm.InitializationSettings))
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Creating Handler {0}", new object[1] { s_Handler.GetType().Name }), TraceSeverity.Medium))
				{
					s_Handler.SPFarm_Creating(sender, e);
				}
			}
		}
	}

	private static void OnCreated(object sender, SPFarmCreationEventArgs e)
	{
		foreach (SPUnattendFarmCreationHandler s_Handler in s_Handlers)
		{
			if (s_Handler.ShouldRun(e.Farm.InitializationSettings))
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Created Handler {0}", new object[1] { s_Handler.GetType().Name }), TraceSeverity.Medium))
				{
					s_Handler.SPFarm_Created(sender, e);
				}
			}
		}
	}

	protected virtual void SPFarm_Creating(object sender, SPFarmCreationEventArgs e)
	{
	}

	protected virtual void SPFarm_Created(object sender, SPFarmCreationEventArgs e)
	{
	}
}
