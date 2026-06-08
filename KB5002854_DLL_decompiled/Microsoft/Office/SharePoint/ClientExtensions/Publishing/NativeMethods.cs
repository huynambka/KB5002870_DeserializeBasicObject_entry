using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal static class NativeMethods
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct SYSTEMTIME
	{
		internal short wYear;

		internal short wMonth;

		internal short wDayOfWeek;

		internal short wDay;

		internal short wHour;

		internal short wMinute;

		internal short wSecond;

		internal short wMillisecond;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CERT_EXTENSION
	{
		[MarshalAs(UnmanagedType.LPStr)]
		internal string pszObjId;

		internal bool fCritical;

		internal CRYPTOAPI_BLOB Value;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CERT_EXTENSIONS
	{
		internal uint cExtensions;

		internal IntPtr rgExtension;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CRYPT_ALGORITHM_IDENTIFIER
	{
		[MarshalAs(UnmanagedType.LPStr)]
		internal string pszObjId;

		internal CRYPTOAPI_BLOB Parameters;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CRYPT_KEY_PROV_INFO
	{
		internal string pwszContainerName;

		internal string pwszProvName;

		internal uint dwProvType;

		internal uint dwFlags;

		internal uint cProvParam;

		internal IntPtr rgProvParam;

		internal uint dwKeySpec;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CRYPTOAPI_BLOB
	{
		internal uint cbData;

		internal IntPtr pbData;
	}

	internal const string ADVAPI32 = "advapi32.dll";

	internal const string CRYPT32 = "crypt32.dll";

	internal const string CRYPTUI = "cryptui.dll";

	internal const string KERNEL32 = "kernel32.dll";

	internal const uint LMEM_FIXED = 0u;

	internal const uint LMEM_ZEROINIT = 64u;

	internal const uint LPTR = 64u;

	internal const uint CRYPT_MACHINE_DEFAULT = 1u;

	internal const uint PROV_RSA_FULL = 1u;

	internal const uint AT_SIGNATURE = 2u;

	internal const int S_OK = 0;

	internal const int S_FALSE = 1;

	internal const string szOID_OIWSEC_sha1RSASign = "1.3.14.3.2.29";

	internal const uint CRYPT_VERIFYCONTEXT = 4026531840u;

	internal const uint CRYPT_NEWKEYSET = 8u;

	internal const uint CRYPT_DELETEKEYSET = 16u;

	internal const uint CRYPT_MACHINE_KEYSET = 32u;

	internal const uint CRYPT_SILENT = 64u;

	internal const uint CRYPT_USER_KEYSET = 4096u;

	internal const uint CRYPT_EXPORTABLE = 1u;

	internal const uint CRYPT_USER_PROTECTED = 2u;

	internal const uint CRYPT_CREATE_SALT = 4u;

	internal const uint CRYPT_UPDATE_KEY = 8u;

	internal const uint CRYPT_NO_SALT = 16u;

	internal const uint CRYPT_PREGEN = 64u;

	internal const uint CRYPT_RECIPIENT = 16u;

	internal const uint CRYPT_INITIATOR = 64u;

	internal const uint CRYPT_ONLINE = 128u;

	internal const uint CRYPT_SF = 256u;

	internal const uint CRYPT_CREATE_IV = 512u;

	internal const uint CRYPT_KEK = 1024u;

	internal const uint CRYPT_DATA_KEY = 2048u;

	internal const uint CRYPT_VOLATILE = 4096u;

	internal const uint CRYPT_SGCKEY = 8192u;

	internal const uint CRYPT_ARCHIVABLE = 16384u;

	internal const byte CUR_BLOB_VERSION = 2;

	internal const int NTE_BAD_KEYSET = -2146893802;

	internal const string szOID_ENHANCED_KEY_USAGE = "2.5.29.37";

	internal const string szOID_PKIX_KP_CODE_SIGNING = "1.3.6.1.5.5.7.3.3";

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern SafeLocalAllocHandle LocalAlloc([In] uint uFlags, [In] IntPtr sizetdwBytes);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool CryptGenKey([In] SafeCryptProvHandle hCryptProv, [In] uint Algid, [In] uint dwFlags, [In][Out] ref SafeCryptProvHandle hKey);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool CryptGetDefaultProvider([In] uint dwProvType, [In] IntPtr pdwReserved, [In] uint dwFlags, [Out] StringBuilder lpString, [In][Out] ref uint pcbLength);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool CryptDestroyKey([In] SafeCryptProvHandle hKey);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, EntryPoint = "CryptAcquireContextA")]
	internal static extern bool CryptAcquireContext([In][Out] ref SafeCryptProvHandle hCryptProv, [In][MarshalAs(UnmanagedType.LPStr)] string pszContainer, [In][MarshalAs(UnmanagedType.LPStr)] string pszProvider, [In] uint dwProvType, [In] uint dwFlags);

	[DllImport("crypt32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern SafeCertContextHandle CertCreateSelfSignCertificate([In] SafeCryptProvHandle hProv, [In] IntPtr pSubjectIssuerBlob, [In] uint dwFlags, [In] IntPtr pKeyProvInfo, [In] IntPtr pSignatureAlgorithm, [In] IntPtr pStartTime, [In] IntPtr pEndTime, [In] IntPtr pExtensions);

	[DllImport("advapi32.dll", SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern bool CryptReleaseContext(IntPtr hCryptProv, uint dwFlags);

	[DllImport("crypt32.dll", SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern bool CertFreeCertificateContext(IntPtr pCertContext);

	[DllImport("kernel32.dll", SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern IntPtr LocalFree(IntPtr handle);
}
