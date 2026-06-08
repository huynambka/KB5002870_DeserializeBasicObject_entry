using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Reflection;

namespace System.Data;

public class TypeNameParser
{
	private static readonly Dictionary<string, Type> _defaultSimpleNameMappings = GetDefaultSimpleNameMap();

	public static ITypeNameParser Default => TypeNameParserImpl.Default;

	private static void AddToMap(Type type, Dictionary<string, Type> map)
	{
		map.Add(type.FullName, type);
	}

	private static Dictionary<string, Type> GetDefaultSimpleNameMap()
	{
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		AddToMap(typeof(SqlBinary), dictionary);
		AddToMap(typeof(SqlBoolean), dictionary);
		AddToMap(typeof(SqlByte), dictionary);
		AddToMap(typeof(SqlBytes), dictionary);
		AddToMap(typeof(SqlChars), dictionary);
		AddToMap(typeof(SqlDateTime), dictionary);
		AddToMap(typeof(SqlDecimal), dictionary);
		AddToMap(typeof(SqlDouble), dictionary);
		AddToMap(typeof(SqlGuid), dictionary);
		AddToMap(typeof(SqlInt16), dictionary);
		AddToMap(typeof(SqlInt32), dictionary);
		AddToMap(typeof(SqlInt64), dictionary);
		AddToMap(typeof(SqlMoney), dictionary);
		AddToMap(typeof(SqlSingle), dictionary);
		AddToMap(typeof(SqlString), dictionary);
		dictionary.Add("Type", typeof(Type));
		return dictionary;
	}

	public static TypeInAssembly ParseAssemblyQualifiedName(string assemblyQualifiedName)
	{
		assemblyQualifiedName = assemblyQualifiedName?.Trim();
		if (string.IsNullOrEmpty(assemblyQualifiedName))
		{
			throw new ArgumentOutOfRangeException("assemblyQualifiedName");
		}
		int num = 0;
		for (int i = 0; i < assemblyQualifiedName.Length; i++)
		{
			switch (assemblyQualifiedName[i])
			{
			case '[':
				num = checked(num + 1);
				break;
			case ']':
				num = checked(num - 1);
				break;
			case ',':
			{
				if (num != 0)
				{
					break;
				}
				string typeName = assemblyQualifiedName.Substring(0, i).Trim();
				string text = assemblyQualifiedName.Substring(i + 1);
				string[] array = text.Split(',');
				if (array[0].IndexOf('=') >= 0)
				{
					throw new ArgumentOutOfRangeException("assemblyQualifiedName");
				}
				for (i = 1; i < array.Length; i++)
				{
					string text2 = array[i].Trim();
					if (!text2.StartsWith("Version=", StringComparison.Ordinal) && !text2.StartsWith("Culture=", StringComparison.Ordinal) && !text2.StartsWith("PublicKeyToken=", StringComparison.Ordinal))
					{
						throw new ArgumentOutOfRangeException("assemblyQualifiedName");
					}
				}
				return new TypeInAssembly(typeName, new AssemblyName(text));
			}
			}
		}
		if (num != 0)
		{
			throw new ArgumentOutOfRangeException("assemblyQualifiedName");
		}
		_defaultSimpleNameMappings.TryGetValue(assemblyQualifiedName, out var value);
		value = value ?? typeof(object);
		return new TypeInAssembly(value.FullName, SimplifyAssemblyName(value.Assembly.GetName()));
	}

	private static AssemblyName SimplifyAssemblyName(AssemblyName assemblyName)
	{
		AssemblyName assemblyName2 = new AssemblyName(assemblyName.Name);
		assemblyName2.Version = assemblyName.Version;
		assemblyName2.CultureInfo = assemblyName.CultureInfo;
		assemblyName2.SetPublicKeyToken(assemblyName.GetPublicKeyToken());
		return assemblyName2;
	}
}
