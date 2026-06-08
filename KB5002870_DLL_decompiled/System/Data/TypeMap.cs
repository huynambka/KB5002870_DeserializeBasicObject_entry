using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Administration;

namespace System.Data;

internal sealed class TypeMap
{
	private readonly Dictionary<string, Type> _types = new Dictionary<string, Type>();

	public void Add<T>()
	{
		Add(typeof(T));
	}

	public void Add(Type type)
	{
		SPFarm local = SPFarm.Local;
		if (null != local && local.ServerDebugFlags.Contains(53021))
		{
			_types[type.FullName + ", " + RemoveVersionIdentifier(type.Assembly.FullName)] = type;
			if (type.GetCustomAttribute(typeof(TypeForwardedFromAttribute)) is TypeForwardedFromAttribute typeForwardedFromAttribute)
			{
				_types[type.FullName + ", " + RemoveVersionIdentifier(typeForwardedFromAttribute.AssemblyFullName)] = type;
			}
			return;
		}
		_types.Add(BuildKey(type.FullName, type.Assembly.GetName()), type);
		Attribute customAttribute = type.GetCustomAttribute(typeof(TypeForwardedFromAttribute));
		if (customAttribute is TypeForwardedFromAttribute typeForwardedFromAttribute2)
		{
			_types.Add(BuildKey(type.FullName, new AssemblyName(typeForwardedFromAttribute2.AssemblyFullName)), type);
		}
	}

	public bool Contains(string typeName, AssemblyName assemblyName)
	{
		SPFarm local = SPFarm.Local;
		if (null != local && local.ServerDebugFlags.Contains(53021))
		{
			assemblyName = (AssemblyName)assemblyName.Clone();
			assemblyName.Version = null;
			return _types.ContainsKey(typeName + ", " + assemblyName.ToString());
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentNullException("typeName");
		}
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		return _types.ContainsKey(BuildKey(typeName, assemblyName));
	}

	public static string BuildKey(string typeName, AssemblyName assemblyName)
	{
		AssemblyName assemblyName2 = new AssemblyName(assemblyName.FullName);
		assemblyName2.Version = null;
		AssemblyName assemblyName3 = assemblyName2;
		return $"{typeName}, {assemblyName3.FullName}";
	}

	private static string RemoveVersionIdentifier(string assemblyName)
	{
		AssemblyName assemblyName2 = new AssemblyName(assemblyName);
		assemblyName2.Version = null;
		return assemblyName2.ToString();
	}

	public bool TryLookupType(string typeName, out Type type)
	{
		TypeInAssembly typeInAssembly = TypeNameParser.ParseAssemblyQualifiedName(typeName);
		AssemblyName assemblyName = (AssemblyName)typeInAssembly.AssemblyNameText.Clone();
		assemblyName.Version = null;
		return _types.TryGetValue(typeInAssembly.TypeNameText + ", " + assemblyName.ToString(), out type);
	}
}
