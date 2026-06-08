using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

internal class SPProtectData
{
	[SuppressUnmanagedCodeSecurity]
	private class UnsafeNativeMethods
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct DATA_BLOB
		{
			public int size;

			public IntPtr data;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CRYPTPROTECT_PROMPTSTRUCT
		{
			public int size;

			public int promptFlags;

			public IntPtr hwndApp;

			public string prompt;
		}

		[DllImport("Crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptProtectData(ref DATA_BLOB dataId, string dataDescription, ref DATA_BLOB optionalEntropy, IntPtr reserved, ref CRYPTPROTECT_PROMPTSTRUCT promptStruct, int flags, ref DATA_BLOB dataOut);

		[DllImport("Crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptUnprotectData(ref DATA_BLOB dataIn, string dataDescription, ref DATA_BLOB optionalEntropy, IntPtr reserved, ref CRYPTPROTECT_PROMPTSTRUCT promptStruct, int flags, ref DATA_BLOB dataOut);
	}

	private const int CRYPTPROTECT_UI_FORBIDDEN = 1;

	private const int CRYPTPROTECT_LOCAL_MACHINE = 4;

	private static IntPtr nullPtr = (IntPtr)0;

	internal static byte[] Encrypt(byte[] plainText, byte[] optionalEntropy)
	{
		bool flag = false;
		UnsafeNativeMethods.DATA_BLOB dataId = default(UnsafeNativeMethods.DATA_BLOB);
		UnsafeNativeMethods.DATA_BLOB dataOut = default(UnsafeNativeMethods.DATA_BLOB);
		UnsafeNativeMethods.DATA_BLOB optionalEntropy2 = default(UnsafeNativeMethods.DATA_BLOB);
		UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT ps = default(UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT);
		InitPromptstruct(ref ps);
		try
		{
			try
			{
				int num = plainText.Length;
				dataId.data = Marshal.AllocHGlobal(num);
				if (IntPtr.Zero == dataId.data)
				{
					throw new Exception("Unable to allocate plaintext buffer.");
				}
				dataId.size = num;
				Marshal.Copy(plainText, 0, dataId.data, num);
			}
			catch (Exception ex)
			{
				throw new Exception("Exception marshalling data. " + ex.Message);
			}
			int flags = 5;
			if (optionalEntropy == null)
			{
				optionalEntropy = new byte[0];
			}
			try
			{
				int num2 = optionalEntropy.Length;
				optionalEntropy2.data = Marshal.AllocHGlobal(optionalEntropy.Length);
				if (IntPtr.Zero == optionalEntropy2.data)
				{
					throw new Exception("Unable to allocate entropy data buffer.");
				}
				Marshal.Copy(optionalEntropy, 0, optionalEntropy2.data, num2);
				optionalEntropy2.size = num2;
			}
			catch (Exception ex2)
			{
				throw new Exception("Exception entropy marshalling data. " + ex2.Message);
			}
			if (!UnsafeNativeMethods.CryptProtectData(ref dataId, "", ref optionalEntropy2, IntPtr.Zero, ref ps, flags, ref dataOut))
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
			if (IntPtr.Zero != dataId.data)
			{
				Marshal.FreeHGlobal(dataId.data);
			}
			if (IntPtr.Zero != optionalEntropy2.data)
			{
				Marshal.FreeHGlobal(optionalEntropy2.data);
			}
		}
		byte[] array = new byte[dataOut.size];
		Marshal.Copy(dataOut.data, array, 0, dataOut.size);
		Marshal.FreeHGlobal(dataOut.data);
		return array;
	}

	internal static byte[] Decrypt(byte[] cipherText, byte[] optionalEntropy)
	{
		bool flag = false;
		UnsafeNativeMethods.DATA_BLOB dataOut = default(UnsafeNativeMethods.DATA_BLOB);
		UnsafeNativeMethods.DATA_BLOB dataIn = default(UnsafeNativeMethods.DATA_BLOB);
		UnsafeNativeMethods.DATA_BLOB optionalEntropy2 = default(UnsafeNativeMethods.DATA_BLOB);
		UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT ps = default(UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT);
		InitPromptstruct(ref ps);
		try
		{
			try
			{
				int num = cipherText.Length;
				dataIn.data = Marshal.AllocHGlobal(num);
				if (IntPtr.Zero == dataIn.data)
				{
					throw new Exception("Unable to allocate cipherText buffer.");
				}
				dataIn.size = num;
				Marshal.Copy(cipherText, 0, dataIn.data, dataIn.size);
			}
			catch (Exception ex)
			{
				throw new Exception("Exception marshalling data. " + ex.Message);
			}
			int flags = 5;
			if (optionalEntropy == null)
			{
				optionalEntropy = new byte[0];
			}
			try
			{
				int num2 = optionalEntropy.Length;
				optionalEntropy2.data = Marshal.AllocHGlobal(num2);
				if (IntPtr.Zero == optionalEntropy2.data)
				{
					throw new Exception("Unable to allocate entropy buffer.");
				}
				optionalEntropy2.size = num2;
				Marshal.Copy(optionalEntropy, 0, optionalEntropy2.data, num2);
			}
			catch (Exception ex2)
			{
				throw new Exception("Exception entropy marshalling data. " + ex2.Message);
			}
			if (!UnsafeNativeMethods.CryptUnprotectData(ref dataIn, null, ref optionalEntropy2, IntPtr.Zero, ref ps, flags, ref dataOut))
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
			if (IntPtr.Zero != dataIn.data)
			{
				Marshal.FreeHGlobal(dataIn.data);
			}
			if (IntPtr.Zero != optionalEntropy2.data)
			{
				Marshal.FreeHGlobal(optionalEntropy2.data);
			}
		}
		byte[] array = new byte[dataOut.size];
		Marshal.Copy(dataOut.data, array, 0, dataOut.size);
		Marshal.FreeHGlobal(dataOut.data);
		return array;
	}

	private static void InitPromptstruct(ref UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT ps)
	{
		ps.size = Marshal.SizeOf(typeof(UnsafeNativeMethods.CRYPTPROTECT_PROMPTSTRUCT));
		ps.promptFlags = 0;
		ps.hwndApp = nullPtr;
		ps.prompt = null;
	}
}
