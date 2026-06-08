using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020A1 RID: 8353
	internal class SPProtectData
	{
		// Token: 0x06014883 RID: 84099 RVA: 0x007F36F0 File Offset: 0x007F18F0
		internal static byte[] Encrypt(byte[] plainText, byte[] optionalEntropy)
		{
			SPProtectData.UnsafeNativeMethods.DATA_BLOB data_BLOB = default(SPProtectData.UnsafeNativeMethods.DATA_BLOB);
			SPProtectData.UnsafeNativeMethods.DATA_BLOB data_BLOB2 = default(SPProtectData.UnsafeNativeMethods.DATA_BLOB);
			SPProtectData.UnsafeNativeMethods.DATA_BLOB data_BLOB3 = default(SPProtectData.UnsafeNativeMethods.DATA_BLOB);
			SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT cryptprotect_PROMPTSTRUCT = default(SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT);
			SPProtectData.InitPromptstruct(ref cryptprotect_PROMPTSTRUCT);
			try
			{
				try
				{
					int num = plainText.Length;
					data_BLOB.data = Marshal.AllocHGlobal(num);
					if (IntPtr.Zero == data_BLOB.data)
					{
						throw new Exception("Unable to allocate plaintext buffer.");
					}
					data_BLOB.size = num;
					Marshal.Copy(plainText, 0, data_BLOB.data, num);
				}
				catch (Exception ex)
				{
					throw new Exception("Exception marshalling data. " + ex.Message);
				}
				int num2 = 5;
				if (optionalEntropy == null)
				{
					optionalEntropy = new byte[0];
				}
				try
				{
					int num3 = optionalEntropy.Length;
					data_BLOB3.data = Marshal.AllocHGlobal(optionalEntropy.Length);
					if (IntPtr.Zero == data_BLOB3.data)
					{
						throw new Exception("Unable to allocate entropy data buffer.");
					}
					Marshal.Copy(optionalEntropy, 0, data_BLOB3.data, num3);
					data_BLOB3.size = num3;
				}
				catch (Exception ex2)
				{
					throw new Exception("Exception entropy marshalling data. " + ex2.Message);
				}
				if (!SPProtectData.UnsafeNativeMethods.CryptProtectData(ref data_BLOB, "", ref data_BLOB3, IntPtr.Zero, ref cryptprotect_PROMPTSTRUCT, num2, ref data_BLOB2))
				{
					throw new Exception("Encryption failed.");
				}
			}
			catch (Exception ex3)
			{
				throw new Exception("Exception encrypting. " + ex3.Message);
			}
			finally
			{
				if (IntPtr.Zero != data_BLOB.data)
				{
					Marshal.FreeHGlobal(data_BLOB.data);
				}
				if (IntPtr.Zero != data_BLOB3.data)
				{
					Marshal.FreeHGlobal(data_BLOB3.data);
				}
			}
			byte[] array = new byte[data_BLOB2.size];
			Marshal.Copy(data_BLOB2.data, array, 0, data_BLOB2.size);
			Marshal.FreeHGlobal(data_BLOB2.data);
			return array;
		}

		// Token: 0x06014884 RID: 84100 RVA: 0x007F391C File Offset: 0x007F1B1C
		internal static byte[] Decrypt(byte[] cipherText, byte[] optionalEntropy)
		{
			SPProtectData.UnsafeNativeMethods.DATA_BLOB data_BLOB = default(SPProtectData.UnsafeNativeMethods.DATA_BLOB);
			SPProtectData.UnsafeNativeMethods.DATA_BLOB data_BLOB2 = default(SPProtectData.UnsafeNativeMethods.DATA_BLOB);
			SPProtectData.UnsafeNativeMethods.DATA_BLOB data_BLOB3 = default(SPProtectData.UnsafeNativeMethods.DATA_BLOB);
			SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT cryptprotect_PROMPTSTRUCT = default(SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT);
			SPProtectData.InitPromptstruct(ref cryptprotect_PROMPTSTRUCT);
			try
			{
				try
				{
					int num = cipherText.Length;
					data_BLOB2.data = Marshal.AllocHGlobal(num);
					if (IntPtr.Zero == data_BLOB2.data)
					{
						throw new Exception("Unable to allocate cipherText buffer.");
					}
					data_BLOB2.size = num;
					Marshal.Copy(cipherText, 0, data_BLOB2.data, data_BLOB2.size);
				}
				catch (Exception ex)
				{
					throw new Exception("Exception marshalling data. " + ex.Message);
				}
				int num2 = 5;
				if (optionalEntropy == null)
				{
					optionalEntropy = new byte[0];
				}
				try
				{
					int num3 = optionalEntropy.Length;
					data_BLOB3.data = Marshal.AllocHGlobal(num3);
					if (IntPtr.Zero == data_BLOB3.data)
					{
						throw new Exception("Unable to allocate entropy buffer.");
					}
					data_BLOB3.size = num3;
					Marshal.Copy(optionalEntropy, 0, data_BLOB3.data, num3);
				}
				catch (Exception ex2)
				{
					throw new Exception("Exception entropy marshalling data. " + ex2.Message);
				}
				if (!SPProtectData.UnsafeNativeMethods.CryptUnprotectData(ref data_BLOB2, null, ref data_BLOB3, IntPtr.Zero, ref cryptprotect_PROMPTSTRUCT, num2, ref data_BLOB))
				{
					throw new Exception("Decryption failed.");
				}
			}
			catch (Exception ex3)
			{
				throw new Exception("Exception decrypting. " + ex3.Message);
			}
			finally
			{
				if (IntPtr.Zero != data_BLOB2.data)
				{
					Marshal.FreeHGlobal(data_BLOB2.data);
				}
				if (IntPtr.Zero != data_BLOB3.data)
				{
					Marshal.FreeHGlobal(data_BLOB3.data);
				}
			}
			byte[] array = new byte[data_BLOB.size];
			Marshal.Copy(data_BLOB.data, array, 0, data_BLOB.size);
			Marshal.FreeHGlobal(data_BLOB.data);
			return array;
		}

		// Token: 0x06014885 RID: 84101 RVA: 0x007F3B48 File Offset: 0x007F1D48
		private static void InitPromptstruct(ref SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT ps)
		{
			ps.size = Marshal.SizeOf(typeof(SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT));
			ps.promptFlags = 0;
			ps.hwndApp = SPProtectData.nullPtr;
			ps.prompt = null;
		}

		// Token: 0x0400D690 RID: 54928
		private const int CRYPTPROTECT_UI_FORBIDDEN = 1;

		// Token: 0x0400D691 RID: 54929
		private const int CRYPTPROTECT_LOCAL_MACHINE = 4;

		// Token: 0x0400D692 RID: 54930
		private static IntPtr nullPtr = (IntPtr)0;

		// Token: 0x020020A2 RID: 8354
		[SuppressUnmanagedCodeSecurity]
		private class UnsafeNativeMethods
		{
			// Token: 0x06014888 RID: 84104
			[DllImport("Crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptProtectData(ref SPProtectData.UnsafeNativeMethods.DATA_BLOB dataId, string dataDescription, ref SPProtectData.UnsafeNativeMethods.DATA_BLOB optionalEntropy, IntPtr reserved, ref SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT promptStruct, int flags, ref SPProtectData.UnsafeNativeMethods.DATA_BLOB dataOut);

			// Token: 0x06014889 RID: 84105
			[DllImport("Crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptUnprotectData(ref SPProtectData.UnsafeNativeMethods.DATA_BLOB dataIn, string dataDescription, ref SPProtectData.UnsafeNativeMethods.DATA_BLOB optionalEntropy, IntPtr reserved, ref SPProtectData.UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT promptStruct, int flags, ref SPProtectData.UnsafeNativeMethods.DATA_BLOB dataOut);

			// Token: 0x020020A3 RID: 8355
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct DATA_BLOB
			{
				// Token: 0x0400D693 RID: 54931
				public int size;

				// Token: 0x0400D694 RID: 54932
				public IntPtr data;
			}

			// Token: 0x020020A4 RID: 8356
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CRYPTPROTECT_PROMPTSTRUCT
			{
				// Token: 0x0400D695 RID: 54933
				public int size;

				// Token: 0x0400D696 RID: 54934
				public int promptFlags;

				// Token: 0x0400D697 RID: 54935
				public IntPtr hwndApp;

				// Token: 0x0400D698 RID: 54936
				public string prompt;
			}
		}
	}
}
