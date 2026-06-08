using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Host;

internal class HostManager
{
	private static Dictionary<Type, Type> s_defaultClassNameMap = GetMappingDictionary();

	private static readonly Dictionary<string, PropertyInfo> s_defaultPropertyTypeMap = new Dictionary<string, PropertyInfo>(48);

	private static SpinLock s_propertyTypeMapLock = default(SpinLock);

	public static T GetInstance<T>(params object[] parameters)
	{
		return GetInstance<T>(s_defaultClassNameMap[typeof(T)], parameters);
	}

	private static T GetInstance<T>(Type instanceClass, object[] parameters)
	{
		Assembly assembly = instanceClass.Assembly;
		try
		{
			ULS.SendTraceTag(140060u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "HostManager.GetInstance: Creating instance of Class Name: {0} from Assembly Name: {1}", instanceClass.FullName, assembly.FullName);
			T result = (T)assembly.CreateInstance(instanceClass.FullName, ignoreCase: true, BindingFlags.Default, null, parameters, null, null);
			ULS.SendTraceTag(140062u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "HostManager.GetInstance: Created instance of Class Name: {0} from Assembly Name: {1}", instanceClass.FullName, assembly.FullName);
			return result;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(140063u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "HostManager.GetInstance: got file not found exception {0}, when trying to load assembly {1}", ex, assembly.FullName);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(140064u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "HostManager.GetInstance: got exception {0}", ex2);
			throw;
		}
	}

	public static RT GetProperty<CT, RT>(string propertyName)
	{
		try
		{
			Type type = s_defaultClassNameMap[typeof(CT)];
			Assembly assembly = type.Assembly;
			string key = type.FullName + "." + propertyName;
			PropertyInfo propertyInfo = null;
			if (s_defaultPropertyTypeMap.ContainsKey(key))
			{
				propertyInfo = s_defaultPropertyTypeMap[key];
			}
			else
			{
				ULS.SendTraceTag(403406u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "HostManager.GetProperty: Retrieving property: {0} for Class Name: {1} from Assembly Name: {2}", propertyName, type.FullName, assembly.FullName);
				ULS.SendTraceTag(403408u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "HostManager.GetProperty: Retrieve reference to Class Name: {0} from Assembly Name: {1}", type.FullName, assembly.FullName);
				propertyInfo = type.GetProperty(propertyName);
				if (!s_defaultPropertyTypeMap.ContainsKey(key))
				{
					bool lockTaken = false;
					s_propertyTypeMapLock.TryEnter(ref lockTaken);
					if (lockTaken)
					{
						try
						{
							if (!s_defaultPropertyTypeMap.ContainsKey(key))
							{
								s_defaultPropertyTypeMap.Add(key, propertyInfo);
							}
						}
						finally
						{
							s_propertyTypeMapLock.Exit();
						}
					}
				}
			}
			return (RT)propertyInfo.GetValue(type, null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(403409u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "HostManager.GetInstance: got exception {0}", ex);
			throw;
		}
	}

	internal static void RebuildDefaultClassNameMap()
	{
		s_defaultClassNameMap = GetMappingDictionary();
	}

	private static Dictionary<Type, Type> GetMappingDictionary()
	{
		IEnumerable<HostManagerInterfaceType> mappings = HostManagerInterfaceTypeMapping.Mappings;
		Dictionary<AssemblyName, Assembly> dictionary = new Dictionary<AssemblyName, Assembly>();
		Dictionary<Type, Type> dictionary2 = new Dictionary<Type, Type>();
		foreach (HostManagerInterfaceType item in mappings)
		{
			if (!dictionary.TryGetValue(item.AssemblyName, out var value))
			{
				value = GetAssembly(item.AssemblyName);
				dictionary.Add(item.AssemblyName, value);
			}
			dictionary2.Add(item.InterfaceType, value.GetType(item.TypeName));
		}
		return dictionary2;
	}

	private static Assembly GetAssembly(AssemblyName assemblyName)
	{
		ULS.SendTraceTag(140066u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "HostManager.GetAssembly: Loading assembly {0}", assemblyName);
		Assembly assembly = Assembly.Load(assemblyName);
		ULS.SendTraceTag(140067u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "HostManager.GetAssembly: Loaded assembly {0}", assembly);
		return assembly;
	}
}
