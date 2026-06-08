using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPUnattendFarmJoinHandler : SPUnattendHandler
{
	private static List<SPUnattendFarmJoinHandler> s_Handlers = new List<SPUnattendFarmJoinHandler>
	{
		new SetResourceSecurityHandler(),
		new InstallHelpCollectionHandler(),
		new InstallFeaturesHandler(),
		new DisableOrganizationsClaimHierarchyProviderHandler(),
		new RestartCircuitBreakerServiceHandler()
	};

	public static void Initialize(SPFarm farm)
	{
		farm.FarmJoining += OnJoining;
		farm.FarmJoined += OnJoined;
	}

	private static void OnJoining(object sender, SPFarmJoinEventArgs e)
	{
		if (e == null || !(e.Farm != null))
		{
			return;
		}
		foreach (SPUnattendFarmJoinHandler s_Handler in s_Handlers)
		{
			if (s_Handler.ShouldRun(e.Farm.InitializationSettings))
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Joining Handler {0}", new object[1] { s_Handler.GetType().Name }), TraceSeverity.Medium))
				{
					s_Handler.SPFarm_Joining(sender, e);
				}
			}
		}
	}

	private static void OnJoined(object sender, SPFarmJoinEventArgs e)
	{
		foreach (SPUnattendFarmJoinHandler s_Handler in s_Handlers)
		{
			if (s_Handler.ShouldRun(e.Farm.InitializationSettings))
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Joined Handler {0}", new object[1] { s_Handler.GetType().Name }), TraceSeverity.Medium))
				{
					s_Handler.SPFarm_Joined(sender, e);
				}
			}
		}
	}

	protected virtual void SPFarm_Joining(object sender, SPFarmJoinEventArgs e)
	{
	}

	protected virtual void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
	{
	}
}
