using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Administration;

namespace System.Data
{
	// Token: 0x02000017 RID: 23
	internal sealed class TypeMap
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00003430 File Offset: 0x00001630
		public void Add<T>()
		{
			this.Add(typeof(T));
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003444 File Offset: 0x00001644
		public void Add(Type type)
		{
			SPFarm local = SPFarm.Local;
			if (null != local && local.ServerDebugFlags.Contains(53021))
			{
				this._types[type.FullName + ", " + TypeMap.RemoveVersionIdentifier(type.Assembly.FullName)] = type;
				TypeForwardedFromAttribute typeForwardedFromAttribute = type.GetCustomAttribute(typeof(TypeForwardedFromAttribute)) as TypeForwardedFromAttribute;
				if (typeForwardedFromAttribute != null)
				{
					this._types[type.FullName + ", " + TypeMap.RemoveVersionIdentifier(typeForwardedFromAttribute.AssemblyFullName)] = type;
					return;
				}
			}
			else
			{
				this._types.Add(TypeMap.BuildKey(type.FullName, type.Assembly.GetName()), type);
				Attribute customAttribute = type.GetCustomAttribute(typeof(TypeForwardedFromAttribute));
				TypeForwardedFromAttribute typeForwardedFromAttribute2 = customAttribute as TypeForwardedFromAttribute;
				if (typeForwardedFromAttribute2 != null)
				{
					this._types.Add(TypeMap.BuildKey(type.FullName, new AssemblyName(typeForwardedFromAttribute2.AssemblyFullName)), type);
				}
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003544 File Offset: 0x00001744
		public bool Contains(string typeName, AssemblyName assemblyName)
		{
			SPFarm local = SPFarm.Local;
			if (null != local && local.ServerDebugFlags.Contains(53021))
			{
				assemblyName = (AssemblyName)assemblyName.Clone();
				assemblyName.Version = null;
				return this._types.ContainsKey(typeName + ", " + assemblyName.ToString());
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			return this._types.ContainsKey(TypeMap.BuildKey(typeName, assemblyName));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000035D8 File Offset: 0x000017D8
		public static string BuildKey(string typeName, AssemblyName assemblyName)
		{
			AssemblyName assemblyName2 = new AssemblyName(assemblyName.FullName)
			{
				Version = null
			};
			return string.Format("{0}, {1}", typeName, assemblyName2.FullName);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000360C File Offset: 0x0000180C
		private static string RemoveVersionIdentifier(string assemblyName)
		{
			return new AssemblyName(assemblyName)
			{
				Version = null
			}.ToString();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003630 File Offset: 0x00001830
		public bool TryLookupType(string typeName, out Type type)
		{
			TypeInAssembly typeInAssembly = TypeNameParser.ParseAssemblyQualifiedName(typeName);
			AssemblyName assemblyName = (AssemblyName)typeInAssembly.AssemblyNameText.Clone();
			assemblyName.Version = null;
			return this._types.TryGetValue(typeInAssembly.TypeNameText + ", " + assemblyName.ToString(), out type);
		}

		// Token: 0x04000021 RID: 33
		private readonly Dictionary<string, Type> _types = new Dictionary<string, Type>();
	}
}
