using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SharePoint.Administration;

internal class SetInitUserDiagnosticsManagerHandler : SPUnattendFarmCreationHandler
{
	public override string ExpectKey => "SetInitUserDiagnosticsManager";

	public override string ExpectValue => "true";

	protected override void SPFarm_Created(object sender, SPFarmCreationEventArgs e)
	{
		if (e != null && e.Farm != null)
		{
			AssemblyName assemblyRef = new AssemblyName("Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
			Assembly assembly = Assembly.Load(assemblyRef);
			if (assembly == null)
			{
				throw new FileNotFoundException("Microsoft.Online.SharePoint.Common");
			}
			Type type = assembly.GetType("Microsoft.Online.SharePoint.UserDiagnostics.UserDiagnosticsManager");
			if (type == null)
			{
				throw new SPException("UserDiagnosticsManager class doesn't exists.");
			}
			MethodInfo method = type.GetMethod("EnsureManager", BindingFlags.Static | BindingFlags.Public);
			if (method == null)
			{
				throw new SPException("No EnsureManager static method exists.");
			}
			method.Invoke(null, new object[1] { e.Farm });
		}
	}
}
