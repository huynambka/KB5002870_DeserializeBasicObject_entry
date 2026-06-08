using System;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A56 RID: 2646
	internal class InstallSPOSmartMonitors : SPUnattendFarmCreationHandler
	{
		// Token: 0x17001F3E RID: 7998
		// (get) Token: 0x06006E4F RID: 28239 RVA: 0x003394DC File Offset: 0x003376DC
		public override string ExpectKey
		{
			get
			{
				return "IsSPO";
			}
		}

		// Token: 0x17001F3F RID: 7999
		// (get) Token: 0x06006E50 RID: 28240 RVA: 0x003394E3 File Offset: 0x003376E3
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06006E51 RID: 28241 RVA: 0x003394EC File Offset: 0x003376EC
		protected override void SPFarm_Created(object sender, SPFarmCreationEventArgs e)
		{
			if (e != null && e.Farm != null)
			{
				try
				{
					AssemblyName assemblyName = new AssemblyName("Microsoft.Online.SharePoint.SmartMonitor.Monitors, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
					Assembly assembly = Assembly.Load(assemblyName);
					if (assembly != null)
					{
						Type type = assembly.GetType("Microsoft.Online.SharePoint.SmartMonitor.Monitors.Deployment.SPUnattendHelper");
						if (type != null)
						{
							MethodInfo method = type.GetMethod("UnattendedInstall", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
							if (method != null)
							{
								method.Invoke(null, null);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7353216U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Fail to install SMART monitors: {0}", new object[] { ex.ToString() });
				}
			}
		}
	}
}
