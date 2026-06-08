using System;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Host;

internal class HostManagerInterfaceType
{
	public Type InterfaceType { get; private set; }

	public AssemblyName AssemblyName { get; private set; }

	public string TypeName { get; private set; }

	public HostManagerInterfaceType(Type interfaceType, string assemblyName, string typeName)
	{
		InterfaceType = interfaceType;
		AssemblyName = GetAssemblyName(assemblyName);
		TypeName = typeName;
	}

	public HostManagerInterfaceType(Type interfaceType, AssemblyName assemblyName, string typeName)
	{
		InterfaceType = interfaceType;
		AssemblyName = assemblyName;
		TypeName = typeName;
	}

	private static AssemblyName GetAssemblyName(string assemblyName)
	{
		AssemblyName assemblyName2 = new AssemblyName(string.Concat(assemblyName, ", Version=", ServerVersion.CoreAssemblyAssemblyVersion, ", Culture=neutral, PublicKeyToken=", ServerPublicKey.CorePublicKey));
		ULS.SendTraceTag(140065u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "HostManagerInterfaceType.GetAssemblyName: Full Assembly name is: {0}", assemblyName2.FullName);
		return assemblyName2;
	}
}
