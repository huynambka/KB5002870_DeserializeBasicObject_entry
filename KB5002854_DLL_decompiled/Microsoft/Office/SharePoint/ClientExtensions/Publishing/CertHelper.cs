using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal class CertHelper
{
	internal static X509Certificate2 CreateCertificate()
	{
		try
		{
			CspParameters cspParameters = new CspParameters(1);
			cspParameters.KeyNumber = 2;
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			cspParameters.KeyContainerName = WindowsIdentity.GetCurrent().Name;
			CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount("WSS_WPG"), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cspParameters.CryptoKeySecurity = cryptoKeySecurity;
			using (new RSACryptoServiceProvider(2048, cspParameters))
			{
			}
			byte[] rawData = CreateCertificate(cspParameters);
			return new X509Certificate2(rawData);
		}
		catch (Exception innerException)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingFailedToObtainSigningCertificate"), innerException);
		}
	}

	private unsafe static byte[] CreateCertificate(CspParameters parameters)
	{
		SafeCertContextHandle invalidHandle = SafeCertContextHandle.InvalidHandle;
		SafeCryptProvHandle hCryptProv = SafeCryptProvHandle.InvalidHandle;
		uint num = 0u;
		if ((parameters.Flags & CspProviderFlags.UseMachineKeyStore) != CspProviderFlags.NoFlags)
		{
			num |= 0x20;
		}
		uint pcbLength = 0u;
		bool flag = NativeMethods.CryptGetDefaultProvider(1u, IntPtr.Zero, 1u, null, ref pcbLength);
		if (flag)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Capacity = (int)(pcbLength + 1);
			flag = NativeMethods.CryptGetDefaultProvider(1u, IntPtr.Zero, 1u, stringBuilder, ref pcbLength);
			parameters.ProviderName = stringBuilder.ToString();
		}
		if (flag)
		{
			parameters.Flags = CspProviderFlags.UseMachineKeyStore;
			num |= 0x20;
			flag = NativeMethods.CryptAcquireContext(ref hCryptProv, parameters.KeyContainerName, parameters.ProviderName, (uint)parameters.ProviderType, num);
		}
		if (!flag)
		{
			throw new CryptographicException(Marshal.GetLastWin32Error());
		}
		NativeMethods.CRYPT_KEY_PROV_INFO cRYPT_KEY_PROV_INFO = new NativeMethods.CRYPT_KEY_PROV_INFO
		{
			pwszProvName = parameters.ProviderName,
			pwszContainerName = parameters.KeyContainerName,
			dwProvType = (uint)parameters.ProviderType,
			dwKeySpec = (uint)parameters.KeyNumber,
			dwFlags = (((parameters.Flags & CspProviderFlags.UseMachineKeyStore) == CspProviderFlags.UseMachineKeyStore) ? 32u : 0u)
		};
		SafeLocalAllocHandle safeLocalAllocHandle = NativeMethods.LocalAlloc(64u, (IntPtr)Marshal.SizeOf(typeof(NativeMethods.CRYPT_KEY_PROV_INFO)));
		Marshal.StructureToPtr((object)cRYPT_KEY_PROV_INFO, safeLocalAllocHandle.DangerousGetHandle(), fDeleteOld: false);
		NativeMethods.CRYPT_ALGORITHM_IDENTIFIER cRYPT_ALGORITHM_IDENTIFIER = new NativeMethods.CRYPT_ALGORITHM_IDENTIFIER
		{
			pszObjId = "1.3.14.3.2.29"
		};
		SafeLocalAllocHandle safeLocalAllocHandle2 = NativeMethods.LocalAlloc(64u, (IntPtr)Marshal.SizeOf(typeof(NativeMethods.CRYPT_ALGORITHM_IDENTIFIER)));
		Marshal.StructureToPtr((object)cRYPT_ALGORITHM_IDENTIFIER, safeLocalAllocHandle2.DangerousGetHandle(), fDeleteOld: false);
		Oid oid = new Oid("1.3.6.1.5.5.7.3.3");
		OidCollection oidCollection = new OidCollection();
		oidCollection.Add(oid);
		X509EnhancedKeyUsageExtension x509EnhancedKeyUsageExtension = new X509EnhancedKeyUsageExtension(oidCollection, critical: false);
		NativeMethods.CERT_EXTENSION cERT_EXTENSION = new NativeMethods.CERT_EXTENSION
		{
			fCritical = x509EnhancedKeyUsageExtension.Critical,
			pszObjId = "2.5.29.37",
			Value = 
			{
				cbData = (uint)x509EnhancedKeyUsageExtension.RawData.Length,
				pbData = Marshal.AllocHGlobal(x509EnhancedKeyUsageExtension.RawData.Length)
			}
		};
		Marshal.Copy(x509EnhancedKeyUsageExtension.RawData, 0, cERT_EXTENSION.Value.pbData, x509EnhancedKeyUsageExtension.RawData.Length);
		NativeMethods.CERT_EXTENSIONS cERT_EXTENSIONS = new NativeMethods.CERT_EXTENSIONS
		{
			cExtensions = 1u
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(NativeMethods.CERT_EXTENSION)));
		Marshal.StructureToPtr((object)cERT_EXTENSION, intPtr, fDeleteOld: false);
		cERT_EXTENSIONS.rgExtension = intPtr;
		IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(NativeMethods.CERT_EXTENSIONS)));
		Marshal.StructureToPtr((object)cERT_EXTENSIONS, intPtr2, fDeleteOld: false);
		NativeMethods.SYSTEMTIME sYSTEMTIME = new NativeMethods.SYSTEMTIME
		{
			wYear = 2019,
			wMonth = 1,
			wDay = 2
		};
		IntPtr intPtr3 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(NativeMethods.SYSTEMTIME)));
		Marshal.StructureToPtr((object)sYSTEMTIME, intPtr3, fDeleteOld: false);
		X500DistinguishedName x500DistinguishedName = new X500DistinguishedName("cn = SharePoint Business Connectivity Service");
		fixed (byte* rawData = x500DistinguishedName.RawData)
		{
			NativeMethods.CRYPTOAPI_BLOB cRYPTOAPI_BLOB = new NativeMethods.CRYPTOAPI_BLOB
			{
				cbData = (uint)x500DistinguishedName.RawData.Length,
				pbData = new IntPtr(rawData)
			};
			invalidHandle = NativeMethods.CertCreateSelfSignCertificate(hCryptProv, new IntPtr(&cRYPTOAPI_BLOB), 0u, safeLocalAllocHandle.DangerousGetHandle(), safeLocalAllocHandle2.DangerousGetHandle(), IntPtr.Zero, intPtr3, intPtr2);
		}
		Marshal.FreeHGlobal(intPtr3);
		Marshal.FreeHGlobal(intPtr2);
		Marshal.FreeHGlobal(intPtr);
		Marshal.FreeHGlobal(cERT_EXTENSION.Value.pbData);
		Marshal.DestroyStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(NativeMethods.CRYPT_KEY_PROV_INFO));
		safeLocalAllocHandle.Dispose();
		Marshal.DestroyStructure(safeLocalAllocHandle2.DangerousGetHandle(), typeof(NativeMethods.CRYPT_ALGORITHM_IDENTIFIER));
		safeLocalAllocHandle2.Dispose();
		if (invalidHandle == null || invalidHandle.IsInvalid)
		{
			throw new CryptographicException(Marshal.GetLastWin32Error());
		}
		X509Certificate2 x509Certificate = new X509Certificate2(invalidHandle.DangerousGetHandle());
		byte[] result = new X509Certificate2Collection(new X509Certificate2[1] { x509Certificate }).Export(X509ContentType.Pfx);
		invalidHandle.Dispose();
		return result;
	}
}
