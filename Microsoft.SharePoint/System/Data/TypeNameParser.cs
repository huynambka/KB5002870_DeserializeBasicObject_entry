using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Reflection;

namespace System.Data
{
	// Token: 0x02000023 RID: 35
	public class TypeNameParser
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004002 File Offset: 0x00002202
		public static ITypeNameParser Default
		{
			get
			{
				return TypeNameParserImpl.Default;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004009 File Offset: 0x00002209
		private static void AddToMap(Type type, Dictionary<string, Type> map)
		{
			map.Add(type.FullName, type);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004018 File Offset: 0x00002218
		private static Dictionary<string, Type> GetDefaultSimpleNameMap()
		{
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			TypeNameParser.AddToMap(typeof(SqlBinary), dictionary);
			TypeNameParser.AddToMap(typeof(SqlBoolean), dictionary);
			TypeNameParser.AddToMap(typeof(SqlByte), dictionary);
			TypeNameParser.AddToMap(typeof(SqlBytes), dictionary);
			TypeNameParser.AddToMap(typeof(SqlChars), dictionary);
			TypeNameParser.AddToMap(typeof(SqlDateTime), dictionary);
			TypeNameParser.AddToMap(typeof(SqlDecimal), dictionary);
			TypeNameParser.AddToMap(typeof(SqlDouble), dictionary);
			TypeNameParser.AddToMap(typeof(SqlGuid), dictionary);
			TypeNameParser.AddToMap(typeof(SqlInt16), dictionary);
			TypeNameParser.AddToMap(typeof(SqlInt32), dictionary);
			TypeNameParser.AddToMap(typeof(SqlInt64), dictionary);
			TypeNameParser.AddToMap(typeof(SqlMoney), dictionary);
			TypeNameParser.AddToMap(typeof(SqlSingle), dictionary);
			TypeNameParser.AddToMap(typeof(SqlString), dictionary);
			dictionary.Add("Type", typeof(Type));
			return dictionary;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004134 File Offset: 0x00002334
		public static TypeInAssembly ParseAssemblyQualifiedName(string assemblyQualifiedName)
		{
			assemblyQualifiedName = ((assemblyQualifiedName != null) ? assemblyQualifiedName.Trim() : null);
			if (string.IsNullOrEmpty(assemblyQualifiedName))
			{
				throw new ArgumentOutOfRangeException("assemblyQualifiedName");
			}
			int num = 0;
			for (int i = 0; i < assemblyQualifiedName.Length; i++)
			{
				char c = assemblyQualifiedName[i];
				if (c != ',')
				{
					checked
					{
						switch (c)
						{
						case '[':
							num++;
							break;
						case ']':
							num--;
							break;
						}
					}
				}
				else if (num == 0)
				{
					string text = assemblyQualifiedName.Substring(0, i).Trim();
					string text2 = assemblyQualifiedName.Substring(i + 1);
					string[] array = text2.Split(new char[] { ',' });
					if (array[0].IndexOf('=') >= 0)
					{
						throw new ArgumentOutOfRangeException("assemblyQualifiedName");
					}
					for (i = 1; i < array.Length; i++)
					{
						string text3 = array[i].Trim();
						if (!text3.StartsWith("Version=", StringComparison.Ordinal) && !text3.StartsWith("Culture=", StringComparison.Ordinal) && !text3.StartsWith("PublicKeyToken=", StringComparison.Ordinal))
						{
							throw new ArgumentOutOfRangeException("assemblyQualifiedName");
						}
					}
					return new TypeInAssembly(text, new AssemblyName(text2));
				}
			}
			if (num != 0)
			{
				throw new ArgumentOutOfRangeException("assemblyQualifiedName");
			}
			Type type;
			TypeNameParser._defaultSimpleNameMappings.TryGetValue(assemblyQualifiedName, out type);
			type = type ?? typeof(object);
			return new TypeInAssembly(type.FullName, TypeNameParser.SimplifyAssemblyName(type.Assembly.GetName()));
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000042A0 File Offset: 0x000024A0
		private static AssemblyName SimplifyAssemblyName(AssemblyName assemblyName)
		{
			AssemblyName assemblyName2 = new AssemblyName(assemblyName.Name);
			assemblyName2.Version = assemblyName.Version;
			assemblyName2.CultureInfo = assemblyName.CultureInfo;
			assemblyName2.SetPublicKeyToken(assemblyName.GetPublicKeyToken());
			return assemblyName2;
		}

		// Token: 0x0400003F RID: 63
		private static readonly Dictionary<string, Type> _defaultSimpleNameMappings = TypeNameParser.GetDefaultSimpleNameMap();
	}
}
