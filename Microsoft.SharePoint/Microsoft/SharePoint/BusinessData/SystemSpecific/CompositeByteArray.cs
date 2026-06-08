using System;
using System.Collections.Generic;
using Microsoft.BusinessData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x02003757 RID: 14167
	internal static class CompositeByteArray
	{
		// Token: 0x06020CF3 RID: 134387 RVA: 0x00B5CCDB File Offset: 0x00B5AEDB
		public static byte[] Pack(byte[] assembly)
		{
			return CompositeByteArray.Pack(assembly, null);
		}

		// Token: 0x06020CF4 RID: 134388 RVA: 0x00B5CCE4 File Offset: 0x00B5AEE4
		public static byte[] Pack(byte[] assembly, IList<byte[]> assemblies)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			int num = assembly.Length;
			if (assemblies != null)
			{
				foreach (byte[] array in assemblies)
				{
					if (array != null && array.Length != 0)
					{
						num += array.Length;
					}
				}
			}
			List<byte> list = new List<byte>(num);
			list.AddRange(CompositeByteArray.ConvertIntToByteArray(assembly.Length));
			list.AddRange(assembly);
			assembly = null;
			if (assemblies != null)
			{
				foreach (byte[] array2 in assemblies)
				{
					if (array2 != null && array2.Length != 0)
					{
						list.AddRange(CompositeByteArray.ConvertIntToByteArray(array2.Length));
						list.AddRange(array2);
					}
				}
				assemblies = null;
			}
			return list.ToArray();
		}

		// Token: 0x06020CF5 RID: 134389 RVA: 0x00B5CDCC File Offset: 0x00B5AFCC
		public static byte[] Unpack(byte[] block)
		{
			IList<byte[]> list;
			return CompositeByteArray.Unpack(block, out list);
		}

		// Token: 0x06020CF6 RID: 134390 RVA: 0x00B5CDE4 File Offset: 0x00B5AFE4
		public static byte[] Unpack(byte[] block, out IList<byte[]> dependentAssemblies)
		{
			if (block == null)
			{
				throw new ArgumentNullException("block");
			}
			dependentAssemblies = new List<byte[]>(1);
			int i = 0;
			CompositeByteArray.EnsurePackedBlockSize(block, i, 4);
			byte[] array = new byte[4];
			Array.Copy(block, i, array, 0, 4);
			int num = CompositeByteArray.ConvertByteArrayToInt(array);
			i += 4;
			CompositeByteArray.EnsurePackedBlockSize(block, i, num);
			byte[] array2 = new byte[num];
			Array.Copy(block, i, array2, 0, num);
			for (i += num; i < block.Length; i += num)
			{
				CompositeByteArray.EnsurePackedBlockSize(block, i, 4);
				array = new byte[4];
				Array.Copy(block, i, array, 0, 4);
				num = CompositeByteArray.ConvertByteArrayToInt(array);
				i += 4;
				CompositeByteArray.EnsurePackedBlockSize(block, i, num);
				byte[] array3 = new byte[num];
				Array.Copy(block, i, array3, 0, num);
				dependentAssemblies.Add(array3);
			}
			return array2;
		}

		// Token: 0x06020CF7 RID: 134391 RVA: 0x00B5CEA1 File Offset: 0x00B5B0A1
		public static string PackBase64(byte[] assembly)
		{
			return CompositeByteArray.PackBase64(assembly, null);
		}

		// Token: 0x06020CF8 RID: 134392 RVA: 0x00B5CEAA File Offset: 0x00B5B0AA
		public static string PackBase64(byte[] assembly, IList<byte[]> assemblies)
		{
			return Convert.ToBase64String(CompositeByteArray.Pack(assembly, assemblies));
		}

		// Token: 0x06020CF9 RID: 134393 RVA: 0x00B5CEB8 File Offset: 0x00B5B0B8
		public static byte[] UnpackBase64(string packedAssemblies)
		{
			IList<byte[]> list;
			return CompositeByteArray.UnpackBase64(packedAssemblies, out list);
		}

		// Token: 0x06020CFA RID: 134394 RVA: 0x00B5CED0 File Offset: 0x00B5B0D0
		public static byte[] UnpackBase64(string packedAssemblies, out IList<byte[]> dependentAssemblies)
		{
			if (packedAssemblies == null)
			{
				throw new ArgumentNullException("packedAssemblies");
			}
			byte[] array = Convert.FromBase64String(packedAssemblies);
			return CompositeByteArray.Unpack(array, out dependentAssemblies);
		}

		// Token: 0x06020CFB RID: 134395 RVA: 0x00B5CEFC File Offset: 0x00B5B0FC
		public static byte[] ConvertIntToByteArray(int intValue)
		{
			byte[] array = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				array[i] = (byte)((intValue >> i * 8) & 255);
			}
			return array;
		}

		// Token: 0x06020CFC RID: 134396 RVA: 0x00B5CF30 File Offset: 0x00B5B130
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
				int num2 = (int)block[i];
				num += (num2 & 255) << i * 8;
			}
			return num;
		}

		// Token: 0x06020CFD RID: 134397 RVA: 0x00B5CF8A File Offset: 0x00B5B18A
		private static void EnsurePackedBlockSize(byte[] block, int currentPosition, int size)
		{
			if (block.Length < currentPosition + size)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_CompositeByteArray_cs2"));
			}
		}

		// Token: 0x0401AACE RID: 109262
		public const int IntByteBlockSize = 4;
	}
}
