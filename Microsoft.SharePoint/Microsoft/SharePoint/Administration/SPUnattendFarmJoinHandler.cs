using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A57 RID: 2647
	internal abstract class SPUnattendFarmJoinHandler : SPUnattendHandler
	{
		// Token: 0x06006E53 RID: 28243 RVA: 0x003395AC File Offset: 0x003377AC
		public static void Initialize(SPFarm farm)
		{
			farm.FarmJoining += SPUnattendFarmJoinHandler.OnJoining;
			farm.FarmJoined += SPUnattendFarmJoinHandler.OnJoined;
		}

		// Token: 0x06006E54 RID: 28244 RVA: 0x003395D4 File Offset: 0x003377D4
		private static void OnJoining(object sender, SPFarmJoinEventArgs e)
		{
			if (e != null && e.Farm != null)
			{
				foreach (SPUnattendFarmJoinHandler spunattendFarmJoinHandler in SPUnattendFarmJoinHandler.s_Handlers)
				{
					if (spunattendFarmJoinHandler.ShouldRun(e.Farm.InitializationSettings))
					{
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Joining Handler {0}", new object[] { spunattendFarmJoinHandler.GetType().Name }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							spunattendFarmJoinHandler.SPFarm_Joining(sender, e);
						}
					}
				}
			}
		}

		// Token: 0x06006E55 RID: 28245 RVA: 0x0033969C File Offset: 0x0033789C
		private static void OnJoined(object sender, SPFarmJoinEventArgs e)
		{
			foreach (SPUnattendFarmJoinHandler spunattendFarmJoinHandler in SPUnattendFarmJoinHandler.s_Handlers)
			{
				if (spunattendFarmJoinHandler.ShouldRun(e.Farm.InitializationSettings))
				{
					using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Joined Handler {0}", new object[] { spunattendFarmJoinHandler.GetType().Name }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						spunattendFarmJoinHandler.SPFarm_Joined(sender, e);
					}
				}
			}
		}

		// Token: 0x06006E56 RID: 28246 RVA: 0x00339750 File Offset: 0x00337950
		protected virtual void SPFarm_Joining(object sender, SPFarmJoinEventArgs e)
		{
		}

		// Token: 0x06006E57 RID: 28247 RVA: 0x00339752 File Offset: 0x00337952
		protected virtual void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
		{
		}

		// Token: 0x04004075 RID: 16501
		private static List<SPUnattendFarmJoinHandler> s_Handlers = new List<SPUnattendFarmJoinHandler>
		{
			new SetResourceSecurityHandler(),
			new InstallHelpCollectionHandler(),
			new InstallFeaturesHandler(),
			new DisableOrganizationsClaimHierarchyProviderHandler(),
			new RestartCircuitBreakerServiceHandler()
		};
	}
}
