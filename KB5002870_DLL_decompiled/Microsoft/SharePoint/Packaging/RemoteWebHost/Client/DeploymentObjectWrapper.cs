using System;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class DeploymentObjectWrapper : IDisposable
{
	private static Type _type;

	private object _deploymentObject;

	private static Type _deploymentManagerType;

	public object DeploymentObject => _deploymentObject;

	public object SyncParameters => DeploymentObjectType.GetProperty("SyncParameters").GetValue(_deploymentObject, null);

	public static Type DeploymentManagerType
	{
		get
		{
			if (_deploymentManagerType == null)
			{
				_deploymentManagerType = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentManager");
			}
			return _deploymentManagerType;
		}
	}

	public static Type DeploymentObjectType
	{
		get
		{
			if (_type == null)
			{
				_type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentObject");
			}
			return _type;
		}
	}

	public DeploymentObjectWrapper(string provider, string path, object deploymentBaseOptions)
	{
		MethodInfo method = DeploymentManagerType.GetMethod("CreateObject", new Type[3]
		{
			typeof(string),
			typeof(string),
			DeploymentBaseOptionsWrapper.Type
		});
		_deploymentObject = method.Invoke(null, BindingFlags.Static | BindingFlags.Public, null, new object[3] { provider, path, deploymentBaseOptions }, CultureInfo.InvariantCulture);
	}

	public DeploymentObjectWrapper(string provider, string path)
	{
		MethodInfo method = DeploymentManagerType.GetMethod("CreateObject", new Type[2]
		{
			typeof(string),
			typeof(string)
		});
		_deploymentObject = method.Invoke(null, BindingFlags.Static | BindingFlags.Public, null, new object[2] { provider, path }, CultureInfo.InvariantCulture);
	}

	public void SyncTo(string provider, string path, object baseOptions, object syncOptions)
	{
		MethodInfo method = DeploymentObjectType.GetMethod("SyncTo", new Type[4]
		{
			typeof(string),
			typeof(string),
			DeploymentBaseOptionsWrapper.Type,
			DeploymentSyncOptionWrapper.Type
		});
		method.Invoke(_deploymentObject, new object[4] { provider, path, baseOptions, syncOptions });
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && _deploymentObject != null)
		{
			DeploymentObjectType.GetMethod("Dispose").Invoke(_deploymentObject, null);
			_deploymentObject = null;
		}
	}
}
