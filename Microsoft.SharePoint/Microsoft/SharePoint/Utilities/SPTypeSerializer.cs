using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200210A RID: 8458
	internal static class SPTypeSerializer
	{
		// Token: 0x06014C30 RID: 85040 RVA: 0x00800F40 File Offset: 0x007FF140
		public static string SerializeType(Type type)
		{
			return type.AssemblyQualifiedName;
		}

		// Token: 0x06014C31 RID: 85041 RVA: 0x00800F48 File Offset: 0x007FF148
		public static Type DeserializeType(string typeName, bool bThrowOnError)
		{
			Type type = null;
			if (!SPTypeSerializer.s_TypeMap.TryGetValue(typeName, out type))
			{
				try
				{
					type = Type.GetType(typeName, bThrowOnError);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8128320U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type '{0}' could not be deserialized. Exception: {1}", new object[]
					{
						typeName,
						ex.ToString()
					});
					throw;
				}
				if (type != null)
				{
					SPTypeSerializer.s_TypeMap[typeName] = type;
					SPTypeSerializer.s_TypeGuidMap[type.GUID] = type;
				}
			}
			if (bThrowOnError && type == null)
			{
				throw new TypeLoadException(string.Format("SPTypeDeserializer.DeserializeType: The type '{0}' could not be deserialized.", typeName));
			}
			return type;
		}

		// Token: 0x06014C32 RID: 85042 RVA: 0x00800FF4 File Offset: 0x007FF1F4
		public static Type DeserializeType(string typeName, Guid classId, bool bResolveMissingTypes)
		{
			ULS.SendTraceTag(1970102890U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Deserializing the type named {0} and with id {1}.", new object[]
			{
				typeName,
				classId.ToString()
			});
			Type type = null;
			try
			{
				type = SPTypeSerializer.DeserializeType(typeName, false);
			}
			catch (FileLoadException)
			{
				type = null;
			}
			if (type == null)
			{
				ULS.SendTraceTag(1970102891U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type could not be deserialized using the full, assembly qualifed name.  Checking for a variant of the type.", new object[]
				{
					typeName,
					classId.ToString()
				});
			}
			if (type == null || bResolveMissingTypes)
			{
				type = SPTypeSerializer.LoadNewestVersionOfType(classId, typeName, type);
			}
			ULS.SendTraceTag(1861839U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Completed deserializing the type named {0} and with id {1}.", new object[]
			{
				typeName,
				classId.ToString()
			});
			return type;
		}

		// Token: 0x06014C33 RID: 85043 RVA: 0x008010D8 File Offset: 0x007FF2D8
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
				foreach (Type type in ex.Types)
				{
					if (type != null)
					{
						list.Add(type);
					}
				}
				array = list.ToArray();
				foreach (Exception ex2 in ex.LoaderExceptions)
				{
					ULS.SendTraceTag(845248628U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TypeLoadException: {0}", new object[] { ex2.Message });
				}
			}
			return array;
		}

		// Token: 0x06014C34 RID: 85044 RVA: 0x00801194 File Offset: 0x007FF394
		internal static Type LoadNewestVersionOfType(Guid classId, string typeName)
		{
			return SPTypeSerializer.LoadNewestVersionOfType(classId, typeName, null);
		}

		// Token: 0x06014C35 RID: 85045 RVA: 0x008011A0 File Offset: 0x007FF3A0
		internal static Type LoadNewestVersionOfType(Guid classId, string typeName, Type typeOld)
		{
			ULS.SendTraceTag(1970102892U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Looking for the newest version of the type {0}.  TypeId = {1}", new object[]
			{
				typeName,
				classId.ToString()
			});
			Type type = null;
			string[] array = typeName.Split(new char[] { ',' });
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
					ULS.SendTraceTag(1970102893U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Found the type assembly: {0}.", new object[] { assembly.FullName });
					string text = array[0];
					type = assembly.GetType(text);
					if (type == null)
					{
						type = SPTypeSerializer.ScanAssemblyForTypeId(assembly, classId);
					}
					else
					{
						ULS.SendTraceTag(1970102894U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Found the type {0} in the assembly.", new object[] { type.FullName });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1681471334U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Cannot find the type assembly {0}: {1}", new object[]
				{
					array[1],
					ex
				});
			}
			if (type == null && classId != Guid.Empty)
			{
				ULS.SendTraceTag(1970102895U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type {0} could not be found in its specified assembly.  Scanning all assemblies that have been loaded in the current app domain.", new object[] { typeName });
				List<Assembly> list = new List<Assembly>();
				foreach (Assembly assembly2 in AppDomain.CurrentDomain.GetAssemblies())
				{
					list.Add(assembly2);
				}
				list.Sort(new SPTypeSerializer.AssemblyVersionComparer());
				foreach (Assembly assembly3 in list)
				{
					type = SPTypeSerializer.ScanAssemblyForTypeId(assembly3, classId);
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
					ULS.SendTraceTag(1970102896U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The type {0} (Id = {1}) could not be located in any loaded assembly.", new object[]
					{
						typeName,
						classId.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(1647928428U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "The type {0} (Id = {1}) could not be located in the newest version of the assembly ({2}) -- falling back to the preexisting version.", new object[]
					{
						typeName,
						classId.ToString(),
						(assembly == null) ? "(N/A)" : assembly.FullName
					});
					type = typeOld;
				}
			}
			return type;
		}

		// Token: 0x06014C36 RID: 85046 RVA: 0x0080144C File Offset: 0x007FF64C
		private static Type ScanAssemblyForTypeId(Assembly assm, Guid classId)
		{
			ULS.SendTraceTag(1970102897U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Scanning the assembly {0} for the type with id {1}.", new object[]
			{
				assm.FullName,
				classId.ToString()
			});
			Type type = null;
			try
			{
				Type[] array = SPTypeSerializer.LoadTypesFromAssembly(assm);
				foreach (Type type2 in array)
				{
					if (type2.GUID == classId)
					{
						type = type2;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16840919U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Failed to scan the assembly {0} for the type with id {1}: {2}", new object[]
				{
					assm.FullName,
					classId.ToString(),
					ex
				});
			}
			return type;
		}

		// Token: 0x0400D806 RID: 55302
		internal static SPVolatileCache<string, Type> s_TypeMap = new SPVolatileCache<string, Type>();

		// Token: 0x0400D807 RID: 55303
		internal static SPVolatileCache<Guid, Type> s_TypeGuidMap = new SPVolatileCache<Guid, Type>();

		// Token: 0x0200210B RID: 8459
		private class AssemblyVersionComparer : Comparer<Assembly>
		{
			// Token: 0x06014C38 RID: 85048 RVA: 0x0080153A File Offset: 0x007FF73A
			public override int Compare(Assembly x, Assembly y)
			{
				return x.GetName().Version.CompareTo(y.GetName().Version);
			}
		}
	}
}
