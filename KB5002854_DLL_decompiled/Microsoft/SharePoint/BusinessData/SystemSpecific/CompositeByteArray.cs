using System;
using System.Collections.Generic;
using Microsoft.BusinessData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific;

internal static class CompositeByteArray
{
	public const int IntByteBlockSize = 4;

	public static byte[] Pack(byte[] assembly)
	{
		return Pack(assembly, null);
	}

	public static byte[] Pack(byte[] assembly, IList<byte[]> assemblies)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		int num = assembly.Length;
		if (assemblies != null)
		{
			foreach (byte[] assembly2 in assemblies)
			{
				if (assembly2 != null && assembly2.Length != 0)
				{
					num += assembly2.Length;
				}
			}
		}
		List<byte> list = new List<byte>(num);
		list.AddRange(ConvertIntToByteArray(assembly.Length));
		list.AddRange(assembly);
		assembly = null;
		if (assemblies != null)
		{
			foreach (byte[] assembly3 in assemblies)
			{
				if (assembly3 != null && assembly3.Length != 0)
				{
					list.AddRange(ConvertIntToByteArray(assembly3.Length));
					list.AddRange(assembly3);
				}
			}
			assemblies = null;
		}
		return list.ToArray();
	}

	public static byte[] Unpack(byte[] block)
	{
		IList<byte[]> dependentAssemblies;
		return Unpack(block, out dependentAssemblies);
	}

	public static byte[] Unpack(byte[] block, out IList<byte[]> dependentAssemblies)
	{
		if (block == null)
		{
			throw new ArgumentNullException("block");
		}
		byte[] array = null;
		dependentAssemblies = new List<byte[]>(1);
		int num = 0;
		EnsurePackedBlockSize(block, num, 4);
		byte[] array2 = new byte[4];
		Array.Copy(block, num, array2, 0, 4);
		int num2 = ConvertByteArrayToInt(array2);
		num += 4;
		EnsurePackedBlockSize(block, num, num2);
		array = new byte[num2];
		Array.Copy(block, num, array, 0, num2);
		for (num += num2; num < block.Length; num += num2)
		{
			EnsurePackedBlockSize(block, num, 4);
			array2 = new byte[4];
			Array.Copy(block, num, array2, 0, 4);
			num2 = ConvertByteArrayToInt(array2);
			num += 4;
			EnsurePackedBlockSize(block, num, num2);
			byte[] array3 = new byte[num2];
			Array.Copy(block, num, array3, 0, num2);
			dependentAssemblies.Add(array3);
		}
		return array;
	}

	public static string PackBase64(byte[] assembly)
	{
		return PackBase64(assembly, null);
	}

	public static string PackBase64(byte[] assembly, IList<byte[]> assemblies)
	{
		return Convert.ToBase64String(Pack(assembly, assemblies));
	}

	public static byte[] UnpackBase64(string packedAssemblies)
	{
		IList<byte[]> dependentAssemblies;
		return UnpackBase64(packedAssemblies, out dependentAssemblies);
	}

	public static byte[] UnpackBase64(string packedAssemblies, out IList<byte[]> dependentAssemblies)
	{
		if (packedAssemblies == null)
		{
			throw new ArgumentNullException("packedAssemblies");
		}
		byte[] block = Convert.FromBase64String(packedAssemblies);
		return Unpack(block, out dependentAssemblies);
	}

	public static byte[] ConvertIntToByteArray(int intValue)
	{
		byte[] array = new byte[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = (byte)((intValue >> i * 8) & 0xFF);
		}
		return array;
	}

	public static int ConvertByteArrayToInt(byte[] block)
	{
		if (block == null)
		{
			throw new ArgumentNullException("block");
		}
		if (block.Length != 4)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_CompositeByteArray_cs1"));
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			int num2 = block[i];
			num += (num2 & 0xFF) << i * 8;
		}
		return num;
	}

	private static void EnsurePackedBlockSize(byte[] block, int currentPosition, int size)
	{
		if (block.Length < currentPosition + size)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_CompositeByteArray_cs2"));
		}
	}
}
