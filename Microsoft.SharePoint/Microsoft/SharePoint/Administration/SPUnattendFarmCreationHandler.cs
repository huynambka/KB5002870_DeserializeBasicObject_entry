using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A53 RID: 2643
	internal abstract class SPUnattendFarmCreationHandler : SPUnattendHandler
	{
		// Token: 0x06006E40 RID: 28224 RVA: 0x003391F3 File Offset: 0x003373F3
		public static void Initialize()
		{
			SPFarm.FarmCreating += SPUnattendFarmCreationHandler.OnCreating;
			SPFarm.FarmCreated += SPUnattendFarmCreationHandler.OnCreated;
		}

		// Token: 0x06006E41 RID: 28225 RVA: 0x00339218 File Offset: 0x00337418
		private static void OnCreating(object sender, SPFarmCreationEventArgs e)
		{
			if (e != null && e.Farm != null)
			{
				foreach (SPUnattendFarmCreationHandler spunattendFarmCreationHandler in SPUnattendFarmCreationHandler.s_Handlers)
				{
					if (spunattendFarmCreationHandler.ShouldRun(e.Farm.InitializationSettings))
					{
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Creating Handler {0}", new object[] { spunattendFarmCreationHandler.GetType().Name }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							spunattendFarmCreationHandler.SPFarm_Creating(sender, e);
						}
					}
				}
			}
		}

		// Token: 0x06006E42 RID: 28226 RVA: 0x003392E0 File Offset: 0x003374E0
		private static void OnCreated(object sender, SPFarmCreationEventArgs e)
		{
			foreach (SPUnattendFarmCreationHandler spunattendFarmCreationHandler in SPUnattendFarmCreationHandler.s_Handlers)
			{
				if (spunattendFarmCreationHandler.ShouldRun(e.Farm.InitializationSettings))
				{
					using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Excuting Farm Created Handler {0}", new object[] { spunattendFarmCreationHandler.GetType().Name }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						spunattendFarmCreationHandler.SPFarm_Created(sender, e);
					}
				}
			}
		}

		// Token: 0x06006E43 RID: 28227 RVA: 0x00339394 File Offset: 0x00337594
		protected virtual void SPFarm_Creating(object sender, SPFarmCreationEventArgs e)
		{
		}

		// Token: 0x06006E44 RID: 28228 RVA: 0x00339396 File Offset: 0x00337596
		protected virtual void SPFarm_Created(object sender, SPFarmCreationEventArgs e)
		{
		}

		// Token: 0x04004074 RID: 16500
		private static List<SPUnattendFarmCreationHandler> s_Handlers = new List<SPUnattendFarmCreationHandler>
		{
			new SetSPORoamingAppsHandler(),
			new SetInitUserDiagnosticsManagerHandler(),
			new InstallSPOSmartMonitors()
		};
	}
}
