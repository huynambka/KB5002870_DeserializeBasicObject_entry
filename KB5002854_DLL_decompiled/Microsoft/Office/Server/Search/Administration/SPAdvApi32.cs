using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SPAdvApi32
{
	[SuppressUnmanagedCodeSecurity]
	internal class UnsafeNativeMethods
	{
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptAcquireContext(out IntPtr phProv, string pszContainer, string pszProvider, uint dwProvType, uint dwFlags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptReleaseContext(IntPtr hProv, uint dwFlags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptCreateHash(IntPtr hProv, uint Algid, IntPtr hKey, uint dwFlags, out IntPtr phHash);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDestroyHash(IntPtr hHash);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptHashData(IntPtr hHash, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, uint dwDataLen, uint dwFlags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDeriveKey(IntPtr hProv, uint Algid, IntPtr hBaseData, uint dwFlags, out IntPtr phKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDestroyKey(IntPtr hKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptExportKey(IntPtr hKey, IntPtr hExpKey, uint dwBlobType, uint dwFlags, [MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptImportKey(IntPtr hProv, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, uint dwDataLen, IntPtr hPubKey, uint dwFlags, out IntPtr phKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptGenKey(IntPtr hProv, uint Algid, uint dwFlags, out IntPtr phKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptEncrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [In][MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen, uint dwBufLen);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDecrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [In][MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen);

		[DllImport("Advapi32.dll", SetLastError = true)]
		internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, out uint data, ref uint length, uint flags);

		[DllImport("Advapi32.dll", SetLastError = true)]
		internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, [MarshalAs(UnmanagedType.LPArray)][Out] byte[] digest, ref uint length, uint flags);
	}

	private const string AdvApi = "Advapi32.dll";

	internal const uint ALG_CLASS_ANY = 0u;

	internal const uint ALG_CLASS_DATA_ENCRYPT = 24576u;

	internal const uint ALG_CLASS_HASH = 32768u;

	internal const uint ALG_CLASS_ALL = 57344u;

	internal const uint ALG_TYPE_ANY = 0u;

	internal const uint ALG_TYPE_BLOCK = 1536u;

	internal const uint ALG_SID_ANY = 0u;

	internal const uint ALG_SID_DES = 1u;

	internal const uint ALG_SID_3DES = 3u;

	internal const uint ALG_SID_3DES_112 = 9u;

	internal const uint ALG_SID_AES_128 = 14u;

	internal const uint ALG_SID_AES_192 = 15u;

	internal const uint ALG_SID_AES_256 = 16u;

	internal const uint ALG_SID_AES = 17u;

	internal const uint ALG_SID_MD5 = 3u;

	internal const uint ALG_SID_SHA = 4u;

	internal const uint ALG_SID_SHA1 = 4u;

	internal const uint ALG_SID_SHA_256 = 12u;

	internal const uint ALG_SID_SHA_384 = 13u;

	internal const uint ALG_SID_SHA_512 = 14u;

	internal const uint CALG_MD5 = 32771u;

	internal const uint CALG_SHA = 32772u;

	internal const uint CALG_SHA1 = 32772u;

	internal const uint CALG_DES = 26113u;

	internal const uint CALG_3DES_112 = 26121u;

	internal const uint CALG_3DES = 26115u;

	internal const uint CALG_AES_128 = 26126u;

	internal const uint CALG_AES_192 = 26127u;

	internal const uint CALG_AES_256 = 26128u;

	internal const uint CALG_AES = 26129u;

	internal const uint CALG_SHA_256 = 32780u;

	internal const uint CALG_SHA_384 = 32781u;

	internal const uint CALG_SHA_512 = 32782u;

	internal const uint CRYPT_VERIFYCONTEXT = 4026531840u;

	internal const uint CRYPT_NEWKEYSET = 8u;

	internal const uint CRYPT_DELETEKEYSET = 16u;

	internal const uint CRYPT_MACHINE_KEYSET = 32u;

	internal const uint CRYPT_SILENT = 64u;

	internal const uint CRYPT_EXPORTABLE = 1u;

	internal const uint CRYPT_CREATE_SALT = 4u;

	internal const uint CRYPT_UPDATE_KEY = 8u;

	internal const uint CRYPT_NO_SALT = 16u;

	internal const uint SIMPLEBLOB = 1u;

	internal const uint PUBLICKEYBLOB = 6u;

	internal const uint PRIVATEKEYBLOB = 7u;

	internal const uint PLAINTEXTKEYBLOB = 8u;

	internal const uint OPAQUEKEYBLOB = 9u;

	internal const uint PROV_RSA_FULL = 1u;

	internal const uint PROV_RSA_AES = 24u;

	internal const uint CRYPTPROTECT_UI_FORBIDDEN = 1u;

	internal const uint CRYPTPROTECT_LOCAL_MACHINE = 4u;

	internal const uint CRYPTPROTECT_CRED_SYNC = 8u;

	internal const uint CRYPTPROTECT_AUDIT = 16u;

	internal const uint HP_HASHVAL = 2u;

	internal const uint HP_HASHSIZE = 4u;

	internal static bool GenerateProtectedKey(out byte[] rgbProtectedKey, out int sec)
	{
		rgbProtectedKey = null;
		sec = 0;
		IntPtr phProv = IntPtr.Zero;
		IntPtr phKey = IntPtr.Zero;
		if (!UnsafeNativeMethods.CryptAcquireContext(out phProv, null, null, 24u, 4026531904u))
		{
			sec = Marshal.GetLastWin32Error();
			return false;
		}
		try
		{
			if (!UnsafeNativeMethods.CryptGenKey(phProv, 26128u, 16777221u, out phKey))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			return ExportAndProtectKey(phKey, out rgbProtectedKey, out sec);
		}
		finally
		{
			if (phKey != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptDestroyKey(phKey);
			}
			if (phProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(phProv, 0u);
			}
		}
	}

	private static bool ExportAndProtectKey(IntPtr hKey, out byte[] rgbProtectedKey, out int sec)
	{
		rgbProtectedKey = null;
		sec = 0;
		byte[] array = new byte[256];
		uint pdwDataLen = 256u;
		if (!UnsafeNativeMethods.CryptExportKey(hKey, IntPtr.Zero, 8u, 0u, array, ref pdwDataLen))
		{
			sec = Marshal.GetLastWin32Error();
			if (sec != 234)
			{
				return false;
			}
			array = new byte[pdwDataLen];
			if (!UnsafeNativeMethods.CryptExportKey(hKey, IntPtr.Zero, 8u, 0u, array, ref pdwDataLen))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
		}
		rgbProtectedKey = array;
		return true;
	}

	private static bool GetProviderAndKey(byte[] rgbProtectedKey, out IntPtr hProv, out IntPtr hKey, out int sec)
	{
		hProv = IntPtr.Zero;
		hKey = IntPtr.Zero;
		sec = 0;
		if (!UnsafeNativeMethods.CryptAcquireContext(out hProv, null, null, 24u, 4026531904u))
		{
			sec = Marshal.GetLastWin32Error();
			return false;
		}
		try
		{
			if (!UnsafeNativeMethods.CryptImportKey(hProv, rgbProtectedKey, (uint)rgbProtectedKey.Length, IntPtr.Zero, 0u, out hKey))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			return true;
		}
		catch
		{
			if (hProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(hProv, 0u);
			}
			throw;
		}
	}
}
