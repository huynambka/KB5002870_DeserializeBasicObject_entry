using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

namespace AbsBlobStore;

public static class Rand
{
	private static Random _random = new Random(247534372);

	private static readonly RNGCryptoServiceProvider RngCryptoServiceProvider = new RNGCryptoServiceProvider();

	public static Random Random => _random;

	public static void SeedRandom(int seed)
	{
		_random = new Random(seed);
	}

	public static ulong RandUInt64()
	{
		byte[] array = new byte[8];
		_random.NextBytes(array);
		return BitConverter.ToUInt64(array, 0);
	}

	public static long RandInt64()
	{
		byte[] array = new byte[8];
		_random.NextBytes(array);
		return BitConverter.ToInt64(array, 0);
	}

	public static ulong RandUInt32()
	{
		byte[] array = new byte[4];
		_random.NextBytes(array);
		return BitConverter.ToUInt32(array, 0);
	}

	public static uint RandUInt32(uint rangeMax)
	{
		byte[] array = new byte[4];
		uint num;
		do
		{
			RngCryptoServiceProvider.GetBytes(array);
			num = BitConverter.ToUInt32(array, 0);
		}
		while (!IsInFairRange(num, rangeMax));
		return num % rangeMax;
	}

	public static ulong RandUInt64(ulong rangeMax)
	{
		byte[] array = new byte[8];
		ulong num;
		do
		{
			RngCryptoServiceProvider.GetBytes(array);
			num = BitConverter.ToUInt64(array, 0);
		}
		while (!IsInFairRange(num, rangeMax));
		return num % rangeMax;
	}

	private static bool IsInFairRange(uint number, uint rangeMax)
	{
		uint num = uint.MaxValue / rangeMax;
		return number < checked(rangeMax * num);
	}

	private static bool IsInFairRange(ulong number, ulong rangeMax)
	{
		ulong num = ulong.MaxValue / rangeMax;
		return number < checked(rangeMax * num);
	}

	public static T SelectRandomlyFromList<T>(IList<T> array)
	{
		if (array.Count == 0)
		{
			return default(T);
		}
		return array[Random.Next(0, array.Count)];
	}

	public static T SelectRandomlyFromCollection<T>(ICollection<T> collection)
	{
		if (collection.Count == 0)
		{
			return default(T);
		}
		return collection.ElementAt(Random.Next(0, collection.Count));
	}

	public static T SelectRandomlyFromEnumerable<T>(IEnumerable<T> enumerable)
	{
		int num = enumerable.Count();
		if (num == 0)
		{
			return default(T);
		}
		return enumerable.ElementAt(Random.Next(0, num));
	}

	public static void ShuffleList<T>(IList<T> list)
	{
		checked
		{
			for (int num = list.Count - 1; num > 1; num--)
			{
				int index = _random.Next(num);
				T value = list[num];
				list[num] = list[index];
				list[index] = value;
			}
		}
	}

	public static void WriteRandomBytes(Stream stream, int length)
	{
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		byte[] array = new byte[4096];
		while (length > 0)
		{
			Random.NextBytes(array);
			int num = Math.Min(length, array.Length);
			binaryWriter.Write(array, 0, num);
			length = checked(length - num);
		}
		binaryWriter.Flush();
	}

	public static byte[] RandomByteArray(int minLength, int maxLength)
	{
		byte[] array = new byte[Random.Next(minLength, maxLength)];
		Random.NextBytes(array);
		return array;
	}

	public static List<T> RandomList<T>(int minLength, int maxLength)
	{
		int count = Random.Next(minLength, maxLength);
		return new List<T>(from x in Enumerable.Repeat(0, count)
			select RandomValue<T>(new object[0]));
	}

	public static T RandomValue<T>(params object[] excludeValues)
	{
		if (excludeValues.Length == 0)
		{
			return (T)RandomValue(typeof(T));
		}
		T value;
		do
		{
			value = (T)RandomValue(typeof(T));
		}
		while (Array.Find(excludeValues, (object valuePred) => Utils.CompareObjects(valuePred, value)) != null);
		return value;
	}

	public static object RandomValue(Type type)
	{
		checked
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
			{
				Type type2 = type.GetGenericArguments()[0];
				object obj = Activator.CreateInstance(type);
				MethodInfo method = type.GetMethod("Add", new Type[1] { type2 });
				int num = Random.Next(0, 30);
				for (int i = 0; i < num; i++)
				{
					method.Invoke(obj, new object[1] { RandomValue(type2) });
				}
				return obj;
			}
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IDictionary<, >))
			{
				Type type3 = type.GetGenericArguments()[0];
				Type type4 = type.GetGenericArguments()[1];
				object obj2 = Activator.CreateInstance(typeof(Dictionary<, >).MakeGenericType(type3, type4));
				MethodInfo method2 = type.GetMethod("Add", new Type[2] { type3, type4 });
				int num2 = Random.Next(0, 30);
				for (int j = 0; j < num2; j++)
				{
					method2.Invoke(obj2, new object[2]
					{
						RandomValue(type3),
						RandomValue(type4)
					});
				}
				return obj2;
			}
			if (type.IsEnum)
			{
				AutoRandomEnumAttribute singleCustomAttribute = Utils.GetSingleCustomAttribute<AutoRandomEnumAttribute>(type);
				if (singleCustomAttribute != null)
				{
					List<FieldInfo> list = new List<FieldInfo>();
					FieldInfo[] fields = type.GetFields();
					foreach (FieldInfo fieldInfo in fields)
					{
						if (Utils.GetSingleCustomAttribute<ExcludeAndBeyondFromRandomAttribute>(fieldInfo) != null)
						{
							break;
						}
						if (!fieldInfo.IsSpecialName && Utils.GetSingleCustomAttribute<ExcludeFromRandomAttribute>(fieldInfo) == null)
						{
							list.Add(fieldInfo);
						}
					}
					FieldInfo fieldInfo2 = SelectRandomlyFromList(list);
					if (fieldInfo2 == null)
					{
						return Activator.CreateInstance(type);
					}
					return fieldInfo2.GetValue(type);
				}
			}
			if (!type.IsPrimitive)
			{
				AutoRandomFromDerivedAttribute singleCustomAttribute2 = Utils.GetSingleCustomAttribute<AutoRandomFromDerivedAttribute>(type);
				if (singleCustomAttribute2 != null)
				{
					Type type5 = SelectRandomlyFromList(singleCustomAttribute2.DerivedTypes);
					return RandomValue(type5);
				}
				AutoRandomUsingConstructorAttribute singleCustomAttribute3 = Utils.GetSingleCustomAttribute<AutoRandomUsingConstructorAttribute>(type);
				if (singleCustomAttribute3 != null)
				{
					List<ConstructorInfo> list2 = new List<ConstructorInfo>();
					ConstructorInfo[] constructors = type.GetConstructors();
					foreach (ConstructorInfo constructorInfo in constructors)
					{
						AutoRandomConstructorAttribute singleCustomAttribute4 = Utils.GetSingleCustomAttribute<AutoRandomConstructorAttribute>(constructorInfo);
						if (singleCustomAttribute4 != null)
						{
							list2.Add(constructorInfo);
						}
					}
					if (list2.Count == 0)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "No constructors tagged for use in random value generation on type '{0}'", new object[1] { type.Name }));
					}
					ConstructorInfo constructorInfo2 = SelectRandomlyFromList(list2);
					object[] array = new object[constructorInfo2.GetParameters().Length];
					int num3 = 0;
					ParameterInfo[] parameters = constructorInfo2.GetParameters();
					foreach (ParameterInfo parameterInfo in parameters)
					{
						array[num3] = RandomValue(parameterInfo.ParameterType);
						num3++;
					}
					return Activator.CreateInstance(type, array);
				}
			}
			if (type == typeof(long))
			{
				return RandInt64();
			}
			if (type == typeof(int))
			{
				return (int)(RandInt64() >> 32);
			}
			if (type == typeof(short))
			{
				return (short)(RandInt64() >> 48);
			}
			if (type == typeof(ulong))
			{
				return RandUInt64();
			}
			if (type == typeof(uint))
			{
				return (uint)(RandUInt64() >> 32);
			}
			if (type == typeof(ushort))
			{
				return (ushort)(RandUInt64() >> 48);
			}
			if (type == typeof(byte))
			{
				return (uint)(RandUInt64() >> 56);
			}
		}
		if (type == typeof(bool))
		{
			return _random.Next() % 2 == 0;
		}
		if (type == typeof(byte[]))
		{
			return RandomByteArray(0, 4096);
		}
		if (type == typeof(Guid))
		{
			return CreateCryptoGuid();
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "No rules for random value generation on type '{0}'", new object[1] { type.Name }));
	}

	private static Guid CreateCryptoGuid()
	{
		byte[] array = new byte[16];
		RngCryptoServiceProvider.GetBytes(array);
		checked
		{
			array[7] = (byte)((array[7] | 0x40) & 0x4F);
			array[8] = (byte)((array[8] | 0x80) & 0xBF);
			return new Guid(array);
		}
	}
}
