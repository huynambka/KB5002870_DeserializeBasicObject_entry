using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient.MsoID;

internal sealed class MsoIDCRL
{
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct PassportCredUIInfo
	{
		internal IntPtr hwndParent;

		internal Point ptPosition;

		internal Size szSize;

		internal bool bShow;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct PassportCredCustomUI
	{
		internal uint cElements;

		internal IntPtr customValues;

		internal PassportCredCustomUI(uint cElements, IntPtr customValues)
		{
			this.cElements = cElements;
			this.customValues = customValues;
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct POINT
	{
		internal int x;

		internal int y;

		internal POINT(int x, int y)
		{
			this.x = x;
			this.y = y;
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct SIZE
	{
		internal int cx;

		internal int cy;

		internal SIZE(int cx, int cy)
		{
			this.cx = cx;
			this.cy = cy;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct PassportIdentityHandle
	{
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct PassportUIAuthContextHandle
	{
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct PassportEnumIdentitiesHandle
	{
	}

	internal delegate uint CallBackDelegateWithData(IntPtr Identity, IntPtr ptr, bool CanContinue);

	internal delegate void UserStateChangedCallback(uint dwChangeID, IntPtr changeData);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct IDCRL_OPTION
	{
		internal IDCRL_OPTION_ID m_dwId;

		internal IntPtr m_pValue;

		internal uint m_cbValue;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct IDCRL_OPTIONS
	{
		internal uint m_dwCount;

		internal IDCRL_OPTION m_arrOptions;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct INTERNET_PROXY_INFO
	{
		internal uint dwAccessType;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string proxyName;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string ProxyBypassList;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct RSTParams
	{
		internal uint cbSize;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string serviceName;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string servicePolicy;

		internal uint tokenFlags;

		internal uint tokenParams;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal sealed class IDCRL_STATUS_CURRENT
	{
		internal int hrAuthState;

		internal int hrAuthRequired;

		internal int hrRequestStatus;

		internal int hrUIError;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string wszWebFlowUrl;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal sealed class UIParam
	{
		internal uint uiFlag;

		internal IntPtr hwndParent;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string cobrandingText;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string appName;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string signUpText;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string cobrandingLogoPath;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string headerBgImage;

		internal uint bgColor;

		internal uint urlColor;

		internal uint tileBgColor;

		internal uint tileBdColor;

		internal uint fieldBdColor;

		internal uint checkboxLbColor;

		internal uint btTxtColor;

		internal uint tileLbColor;

		internal int lWinLeft;

		internal int lWinTop;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string signupUrl;
	}

	internal struct AuthState
	{
		internal string token;

		internal uint resultFlags;

		internal string sessionKey;

		internal uint sessionKeyLength;

		internal string Token => token;

		internal uint ResultFlags => resultFlags;

		internal string SessionKey => sessionKey;

		internal uint SessionKeyLength => sessionKeyLength;
	}

	internal struct LogonState
	{
		internal int AuthState;

		internal int AuthRequired;

		internal int RequestStatus;

		internal string WebFlowUrl;
	}

	internal struct MD5Data
	{
		internal string md5Url;

		internal string postData;

		internal string MD5Url => md5Url;

		internal string PostData => postData;
	}

	internal struct SHA1
	{
		internal string sha1Url;

		internal string sha1PostData;

		internal string Sha1Url => sha1Url;

		internal string Sha1PostData => sha1PostData;
	}

	internal struct CertSet
	{
		internal IntPtr ppcertContext;

		internal IntPtr ppCACertContext;

		internal uint popSize;

		internal IntPtr popBlob;

		internal X509Certificate x509Cert;

		internal X509Certificate x509CACert;

		internal X509Certificate2 x509Cert2;

		internal X509Certificate2 x509CACert2;

		internal string x509CertStr;

		internal string x509CACertStr;

		internal string popBlobStr;

		internal IntPtr PPCertContext => ppcertContext;

		internal IntPtr PPCACertContext => ppCACertContext;

		internal IntPtr PopBlob => popBlob;

		internal uint PopSize => popSize;

		internal X509Certificate X509Cert => x509Cert;

		internal X509Certificate X509CACert => x509CACert;

		internal X509Certificate2 X509Cert2 => x509Cert2;

		internal X509Certificate2 X509CACert2 => x509CACert2;

		internal string PopBlobStr => popBlobStr;

		internal string X509CertStr => x509CertStr;

		internal string X509CACertStr => x509CACertStr;

		internal CertSet(IntPtr certContext, IntPtr popBlob, uint popSize, IntPtr caCertContext)
		{
			if (certContext != IntPtr.Zero)
			{
				ppcertContext = certContext;
				x509Cert = new X509Certificate(certContext);
				x509CertStr = Marshal.PtrToStringUni(certContext);
				x509Cert2 = new X509Certificate2(certContext);
			}
			else
			{
				ppcertContext = IntPtr.Zero;
				x509Cert = new X509Certificate();
				x509Cert2 = new X509Certificate2();
				x509CertStr = string.Empty;
			}
			if (caCertContext != IntPtr.Zero)
			{
				ppCACertContext = caCertContext;
				x509CACert = ((caCertContext == IntPtr.Zero) ? new X509Certificate() : new X509Certificate(caCertContext));
				x509CACertStr = Marshal.PtrToStringUni(caCertContext);
				x509CACert2 = ((caCertContext == IntPtr.Zero) ? new X509Certificate2() : new X509Certificate2(caCertContext));
			}
			else
			{
				ppCACertContext = IntPtr.Zero;
				x509CACert = new X509Certificate();
				x509CACertStr = string.Empty;
				x509CACert2 = new X509Certificate2();
			}
			this.popBlob = popBlob;
			if (popBlob != IntPtr.Zero)
			{
				popBlobStr = Marshal.PtrToStringUni(popBlob);
			}
			else
			{
				popBlobStr = string.Empty;
			}
			this.popSize = popSize;
		}
	}

	internal struct ExtendedError
	{
		internal IDCRL_ERROR_CATEGORY category;

		internal uint errorCode;

		internal string errorBlob;

		internal IDCRL_ERROR_CATEGORY Category => category;

		internal uint ErrorCode => errorCode;

		internal string ErrorBlob => errorBlob;
	}

	internal struct Initialize_Options
	{
		internal IDCRL_OPTION_ID optionType;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string proxyUserInfo;

		internal int[] timeOut;

		internal INTERNET_PROXY_INFO proxyInfo;
	}

	internal enum INTERNET_CONNECTION_OPTIONS
	{
		INTERNET_OPEN_TYPE_PRECONFIG = 0,
		INTERNET_OPEN_TYPE_DIRECT = 1,
		INTERNET_OPEN_TYPE_PROXY = 3,
		INTERNET_OPEN_TYPE_PRECONFIG_WITH_NO_AUTOPROXY = 4
	}

	internal enum AUTHENTICATION_STATE
	{
		AUTHENTICATED_USING_PASSWORD = 296963
	}

	internal enum IDCRL_OPTION_ID
	{
		IDCRL_OPTION_ALL_BIT = 127,
		IDCRL_OPTION_PROXY = 1,
		IDCRL_OPTION_CONNECT_TIMEOUT = 2,
		IDCRL_OPTION_SEND_TIMEOUT = 4,
		IDCRL_OPTION_RECEIVE_TIMEOUT = 8,
		IDCRL_OPTION_PROXY_PASSWORD = 16,
		IDCRL_OPTION_PROXY_USERNAME = 32,
		IDCRL_OPTION_ENVIRONMENT = 64,
		IDCRL_OPTION_MSC_TIMEOUT = 128
	}

	internal enum PassportIdentityProperty
	{
		IDENTITY_MEMBER_NAME = 1,
		IDENTITY_PUIDSTR
	}

	internal enum UpdateFlag : uint
	{
		UPDATE_FLAG_ALL_BIT = 15u,
		DEFAULT_UPDATE_POLICY = 0u,
		OFFLINE_MODE_ALLOWED = 1u,
		NO_UI = 2u,
		SKIP_CONNECTION_CHECK = 4u,
		SET_EXTENDED_ERROR = 8u,
		SEND_VERSION = 16u,
		UPDATE_DEFAULT = 0u
	}

	internal enum LogonFlag : uint
	{
		LOGONIDENTITY_ALL_BIT = 511u,
		LOGONIDENTITY_DEFAULT = 0u,
		LOGONIDENTITY_ALLOW_OFFLINE = 1u,
		LOGONIDENTITY_FORCE_OFFLINE = 2u,
		LOGONIDENTITY_CREATE_OFFLINE_HASH = 4u,
		LOGONIDENTITY_ALLOW_PERSISTENT_COOKIES = 8u,
		LOGONIDENTITY_USE_EID_AUTH = 16u,
		LOGONIDENTITY_USE_LINKED_ACCOUNTS = 32u,
		LOGONIDENTITY_FEDERATED = 64u,
		LOGONIDENTITY_WLID = 128u,
		LOGONIDENTITY_AUTO_PARTNER_REDIRECT = 256u,
		LOGONIDENTITY_IGNORE_CACHED_TOKENS = 512u
	}

	internal enum IdentityFlag : uint
	{
		IDENTITY_ALL_BIT = 1023u,
		IDENTITY_SHARE_ALL = 255u,
		IDENTITY_LOAD_FROM_PERSISTED_STORE = 256u,
		IDENTITY_AUTHSTATE_ENCRYPTED = 512u
	}

	internal enum OfflineKeyMethod
	{
		OFFLINE_KEY_PBKDF2_ON_PASSWORD = 1
	}

	internal enum ServiceTokenFlags : uint
	{
		SERVICE_TOKEN_TYPE_LEGACY_PASSPORT = 1u,
		SERVICE_TOKEN_TYPE_WEBSSO = 2u,
		SERVICE_TOKEN_TYPE_COMPACT_WEBSSO = 4u,
		SERVICE_TOKEN_TYPE_ANY = 255u,
		SERVICE_TOKEN_FROM_CACHE = 65536u,
		SERVICE_TOKEN_TYPE_X509V3 = 8u,
		SERVICE_TOKEN_CERT_IN_MEMORY_PRIVATE_KEY = 16u,
		SERVICE_TOKEN_REQUEST_TYPE_NONE = 0u,
		SERVICE_TOKEN_TYPE_PROPRIETARY = 1u,
		SERVICE_TOKEN_TYPE_SAML = 2u
	}

	internal enum CertRequestFlags : uint
	{
		CERT_FROM_CACHE = 0x10000u,
		CERT_FROM_SERVER = 0x20000u
	}

	internal enum ResponseType : uint
	{
		PPCRL_RESPONSE_TYPE_AUTH,
		PPCRL_RESPONSE_TYPE_SERVICE
	}

	internal enum WebAuthOptions : uint
	{
		IDCRL_WEBAUTH_NONE,
		IDCRL_WEBAUTH_REAUTH,
		IDCRL_WEBAUTH_PERSISTENT
	}

	internal enum IDCRL_ERROR_CATEGORY : uint
	{
		IDCRL_REQUEST_BUILD_ERROR = 1u,
		IDCRL_REQUEST_SEND_ERROR,
		IDCRL_RESPONSE_RECEIVE_ERROR,
		IDCRL_RESPONSE_READ_ERROR,
		IDCRL_REPSONSE_PARSE_ERROR,
		IDCRL_RESPONSE_SIG_DECRYPT_ERROR,
		IDCRL_RESPONSE_PARSE_HEADER_ERROR,
		IDCRL_RESPONSE_PARSE_TOKEN_ERROR,
		IDCRL_RESPONSE_PUTCERT_ERROR
	}

	internal enum NOTIFICATION_CHANGE_TYPE : uint
	{
		NOTIFICATION_CHANGE_ALL_BIT = 3u,
		IDS_USER_ACCOUNT_CHANGE = 1u,
		IDS_USER_PROPERTY_CHANGE = 2u
	}

	internal enum NOTIFICATION_ACTION_TYPE : uint
	{
		IDS_NOTIFY_ACTION_ALL_BIT = 7u,
		IDS_NOTIFY_ACTION_ADD = 1u,
		IDS_NOTIFY_ACTION_UPDATE = 2u,
		IDS_NOTIFY_ACTION_DELETE = 4u
	}

	internal enum IDCRL_SETOPTIONS_FLAG : uint
	{
		IDCRL_SETOPTIONS_DEFAULT = 0u,
		IDCRL_SETOPTIONS_SET = 0u,
		IDCRL_SETOPTIONS_RESET = 1u
	}

	internal enum IDCRL_DEVICE_ID_OPTIONS
	{
		IDCRL_DEVICE_ID_FORCENEWPASSWORD = 1,
		IDCRL_DEVICE_ID_IMPERSONATE = 2,
		IDCRL_DEVICE_ID_KEYROLLOVER = 4,
		IDCRL_DEVICE_ID_PHYSICAL = 8,
		IDCRL_DEVICE_ID_LOGICAL = 0,
		IDCRL_DEVICE_ID_FROMCACHE = 16,
		IDCRL_DEVICE_ID_ACCESSCHECK = 32,
		IDCRL_DEVICE_ID_NO_SIGNUP = 256,
		IDCRL_DEVICE_ID_RENEW_CERT = 512
	}

	internal enum IDCRL_DEVICE_CONSENT_OPTIONS
	{
		IDCRL_DEVICE_ID_CONSENT_MIN,
		IDCRL_DEVICE_ID_CONSENT_GRANT,
		IDCRL_DEVICE_ID_CONSENT_REVOKE,
		IDCRL_DEVICE_ID_CONSENT_REMOVE,
		IDCRL_DEVICE_ID_CONSENT_MAX
	}

	internal enum UIFlag : uint
	{
		WLIDUI_ALL_BIT = 1023u,
		WLIDUI_DEFAULT = 0u,
		WLIDUI_DISABLE_REMEBERME = 1u,
		WLIDUI_DISABLE_SAVEPASSWORD = 2u,
		WLIDUI_DISABLE_DIFFERENTUSER = 4u,
		WLIDUI_DISABLE_EID = 32u,
		WLIDUI_DISABLE_SIGNUPLINK = 64u,
		WLIDUI_DISABLE_SAVEDUSERS = 128u,
		WLIDUI_FORCE_SAVEPASSWORD = 256u,
		WLIDUI_FORCE_SMARTCARD = 512u
	}

	internal enum SSOFlags : uint
	{
		SSO_ALL_BIT = 15u,
		SSO_DEFAULT = 0u,
		SSO_NO_UI = 1u,
		SSO_ALWAYS_SHOW_UI = 2u,
		SSO_HANDLE_ERROR = 4u
	}

	internal enum WINHTTP_INTERNET_CONNECTION_OPTIONS
	{
		WINHTTP_ACCESS_TYPE_DEFAULT_PROXY = 0,
		WINHTTP_ACCESS_TYPE_NO_PROXY = 1,
		WINHTTP_ACCESS_TYPE_NAMED_PROXY = 3
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct IDSUserNotification
	{
		internal uint type;

		internal uint action;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string accountName;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string credType;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct IDSUserPropertyNotification
	{
		internal uint type;

		internal uint action;

		private bool bValueTooLarge;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string accountName;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string propertyName;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string propertyValue;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct IDCRLCertInfo
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
		internal char[] thumbprint;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 96)]
		internal char[] description;
	}

	internal struct CertificateInfo
	{
		internal string thumbprint;

		internal string description;
	}

	internal const int IDCRL_API_VERSION_1 = 1;

	internal const int IDCRL_API_VERSION_CURRENT = 1;

	internal const string PPCRL_CREDTYPE_PASSWORD = "ps:password";

	internal const string PPCRL_CREDTYPE_MEMBERNAMEONLY = "ps:membernameonly";

	internal const string PPCRL_CREDTYPE_ACTIVEUSER = "ps:active";

	internal const string PPCRL_CREDTYPE_VIRUTUALAPPPrefix = "ps:virtualapp=";

	internal const string PPCRL_CREDTYPE_PIN = "ps:pin";

	internal const string PPCRL_CREDTYPE_EID = "ps:eid";

	internal const string EXT_USER_PROPERTY_NAME_USERTILEURL = "UserTileUrl";

	internal const string EXT_USER_PROPERTY_NAME_IDTILETIMESTAMP = "IDTileTimestamp";

	internal const string EXT_USER_PROPERTY_VALUE_REMOVE = null;

	internal const string PPCRL_CREDPROPERTY_MEMBER_NAME = "MemberName";

	internal const string PPCRL_CREDPROPERTY_PUIDSTR = "PUID";

	internal const string PPCRL_CREDPROPERTY_ONETIMECREDENTIAL = "OneTimeCredential";

	internal const string PPCRL_CREDPROPERTY_CID = "CID";

	internal const string PPCRL_CREDPROPERTY_MAINBRANDID = "MainBrandID";

	internal const string PCRL_CREDPROPERTY_BRANDIDLIST = "BrandIDList";

	internal const string PPCRL_CREDPROPERTY_ISWINLIVEUSER = "IsWinLiveUser";

	internal const string PPCRL_CREDPROPERTY_EID = "EID";

	internal const string PPCRL_CREDPROPERTY_LINKID = "LinkId";

	internal const string PPCRL_CREDPROPERTY_LINKVER = "LinkVer";

	internal const string PPCRL_CREDPROPERTY_LINKEDIDS = "LinkedIds";

	internal const string PPCRL_CREDPROPERTY_ISDOMAINUSER = "IsDomainUser";

	internal const int S_OK = 0;

	internal const int Default_Flag = 0;

	internal const string EXT_PROPERTY_NAME_internalCOMPUTER = "internalComputer";

	internal const string EXT_PROPERTY_VALUE_TRUE = "1";

	internal const string EXT_PROPERTY_VALUE_FALSE = "0";

	internal const string EXT_PROPERTY_VALUE_REMOVE = null;

	internal MsoIDCRL()
	{
	}

	internal int Initialize(ref Guid appGuid, int ppclrVersion, uint updateFlags)
	{
		int num = 0;
		num = NativeMethods.Initialize(ref appGuid, ppclrVersion, updateFlags);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int InitializeEx(ref Guid appGuid, int ppcrlVersion, uint updateFlags)
	{
		int num = 0;
		num = NativeMethods.InitializeEx(ref appGuid, ppcrlVersion, updateFlags, null, 0u);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int InitializeEx(ref Guid appGuid, int ppcrlVersion, uint updateFlags, IDCRL_OPTION[] options, uint count)
	{
		int num = 0;
		num = NativeMethods.InitializeEx(ref appGuid, ppcrlVersion, updateFlags, options, count);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int InitializeEx(ref Guid appGuid, int ppcrlVersion, uint updateFlags, Initialize_Options[] initOptions)
	{
		int num = 0;
		IDCRL_OPTION[] array = new IDCRL_OPTION[initOptions.Length];
		IntPtr zero = IntPtr.Zero;
		GCHandle[] array2 = new GCHandle[initOptions.Length];
		int num2 = 0;
		for (int i = 0; i < initOptions.Length; i++)
		{
			switch (initOptions[i].optionType)
			{
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY:
			{
				num2 = Marshal.SizeOf(initOptions[i].proxyInfo);
				byte[] value8 = new byte[num2];
				ref GCHandle reference8 = ref array2[i];
				reference8 = GCHandle.Alloc(value8, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.StructureToPtr(initOptions[i].proxyInfo, zero, fDeleteOld: true);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_PASSWORD:
			{
				byte[] bytes3 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes3.Length;
				byte[] value7 = new byte[bytes3.Length];
				ref GCHandle reference7 = ref array2[i];
				reference7 = GCHandle.Alloc(value7, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes3, 0, zero, bytes3.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_USERNAME:
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes2.Length;
				byte[] value6 = new byte[bytes2.Length];
				ref GCHandle reference6 = ref array2[i];
				reference6 = GCHandle.Alloc(value6, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes2, 0, zero, bytes2.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_CONNECT_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value5 = new byte[num2];
				ref GCHandle reference5 = ref array2[i];
				reference5 = GCHandle.Alloc(value5, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_RECEIVE_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value4 = new byte[num2];
				ref GCHandle reference4 = ref array2[i];
				reference4 = GCHandle.Alloc(value4, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_SEND_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value3 = new byte[num2];
				ref GCHandle reference3 = ref array2[i];
				reference3 = GCHandle.Alloc(value3, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_ENVIRONMENT:
			{
				byte[] bytes = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes.Length;
				byte[] value2 = new byte[bytes.Length];
				ref GCHandle reference2 = ref array2[i];
				reference2 = GCHandle.Alloc(value2, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes, 0, zero, bytes.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_MSC_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value = new byte[num2];
				ref GCHandle reference = ref array2[i];
				reference = GCHandle.Alloc(value, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			default:
				zero = IntPtr.Zero;
				num2 = 0;
				break;
			}
			array[i].m_dwId = initOptions[i].optionType;
			array[i].m_pValue = zero;
			array[i].m_cbValue = (uint)num2;
			zero = IntPtr.Zero;
			num2 = 0;
		}
		num = NativeMethods.InitializeEx(ref appGuid, ppcrlVersion, updateFlags, array, (uint)array.Length);
		for (int j = 0; j < initOptions.Length; j++)
		{
			array[j].m_pValue = IntPtr.Zero;
			if (array2[j].IsAllocated)
			{
				array2[j].Free();
			}
		}
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int InitializeEx(ref Guid appGuid, int ppcrlVersion, uint updateFlags, Initialize_Options[] initOptions, uint count)
	{
		int num = 0;
		IDCRL_OPTION[] array = new IDCRL_OPTION[initOptions.Length];
		IntPtr zero = IntPtr.Zero;
		GCHandle[] array2 = new GCHandle[initOptions.Length];
		int num2 = 0;
		for (int i = 0; i < initOptions.Length; i++)
		{
			switch (initOptions[i].optionType)
			{
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY:
			{
				num2 = Marshal.SizeOf(initOptions[i].proxyInfo);
				byte[] value7 = new byte[num2];
				ref GCHandle reference7 = ref array2[i];
				reference7 = GCHandle.Alloc(value7, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.StructureToPtr(initOptions[i].proxyInfo, zero, fDeleteOld: true);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_PASSWORD:
			{
				byte[] bytes3 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes3.Length;
				byte[] value6 = new byte[bytes3.Length];
				ref GCHandle reference6 = ref array2[i];
				reference6 = GCHandle.Alloc(value6, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes3, 0, zero, bytes3.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_USERNAME:
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes2.Length;
				byte[] value5 = new byte[bytes2.Length];
				ref GCHandle reference5 = ref array2[i];
				reference5 = GCHandle.Alloc(value5, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes2, 0, zero, bytes2.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_CONNECT_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value4 = new byte[num2];
				ref GCHandle reference4 = ref array2[i];
				reference4 = GCHandle.Alloc(value4, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_RECEIVE_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value3 = new byte[num2];
				ref GCHandle reference3 = ref array2[i];
				reference3 = GCHandle.Alloc(value3, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_SEND_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value2 = new byte[num2];
				ref GCHandle reference2 = ref array2[i];
				reference2 = GCHandle.Alloc(value2, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_ENVIRONMENT:
			{
				byte[] bytes = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes.Length;
				byte[] value = new byte[bytes.Length];
				ref GCHandle reference = ref array2[i];
				reference = GCHandle.Alloc(value, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes, 0, zero, bytes.Length);
				break;
			}
			default:
				zero = IntPtr.Zero;
				num2 = 0;
				break;
			}
			array[i].m_dwId = initOptions[i].optionType;
			array[i].m_pValue = zero;
			array[i].m_cbValue = (uint)num2;
			zero = IntPtr.Zero;
			num2 = 0;
		}
		num = NativeMethods.InitializeEx(ref appGuid, ppcrlVersion, updateFlags, array, count);
		for (int j = 0; j < initOptions.Length; j++)
		{
			array[j].m_pValue = IntPtr.Zero;
			if (array2[j].IsAllocated)
			{
				array2[j].Free();
			}
		}
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int InitializeApp(string appID, int ppcrlVersion, uint updateFlags, Initialize_Options[] initOptions)
	{
		int num = 0;
		IDCRL_OPTION[] array = new IDCRL_OPTION[initOptions.Length];
		IntPtr zero = IntPtr.Zero;
		GCHandle[] array2 = new GCHandle[initOptions.Length];
		int num2 = 0;
		for (int i = 0; i < initOptions.Length; i++)
		{
			switch (initOptions[i].optionType)
			{
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY:
			{
				num2 = Marshal.SizeOf(initOptions[i].proxyInfo);
				byte[] value7 = new byte[num2];
				ref GCHandle reference7 = ref array2[i];
				reference7 = GCHandle.Alloc(value7, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.StructureToPtr(initOptions[i].proxyInfo, zero, fDeleteOld: true);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_PASSWORD:
			{
				byte[] bytes3 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes3.Length;
				byte[] value6 = new byte[bytes3.Length];
				ref GCHandle reference6 = ref array2[i];
				reference6 = GCHandle.Alloc(value6, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes3, 0, zero, bytes3.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_USERNAME:
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes2.Length;
				byte[] value5 = new byte[bytes2.Length];
				ref GCHandle reference5 = ref array2[i];
				reference5 = GCHandle.Alloc(value5, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes2, 0, zero, bytes2.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_CONNECT_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value4 = new byte[num2];
				ref GCHandle reference4 = ref array2[i];
				reference4 = GCHandle.Alloc(value4, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_RECEIVE_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value3 = new byte[num2];
				ref GCHandle reference3 = ref array2[i];
				reference3 = GCHandle.Alloc(value3, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_SEND_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value2 = new byte[num2];
				ref GCHandle reference2 = ref array2[i];
				reference2 = GCHandle.Alloc(value2, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_ENVIRONMENT:
			{
				byte[] bytes = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes.Length;
				byte[] value = new byte[bytes.Length];
				ref GCHandle reference = ref array2[i];
				reference = GCHandle.Alloc(value, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes, 0, zero, bytes.Length);
				break;
			}
			default:
				zero = IntPtr.Zero;
				num2 = 0;
				break;
			}
			array[i].m_dwId = initOptions[i].optionType;
			array[i].m_pValue = zero;
			array[i].m_cbValue = (uint)num2;
			zero = IntPtr.Zero;
			num2 = 0;
		}
		num = NativeMethods.InitializeApp(appID, ppcrlVersion, updateFlags, array, (uint)array.Length);
		for (int j = 0; j < initOptions.Length; j++)
		{
			array[j].m_pValue = IntPtr.Zero;
			if (array2[j].IsAllocated)
			{
				array2[j].Free();
			}
		}
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetIdcrlOptions(Initialize_Options[] initOptions, uint updateFlags)
	{
		int num = 0;
		IDCRL_OPTION[] array = new IDCRL_OPTION[initOptions.Length];
		IntPtr zero = IntPtr.Zero;
		GCHandle[] array2 = new GCHandle[initOptions.Length];
		int num2 = 0;
		for (int i = 0; i < initOptions.Length; i++)
		{
			switch (initOptions[i].optionType)
			{
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY:
			{
				num2 = Marshal.SizeOf(initOptions[i].proxyInfo);
				byte[] value7 = new byte[num2];
				ref GCHandle reference7 = ref array2[i];
				reference7 = GCHandle.Alloc(value7, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.StructureToPtr(initOptions[i].proxyInfo, zero, fDeleteOld: true);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_PASSWORD:
			{
				byte[] bytes3 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes3.Length;
				byte[] value6 = new byte[bytes3.Length];
				ref GCHandle reference6 = ref array2[i];
				reference6 = GCHandle.Alloc(value6, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes3, 0, zero, bytes3.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_PROXY_USERNAME:
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes2.Length;
				byte[] value5 = new byte[bytes2.Length];
				ref GCHandle reference5 = ref array2[i];
				reference5 = GCHandle.Alloc(value5, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes2, 0, zero, bytes2.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_CONNECT_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value4 = new byte[num2];
				ref GCHandle reference4 = ref array2[i];
				reference4 = GCHandle.Alloc(value4, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_RECEIVE_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value3 = new byte[num2];
				ref GCHandle reference3 = ref array2[i];
				reference3 = GCHandle.Alloc(value3, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_SEND_TIMEOUT:
			{
				num2 = Marshal.SizeOf(initOptions[i].timeOut[0].GetType()) * initOptions[i].timeOut.Length;
				byte[] value2 = new byte[num2];
				ref GCHandle reference2 = ref array2[i];
				reference2 = GCHandle.Alloc(value2, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(initOptions[i].timeOut, 0, zero, initOptions[i].timeOut.Length);
				break;
			}
			case IDCRL_OPTION_ID.IDCRL_OPTION_ENVIRONMENT:
			{
				byte[] bytes = Encoding.Unicode.GetBytes(initOptions[i].proxyUserInfo);
				num2 = bytes.Length;
				byte[] value = new byte[bytes.Length];
				ref GCHandle reference = ref array2[i];
				reference = GCHandle.Alloc(value, GCHandleType.Pinned);
				zero = array2[i].AddrOfPinnedObject();
				Marshal.Copy(bytes, 0, zero, bytes.Length);
				break;
			}
			default:
				zero = IntPtr.Zero;
				num2 = 0;
				break;
			}
			array[i].m_dwId = initOptions[i].optionType;
			array[i].m_pValue = zero;
			array[i].m_cbValue = (uint)num2;
			zero = IntPtr.Zero;
			num2 = 0;
		}
		num = NativeMethods.SetIdcrlOptions(array, (uint)array.Length, updateFlags);
		for (int j = 0; j < initOptions.Length; j++)
		{
			array[j].m_pValue = IntPtr.Zero;
			if (array2[j].IsAllocated)
			{
				array2[j].Free();
			}
		}
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int Uninitialize()
	{
		int num = 0;
		num = NativeMethods.Uninitialize();
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CreateIdentityHandle(string memberName, uint identityFlags, out IntPtr hIdentity)
	{
		int num = 0;
		hIdentity = IntPtr.Zero;
		num = NativeMethods.CreateIdentityHandle(memberName, identityFlags, out hIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int AuthIdentityToService(IntPtr hIdentity, string serviceTarget, string servicePolicy, uint serviceTokenFlags, out AuthState authState)
	{
		int num = 0;
		IntPtr Token = IntPtr.Zero;
		uint ResultFlags = 0u;
		IntPtr SessionKey = IntPtr.Zero;
		uint SessionKeyLength = 0u;
		num = NativeMethods.AuthIdentityToService(hIdentity, serviceTarget, servicePolicy, serviceTokenFlags, out Token, out ResultFlags, out SessionKey, out SessionKeyLength);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		authState = default(AuthState);
		authState.token = ((Token == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(Token));
		authState.resultFlags = ResultFlags;
		authState.sessionKey = ((SessionKey == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(SessionKey));
		authState.sessionKeyLength = SessionKeyLength;
		InternalPassportFreeMemory(Token);
		InternalPassportFreeMemory(SessionKey);
		return num;
	}

	internal int LogonIdentity(IntPtr hIdentity, string servicePolicy, uint logonFlags)
	{
		int num = 0;
		num = NativeMethods.LogonIdentity(hIdentity, servicePolicy, logonFlags);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int LogonIdentityEx(IntPtr hIdentity, string authPolicy, uint logonFlags, RSTParams[] rstParam, uint paramCount)
	{
		int num = 0;
		num = NativeMethods.LogonIdentityEx(hIdentity, authPolicy, logonFlags, rstParam, paramCount);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetCredential(IntPtr hIdentity, string credType, string credValue)
	{
		int num = 0;
		num = NativeMethods.SetCredential(hIdentity, credType, credValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetAuthState(IntPtr hIdentity, out LogonState state)
	{
		int AuthState = 0;
		int AuthRequired = 0;
		int RequestStatus = 0;
		IntPtr WebFlowUrl = IntPtr.Zero;
		int num = 0;
		num = NativeMethods.GetAuthState(hIdentity, out AuthState, out AuthRequired, out RequestStatus, out WebFlowUrl);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		state = default(LogonState);
		state.AuthRequired = AuthRequired;
		state.AuthState = AuthState;
		state.RequestStatus = RequestStatus;
		state.WebFlowUrl = ((WebFlowUrl == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(WebFlowUrl));
		InternalPassportFreeMemory(WebFlowUrl);
		return num;
	}

	internal int AuthIdentityToServiceEx(IntPtr hIdentity, uint serviceTokenFlags, RSTParams[] rstParams, uint rstParamCount)
	{
		int num = 0;
		num = NativeMethods.AuthIdentityToServiceEx(hIdentity, serviceTokenFlags, rstParams, rstParamCount);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetCertificate(IntPtr hIdentity, RSTParams pcRSTParams, uint dwMinTTL, uint certRequestFlags, out IntPtr certContext)
	{
		int num = 0;
		IntPtr ppbPOP = IntPtr.Zero;
		uint pcbPOP = 0u;
		certContext = IntPtr.Zero;
		IntPtr ppCACertContext = IntPtr.Zero;
		num = NativeMethods.GetCertificate(hIdentity, ref pcRSTParams, ref dwMinTTL, certRequestFlags, out certContext, out ppbPOP, out pcbPOP, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetCertificate(IntPtr hIdentity, RSTParams pcRSTParams, uint dwMinTTL, uint certRequestFlags, out X509Certificate cert)
	{
		int num = 0;
		IntPtr ppbPOP = IntPtr.Zero;
		uint pcbPOP = 0u;
		IntPtr pcertContext = IntPtr.Zero;
		IntPtr ppCACertContext = IntPtr.Zero;
		num = NativeMethods.GetCertificate(hIdentity, ref pcRSTParams, ref dwMinTTL, certRequestFlags, out pcertContext, out ppbPOP, out pcbPOP, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		cert = new X509Certificate(pcertContext);
		return num;
	}

	internal int GetCertificate(IntPtr hIdentity, RSTParams pcRSTParams, uint dwMinTTL, uint certRequestFlags, out IntPtr certContext, IntPtr popBlob, out uint popBlobSize, out IntPtr ppCACertContext)
	{
		int num = 0;
		popBlob = IntPtr.Zero;
		popBlobSize = 0u;
		certContext = IntPtr.Zero;
		ppCACertContext = IntPtr.Zero;
		num = NativeMethods.GetCertificate(hIdentity, ref pcRSTParams, ref dwMinTTL, certRequestFlags, out certContext, out popBlob, out popBlobSize, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetCertificate(IntPtr hIdentity, RSTParams pcRSTParams, uint dwMinTTL, uint certRequestFlags, out CertSet certSet)
	{
		int num = 0;
		IntPtr ppbPOP = IntPtr.Zero;
		uint pcbPOP = 0u;
		IntPtr pcertContext = IntPtr.Zero;
		IntPtr ppCACertContext = IntPtr.Zero;
		num = NativeMethods.GetCertificate(hIdentity, ref pcRSTParams, ref dwMinTTL, certRequestFlags, out pcertContext, out ppbPOP, out pcbPOP, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		if (num == 297031)
		{
			certSet = default(CertSet);
		}
		else
		{
			certSet = new CertSet(pcertContext, ppbPOP, pcbPOP, ppCACertContext);
		}
		return num;
	}

	internal int GetAssertion(IntPtr hIdentity, RSTParams pcRSTParams, uint dwMinTTL, uint certRequestFlags, out CertSet certSet)
	{
		int num = 0;
		IntPtr ppbPOP = IntPtr.Zero;
		uint pcbPOP = 0u;
		IntPtr pcertContext = IntPtr.Zero;
		IntPtr ppCACertContext = IntPtr.Zero;
		num = NativeMethods.GetAssertion(hIdentity, ref pcRSTParams, ref dwMinTTL, certRequestFlags, out pcertContext, out ppbPOP, out pcbPOP, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		if (num == 297031)
		{
			certSet = default(CertSet);
		}
		else
		{
			certSet = new CertSet(pcertContext, ppbPOP, pcbPOP, ppCACertContext);
		}
		return num;
	}

	internal int GetAuthStateEx(IntPtr hIdentity, string serviceTarget, out LogonState state)
	{
		int AuthState = 0;
		int AuthRequired = 0;
		int RequestStatus = 0;
		IntPtr WebFlowUrl = IntPtr.Zero;
		int num = 0;
		num = NativeMethods.GetAuthStateEx(hIdentity, serviceTarget, out AuthState, out AuthRequired, out RequestStatus, out WebFlowUrl);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		state = default(LogonState);
		state.AuthState = AuthState;
		state.AuthRequired = AuthRequired;
		state.RequestStatus = RequestStatus;
		state.WebFlowUrl = ((WebFlowUrl == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(WebFlowUrl));
		InternalPassportFreeMemory(WebFlowUrl);
		return num;
	}

	internal int GetAuthenticationStatus(IntPtr hIdentity, string wzServiceTarget, uint dwVersion, out IDCRL_STATUS_CURRENT currentStatus)
	{
		IntPtr ppStatus = IntPtr.Zero;
		int num = 0;
		num = NativeMethods.GetAuthenticationStatus(hIdentity, wzServiceTarget, dwVersion, out ppStatus);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		currentStatus = new IDCRL_STATUS_CURRENT();
		Marshal.PtrToStructure(ppStatus, currentStatus);
		InternalPassportFreeMemory(ppStatus);
		return num;
	}

	internal int VerifyCertificate(IntPtr pcertContext, ref uint dwMinTTL, IntPtr popBlob, uint popSize, out IntPtr ppCACertContext)
	{
		int num = 0;
		ppCACertContext = IntPtr.Zero;
		num = NativeMethods.VerifyCertificate(pcertContext, ref dwMinTTL, popBlob, popSize, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int VerifyCertificate(IntPtr pcertContext, ref uint dwMinTTL, IntPtr popBlob, uint popSize, out X509Certificate ppCACert)
	{
		int num = 0;
		IntPtr ppCACertContext = IntPtr.Zero;
		num = NativeMethods.VerifyCertificate(pcertContext, ref dwMinTTL, popBlob, popSize, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		ppCACert = new X509Certificate(ppCACertContext);
		return num;
	}

	internal int VerifyCertificate(IntPtr pcertContext, ref uint dwMinTTL, out X509Certificate ppCACert)
	{
		int num = 0;
		IntPtr ppCACertContext = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		uint cbPOP = 0u;
		num = NativeMethods.VerifyCertificate(pcertContext, ref dwMinTTL, zero, cbPOP, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		ppCACert = new X509Certificate(ppCACertContext);
		return num;
	}

	internal int VerifyAssertion(IntPtr pcertContext, ref uint dwMinTTL, IntPtr popBlob, uint popSize, out IntPtr ppCACertContext)
	{
		int num = 0;
		ppCACertContext = IntPtr.Zero;
		num = NativeMethods.VerifyAssertion(pcertContext, ref dwMinTTL, popBlob, popSize, out ppCACertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetIdentityCallback(IntPtr hIdentity, CallBackDelegateWithData CallbackFunction)
	{
		int num = 0;
		IntPtr zero = IntPtr.Zero;
		num = NativeMethods.SetIdentityCallback(hIdentity, CallbackFunction, zero);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetIdentityCallback(IntPtr hIdentity, CallBackDelegateWithData CallbackFunction, IntPtr callBackData)
	{
		int num = 0;
		num = NativeMethods.SetIdentityCallback(hIdentity, CallbackFunction, callBackData);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetChangeNotificationCallback(string virtualApp, uint flags, UserStateChangedCallback callback)
	{
		int num = 0;
		num = NativeMethods.SetChangeNotificationCallback(virtualApp, flags, callback);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetChangeNotificationCallback(UserStateChangedCallback callback)
	{
		int num = 0;
		num = NativeMethods.SetChangeNotificationCallback(string.Empty, 0u, callback);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int RemoveChangeNotificationCallback()
	{
		int num = 0;
		num = NativeMethods.RemoveChangeNotificationCallback();
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CancelPendingRequest(IntPtr hIdentity)
	{
		int num = 0;
		num = NativeMethods.CancelPendingRequest(hIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CloseIdentityHandle(IntPtr hIdentity)
	{
		int num = 0;
		num = NativeMethods.CloseIdentityHandle(hIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int PersistCredential(IntPtr hIdentity, string credType)
	{
		int num = 0;
		num = NativeMethods.PersistCredential(hIdentity, credType);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int EnumIdentitiesWithCachedCredentials(string credType, out long credHandle)
	{
		int num = 0;
		IntPtr EnumHandle = IntPtr.Zero;
		credHandle = 0L;
		num = NativeMethods.EnumIdentitiesWithCachedCredentials(credType, out EnumHandle);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		credHandle = EnumHandle.ToInt64();
		return num;
	}

	internal string NextIdentity(int enumHandle)
	{
		int num = 0;
		IntPtr MemberName = default(IntPtr);
		IntPtr enumHandle2 = new IntPtr(enumHandle);
		num = NativeMethods.NextIdentity(enumHandle2, ref MemberName);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return Marshal.PtrToStringUni(MemberName);
	}

	internal int NextIdentity(int enumHandle, out string userName)
	{
		int num = 0;
		IntPtr MemberName = default(IntPtr);
		IntPtr enumHandle2 = new IntPtr(enumHandle);
		num = NativeMethods.NextIdentity(enumHandle2, ref MemberName);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		userName = Marshal.PtrToStringUni(MemberName);
		return num;
	}

	internal int CloseEnumIdentitiesHandle(int enumHandle)
	{
		int num = 0;
		IntPtr enumHandle2 = new IntPtr(enumHandle);
		num = NativeMethods.CloseEnumIdentitiesHandle(enumHandle2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int RemovePersistedCredential(IntPtr hIdentity, string credType)
	{
		int num = 0;
		num = NativeMethods.RemovePersistedCredential(hIdentity, credType);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetIdentityPropertyByName(IntPtr hIdentity, string PropertyName, out string strPropertyVal)
	{
		int num = 0;
		IntPtr PropertyValue = IntPtr.Zero;
		strPropertyVal = string.Empty;
		num = NativeMethods.GetIdentityPropertyByName(hIdentity, PropertyName, out PropertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		strPropertyVal = Marshal.PtrToStringUni(PropertyValue);
		return num;
	}

	internal string GetIdentityPropertyByName(IntPtr hIdentity, string PropertyName)
	{
		int num = 0;
		IntPtr PropertyValue = IntPtr.Zero;
		string empty = string.Empty;
		num = NativeMethods.GetIdentityPropertyByName(hIdentity, PropertyName, out PropertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return (PropertyValue == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(PropertyValue);
	}

	internal int GetIdentityProperty(IntPtr hIdentity, PassportIdentityProperty PropertyName, out string strPropertyVal)
	{
		int num = 0;
		IntPtr PropertyValue = IntPtr.Zero;
		strPropertyVal = string.Empty;
		num = NativeMethods.GetIdentityProperty(hIdentity, PropertyName, out PropertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		strPropertyVal = Marshal.PtrToStringUni(PropertyValue);
		return num;
	}

	internal string GetIdentityProperty(IntPtr hIdentity, PassportIdentityProperty PropertyName)
	{
		int num = 0;
		IntPtr PropertyValue = IntPtr.Zero;
		string empty = string.Empty;
		num = NativeMethods.GetIdentityProperty(hIdentity, PropertyName, out PropertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		empty = ((PropertyValue == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(PropertyValue));
		InternalPassportFreeMemory(PropertyValue);
		return empty;
	}

	internal int GetPreferredAuthUIContextSize(IntPtr hIdentity, out Size size)
	{
		int num = 0;
		size = default(Size);
		num = NativeMethods.GetPreferredAuthUIContextSize(hIdentity, out size);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CreatePassportAuthUIContext(ref PassportCredUIInfo credUIInfo, ref PassportCredCustomUI credUICustomUI, out long authUIContextHandle)
	{
		IntPtr AuthContext = IntPtr.Zero;
		int num = 0;
		authUIContextHandle = 0L;
		num = NativeMethods.CreatePassportAuthUIContext(ref credUIInfo, ref credUICustomUI, out AuthContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		authUIContextHandle = AuthContext.ToInt64();
		return num;
	}

	internal int DestroyPassportAuthUIContext(int authUIContextHandle)
	{
		int num = 0;
		IntPtr authContext = new IntPtr(authUIContextHandle);
		num = NativeMethods.DestroyPassportAuthUIContext(authContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int LogonIdentityWithUI(int authContext, IntPtr hIdentity, string policy, uint logonFlags)
	{
		IntPtr authContext2 = new IntPtr(authContext);
		int num = 0;
		num = NativeMethods.LogonIdentityWithUI(authContext2, hIdentity, policy, logonFlags);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int MoveAuthUIContext(int authContext, Point position, Size newSize)
	{
		IntPtr authContext2 = new IntPtr(authContext);
		int num = 0;
		num = NativeMethods.MoveAuthUIContext(authContext2, position, newSize);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetWebAuthUrl(IntPtr hIdentity, string targetService, string policy, string additionalParams, string sourceService, out MD5Data md5data)
	{
		IntPtr WebAuthUrl = IntPtr.Zero;
		IntPtr PostData = IntPtr.Zero;
		md5data = default(MD5Data);
		int num = 0;
		num = NativeMethods.GetWebAuthUrl(hIdentity, targetService, policy, additionalParams, sourceService, out WebAuthUrl, out PostData);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		if (WebAuthUrl != IntPtr.Zero && PostData != IntPtr.Zero)
		{
			md5data.md5Url = Marshal.PtrToStringUni(WebAuthUrl);
			md5data.postData = Marshal.PtrToStringUni(PostData);
		}
		InternalPassportFreeMemory(WebAuthUrl);
		InternalPassportFreeMemory(PostData);
		return num;
	}

	internal bool HasPersistedCredentials(IntPtr hIdentity, string CredType)
	{
		long HasPersistentCred = 0L;
		int num = 0;
		num = NativeMethods.HasPersistedCredential(hIdentity, CredType, out HasPersistentCred);
		if (num != 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return (HasPersistentCred == 1) ? true : false;
	}

	internal int PassportFreeMemory(IntPtr buffer)
	{
		int num = 0;
		num = NativeMethods.PassportFreeMemory(buffer);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int SetIdentityProperty(IntPtr hIdentity, PassportIdentityProperty iProperty, string propertyValue)
	{
		int num = 0;
		num = NativeMethods.SetIdentityProperty(hIdentity, iProperty, propertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetExtendedError(IntPtr hIdentity, out IDCRL_ERROR_CATEGORY category, out uint errorCode, out string errorBlob)
	{
		int num = 0;
		IntPtr zero = IntPtr.Zero;
		IntPtr errorBlob2 = IntPtr.Zero;
		uint errorCategory = 0u;
		num = NativeMethods.GetExtendedError(hIdentity, zero, out errorCategory, out errorCode, out errorBlob2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		errorBlob = ((errorBlob2 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(errorBlob2));
		switch (errorCategory)
		{
		case 1u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_REQUEST_BUILD_ERROR;
			break;
		case 2u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_REQUEST_SEND_ERROR;
			break;
		case 3u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_RECEIVE_ERROR;
			break;
		case 4u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_READ_ERROR;
			break;
		case 5u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_REPSONSE_PARSE_ERROR;
			break;
		case 6u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_SIG_DECRYPT_ERROR;
			break;
		case 7u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_PARSE_HEADER_ERROR;
			break;
		case 8u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_PARSE_TOKEN_ERROR;
			break;
		case 9u:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_PUTCERT_ERROR;
			break;
		default:
			category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_RECEIVE_ERROR;
			break;
		}
		InternalPassportFreeMemory(errorBlob2);
		return num;
	}

	internal int GetExtendedError(IntPtr hIdentity, out ExtendedError extentedError)
	{
		int num = 0;
		IntPtr zero = IntPtr.Zero;
		IntPtr errorBlob = IntPtr.Zero;
		uint errorCategory = 0u;
		uint errorCode = 0u;
		extentedError = default(ExtendedError);
		try
		{
			num = NativeMethods.GetExtendedError(hIdentity, zero, out errorCategory, out errorCode, out errorBlob);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
		}
		if (num < 0)
		{
			IDCRLException ex2 = new IDCRLException(num);
			throw ex2;
		}
		extentedError.errorBlob = ((errorBlob == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(errorBlob));
		extentedError.errorCode = errorCode;
		switch (errorCategory)
		{
		case 1u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_REQUEST_BUILD_ERROR;
			break;
		case 2u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_REQUEST_SEND_ERROR;
			break;
		case 3u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_RECEIVE_ERROR;
			break;
		case 4u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_READ_ERROR;
			break;
		case 5u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_REPSONSE_PARSE_ERROR;
			break;
		case 6u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_SIG_DECRYPT_ERROR;
			break;
		case 7u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_PARSE_HEADER_ERROR;
			break;
		case 8u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_PARSE_TOKEN_ERROR;
			break;
		case 9u:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_PUTCERT_ERROR;
			break;
		default:
			extentedError.category = IDCRL_ERROR_CATEGORY.IDCRL_RESPONSE_RECEIVE_ERROR;
			break;
		}
		return num;
	}

	private void InternalPassportFreeMemory(IntPtr o)
	{
		int num = NativeMethods.PassportFreeMemory(o);
		StackTrace stackTrace = new StackTrace();
		string name = stackTrace.GetFrame(1).GetMethod().Name;
		if (num < 0)
		{
			string message = "PassportFreeMemory Called from " + name + " threw an Exception " + num.ToString("X", CultureInfo.InvariantCulture);
			IDCRLException ex = new IDCRLException(num, message, null);
			throw ex;
		}
	}

	internal IntPtr ConvertStrToPtr(string str)
	{
		IntPtr zero = IntPtr.Zero;
		GCHandle gCHandle = default(GCHandle);
		byte[] bytes = Encoding.Unicode.GetBytes(str);
		byte[] value = new byte[bytes.Length];
		zero = GCHandle.Alloc(value, GCHandleType.Pinned).AddrOfPinnedObject();
		Marshal.Copy(bytes, 0, zero, bytes.Length);
		return zero;
	}

	internal int CacheAuthState(IntPtr hIdentity, string virtualAppName)
	{
		int num = 0;
		num = NativeMethods.CacheAuthState(hIdentity, virtualAppName, 0u);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CacheAuthState(IntPtr hIdentity, string virtualAppName, uint flags)
	{
		int num = 0;
		num = NativeMethods.CacheAuthState(hIdentity, virtualAppName, flags);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int RemoveAuthStateFromCache(string username, string virtualAppName, uint flags)
	{
		int num = 0;
		num = NativeMethods.RemoveAuthStateFromCache(username, virtualAppName, flags);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int RemoveAuthStateFromCache(string username, string virtualAppName)
	{
		int num = 0;
		num = NativeMethods.RemoveAuthStateFromCache(username, virtualAppName, 0u);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CreateIdentityHandleFromCachedAuthState(string username, string virtualAppName, uint flags, out IntPtr hIdentity)
	{
		int num = 0;
		hIdentity = IntPtr.Zero;
		num = NativeMethods.CreateIdentityHandleFromCachedAuthState(username, virtualAppName, flags, out hIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CreateIdentityHandleFromCachedAuthState(string virtualAppName, uint flags, out IntPtr hIdentity)
	{
		int num = 0;
		hIdentity = IntPtr.Zero;
		num = NativeMethods.CreateIdentityHandleFromCachedAuthState(virtualAppName, flags, out hIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CreateIdentityHandleFromAuthState(string authToken, uint flags, out IntPtr hIdentity)
	{
		int num = 0;
		hIdentity = IntPtr.Zero;
		num = NativeMethods.CreateIdentityHandleFromAuthState(authToken, flags, out hIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetWebAuthUrlEx(IntPtr hIdentity, WebAuthOptions authType, string targetService, string policy, string additionalParams, out SHA1 sha1Data)
	{
		IntPtr WebAuthUrl = IntPtr.Zero;
		IntPtr PostData = IntPtr.Zero;
		sha1Data = default(SHA1);
		int num = 0;
		num = NativeMethods.GetWebAuthUrlEx(hIdentity, (uint)authType, targetService, policy, additionalParams, out WebAuthUrl, out PostData);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		if (WebAuthUrl != IntPtr.Zero && PostData != IntPtr.Zero)
		{
			sha1Data.sha1Url = Marshal.PtrToStringUni(WebAuthUrl);
			sha1Data.sha1PostData = Marshal.PtrToStringUni(PostData);
		}
		InternalPassportFreeMemory(WebAuthUrl);
		InternalPassportFreeMemory(PostData);
		return num;
	}

	internal int ExportAuthState(IntPtr hIdentity, uint flags, out string authToken)
	{
		int num = 0;
		authToken = string.Empty;
		IntPtr authToken2 = IntPtr.Zero;
		num = NativeMethods.ExportAuthState(hIdentity, flags, out authToken2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		authToken = ((authToken2 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(authToken2));
		return num;
	}

	internal int ExportAuthState(IntPtr hIdentity, out string authToken)
	{
		int num = 0;
		authToken = string.Empty;
		IntPtr authToken2 = IntPtr.Zero;
		num = NativeMethods.ExportAuthState(hIdentity, 0u, out authToken2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		authToken = ((authToken2 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(authToken2));
		InternalPassportFreeMemory(authToken2);
		return num;
	}

	internal string GetExtendedProperty(string propertyName)
	{
		int num = 0;
		IntPtr propertyValue = IntPtr.Zero;
		string empty = string.Empty;
		num = NativeMethods.GetExtendedProperty(propertyName, out propertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		empty = ((propertyValue == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(propertyValue));
		InternalPassportFreeMemory(propertyValue);
		return empty;
	}

	internal int SetExtendedProperty(string propertyName, string propertyValue)
	{
		int num = 0;
		num = NativeMethods.SetExtendedProperty(propertyName, propertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal string GetUserExtendedProperty(string userName, string property)
	{
		int num = 0;
		IntPtr propertyValue = IntPtr.Zero;
		string empty = string.Empty;
		num = NativeMethods.GetUserExtendedProperty(userName, property, out propertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		empty = ((propertyValue == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(propertyValue));
		InternalPassportFreeMemory(propertyValue);
		return empty;
	}

	internal int SetUserExtendedProperty(string username, string property, string propertyValue)
	{
		int num = 0;
		num = NativeMethods.SetUserExtendedProperty(username, property, propertyValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal string GetServiceConfig(string valueName)
	{
		int num = 0;
		IntPtr UrlValue = IntPtr.Zero;
		string empty = string.Empty;
		num = NativeMethods.GetServiceConfig(valueName, out UrlValue);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		empty = ((UrlValue == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(UrlValue));
		InternalPassportFreeMemory(UrlValue);
		return empty;
	}

	internal int EncryptWithSessionKey(IntPtr hIdentity, string serviceName, uint algIdEncrypt, uint algIdHash, string data, out IntPtr cipherPtr, out uint cipherSize)
	{
		IntPtr zero = IntPtr.Zero;
		GCHandle gCHandle = default(GCHandle);
		int length = data.Length;
		int num = 0;
		byte[] value = new byte[data.Length];
		zero = GCHandle.Alloc(value, GCHandleType.Pinned).AddrOfPinnedObject();
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		byte[] bytes = aSCIIEncoding.GetBytes(data);
		Marshal.Copy(bytes, 0, zero, length);
		cipherPtr = IntPtr.Zero;
		num = NativeMethods.EncryptWithSessionKey(hIdentity, serviceName, algIdEncrypt, algIdHash, zero, (uint)length, out cipherPtr, out cipherSize);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int DecryptWithSessionKey(IntPtr hIdentity, string serviceName, uint algIdEncrypt, uint algIdHash, IntPtr cipherPtr, uint cipherSize, out string data, out uint dataSize)
	{
		IntPtr data2 = IntPtr.Zero;
		int num = 0;
		dataSize = 0u;
		num = NativeMethods.DecryptWithSessionKey(hIdentity, serviceName, algIdEncrypt, algIdHash, cipherPtr, cipherSize, out data2, out dataSize);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		byte[] array = new byte[dataSize];
		Marshal.Copy(data2, array, 0, (int)dataSize);
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		data = aSCIIEncoding.GetString(array);
		InternalPassportFreeMemory(data2);
		return num;
	}

	internal int MigratePersistedCredentials(ref Guid appGuid, bool keepOldCreds, out uint migratedUserCount)
	{
		int num = 0;
		migratedUserCount = 0u;
		num = NativeMethods.MigratePersistedCredentials(ref appGuid, keepOldCreds, out migratedUserCount);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetDeviceID(int dwFlags, string additionalParams, out string strDeviceId, out X509Certificate2 didCert)
	{
		int num = 0;
		didCert = null;
		IntPtr deviceId = IntPtr.Zero;
		strDeviceId = string.Empty;
		IntPtr didCertContext = IntPtr.Zero;
		num = NativeMethods.GetDeviceId(dwFlags, additionalParams, out deviceId, out didCertContext);
		if (num == 0)
		{
			strDeviceId = Marshal.PtrToStringUni(deviceId);
			didCert = new X509Certificate2(didCertContext);
		}
		return num;
	}

	internal int GetDeviceID(int dwFlags, string additionalParams, out string strDeviceId, out CertSet certSet)
	{
		int num = 0;
		certSet = default(CertSet);
		IntPtr deviceId = IntPtr.Zero;
		strDeviceId = string.Empty;
		IntPtr didCertContext = IntPtr.Zero;
		num = NativeMethods.GetDeviceId(dwFlags, additionalParams, out deviceId, out didCertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		strDeviceId = Marshal.PtrToStringUni(deviceId);
		InternalPassportFreeMemory(deviceId);
		if (num == 297031)
		{
			certSet = default(CertSet);
		}
		else
		{
			certSet = new CertSet(didCertContext, IntPtr.Zero, 0u, IntPtr.Zero);
		}
		return num;
	}

	internal int SetDeviceConsent(int dwFlags, int dwConsentSetting, string additionalParams)
	{
		int num = 0;
		return NativeMethods.SetDeviceConsent(dwFlags, dwConsentSetting, additionalParams);
	}

	internal int SetDeviceConsentExcpt(int dwFlags, int dwConsentSetting, string additionalParams)
	{
		int num = 0;
		num = NativeMethods.SetDeviceConsent(dwFlags, dwConsentSetting, additionalParams);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int CloseDeviceID(int dwFlags, string additionalParams)
	{
		int num = 0;
		return NativeMethods.CloseDeviceID(dwFlags, additionalParams);
	}

	internal int CloseDeviceIDExcpt(int dwFlags, string additionalParams)
	{
		int num = 0;
		num = NativeMethods.CloseDeviceID(dwFlags, additionalParams);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GenerateDeviceToken(int dwFlags, string additionalParams, string audience, out string strDeviceToken)
	{
		int num = 0;
		IntPtr pwszDeviceToken = IntPtr.Zero;
		strDeviceToken = string.Empty;
		num = NativeMethods.GenerateDeviceToken(dwFlags, additionalParams, audience, out pwszDeviceToken);
		if (num == 0)
		{
			strDeviceToken = Marshal.PtrToStringUni(pwszDeviceToken);
			InternalPassportFreeMemory(pwszDeviceToken);
		}
		return num;
	}

	internal int GenerateDeviceTokenExcpt(int dwFlags, string additionalParams, string audience, out string strDeviceToken)
	{
		int num = 0;
		IntPtr pwszDeviceToken = IntPtr.Zero;
		strDeviceToken = string.Empty;
		num = NativeMethods.GenerateDeviceToken(dwFlags, additionalParams, audience, out pwszDeviceToken);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		if (num == 0)
		{
			strDeviceToken = Marshal.PtrToStringUni(pwszDeviceToken);
			InternalPassportFreeMemory(pwszDeviceToken);
		}
		return num;
	}

	internal int GenerateCertToken(IntPtr hIdentity, uint dwFlags, ref string strCertToken)
	{
		int num = 0;
		IntPtr certToken = IntPtr.Zero;
		num = NativeMethods.GenerateCertToken(hIdentity, dwFlags, out certToken);
		if (num == 0)
		{
			strCertToken = Marshal.PtrToStringUni(certToken);
		}
		return num;
	}

	internal int EnumerateCertificates(uint dwFlags, string prgwszCSPs, string prgwszThumbprints, ref IDCRLCertInfo[] idcrlCertInfo)
	{
		int num = 0;
		IntPtr CertInfo = IntPtr.Zero;
		uint dwCerts = 0u;
		num = NativeMethods.EnumerateCertificates(dwFlags, prgwszCSPs, prgwszThumbprints, out dwCerts, out CertInfo);
		idcrlCertInfo = new IDCRLCertInfo[dwCerts];
		for (int i = 0; i < dwCerts; i++)
		{
			ref IDCRLCertInfo reference = ref idcrlCertInfo[i];
			reference = (IDCRLCertInfo)Marshal.PtrToStructure(CertInfo, typeof(IDCRLCertInfo));
			string text = new string(idcrlCertInfo[i].description, 0, new string(idcrlCertInfo[i].description).IndexOf('\0'));
			string text2 = new string(idcrlCertInfo[i].thumbprint, 0, new string(idcrlCertInfo[i].thumbprint).IndexOf('\0'));
			Console.WriteLine("\nDESC: " + text);
			Console.WriteLine("\nTP: " + text2);
			CertInfo = new IntPtr(CertInfo.ToInt64() + Marshal.SizeOf(idcrlCertInfo[i]));
		}
		return num;
	}

	internal int EnumerateCertificates(uint dwFlags, string prgwszCSPs, string prgwszThumbprints, out CertificateInfo[] certInfoList)
	{
		int num = 0;
		IntPtr CertInfo = IntPtr.Zero;
		uint dwCerts = 0u;
		num = NativeMethods.EnumerateCertificates(dwFlags, prgwszCSPs, prgwszThumbprints, out dwCerts, out CertInfo);
		IDCRLCertInfo[] array = new IDCRLCertInfo[dwCerts];
		certInfoList = new CertificateInfo[dwCerts];
		for (int i = 0; i < dwCerts; i++)
		{
			ref IDCRLCertInfo reference = ref array[i];
			reference = (IDCRLCertInfo)Marshal.PtrToStructure(CertInfo, typeof(IDCRLCertInfo));
			certInfoList[i].description = new string(array[i].description, 0, new string(array[i].description).IndexOf('\0'));
			certInfoList[i].thumbprint = new string(array[i].thumbprint, 0, new string(array[i].thumbprint).IndexOf('\0'));
			CertInfo = new IntPtr(CertInfo.ToInt64() + Marshal.SizeOf(array[i]));
		}
		return num;
	}

	internal int EnumerateDeviceID(int dwFlags, string additionalParams, out string[] deviceIDs, out CertSet[] certSet)
	{
		int num = 0;
		uint dwCount = 0u;
		num = NativeMethods.EnumerateDeviceID(dwFlags, additionalParams, out dwCount, out var deviceId, out var didCertContext);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		IntPtr[] array = new IntPtr[dwCount];
		IntPtr[] array2 = new IntPtr[dwCount];
		if (dwCount != 0)
		{
			Marshal.Copy(deviceId, array, 0, (int)dwCount);
			Marshal.Copy(didCertContext, array2, 0, (int)dwCount);
		}
		deviceIDs = new string[dwCount];
		certSet = new CertSet[dwCount];
		for (int i = 0; i < dwCount; i++)
		{
			ref CertSet reference = ref certSet[i];
			reference = new CertSet(array2[i], IntPtr.Zero, 0u, IntPtr.Zero);
			deviceIDs[i] = Marshal.PtrToStringUni(array[i]);
		}
		return num;
	}

	internal int CreateLinkedIdentityHandle(IntPtr hIdentity, uint dwFlags, string wszMemberName, out long linkedIdentity)
	{
		int num = 0;
		IntPtr LinkedIdentity = IntPtr.Zero;
		linkedIdentity = 0L;
		num = NativeMethods.CreateLinkedIdentityHandle(hIdentity, dwFlags, wszMemberName, out LinkedIdentity);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		linkedIdentity = LinkedIdentity.ToInt64();
		return num;
	}

	internal int SaveTweenerCreds(string strUserName, string strPwd)
	{
		int num = 0;
		IntPtr zero = IntPtr.Zero;
		uint dwLen = (uint)(strPwd.Length * 2);
		zero = Marshal.StringToCoTaskMemUni(strPwd);
		num = NativeMethods.SaveTweenerCreds(strUserName, zero, dwLen);
		Marshal.FreeCoTaskMem(zero);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int DeleteTweenerCreds(string strUserName)
	{
		int num = 0;
		num = NativeMethods.DeleteTweenerCreds(strUserName);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int OpenAuthenticatedBrowser(IntPtr hIdentity, WebAuthOptions authType, string targetService, string policy, string additionalParams)
	{
		int num = 0;
		num = NativeMethods.OpenAuthenticatedBrowser(hIdentity, (uint)authType, targetService, policy, additionalParams);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int InitializeIDCRLTraceBuffer(uint dwMaxBufferSizeBytes)
	{
		int num = 0;
		num = NativeMethods.InitializeIDCRLTraceBuffer(dwMaxBufferSizeBytes, null, 0u);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int FlushIDCRLTraceBuffer(string wszFileLocation, out string pwszTraceBuf)
	{
		int num = 0;
		pwszTraceBuf = string.Empty;
		IntPtr pwszTraceBuf2 = IntPtr.Zero;
		num = NativeMethods.FlushIDCRLTraceBuffer(wszFileLocation, null, 0u, out pwszTraceBuf2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		pwszTraceBuf = ((pwszTraceBuf2 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(pwszTraceBuf2));
		InternalPassportFreeMemory(pwszTraceBuf2);
		return num;
	}

	internal int LogonIdentityExWithUI(IntPtr hIdentity, string authPolicy, uint logonFlags, uint ssoFlags, UIParam pcUIParam, RSTParams[] rstParam, uint paramCount)
	{
		int num = 0;
		num = NativeMethods.LogonIdentityExWithUI(hIdentity, authPolicy, logonFlags, ssoFlags, pcUIParam, rstParam, paramCount);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetResponseForHttpChallenge(IntPtr hIdentity, uint logonFlags, uint ssoFlags, UIParam pcUIParam, string wszServiceTarget, string wszChallenge, out string pwszResponse)
	{
		int num = 0;
		pwszResponse = string.Empty;
		IntPtr pwszResponse2 = IntPtr.Zero;
		num = NativeMethods.GetResponseForHttpChallenge(hIdentity, logonFlags, ssoFlags, pcUIParam, wszServiceTarget, wszChallenge, out pwszResponse2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		pwszResponse = ((pwszResponse2 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(pwszResponse2));
		return num;
	}

	internal int SetDefaultUserForTarget(IntPtr hIdentity, uint dwFlags, string wszServiceTarget)
	{
		int num = 0;
		num = NativeMethods.SetDefaultUserForTarget(hIdentity, dwFlags, wszServiceTarget);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetDefaultUserForTarget(uint dwFlags, string wszServiceTarget, out string pwszMemberName)
	{
		int num = 0;
		pwszMemberName = string.Empty;
		IntPtr pwszMemberName2 = IntPtr.Zero;
		num = NativeMethods.GetDefaultUserForTarget(dwFlags, wszServiceTarget, out pwszMemberName2);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		pwszMemberName = ((pwszMemberName2 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringUni(pwszMemberName2));
		return num;
	}

	internal int AssociateDeviceToUser(IntPtr hIdentity, string pwszFriendlyName, uint dwAssocType)
	{
		int num = 0;
		num = NativeMethods.AssociateDeviceToUser(hIdentity, pwszFriendlyName, dwAssocType);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int DisassociateDeviceFromUser(IntPtr hIdentity, uint dwAssocType)
	{
		int num = 0;
		num = NativeMethods.DisassociateDeviceFromUser(hIdentity, dwAssocType);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int EnumerateUserAssociatedDevices(IntPtr hIdentity, uint dwAssocType, string pwzOwnerUserName, out uint pdwCount, out string[] paNames, out string[] paFriendlyNames)
	{
		int num = 0;
		IntPtr paNames2 = IntPtr.Zero;
		IntPtr paFriendlyNames2 = IntPtr.Zero;
		num = NativeMethods.EnumerateUserAssociatedDevices(hIdentity, dwAssocType, pwzOwnerUserName, out pdwCount, out paNames2, out paFriendlyNames2);
		IntPtr[] array = new IntPtr[pdwCount];
		IntPtr[] array2 = new IntPtr[pdwCount];
		if (array.Length > 0)
		{
			Marshal.Copy(paNames2, array, 0, (int)pdwCount);
		}
		if (array2.Length > 0)
		{
			Marshal.Copy(paFriendlyNames2, array2, 0, (int)pdwCount);
		}
		paNames = new string[pdwCount];
		paFriendlyNames = new string[pdwCount];
		for (int i = 0; i < pdwCount; i++)
		{
			paNames[i] = Marshal.PtrToStringUni(array[i]);
			paFriendlyNames[i] = Marshal.PtrToStringUni(array2[i]);
		}
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int UpdateUserAssociatedDeviceProperties(IntPtr hIdentity, uint dwAssocType, uint pdwCount, string[] paPropertyNames, string[] paPropertyValues)
	{
		int num = 0;
		num = NativeMethods.UpdateUserAssociatedDeviceProperties(hIdentity, dwAssocType, pdwCount, paPropertyNames, paPropertyValues);
		if (num < 0)
		{
			IDCRLException ex = new IDCRLException(num);
			throw ex;
		}
		return num;
	}

	internal int GetDeviceShortLivedToken(out string ppszDIDDAtoken)
	{
		int num = 0;
		ppszDIDDAtoken = string.Empty;
		IntPtr ppszDIDDAtoken2 = IntPtr.Zero;
		num = NativeMethods.GetDeviceShortLivedToken(out ppszDIDDAtoken2);
		if (num == 0)
		{
			ppszDIDDAtoken = Marshal.PtrToStringUni(ppszDIDDAtoken2);
		}
		return num;
	}

	internal int ProvisionDeviceId(uint dwDeviceType, uint dwFlags)
	{
		return NativeMethods.ProvisionDeviceId(dwDeviceType, dwFlags);
	}

	internal int DeProvisionDeviceId(uint dwDeviceType, uint dwFlags)
	{
		return NativeMethods.DeProvisionDeviceId(dwDeviceType, dwFlags);
	}

	internal int RenewDeviceId(uint dwDeviceType, uint dwFlags)
	{
		return NativeMethods.RenewDeviceId(dwDeviceType, dwFlags);
	}

	internal int GetDeviceIdEx(uint dwDeviceType, uint dwFlags, string additionalParams, out string strDeviceId, out CertSet certSet)
	{
		int num = 0;
		certSet = default(CertSet);
		IntPtr deviceId = IntPtr.Zero;
		strDeviceId = string.Empty;
		IntPtr didCertContext = IntPtr.Zero;
		num = NativeMethods.GetDeviceIdEx(dwDeviceType, dwFlags, additionalParams, out deviceId, out didCertContext);
		if (num < 0)
		{
			return num;
		}
		strDeviceId = Marshal.PtrToStringUni(deviceId);
		InternalPassportFreeMemory(deviceId);
		if (num == 297031)
		{
			certSet = default(CertSet);
		}
		else
		{
			certSet = new CertSet(didCertContext, IntPtr.Zero, 0u, IntPtr.Zero);
		}
		return num;
	}
}
