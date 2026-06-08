using System;
using System.AddIn.Contract.Collections;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Office.InfoPath.CLRLoader;

[SecurityPermission(SecurityAction.Demand)]
public class RuntimeLoader : MarshalByRefObject
{
	private IInfoPathRuntime _runtime;

	public bool IsLoaded => _runtime != null;

	public void LoadAndInitializeAddIn(IInfoPathHostItemProvider itemProvider, string assemblyPath)
	{
		PermissionSet permissions = GetPermissions(assemblyPath);
		permissions.Assert();
		Assembly userAssembly = Assembly.LoadFile(assemblyPath);
		LoadAndInitializeAddIn(itemProvider, userAssembly);
	}

	public void LoadAndInitializeAddIn(IInfoPathHostItemProvider itemProvider, Assembly userAssembly)
	{
		if (_runtime != null)
		{
			throw new InvalidOperationException("Attempting to initialize user's code twice!");
		}
		try
		{
			Type startupType = GetStartupType(userAssembly);
			_runtime = GetStartupObject(startupType);
			_runtime.InitializeHostProvider(itemProvider);
			new PermissionSet(PermissionState.Unrestricted).Assert();
			_runtime.Initialize();
			CodeAccessPermission.RevertAssert();
			new PermissionSet(PermissionState.Unrestricted).Assert();
			_runtime.FinishInitialization();
		}
		catch (Exception)
		{
			if (_runtime != null)
			{
				UnloadRuntime();
			}
			_runtime = null;
			throw;
		}
	}

	public void UnloadRuntime()
	{
		new PermissionSet(PermissionState.Unrestricted).Assert();
		if (_runtime != null)
		{
			_runtime.OnShutdown();
			_runtime = null;
		}
	}

	private static PermissionSet GetPermissions(string assemblyPath)
	{
		PermissionSet permissionSet = new PermissionSet(PermissionState.None);
		permissionSet.AddPermission(new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, Path.GetDirectoryName(assemblyPath)));
		permissionSet.AddPermission(new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, assemblyPath));
		return permissionSet;
	}

	private static Type GetStartupType(Assembly rootAssembly)
	{
		Type[] types = rootAssembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.BaseType != null && type.BaseType.FullName == "Microsoft.Office.InfoPath.XmlFormHostItem")
			{
				return type;
			}
		}
		throw new NotImplementedException("Could not find class extending XmlFormHostItem.");
	}

	private static IInfoPathRuntime GetStartupObject(Type startupType)
	{
		new PermissionSet(PermissionState.Unrestricted).Assert();
		Type typeFromHandle = typeof(IRemoteArgumentArrayContract);
		ConstructorInfo constructor = startupType.GetConstructor(new Type[1] { typeFromHandle });
		object[] parameters = new object[1];
		object obj = constructor.Invoke(parameters);
		return (IInfoPathRuntime)((obj is IInfoPathRuntime) ? obj : null);
	}
}
