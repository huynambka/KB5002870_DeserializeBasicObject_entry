using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPTypeSerializer
{
	private class AssemblyVersionComparer : Comparer<Assembly>
	{
		public override int Compare(Assembly x, Assembly y)
		{
			return x.GetName().Version.CompareTo(y.GetName().Version);
		}
	}

	internal static SPVolatileCache<string, Type> s_TypeMap = new SPVolatileCache<string, Type>();

	internal static SPVolatileCache<Guid, Type> s_TypeGuidMap = new SPVolatileCache<Guid, Type>();

	public static string SerializeType(Type type)
	{
		return type.AssemblyQualifiedName;
	}

	public static Type DeserializeType(string typeName, bool bThrowOnError)
	{
		Type retval = null;
		if (!s_TypeMap.TryGetValue(typeName, out retval))
		{
			try
			{
				retval = Type.GetType(typeName, bThrowOnError);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8128320u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type '{0}' could not be deserialized. Exception: {1}", typeName, ex.ToString());
				throw;
			}
			if (retval != null)
			{
				s_TypeMap[typeName] = retval;
				s_TypeGuidMap[retval.GUID] = retval;
			}
		}
		if (bThrowOnError && retval == null)
		{
			throw new TypeLoadException($"SPTypeDeserializer.DeserializeType: The type '{typeName}' could not be deserialized.");
		}
		return retval;
	}

	public static Type DeserializeType(string typeName, Guid classId, bool bResolveMissingTypes)
	{
		ULS.SendTraceTag(1970102890u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Deserializing the type named {0} and with id {1}.", typeName, classId.ToString());
		Type type = null;
		try
		{
			type = DeserializeType(typeName, bThrowOnError: false);
		}
		catch (FileLoadException)
		{
			type = null;
		}
		if (type == null)
		{
			ULS.SendTraceTag(1970102891u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type could not be deserialized using the full, assembly qualifed name.  Checking for a variant of the type.", typeName, classId.ToString());
		}
		if (type == null || bResolveMissingTypes)
		{
			type = LoadNewestVersionOfType(classId, typeName, type);
		}
		ULS.SendTraceTag(1861839u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Completed deserializing the type named {0} and with id {1}.", typeName, classId.ToString());
		return type;
	}

	public static Type[] LoadTypesFromAssembly(Assembly assm)
	{
		Type[] array = null;
		try
		{
			array = assm.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			List<Type> list = new List<Type>();
			Type[] types = ex.Types;
			foreach (Type type in types)
			{
				if (type != null)
				{
					list.Add(type);
				}
			}
			array = list.ToArray();
			Exception[] loaderExceptions = ex.LoaderExceptions;
			foreach (Exception ex2 in loaderExceptions)
			{
				ULS.SendTraceTag(845248628u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TypeLoadException: {0}", ex2.Message);
			}
		}
		return array;
	}

	internal static Type LoadNewestVersionOfType(Guid classId, string typeName)
	{
		return LoadNewestVersionOfType(classId, typeName, null);
	}

	internal static Type LoadNewestVersionOfType(Guid classId, string typeName, Type typeOld)
	{
		ULS.SendTraceTag(1970102892u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Looking for the newest version of the type {0}.  TypeId = {1}", typeName, classId.ToString());
		Type type = null;
		string[] array = typeName.Split(',');
		if (array.Length < 2)
		{
			return null;
		}
		Assembly assembly = null;
		try
		{
			assembly = Assembly.LoadWithPartialName(array[1]);
			if (assembly != null)
			{
				ULS.SendTraceTag(1970102893u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Found the type assembly: {0}.", assembly.FullName);
				string name = array[0];
				type = assembly.GetType(name);
				if (type == null)
				{
					type = ScanAssemblyForTypeId(assembly, classId);
				}
				else
				{
					ULS.SendTraceTag(1970102894u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Found the type {0} in the assembly.", type.FullName);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1681471334u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Cannot find the type assembly {0}: {1}", array[1], ex);
		}
		if (type == null && classId != Guid.Empty)
		{
			ULS.SendTraceTag(1970102895u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type {0} could not be found in its specified assembly.  Scanning all assemblies that have been loaded in the current app domain.", typeName);
			List<Assembly> list = new List<Assembly>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly item in assemblies)
			{
				list.Add(item);
			}
			list.Sort(new AssemblyVersionComparer());
			foreach (Assembly item2 in list)
			{
				type = ScanAssemblyForTypeId(item2, classId);
				if (type != null && string.Compare(typeName, type.AssemblyQualifiedName, StringComparison.Ordinal) != 0)
				{
					break;
				}
			}
		}
		if (type == null)
		{
			if (typeOld == null)
			{
				ULS.SendTraceTag(1970102896u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type {0} (Id = {1}) could not be located in any loaded assembly.", typeName, classId.ToString());
			}
			else
			{
				ULS.SendTraceTag(1647928428u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "The type {0} (Id = {1}) could not be located in the newest version of the assembly ({2}) -- falling back to the preexisting version.", typeName, classId.ToString(), (assembly == null) ? "(N/A)" : assembly.FullName);
				type = typeOld;
			}
		}
		return type;
	}

	private static Type ScanAssemblyForTypeId(Assembly assm, Guid classId)
	{
		ULS.SendTraceTag(1970102897u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Scanning the assembly {0} for the type with id {1}.", assm.FullName, classId.ToString());
		Type result = null;
		try
		{
			Type[] array = LoadTypesFromAssembly(assm);
			Type[] array2 = array;
			foreach (Type type in array2)
			{
				if (type.GUID == classId)
				{
					result = type;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16840919u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Failed to scan the assembly {0} for the type with id {1}: {2}", assm.FullName, classId.ToString(), ex);
		}
		return result;
	}
}
