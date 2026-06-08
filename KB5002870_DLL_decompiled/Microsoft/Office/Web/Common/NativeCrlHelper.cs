using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.ServiceInfrastructure.Runtime;

namespace Microsoft.Office.Web.Common;

internal static class NativeCrlHelper
{
	[SuppressUnmanagedCodeSecurity]
	private static class SafeNativeMethods
	{
		internal static readonly IntPtr X509_CRL_DIST_POINTS = new IntPtr(35);

		internal const int WINERROR_INVALID_TIME = 1901;

		internal const int WINERROR_FILE_NOT_FOUND = 2;

		[DllImport("cryptnet.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptRetrieveObjectByUrl(string pszUrl, IntPtr pszObjectOid, RetrievalFlags dwRetrievalFlags, uint dwTimeout, out IntPtr ppvObject, IntPtr hAsyncRetrieve, IntPtr pCredentials, IntPtr pvVerify, ref CRYPT_RETRIEVE_AUX_INFO pAuxInfo);

		[DllImport("crypt32.dll")]
		internal static extern bool CertFreeCRLContext(IntPtr pCrlContext);

		[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptDecodeObjectEx(CertEncodingType certEncodingType, IntPtr x509CrlDistPoints, byte[] rawData, int dataLength, int encodingFlags, IntPtr pDecodePara, IntPtr pvStructInfo, ref int pcbStructInfo);
	}

	private enum CertAltNameChoice
	{
		Url = 7
	}

	private enum ObjectOid
	{
		ContextOidCrl = 2
	}

	[Flags]
	private enum RetrievalFlags
	{
		CacheOnly = 2,
		WireOnly = 4,
		HttpNotModified = 0x400000
	}

	[Flags]
	private enum CertEncodingType
	{
		X509AsnEncoding = 1,
		Pkcs7AsnEncoding = 0x10000,
		AnyAsnEncoding = 0x10001
	}

	private struct CRYPTNET_URL_CACHE_PRE_FETCH_INFO
	{
		private uint cbSize;

		private uint dwObjectType;

		private uint dwError;

		private uint dwReserved;

		private System.Runtime.InteropServices.ComTypes.FILETIME ThisUpdateTime;

		private System.Runtime.InteropServices.ComTypes.FILETIME NextUpdateTime;

		private System.Runtime.InteropServices.ComTypes.FILETIME PublishTime;
	}

	private struct CRL_CONTEXT
	{
		private uint dwCertEncodingType;

		[MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)]
		private byte[] pbCrlEncoded;

		private uint cbCrlEncoded;

		private IntPtr pCrlInfo;

		private IntPtr hCertStore;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct CRYPT_RETRIEVE_AUX_INFO
	{
		[FieldOffset(0)]
		internal uint cbSize;

		[FieldOffset(8)]
		internal IntPtr pLastSyncTime;

		[FieldOffset(16)]
		private uint dwMaxUrlRetrievalByteCount;

		[FieldOffset(24)]
		internal IntPtr pPreFetchInfo;

		[FieldOffset(32)]
		internal IntPtr pFlushInfo;

		[FieldOffset(40)]
		internal IntPtr ppResponseInfo;

		[FieldOffset(48)]
		private string pwszCacheFileNamePrefix;

		[FieldOffset(56)]
		internal IntPtr pftCacheResync;

		[FieldOffset(64)]
		private uint fProxyCacheRetrieval;

		[FieldOffset(72)]
		private uint dwHttpStatusCode;
	}

	private struct CRYPTNET_URL_CACHE_FLUSH_INFO
	{
		private uint cbSize;

		private uint dwExemptSeconds;

		private System.Runtime.InteropServices.ComTypes.FILETIME ExpireTime;
	}

	private struct CRYPTNET_URL_CACHE_RESPONSE_INFO
	{
		private uint cbSize;

		private ushort wResponseType;

		private ushort wResponseFlags;

		private System.Runtime.InteropServices.ComTypes.FILETIME LastModifiedTime;

		private uint dwMaxAge;

		private IntPtr pwszETag;

		private uint dwProxyId;
	}

	private struct CRL_DIST_POINTS_INFO
	{
		internal uint cDistPoint;

		internal IntPtr rgDistPoint;
	}

	private struct CRL_DIST_POINT
	{
		internal CRL_DIST_POINT_NAME DistPointName;

		private CRYPT_BIT_BLOB ReasonFlags;

		private CERT_ALT_NAME_INFO CRLIssuer;
	}

	private struct CRL_DIST_POINT_NAME
	{
		private uint dwDistPointNameChoice;

		internal CERT_ALT_NAME_INFO FullName;
	}

	private struct CRYPT_BIT_BLOB
	{
		private uint cbData;

		private IntPtr pbData;

		private uint cUnusedBits;
	}

	private struct CERT_ALT_NAME_INFO
	{
		internal uint cAltEntry;

		internal IntPtr rgAltEntry;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct CERT_ALT_NAME_ENTRY
	{
		internal CertAltNameChoice dwAltNameChoice;

		internal CERT_ALT_NAME_ENTRY_UNION Value;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct CRYPTOAPI_BLOB
	{
		private uint cbData;

		private IntPtr pbData;
	}

	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
	private struct CERT_ALT_NAME_ENTRY_UNION
	{
		[FieldOffset(0)]
		private IntPtr pOtherName;

		[FieldOffset(0)]
		private IntPtr pwszRfc822Name;

		[FieldOffset(0)]
		private IntPtr pwszDNSName;

		[FieldOffset(0)]
		private CRYPTOAPI_BLOB DirectoryName;

		[FieldOffset(0)]
		internal IntPtr pwszURL;

		[FieldOffset(0)]
		private CRYPTOAPI_BLOB IPAddress;

		[FieldOffset(0)]
		private IntPtr pszRegisteredID;
	}

	private const LogCategory LogCategory = (LogCategory)410;

	private static readonly Oid CrlOid = new Oid("2.5.29.31");

	internal static DateTime GetLastCrlUpdateTime(X509Certificate2 cert)
	{
		Uri crlLocation = GetCrlLocation(cert);
		if (crlLocation == null)
		{
			return DateTime.MinValue;
		}
		IntPtr ppvObject = IntPtr.Zero;
		IntPtr intPtr = AllocCbSizeHGlobal<CRYPTNET_URL_CACHE_PRE_FETCH_INFO>();
		IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(System.Runtime.InteropServices.ComTypes.FILETIME)));
		IntPtr intPtr3 = AllocCbSizeHGlobal<CRYPTNET_URL_CACHE_FLUSH_INFO>();
		IntPtr intPtr4 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(IntPtr)));
		checked
		{
			try
			{
				CRYPT_RETRIEVE_AUX_INFO pAuxInfo = new CRYPT_RETRIEVE_AUX_INFO
				{
					cbSize = (uint)Marshal.SizeOf(typeof(CRYPT_RETRIEVE_AUX_INFO)),
					pLastSyncTime = intPtr2,
					pPreFetchInfo = intPtr,
					pFlushInfo = intPtr3,
					ppResponseInfo = intPtr4
				};
				if (SafeNativeMethods.CryptRetrieveObjectByUrl(crlLocation.AbsoluteUri, new IntPtr(2L), RetrievalFlags.CacheOnly, (uint)RuntimeSettings.Instance.CrlHelperUrlFetchTimeout.CurrentValue.TotalMilliseconds, out ppvObject, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref pAuxInfo))
				{
					return DateTimeFromFileTime(MarshalPtrToStructure<System.Runtime.InteropServices.ComTypes.FILETIME>(pAuxInfo.pLastSyncTime));
				}
				return DateTime.MinValue;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				Marshal.FreeHGlobal(intPtr2);
				Marshal.FreeHGlobal(intPtr3);
				Marshal.FreeHGlobal(intPtr4);
				SafeNativeMethods.CertFreeCRLContext(ppvObject);
			}
		}
	}

	internal static void RefreshCrl(X509Certificate2 cert)
	{
		RefreshCrl(cert, DateTime.UtcNow);
	}

	internal static bool RefreshCrl(X509Certificate2 cert, DateTime oldestValidTime)
	{
		Uri crlLocation = GetCrlLocation(cert);
		if (crlLocation == null)
		{
			return false;
		}
		IntPtr ppvObject = IntPtr.Zero;
		IntPtr intPtr = AllocCbSizeHGlobal<CRYPTNET_URL_CACHE_PRE_FETCH_INFO>();
		IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(System.Runtime.InteropServices.ComTypes.FILETIME)));
		IntPtr intPtr3 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(System.Runtime.InteropServices.ComTypes.FILETIME)));
		IntPtr intPtr4 = AllocCbSizeHGlobal<CRYPTNET_URL_CACHE_FLUSH_INFO>();
		IntPtr intPtr5 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(IntPtr)));
		Marshal.WriteInt64(intPtr3, oldestValidTime.ToFileTime());
		checked
		{
			try
			{
				CRYPT_RETRIEVE_AUX_INFO pAuxInfo = new CRYPT_RETRIEVE_AUX_INFO
				{
					cbSize = (uint)Marshal.SizeOf(typeof(CRYPT_RETRIEVE_AUX_INFO)),
					pLastSyncTime = intPtr2,
					pftCacheResync = intPtr3,
					pPreFetchInfo = intPtr,
					pFlushInfo = intPtr4,
					ppResponseInfo = intPtr5
				};
				bool flag = SafeNativeMethods.CryptRetrieveObjectByUrl(crlLocation.AbsoluteUri, new IntPtr(2L), RetrievalFlags.CacheOnly, 10000u, out ppvObject, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref pAuxInfo);
				if (!flag)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error == 1901 || lastWin32Error == 2)
					{
						flag = SafeNativeMethods.CryptRetrieveObjectByUrl(crlLocation.AbsoluteUri, new IntPtr(2L), RetrievalFlags.HttpNotModified, (uint)RuntimeSettings.Instance.CrlHelperUrlFetchTimeout.CurrentValue.TotalMilliseconds, out ppvObject, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref pAuxInfo);
						if (!flag)
						{
							lastWin32Error = Marshal.GetLastWin32Error();
							Log.TraceTag(17359234u, (LogCategory)410, Log.Level.Warning, "CryptRetrieveObjectByUrl failed with error 0x{0:X} when retrieving CRL ({1}) for CA {2}", lastWin32Error, crlLocation.AbsoluteUri, cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true));
						}
					}
					else
					{
						Log.TraceTag(17359235u, (LogCategory)410, Log.Level.Warning, "Unexpected Win32Error '{0}' from CryptRetrieveObjectByUrl", lastWin32Error);
					}
				}
				if (flag)
				{
					DateTime dateTime = DateTimeFromFileTime(MarshalPtrToStructure<System.Runtime.InteropServices.ComTypes.FILETIME>(pAuxInfo.pLastSyncTime));
					if (dateTime >= oldestValidTime)
					{
						return true;
					}
					Log.TraceTag(17359236u, (LogCategory)410, Log.Level.Warning, "CryptRetrieveObjectByUrl returned success, but reports the last sync time ({0}) to be less than the min allowed time ({1})", dateTime, oldestValidTime);
				}
				return false;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				Marshal.FreeHGlobal(intPtr2);
				Marshal.FreeHGlobal(intPtr3);
				Marshal.FreeHGlobal(intPtr4);
				Marshal.FreeHGlobal(intPtr5);
				SafeNativeMethods.CertFreeCRLContext(ppvObject);
			}
		}
	}

	internal static Uri GetCrlLocation(X509Certificate2 cert)
	{
		if (cert == null)
		{
			return null;
		}
		X509Extension x509Extension = cert.Extensions[CrlOid.Value];
		if (x509Extension == null)
		{
			return null;
		}
		int pcbStructInfo = 0;
		SafeNativeMethods.CryptDecodeObjectEx(CertEncodingType.AnyAsnEncoding, SafeNativeMethods.X509_CRL_DIST_POINTS, x509Extension.RawData, x509Extension.RawData.Length, 0, IntPtr.Zero, IntPtr.Zero, ref pcbStructInfo);
		if (pcbStructInfo > 0)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(pcbStructInfo);
			try
			{
				if (SafeNativeMethods.CryptDecodeObjectEx(CertEncodingType.AnyAsnEncoding, SafeNativeMethods.X509_CRL_DIST_POINTS, x509Extension.RawData, x509Extension.RawData.Length, 0, IntPtr.Zero, intPtr, ref pcbStructInfo))
				{
					return GetCrlLocationFromBlob(intPtr);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		return null;
	}

	private static IntPtr AllocCbSizeHGlobal<T>() where T : struct
	{
		int num = Marshal.SizeOf(typeof(T));
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		Marshal.WriteInt32(intPtr, 0, num);
		return intPtr;
	}

	private static T MarshalPtrToStructure<T>(IntPtr ptr)
	{
		return (T)Marshal.PtrToStructure(ptr, typeof(T));
	}

	private static DateTime DateTimeFromFileTime(System.Runtime.InteropServices.ComTypes.FILETIME filetime)
	{
		uint dwLowDateTime = (uint)filetime.dwLowDateTime;
		return DateTime.FromFileTime(((long)filetime.dwHighDateTime << 32) | dwLowDateTime).ToUniversalTime();
	}

	private static Uri GetCrlLocationFromBlob(IntPtr dataBlock)
	{
		CRL_DIST_POINTS_INFO cRL_DIST_POINTS_INFO = MarshalPtrToStructure<CRL_DIST_POINTS_INFO>(dataBlock);
		checked
		{
			for (int i = 0; i < cRL_DIST_POINTS_INFO.cDistPoint; i++)
			{
				long num = i * Marshal.SizeOf(typeof(CRL_DIST_POINT));
				CRL_DIST_POINT distPoint = MarshalPtrToStructure<CRL_DIST_POINT>(new IntPtr(cRL_DIST_POINTS_INFO.rgDistPoint.ToInt64() + num));
				Uri crlLocationFromDistPoint = GetCrlLocationFromDistPoint(ref distPoint);
				if (crlLocationFromDistPoint != null)
				{
					return crlLocationFromDistPoint;
				}
			}
			return null;
		}
	}

	private static Uri GetCrlLocationFromDistPoint(ref CRL_DIST_POINT distPoint)
	{
		IntPtr rgAltEntry = distPoint.DistPointName.FullName.rgAltEntry;
		checked
		{
			for (int i = 0; i < distPoint.DistPointName.FullName.cAltEntry; i++)
			{
				long num = i * Marshal.SizeOf(typeof(CERT_ALT_NAME_ENTRY));
				CERT_ALT_NAME_ENTRY cERT_ALT_NAME_ENTRY = MarshalPtrToStructure<CERT_ALT_NAME_ENTRY>(new IntPtr(rgAltEntry.ToInt64() + num));
				CertAltNameChoice dwAltNameChoice = cERT_ALT_NAME_ENTRY.dwAltNameChoice;
				if (dwAltNameChoice != CertAltNameChoice.Url)
				{
					continue;
				}
				try
				{
					string text = Marshal.PtrToStringUni(cERT_ALT_NAME_ENTRY.Value.pwszURL);
					if (text != null)
					{
						Uri uri = new Uri(text);
						if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
						{
							return uri;
						}
					}
				}
				catch (UriFormatException)
				{
				}
			}
			return null;
		}
	}
}
