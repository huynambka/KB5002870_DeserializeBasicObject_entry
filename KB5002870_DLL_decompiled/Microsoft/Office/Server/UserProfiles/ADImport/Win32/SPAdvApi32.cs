using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Server.UserProfiles.ADImport.Win32;

internal static class SPAdvApi32
{
	internal class UnsafeNativeMethods
	{
		[DllImport("dummy")]
		internal static extern bool CryptAcquireContext(out IntPtr phProv, string pszContainer, string pszProvider, uint dwProvType, uint dwFlags);

		[DllImport("dummy")]
		internal static extern bool CryptReleaseContext(IntPtr hProv, uint dwFlags);

		[DllImport("dummy")]
		internal static extern bool CryptCreateHash(IntPtr hProv, uint Algid, IntPtr hKey, uint dwFlags, out IntPtr phHash);

		[DllImport("dummy")]
		internal static extern bool CryptDestroyHash(IntPtr hHash);

		[DllImport("dummy")]
		internal static extern bool CryptHashData(IntPtr hHash, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, uint dwDataLen, uint dwFlags);

		[DllImport("dummy")]
		internal static extern bool CryptDeriveKey(IntPtr hProv, uint Algid, IntPtr hBaseData, uint dwFlags, out IntPtr phKey);

		[DllImport("dummy")]
		internal static extern bool CryptDestroyKey(IntPtr hKey);

		[DllImport("dummy")]
		internal static extern bool CryptExportKey(IntPtr hKey, IntPtr hExpKey, uint dwBlobType, uint dwFlags, [MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen);

		[DllImport("dummy")]
		internal static extern bool CryptImportKey(IntPtr hProv, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, uint dwDataLen, IntPtr hPubKey, uint dwFlags, out IntPtr phKey);

		[DllImport("dummy")]
		internal static extern bool CryptGenKey(IntPtr hProv, uint Algid, uint dwFlags, out IntPtr phKey);

		[DllImport("dummy")]
		internal static extern bool CryptEncrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [In][MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen, uint dwBufLen);

		[DllImport("dummy")]
		internal static extern bool CryptDecrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [In][MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen);

		[DllImport("dummy")]
		internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, out uint data, ref uint length, uint flags);

		[DllImport("dummy")]
		internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, [MarshalAs(UnmanagedType.LPArray)][Out] byte[] digest, ref uint length, uint flags);
	}

	internal const uint ALG_CLASS_ALL = 57344u;

	internal const uint ALG_CLASS_ANY = 0u;

	internal const uint ALG_CLASS_DATA_ENCRYPT = 24576u;

	internal const uint ALG_CLASS_HASH = 32768u;

	internal const uint ALG_SID_3DES = 3u;

	internal const uint ALG_SID_3DES_112 = 9u;

	internal const uint ALG_SID_AES = 17u;

	internal const uint ALG_SID_AES_128 = 14u;

	internal const uint ALG_SID_AES_192 = 15u;

	internal const uint ALG_SID_AES_256 = 16u;

	internal const uint ALG_SID_ANY = 0u;

	internal const uint ALG_SID_DES = 1u;

	internal const uint ALG_SID_MD5 = 3u;

	internal const uint ALG_SID_SHA = 4u;

	internal const uint ALG_SID_SHA1 = 4u;

	internal const uint ALG_SID_SHA_256 = 12u;

	internal const uint ALG_SID_SHA_384 = 13u;

	internal const uint ALG_SID_SHA_512 = 14u;

	internal const uint ALG_TYPE_ANY = 0u;

	internal const uint ALG_TYPE_BLOCK = 1536u;

	internal const uint CALG_3DES = 26115u;

	internal const uint CALG_3DES_112 = 26121u;

	internal const uint CALG_AES = 26129u;

	internal const uint CALG_AES_128 = 26126u;

	internal const uint CALG_AES_192 = 26127u;

	internal const uint CALG_AES_256 = 26128u;

	internal const uint CALG_DES = 26113u;

	internal const uint CALG_MD5 = 32771u;

	internal const uint CALG_SHA = 32772u;

	internal const uint CALG_SHA1 = 32772u;

	internal const uint CALG_SHA_256 = 32780u;

	internal const uint CALG_SHA_384 = 32781u;

	internal const uint CALG_SHA_512 = 32782u;

	internal const uint CRYPTPROTECT_AUDIT = 16u;

	internal const uint CRYPTPROTECT_CRED_SYNC = 8u;

	internal const uint CRYPTPROTECT_LOCAL_MACHINE = 4u;

	internal const uint CRYPTPROTECT_UI_FORBIDDEN = 1u;

	internal const uint CRYPT_CREATE_SALT = 4u;

	internal const uint CRYPT_DELETEKEYSET = 16u;

	internal const uint CRYPT_EXPORTABLE = 1u;

	internal const uint CRYPT_MACHINE_KEYSET = 32u;

	internal const uint CRYPT_NEWKEYSET = 8u;

	internal const uint CRYPT_NO_SALT = 16u;

	internal const uint CRYPT_SILENT = 64u;

	internal const uint CRYPT_UPDATE_KEY = 8u;

	internal const uint CRYPT_VERIFYCONTEXT = 4026531840u;

	internal const uint HP_HASHSIZE = 4u;

	internal const uint HP_HASHVAL = 2u;

	internal const uint OPAQUEKEYBLOB = 9u;

	internal const uint PLAINTEXTKEYBLOB = 8u;

	internal const uint PRIVATEKEYBLOB = 7u;

	internal const uint PROV_RSA_AES = 24u;

	internal const uint PROV_RSA_FULL = 1u;

	internal const uint PUBLICKEYBLOB = 6u;

	internal const uint SIMPLEBLOB = 1u;

	internal static bool DeriveProtectedKey(SecureString sstrPassphrase, out byte[] rgbProtectedKey, out int sec)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool EncryptWithProtectedKey(SecureString sstrPassphrase, byte[] rgbProtectedKey, out byte[] rgbEncryptedPassphrase, out int sec)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool DecryptWithProtectedKey(byte[] rgbEncryptedPassphrase, byte[] rgbProtectedKey, out SecureString sstrPassphrase, out int sec)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool GenerateProtectedKey(out byte[] rgbProtectedKey, out int sec)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
