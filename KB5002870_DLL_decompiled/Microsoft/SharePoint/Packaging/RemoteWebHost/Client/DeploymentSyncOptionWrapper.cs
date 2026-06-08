using System;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class DeploymentSyncOptionWrapper
{
	private static Type _type;

	public static Type Type
	{
		get
		{
			if (_type == null)
			{
				_type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentSyncOptions");
			}
			return _type;
		}
	}

	public static object CreateDeploymentSyncOptions()
	{
		return Activator.CreateInstance(Type);
	}
}
