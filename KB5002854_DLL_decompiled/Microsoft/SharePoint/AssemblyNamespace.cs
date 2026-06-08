using System.Reflection;

namespace Microsoft.SharePoint;

internal class AssemblyNamespace : RegisterDirectiveSuffix
{
	public readonly Assembly Assembly;

	public readonly string AssemblyName;

	public readonly string Namespace;

	public AssemblyNamespace(string assemblyName, string nameSpace, bool loadAssembly)
	{
		if (!loadAssembly)
		{
			AssemblyName = assemblyName;
		}
		else
		{
			Assembly = SPAssemblyLoader.Load(assemblyName);
			if (Assembly.GlobalAssemblyCache)
			{
				AssemblyName = Assembly.FullName;
			}
			else
			{
				AssemblyName = Assembly.GetName().Name;
			}
		}
		Namespace = nameSpace;
	}

	public AssemblyNamespace(Assembly assembly, string nameSpace)
	{
		Assembly = assembly;
		if (Assembly.GlobalAssemblyCache)
		{
			AssemblyName = Assembly.FullName;
		}
		else
		{
			AssemblyName = Assembly.GetName().Name;
		}
		Namespace = nameSpace;
	}

	public string GetTypeName(string type)
	{
		return Namespace + "." + type;
	}
}
