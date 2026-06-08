using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Microsoft.Office.Server.Search.ClickPredict;

public abstract class TypeSerializer
{
	public static event EventHandler<TypeLookupEventArgs> TypeLookup;

	public static ICollection<Assembly> GetUniqueAssemblies(IEnumerable<Assembly> assemblies)
	{
		List<Assembly> list = new List<Assembly>();
		foreach (Assembly asm in assemblies)
		{
			Predicate<Assembly> match = (Assembly a) => a.FullName == asm.FullName;
			if (!list.Exists(match))
			{
				list.Add(asm);
			}
		}
		return list;
	}

	private static ICollection<Assembly> GetLocalReferences(Assembly assembly)
	{
		string currentDirectory = Environment.CurrentDirectory.ToUpperInvariant();
		List<Assembly> list = (from name in assembly.GetReferencedAssemblies()
			let a = Assembly.Load(name)
			where Path.GetDirectoryName(a.Location).ToUpperInvariant() == currentDirectory
			select a).ToList();
		List<Assembly> list2 = new List<Assembly>();
		foreach (Assembly item in list)
		{
			list2.AddRange(GetLocalReferences(item));
		}
		return GetUniqueAssemblies(list.Concat(list2));
	}

	private static void WriteTypeBinary(BinaryWriter writer, Type type)
	{
		writer.Write(type.Assembly.FullName);
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			writer.Write(genericTypeDefinition.FullName);
			Type[] genericArguments = type.GetGenericArguments();
			writer.Write(genericArguments.Length);
			Type[] array = genericArguments;
			foreach (Type type2 in array)
			{
				WriteTypeBinary(writer, type2);
			}
		}
		else
		{
			writer.Write(type.FullName);
			writer.Write(0);
		}
	}

	private static Type ReadTypeBinary(BinaryReader reader)
	{
		string assemblyName = reader.ReadString();
		AssemblyName assemblyName2 = new AssemblyName(assemblyName);
		string text = reader.ReadString();
		int num = reader.ReadInt32();
		Type[] array = new Type[num];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ReadTypeBinary(reader);
		}
		byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
		Assembly assembly = (from asm in AppDomain.CurrentDomain.GetAssemblies()
			where asm.GetName().Name == assemblyName2.Name && asm.GetName().GetPublicKeyToken().Select((byte b, int num2) => publicKeyToken[num2] == b)
				.All((bool b) => b)
			select asm).FirstOrDefault();
		if (assembly == null)
		{
			throw new TypeLoadException(string.Format(CultureInfo.InvariantCulture, "Failed to load type {0}.", new object[1] { text }));
		}
		TypeLookupEventArgs e = new TypeLookupEventArgs(assembly, text);
		OnTypeLookup(e);
		Type type = e.Type;
		if (type == null)
		{
			type = assembly.GetType(text);
		}
		if (array.Length > 0)
		{
			return type.MakeGenericType(array);
		}
		return type;
	}

	private static void IgnoreTypeBinary(BinaryReader reader)
	{
		reader.ReadString();
		reader.ReadString();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			IgnoreTypeBinary(reader);
		}
	}

	public static ICollection<Assembly> GetLocalReferencesOfAssemblies(IEnumerable<Assembly> assemblies)
	{
		string currentDirectory = Environment.CurrentDirectory.ToUpperInvariant();
		IEnumerable<Assembly> enumerable = assemblies.Where((Assembly asm) => Path.GetDirectoryName(asm.Location).ToUpperInvariant() == currentDirectory);
		foreach (Assembly assembly in assemblies)
		{
			enumerable = enumerable.Concat(GetLocalReferences(assembly));
		}
		return GetUniqueAssemblies(enumerable);
	}

	public static Assembly[] GetTypeParameterAssemblies(Type type)
	{
		return (from typeParam in type.GetGenericArguments()
			select typeParam.Assembly).ToArray();
	}

	public static void WriteAssembly(BinaryWriter writer, Assembly assembly)
	{
		if (!File.Exists(assembly.Location))
		{
			throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Could not find assembly file {0}.", new object[1] { assembly.Location }), assembly.Location);
		}
		byte[] array = File.ReadAllBytes(assembly.Location);
		writer.Write(assembly.FullName);
		writer.Write(array.Length);
		writer.Write(array);
	}

	public static void ReadAndLoadAssembly(BinaryReader reader)
	{
		string name = reader.ReadString();
		int count = reader.ReadInt32();
		byte[] rawAssembly = reader.ReadBytes(count);
		AppDomain currentDomain = AppDomain.CurrentDomain;
		try
		{
			if (!currentDomain.GetAssemblies().Any((Assembly asm) => asm.FullName == name))
			{
				currentDomain.Load(name);
			}
		}
		catch (FileNotFoundException)
		{
			currentDomain.Load(rawAssembly);
		}
	}

	public static void SkipAssembly(BinaryReader reader)
	{
		reader.ReadString();
		int count = reader.ReadInt32();
		reader.ReadBytes(count);
	}

	public static void WriteType(BinaryWriter writer, Type type)
	{
		WriteTypeBinary(writer, type);
	}

	public static Type ReadType(BinaryReader reader)
	{
		return ReadTypeBinary(reader);
	}

	public static void SkipType(BinaryReader reader)
	{
		IgnoreTypeBinary(reader);
	}

	protected static void OnTypeLookup(TypeLookupEventArgs e)
	{
		if (TypeSerializer.TypeLookup != null)
		{
			TypeSerializer.TypeLookup(null, e);
		}
	}
}
