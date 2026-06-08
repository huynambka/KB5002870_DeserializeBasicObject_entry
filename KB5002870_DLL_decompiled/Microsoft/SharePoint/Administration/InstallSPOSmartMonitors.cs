using System;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class InstallSPOSmartMonitors : SPUnattendFarmCreationHandler
{
	public override string ExpectKey => "IsSPO";

	public override string ExpectValue => "true";

	protected override void SPFarm_Created(object sender, SPFarmCreationEventArgs e)
	{
		if (e == null || !(e.Farm != null))
		{
			return;
		}
		try
		{
			AssemblyName assemblyRef = new AssemblyName("Microsoft.Online.SharePoint.SmartMonitor.Monitors, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
			Assembly assembly = Assembly.Load(assemblyRef);
			if (!(assembly != null))
			{
				return;
			}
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
		catch (Exception ex)
		{
			ULS.SendTraceTag(7353216u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Fail to install SMART monitors: {0}", ex.ToString());
		}
	}
}
