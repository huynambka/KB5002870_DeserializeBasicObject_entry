using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.AdomdClient.MsoID;

internal sealed class NativeMethods
{
	private const string IdcrlFileName = "msoidcli.dll";

	static NativeMethods()
	{
		if (!(Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\MSOIdentityCRL", "TargetDir", null) is string path) || LoadLibrary(Path.Combine(path, "msoidcli.dll")) == IntPtr.Zero)
		{
			throw new IDCRLException(string.Format(CultureInfo.CurrentCulture, "Failed to load {0}.\nMicrosoft Online Services Sign-in Assistant should be installed.", "msoidcli.dll"));
		}
	}

	private NativeMethods()
	{
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	internal static extern IntPtr LoadLibrary(string filePath);

	[DllImport("msoidcli.dll")]
	internal static extern int Initialize([In] ref Guid AppGuid, [In] int PpcrlVersion, [In] uint Flags);

	[DllImport("msoidcli.dll")]
	internal static extern int CreateIdentityHandle([In][MarshalAs(UnmanagedType.LPWStr)][Optional] string MemberName, [In] uint Flags, out IntPtr Identity);

	[DllImport("msoidcli.dll")]
	internal static extern int AuthIdentityToService([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string ServiceTarget, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string ServicePolicy, [In] uint TokenRequestFlags, out IntPtr Token, out uint ResultFlags, out IntPtr SessionKey, out uint SessionKeyLength);

	[DllImport("msoidcli.dll")]
	internal static extern int Uninitialize();

	[DllImport("msoidcli.dll")]
	internal static extern int MoveAuthUIContext([In] IntPtr AuthContext, [In] Point Position, [In] Size NewSize);

	[DllImport("msoidcli.dll")]
	internal static extern int DestroyPassportAuthUIContext([In] IntPtr AuthContext);

	[DllImport("msoidcli.dll")]
	internal static extern int CreatePassportAuthUIContext(ref MsoIDCRL.PassportCredUIInfo CredUIInfo, ref MsoIDCRL.PassportCredCustomUI CredUICustomUI, out IntPtr AuthContext);

	[DllImport("msoidcli.dll")]
	internal static extern int GetPreferredAuthUIContextSize([In] IntPtr Identity, out Size Size);

	[DllImport("msoidcli.dll")]
	internal static extern int CloseIdentityHandle([In] IntPtr Identity);

	[DllImport("msoidcli.dll")]
	internal static extern int LogonIdentityWithUI([In] IntPtr AuthContext, [In] IntPtr User, [In][MarshalAs(UnmanagedType.LPWStr)] string wszPolicy, [In] uint dwAuthFlags);

	[DllImport("msoidcli.dll")]
	internal static extern int GetAuthState([In] IntPtr Identity, out int AuthState, out int AuthRequired, out int RequestStatus, out IntPtr WebFlowUrl);

	[DllImport("msoidcli.dll")]
	internal static extern int PassportFreeMemory([In][Out] IntPtr o);

	[DllImport("msoidcli.dll")]
	internal static extern int PersistCredential([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string CredType);

	[DllImport("msoidcli.dll")]
	internal static extern int HasPersistedCredential([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string CredType, out long HasPersistentCred);

	[DllImport("msoidcli.dll")]
	internal static extern int EnumIdentitiesWithCachedCredentials([In][MarshalAs(UnmanagedType.LPWStr)] string CredType, out IntPtr EnumHandle);

	[DllImport("msoidcli.dll")]
	internal static extern int NextIdentity([In] IntPtr EnumHandle, ref IntPtr MemberName);

	[DllImport("msoidcli.dll")]
	internal static extern int SetIdentityProperty([In] IntPtr Identity, MsoIDCRL.PassportIdentityProperty Property, [In][MarshalAs(UnmanagedType.LPWStr)] string PropertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int GetIdentityProperty([In] IntPtr Identity, MsoIDCRL.PassportIdentityProperty Property, out IntPtr PropertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int GetIdentityPropertyByName([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string PropertyName, out IntPtr PropertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int LogonIdentity([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string Policy, uint AuthFlags);

	[DllImport("msoidcli.dll")]
	internal static extern int InitializeEx([In] ref Guid AppGuid, [In] int PpcrlVersion, [In] uint Flags, [In][MarshalAs(UnmanagedType.LPArray)][Optional] MsoIDCRL.IDCRL_OPTION[] pOptions, [In][Optional] uint dwOptions);

	[DllImport("msoidcli.dll")]
	internal static extern int InitializeApp([In][MarshalAs(UnmanagedType.LPWStr)] string AppID, [In] int PpcrlVersion, [In] uint Flags, [In][MarshalAs(UnmanagedType.LPArray)] MsoIDCRL.IDCRL_OPTION[] pOptions, [In] uint dwOptions);

	[DllImport("msoidcli.dll")]
	internal static extern int SetIdcrlOptions([In][MarshalAs(UnmanagedType.LPArray)] MsoIDCRL.IDCRL_OPTION[] pOptions, [In] uint dwOptions, [In] uint Flags);

	[DllImport("msoidcli.dll")]
	internal static extern int SetCredential([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string CredType, [In][MarshalAs(UnmanagedType.LPWStr)] string CredValue);

	[DllImport("msoidcli.dll")]
	internal static extern int BuildAuthTokenRequest([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string Policy, uint AuthFlags, ref IntPtr RequestXML);

	[DllImport("msoidcli.dll")]
	internal static extern int GetWebAuthUrl([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string TargetServiceName, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string ServicePolicy, [In][MarshalAs(UnmanagedType.LPWStr)] string AdditionalPostParams, [In][MarshalAs(UnmanagedType.LPWStr)] string SourceServiceName, out IntPtr WebAuthUrl, out IntPtr PostData);

	[DllImport("msoidcli.dll")]
	internal static extern int RemovePersistedCredential([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string CredType);

	[DllImport("msoidcli.dll")]
	internal static extern int CloseEnumIdentitiesHandle([In] IntPtr EnumHandle);

	[DllImport("msoidcli.dll")]
	internal static extern int BuildServiceTokenRequest([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string ServiceTarget, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string ServicePolicy, uint TokenRequestFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string RequestXML);

	[DllImport("msoidcli.dll")]
	internal static extern int PutTokenResponseEx([In] IntPtr Identity, uint tokenType, [In][MarshalAs(UnmanagedType.LPWStr)] string Response);

	[DllImport("msoidcli.dll")]
	internal static extern int DeriveOfflineKey([In] IntPtr Identity, MsoIDCRL.OfflineKeyMethod Method, ref object OfflineKeyParameters, ref object OfflineKeyMaterial, [In] IntPtr CryptProv, [In] IntPtr SessionKey);

	[DllImport("msoidcli.dll")]
	internal static extern int GetCertificate([In] IntPtr Identity, [In] ref MsoIDCRL.RSTParams pcRSTParams, [In][Out] ref uint dwMinTTL, [In] uint dwRequestFlags, out IntPtr pcertContext, out IntPtr ppbPOP, out uint pcbPOP, out IntPtr ppCACertContext);

	[DllImport("msoidcli.dll")]
	internal static extern int GetAuthStateEx([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string ServiceTarget, out int AuthState, out int AuthRequired, out int RequestStatus, out IntPtr WebFlowUrl);

	[DllImport("msoidcli.dll")]
	internal static extern int AuthIdentityToServiceEx([In] IntPtr Identity, [In] uint swRequestFlags, [In][MarshalAs(UnmanagedType.LPArray)] MsoIDCRL.RSTParams[] pcRSTParams, [In] uint dwpcRSTParamsCount);

	[DllImport("msoidcli.dll")]
	internal static extern int LogonIdentityEx([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string authPolicy, [In] uint dwAuthFlags, [In][MarshalAs(UnmanagedType.LPArray)] MsoIDCRL.RSTParams[] pcRSTParams, [In] uint dwpcRSTParamsCount);

	[DllImport("msoidcli.dll")]
	internal static extern int VerifyCertificate([In] IntPtr pcertContext, [In][Out] ref uint dwMinTTL, [In] IntPtr pbPOP, [In] uint cbPOP, out IntPtr ppCACertContext);

	[DllImport("msoidcli.dll")]
	internal static extern int SetIdentityCallback([In] IntPtr Identity, MsoIDCRL.CallBackDelegateWithData CallBackFunction, IntPtr callBackData);

	[DllImport("msoidcli.dll")]
	internal static extern int CancelPendingRequest([In] IntPtr Identity);

	[DllImport("msoidcli.dll")]
	internal static extern int GetExtendedError([In] IntPtr Identity, [In] IntPtr pReserved, out uint errorCategory, out uint errorCode, out IntPtr errorBlob);

	[DllImport("msoidcli.dll")]
	internal static extern int SaveTweenerCreds([In][MarshalAs(UnmanagedType.LPWStr)] string strUserName, [In] IntPtr pEncPwd, uint dwLen);

	[DllImport("msoidcli.dll")]
	internal static extern int DeleteTweenerCreds([In][MarshalAs(UnmanagedType.LPWStr)] string strUserName);

	[DllImport("msoidcli.dll")]
	internal static extern int GetExtendedProperty([In][MarshalAs(UnmanagedType.LPWStr)] string propertyName, out IntPtr propertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int SetExtendedProperty([In][MarshalAs(UnmanagedType.LPWStr)] string propertyName, [In][MarshalAs(UnmanagedType.LPWStr)] string propertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int GetWebAuthUrlEx([In] IntPtr Identity, [In] uint webAuthFlag, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string TargetServiceName, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string ServicePolicy, [In][MarshalAs(UnmanagedType.LPWStr)] string AdditionalPostParams, out IntPtr WebAuthUrl, out IntPtr PostData);

	[DllImport("msoidcli.dll")]
	internal static extern int CacheAuthState([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string VirtualAppName, [In] uint Flags);

	[DllImport("msoidcli.dll")]
	internal static extern int RemoveAuthStateFromCache([In][MarshalAs(UnmanagedType.LPWStr)] string username, [In][MarshalAs(UnmanagedType.LPWStr)] string VirtualAppName, [In] uint Flags);

	[DllImport("msoidcli.dll")]
	internal static extern int CreateIdentityHandleFromCachedAuthState([In][MarshalAs(UnmanagedType.LPWStr)] string username, [In][MarshalAs(UnmanagedType.LPWStr)] string VirtualAppName, [In] uint Flags, out IntPtr identity);

	[DllImport("msoidcli.dll")]
	internal static extern int CreateIdentityHandleFromCachedAuthState([In][MarshalAs(UnmanagedType.LPWStr)] string VirtualAppName, [In] uint Flags, out IntPtr identity);

	[DllImport("msoidcli.dll")]
	internal static extern int CreateIdentityHandleFromAuthState([In][MarshalAs(UnmanagedType.LPWStr)] string authToken, [In] uint flags, out IntPtr identity);

	[DllImport("msoidcli.dll")]
	internal static extern int ExportAuthState([In] IntPtr identity, [In] uint flags, out IntPtr authToken);

	[DllImport("msoidcli.dll")]
	internal static extern int SetUserExtendedProperty([In][MarshalAs(UnmanagedType.LPWStr)] string userName, [In][MarshalAs(UnmanagedType.LPWStr)] string propertyName, [In][MarshalAs(UnmanagedType.LPWStr)] string propertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int GetUserExtendedProperty([In][MarshalAs(UnmanagedType.LPWStr)] string userName, [In][MarshalAs(UnmanagedType.LPWStr)] string propertyName, out IntPtr propertyValue);

	[DllImport("msoidcli.dll")]
	internal static extern int GetServiceConfig([In][MarshalAs(UnmanagedType.LPWStr)] string valueName, out IntPtr UrlValue);

	[DllImport("msoidcli.dll")]
	internal static extern int EncryptWithSessionKey([In] IntPtr identity, [In][MarshalAs(UnmanagedType.LPWStr)] string serviceName, [In] uint algIdEncrypt, [In] uint algIdHash, [In] IntPtr data, [In] uint dataSize, out IntPtr cipher, out uint cipherSize);

	[DllImport("msoidcli.dll")]
	internal static extern int DecryptWithSessionKey([In] IntPtr identity, [In][MarshalAs(UnmanagedType.LPWStr)] string serviceName, [In] uint algIdEncrypt, [In] uint algIdHash, [In] IntPtr cipher, [In] uint cipherSize, out IntPtr data, out uint dataSize);

	[DllImport("msoidcli.dll")]
	internal static extern int MigratePersistedCredentials([In] ref Guid AppGuid, [In] bool keepOldCreds, out uint userCount);

	[DllImport("msoidcli.dll")]
	internal static extern int SetChangeNotificationCallback([In][MarshalAs(UnmanagedType.LPWStr)] string virtualApp, [In] uint reservedFlag, MsoIDCRL.UserStateChangedCallback callBackFunction);

	[DllImport("msoidcli.dll")]
	internal static extern int RemoveChangeNotificationCallback();

	[DllImport("msoidcli.dll")]
	internal static extern int GetDeviceId([In] int dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string pvAdditionalParams, out IntPtr deviceId, out IntPtr didCertContext);

	[DllImport("msoidcli.dll")]
	internal static extern int GenerateDeviceToken([In] int dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string pvAdditionalParams, [In][MarshalAs(UnmanagedType.LPWStr)] string wszAudience, out IntPtr pwszDeviceToken);

	[DllImport("msoidcli.dll")]
	internal static extern int SetDeviceConsent([In] int dwFlags, [In] int dwConsentSetting, [In][MarshalAs(UnmanagedType.LPWStr)] string pvAdditionalParams);

	[DllImport("msoidcli.dll")]
	internal static extern int CloseDeviceID([In] int dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string pvAdditionalParams);

	[DllImport("msoidcli.dll")]
	internal static extern int GenerateCertToken([In] IntPtr hExternalIdentity, [In] uint dwFlags, out IntPtr certToken);

	[DllImport("msoidcli.dll")]
	internal static extern int EnumerateCertificates([In] uint dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string prgwszCSPs, [In][MarshalAs(UnmanagedType.LPWStr)] string prgwszThumbprints, out uint dwCerts, out IntPtr CertInfo);

	[DllImport("msoidcli.dll")]
	internal static extern int EnumerateDeviceID([In] int dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string pvAdditionalParams, out uint dwCount, out IntPtr deviceId, out IntPtr didCertContext);

	[DllImport("msoidcli.dll")]
	internal static extern int CreateLinkedIdentityHandle([In] IntPtr Identity, [In] uint dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string wszMemberName, out IntPtr LinkedIdentity);

	[DllImport("msoidcli.dll")]
	internal static extern int OpenAuthenticatedBrowser([In] IntPtr Identity, [In] uint webAuthFlag, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string TargetServiceName, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string ServicePolicy, [In][MarshalAs(UnmanagedType.LPWStr)] string AdditionalPostParams);

	[DllImport("msoidcli.dll")]
	internal static extern int GetAssertion([In] IntPtr Identity, [In] ref MsoIDCRL.RSTParams pcRSTParams, [In][Out] ref uint dwMinTTL, [In] uint dwRequestFlags, out IntPtr pcertContext, out IntPtr ppbPOP, out uint pcbPOP, out IntPtr ppCACertContext);

	[DllImport("msoidcli.dll")]
	internal static extern int VerifyAssertion([In] IntPtr pcertContext, [In][Out] ref uint dwMinTTL, [In] IntPtr pbPOP, [In] uint cbPOP, out IntPtr ppCACertContext);

	[DllImport("msoidcli.dll")]
	internal static extern int InitializeIDCRLTraceBuffer([In][Optional] uint dwMaxBufferSizeBytes, [In][MarshalAs(UnmanagedType.LPArray)][Optional] MsoIDCRL.IDCRL_OPTION[] pOptions, [In][Optional] uint dwOptions);

	[DllImport("msoidcli.dll")]
	internal static extern int FlushIDCRLTraceBuffer([In][MarshalAs(UnmanagedType.LPWStr)][Optional] string wszFileLocation, [In][MarshalAs(UnmanagedType.LPArray)][Optional] MsoIDCRL.IDCRL_OPTION[] pOptions, [In][Optional] uint dwOptions, out IntPtr pwszTraceBuf);

	[DllImport("msoidcli.dll")]
	internal static extern int LogonIdentityExWithUI([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string authPolicy, [In] uint dwAuthFlags, [In] uint dwSSOFlags, [In][Optional] MsoIDCRL.UIParam pcUIParam, [In][MarshalAs(UnmanagedType.LPArray)][Optional] MsoIDCRL.RSTParams[] pcRSTParams, [In][Optional] uint dwpcRSTParamsCount);

	[DllImport("msoidcli.dll")]
	internal static extern int GetResponseForHttpChallenge([In] IntPtr Identity, [In] uint dwAuthFlags, [In] uint dwSSOFlags, [In][Optional] MsoIDCRL.UIParam pcUIParam, [In][MarshalAs(UnmanagedType.LPWStr)] string wszServiceTarget, [In][MarshalAs(UnmanagedType.LPWStr)] string wszChallenge, out IntPtr pwszResponse);

	[DllImport("msoidcli.dll")]
	internal static extern int SetDefaultUserForTarget([In] IntPtr Identity, [In] uint dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string wszServiceTarget);

	[DllImport("msoidcli.dll")]
	internal static extern int GetDefaultUserForTarget([In] uint dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string wszServiceTarget, out IntPtr pwszMemberName);

	[DllImport("msoidcli.dll")]
	internal static extern int AssociateDeviceToUser([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string pwszFriendlyName, [In] uint dwAssocType);

	[DllImport("msoidcli.dll")]
	internal static extern int DisassociateDeviceFromUser([In] IntPtr Identity, [In] uint dwAssocType);

	[DllImport("msoidcli.dll")]
	internal static extern int EnumerateUserAssociatedDevices([In] IntPtr Identity, [In] uint dwAssocType, [In][MarshalAs(UnmanagedType.LPWStr)][Optional] string pwzOwnerUserName, out uint pdwCount, out IntPtr paNames, out IntPtr paFriendlyNames);

	[DllImport("msoidcli.dll")]
	internal static extern int UpdateUserAssociatedDeviceProperties([In] IntPtr Identity, [In] uint dwAssocType, [In] uint pdwCount, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 2)] string[] paPropertyNames, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 2)] string[] paPropertyValues);

	[DllImport("msoidcli.dll")]
	internal static extern int GetAuthenticationStatus([In] IntPtr Identity, [In][MarshalAs(UnmanagedType.LPWStr)] string ServiceTarget, [In] uint dwVersion, out IntPtr ppStatus);

	[DllImport("msoidcli.dll")]
	internal static extern int GetDeviceShortLivedToken(out IntPtr ppszDIDDAtoken);

	[DllImport("msoidcli.dll")]
	internal static extern int ProvisionDeviceId([In] uint dwDeviceType, [In] uint dwFlags);

	[DllImport("msoidcli.dll")]
	internal static extern int DeProvisionDeviceId([In] uint dwDeviceType, [In] uint dwFlags);

	[DllImport("msoidcli.dll")]
	internal static extern int RenewDeviceId([In] uint dwDeviceType, [In] uint dwFlags);

	[DllImport("msoidcli.dll")]
	internal static extern int GetDeviceIdEx([In] uint dwDeviceType, [In] uint dwFlags, [In][MarshalAs(UnmanagedType.LPWStr)] string pvAdditionalParams, out IntPtr deviceId, out IntPtr didCertContext);
}
