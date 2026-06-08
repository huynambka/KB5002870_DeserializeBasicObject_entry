using System;
using System.ComponentModel.Design;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public sealed class TypeResolutionService : ITypeResolutionService
{
	Assembly ITypeResolutionService.GetAssembly(AssemblyName name)
	{
		return Assembly.Load(name.FullName);
	}

	Assembly ITypeResolutionService.GetAssembly(AssemblyName name, bool throwOnError)
	{
		return Assembly.Load(name.FullName);
	}

	string ITypeResolutionService.GetPathOfAssembly(AssemblyName name)
	{
		return null;
	}

	Type ITypeResolutionService.GetType(string typeName)
	{
		return GetTypeImpl(typeName, ignoreCase: false);
	}

	Type ITypeResolutionService.GetType(string typeName, bool throwOnError)
	{
		return GetTypeImpl(typeName, ignoreCase: false);
	}

	Type ITypeResolutionService.GetType(string typeName, bool throwOnError, bool ignoreCase)
	{
		return GetTypeImpl(typeName, ignoreCase);
	}

	void ITypeResolutionService.ReferenceAssembly(AssemblyName name)
	{
	}

	private static Type GetTypeImpl(string typeName, bool ignoreCase)
	{
		Type type = null;
		string name = null;
		string text = null;
		if (typeName != null)
		{
			int num = typeName.IndexOf(',');
			if (num >= 0)
			{
				name = typeName.Substring(0, num).Trim();
				text = typeName.Substring(num + 1).Trim();
			}
			else
			{
				name = typeName.Trim();
			}
		}
		if (text != null)
		{
			return GetTypeFromSpecifiedAssembly(name, text, ignoreCase);
		}
		type = GetTypeFromStandardAssemblies(name, ignoreCase);
		if (type != null)
		{
			return type;
		}
		return Type.GetType(typeName, throwOnError: false, ignoreCase);
	}

	private static Type GetTypeFromSpecifiedAssembly(string name, string assemblyName, bool ignoreCase)
	{
		Assembly assembly = Assembly.Load(assemblyName);
		if (assembly != null)
		{
			return assembly.GetType(name, throwOnError: false, ignoreCase);
		}
		return null;
	}

	private static Type GetTypeFromStandardAssemblies(string name, bool ignoreCase)
	{
		Type[] array = new Type[4]
		{
			typeof(Type),
			typeof(Control),
			typeof(ControlDesigner),
			typeof(SPWeb)
		};
		Type[] array2 = array;
		foreach (Type type in array2)
		{
			Type type2 = type.Assembly.GetType(name, throwOnError: false, ignoreCase);
			if (type2 != null)
			{
				break;
			}
		}
		return null;
	}
}
