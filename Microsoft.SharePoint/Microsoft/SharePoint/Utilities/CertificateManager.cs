using System;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002C35 RID: 11317
	internal static class CertificateManager
	{
		// Token: 0x0601B478 RID: 111736 RVA: 0x0095FB4C File Offset: 0x0095DD4C
		internal static X509Certificate2 CreateSelfSignedSslCertificate(CspParameters parameters, X500DistinguishedName name, DateTime expiresAfter)
		{
			X509Certificate2 x509Certificate = null;
			parameters.KeyNumber = 1;
			parameters.KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
			using (RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(parameters))
			{
				uint num = 0U;
				if ((parameters.Flags & CspProviderFlags.UseMachineKeyStore) != CspProviderFlags.NoFlags)
				{
					num |= 32U;
				}
				parameters.KeyContainerName = rsacryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
				parameters.ProviderName = rsacryptoServiceProvider.CspKeyContainerInfo.ProviderName;
				parameters.ProviderType = rsacryptoServiceProvider.CspKeyContainerInfo.ProviderType;
				CertificateManager.SafeCryptProvHandle invalidHandle = CertificateManager.SafeCryptProvHandle.InvalidHandle;
				if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, parameters.KeyContainerName, parameters.ProviderName, (uint)parameters.ProviderType, num))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (-2146893802 != lastWin32Error)
					{
						throw new CryptographicException(lastWin32Error);
					}
					if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, parameters.KeyContainerName, parameters.ProviderName, (uint)parameters.ProviderType, num | 8U))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
				}
				try
				{
					CertificateManager.SafeCertContextHandle safeCertContextHandle = CertificateManager.SafeCertContextHandle.InvalidHandle;
					CertificateManager.CAPI.CRYPT_KEY_PROV_INFO crypt_KEY_PROV_INFO = default(CertificateManager.CAPI.CRYPT_KEY_PROV_INFO);
					crypt_KEY_PROV_INFO.pwszProvName = parameters.ProviderName;
					crypt_KEY_PROV_INFO.pwszContainerName = parameters.KeyContainerName;
					crypt_KEY_PROV_INFO.dwProvType = (uint)parameters.ProviderType;
					crypt_KEY_PROV_INFO.dwKeySpec = (uint)parameters.KeyNumber;
					crypt_KEY_PROV_INFO.dwFlags = (((parameters.Flags & CspProviderFlags.UseMachineKeyStore) == CspProviderFlags.UseMachineKeyStore) ? 33U : 1U);
					CertificateManager.CAPI.SYSTEMTIME systemtime = new CertificateManager.CAPI.SYSTEMTIME(DateTime.Now.ToUniversalTime());
					CertificateManager.CAPI.SYSTEMTIME systemtime2 = new CertificateManager.CAPI.SYSTEMTIME(expiresAfter);
					CertificateManager.CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
					cryptoapi_BLOB.cbData = (uint)name.RawData.Length;
					cryptoapi_BLOB.pbData = Marshal.AllocHGlobal(name.RawData.Length);
					try
					{
						Marshal.Copy(name.RawData, 0, cryptoapi_BLOB.pbData, name.RawData.Length);
						safeCertContextHandle = CertificateManager.CAPI.CertCreateSelfSignCertificate(invalidHandle, ref cryptoapi_BLOB, 0U, ref crypt_KEY_PROV_INFO, IntPtr.Zero, ref systemtime, ref systemtime2, IntPtr.Zero);
						if (safeCertContextHandle == null || safeCertContextHandle.IsInvalid)
						{
							throw new CryptographicException(Marshal.GetLastWin32Error());
						}
						x509Certificate = new X509Certificate2(safeCertContextHandle.DangerousGetHandle());
					}
					finally
					{
						Marshal.FreeHGlobal(cryptoapi_BLOB.pbData);
						if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
						{
							safeCertContextHandle.Dispose();
						}
					}
				}
				finally
				{
					invalidHandle.Close();
				}
				x509Certificate.PrivateKey = rsacryptoServiceProvider;
				X509Store x509Store = new X509Store(parameters.KeyContainerName, ((parameters.Flags & CspProviderFlags.UseMachineKeyStore) != CspProviderFlags.NoFlags) ? StoreLocation.LocalMachine : StoreLocation.CurrentUser);
				x509Store.Open(OpenFlags.ReadWrite);
				try
				{
					x509Store.Add(x509Certificate);
				}
				finally
				{
					x509Store.Close();
				}
			}
			return x509Certificate;
		}

		// Token: 0x0601B479 RID: 111737 RVA: 0x0095FE20 File Offset: 0x0095E020
		internal static X509Certificate2 IssueSelfSignedCertificate(ICspAsymmetricAlgorithm csp, X500DistinguishedName name, DateTime notBefore, DateTime notAfter, X509ExtensionCollection extensions)
		{
			return CertificateManager.IssueCertificate(null, csp, name, notBefore, notAfter, extensions);
		}

		// Token: 0x0601B47A RID: 111738 RVA: 0x0095FE30 File Offset: 0x0095E030
		internal static X509Certificate2 IssueCertificate(X509Certificate2 issuer, ICspAsymmetricAlgorithm csp, X500DistinguishedName name, DateTime notBefore, DateTime notAfter, X509ExtensionCollection extensions)
		{
			if (csp == null)
			{
				throw new ArgumentNullException("csp");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			ICspAsymmetricAlgorithm cspAsymmetricAlgorithm;
			if (issuer == null)
			{
				cspAsymmetricAlgorithm = csp;
			}
			else
			{
				cspAsymmetricAlgorithm = CertificateManager.GetCertificatePrivateKeyAlgorithm(issuer);
			}
			if (!(cspAsymmetricAlgorithm is RSACryptoServiceProvider))
			{
				throw new NotSupportedException("Unsupported cryptographic service provider.");
			}
			string text = "1.2.840.113549.1.1.11";
			CspKeyContainerInfo cspKeyContainerInfo = cspAsymmetricAlgorithm.CspKeyContainerInfo;
			if (cspKeyContainerInfo == null)
			{
				throw new InvalidOperationException("CspKeyContainerInfo is null.");
			}
			X509Certificate2 x509Certificate = null;
			uint num = 64U;
			if (cspKeyContainerInfo.MachineKeyStore)
			{
				num |= 32U;
			}
			CertificateManager.SafeCryptProvHandle invalidHandle = CertificateManager.SafeCryptProvHandle.InvalidHandle;
			if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (-2146893802 != lastWin32Error)
				{
					throw new CryptographicException(lastWin32Error);
				}
				if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num | 8U))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			try
			{
				IntPtr intPtr = IntPtr.Zero;
				IntPtr intPtr2 = IntPtr.Zero;
				IntPtr intPtr3 = IntPtr.Zero;
				IntPtr intPtr4 = IntPtr.Zero;
				IntPtr intPtr5 = IntPtr.Zero;
				CertificateManager.CAPI.CERT_EXTENSION[] array = null;
				IntPtr intPtr6 = IntPtr.Zero;
				IntPtr intPtr7 = IntPtr.Zero;
				IntPtr intPtr8 = IntPtr.Zero;
				try
				{
					X500DistinguishedName x500DistinguishedName;
					string text2;
					if (issuer == null)
					{
						x500DistinguishedName = name;
						text2 = text;
					}
					else
					{
						x500DistinguishedName = issuer.SubjectName;
						text2 = issuer.SignatureAlgorithm.Value;
					}
					intPtr = Marshal.AllocHGlobal(x500DistinguishedName.RawData.Length);
					Marshal.Copy(x500DistinguishedName.RawData, 0, intPtr, x500DistinguishedName.RawData.Length);
					CertificateManager.CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
					cryptoapi_BLOB.cbData = (uint)x500DistinguishedName.RawData.Length;
					cryptoapi_BLOB.pbData = intPtr;
					CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER crypt_ALGORITHM_IDENTIFIER = default(CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER);
					crypt_ALGORITHM_IDENTIFIER.pszObjId = text2;
					crypt_ALGORITHM_IDENTIFIER.Parameters = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
					crypt_ALGORITHM_IDENTIFIER.Parameters.cbData = 0U;
					crypt_ALGORITHM_IDENTIFIER.Parameters.pbData = IntPtr.Zero;
					intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER)));
					Marshal.StructureToPtr(crypt_ALGORITHM_IDENTIFIER, intPtr2, false);
					intPtr3 = Marshal.AllocHGlobal(name.RawData.Length);
					Marshal.Copy(name.RawData, 0, intPtr3, name.RawData.Length);
					CertificateManager.CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB2 = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
					cryptoapi_BLOB2.cbData = (uint)name.RawData.Length;
					cryptoapi_BLOB2.pbData = intPtr3;
					CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER crypt_ALGORITHM_IDENTIFIER2 = default(CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER);
					crypt_ALGORITHM_IDENTIFIER2.pszObjId = text;
					crypt_ALGORITHM_IDENTIFIER2.Parameters = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
					crypt_ALGORITHM_IDENTIFIER2.Parameters.cbData = 0U;
					crypt_ALGORITHM_IDENTIFIER2.Parameters.pbData = IntPtr.Zero;
					intPtr5 = CertificateManager.GetPublicKeyInfo(csp.CspKeyContainerInfo);
					CertificateManager.CAPI.CERT_PUBLIC_KEY_INFO cert_PUBLIC_KEY_INFO = (CertificateManager.CAPI.CERT_PUBLIC_KEY_INFO)Marshal.PtrToStructure(intPtr5, typeof(CertificateManager.CAPI.CERT_PUBLIC_KEY_INFO));
					byte[] array2 = Guid.NewGuid().ToByteArray();
					intPtr4 = Marshal.AllocHGlobal(array2.Length);
					Marshal.Copy(array2, 0, intPtr4, array2.Length);
					CertificateManager.CAPI.CERT_INFO cert_INFO = default(CertificateManager.CAPI.CERT_INFO);
					cert_INFO.dwVersion = 2U;
					cert_INFO.SerialNumber = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
					cert_INFO.SerialNumber.cbData = (uint)array2.Length;
					cert_INFO.SerialNumber.pbData = intPtr4;
					cert_INFO.SignatureAlgorithm = crypt_ALGORITHM_IDENTIFIER2;
					cert_INFO.NotBefore = notBefore.ToFileTimeUtc();
					cert_INFO.NotAfter = notAfter.ToFileTimeUtc();
					cert_INFO.Subject = cryptoapi_BLOB2;
					cert_INFO.Issuer = cryptoapi_BLOB;
					cert_INFO.SubjectPublicKeyInfo = cert_PUBLIC_KEY_INFO;
					cert_INFO.cExtension = 0U;
					if (extensions != null)
					{
						array = new CertificateManager.CAPI.CERT_EXTENSION[extensions.Count];
						foreach (X509Extension x509Extension in extensions)
						{
							array[(int)((UIntPtr)cert_INFO.cExtension)].pszObjId = x509Extension.Oid.Value;
							array[(int)((UIntPtr)cert_INFO.cExtension)].fCritical = x509Extension.Critical;
							array[(int)((UIntPtr)cert_INFO.cExtension)].Value = default(CertificateManager.CAPI.CRYPTOAPI_BLOB);
							array[(int)((UIntPtr)cert_INFO.cExtension)].Value.cbData = (uint)x509Extension.RawData.Length;
							if (array[(int)((UIntPtr)cert_INFO.cExtension)].Value.cbData > 0U)
							{
								array[(int)((UIntPtr)cert_INFO.cExtension)].Value.pbData = Marshal.AllocCoTaskMem((int)array[(int)((UIntPtr)cert_INFO.cExtension)].Value.cbData);
								Marshal.Copy(x509Extension.RawData, 0, array[(int)((UIntPtr)cert_INFO.cExtension)].Value.pbData, (int)array[(int)((UIntPtr)cert_INFO.cExtension)].Value.cbData);
							}
							cert_INFO.cExtension += 1U;
						}
						if (array.Length > 0)
						{
							intPtr6 = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(CertificateManager.CAPI.CERT_EXTENSION)) * array.Length);
							cert_INFO.rgExtension = intPtr6;
							ulong num2 = (ulong)cert_INFO.rgExtension.ToInt64();
							for (int i = 0; i < array.Length; i++)
							{
								Marshal.StructureToPtr(array[i], new IntPtr((long)num2), false);
								num2 += (ulong)Marshal.SizeOf(typeof(CertificateManager.CAPI.CERT_EXTENSION));
							}
						}
					}
					intPtr7 = Marshal.AllocHGlobal(Marshal.SizeOf(cert_INFO));
					Marshal.StructureToPtr(cert_INFO, intPtr7, false);
					uint num3 = 0U;
					if (!CertificateManager.CAPI.CryptSignAndEncodeCertificate(invalidHandle, (uint)cspKeyContainerInfo.KeyNumber, 1U, new IntPtr(2L), intPtr7, intPtr2, IntPtr.Zero, IntPtr.Zero, ref num3))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					intPtr8 = Marshal.AllocHGlobal((int)num3);
					if (!CertificateManager.CAPI.CryptSignAndEncodeCertificate(invalidHandle, (uint)cspKeyContainerInfo.KeyNumber, 1U, new IntPtr(2L), intPtr7, intPtr2, IntPtr.Zero, intPtr8, ref num3))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					byte[] array3 = new byte[num3];
					Marshal.Copy(intPtr8, array3, 0, (int)num3);
					x509Certificate = new X509Certificate2(array3);
					x509Certificate.PrivateKey = (AsymmetricAlgorithm)csp;
				}
				finally
				{
					if (IntPtr.Zero != intPtr)
					{
						Marshal.FreeHGlobal(intPtr);
					}
					if (IntPtr.Zero != intPtr2)
					{
						Marshal.DestroyStructure(intPtr2, typeof(CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER));
						Marshal.FreeHGlobal(intPtr2);
					}
					if (IntPtr.Zero != intPtr3)
					{
						Marshal.FreeHGlobal(intPtr3);
					}
					if (IntPtr.Zero != intPtr4)
					{
						Marshal.FreeHGlobal(intPtr4);
					}
					if (IntPtr.Zero != intPtr5)
					{
						Marshal.FreeHGlobal(intPtr5);
					}
					if (array != null)
					{
						foreach (CertificateManager.CAPI.CERT_EXTENSION cert_EXTENSION in array)
						{
							if (IntPtr.Zero != cert_EXTENSION.Value.pbData)
							{
								Marshal.FreeCoTaskMem(cert_EXTENSION.Value.pbData);
							}
						}
					}
					if (IntPtr.Zero != intPtr6)
					{
						if (array != null)
						{
							ulong num4 = (ulong)intPtr6.ToInt64();
							for (int k = 0; k < array.Length; k++)
							{
								Marshal.DestroyStructure(new IntPtr((long)num4), typeof(CertificateManager.CAPI.CERT_EXTENSION));
								num4 += (ulong)Marshal.SizeOf(typeof(CertificateManager.CAPI.CERT_EXTENSION));
							}
						}
						Marshal.FreeCoTaskMem(intPtr6);
					}
					if (IntPtr.Zero != intPtr7)
					{
						Marshal.DestroyStructure(intPtr7, typeof(CertificateManager.CAPI.CERT_INFO));
						Marshal.FreeHGlobal(intPtr7);
					}
					if (IntPtr.Zero != intPtr8)
					{
						Marshal.FreeHGlobal(intPtr8);
					}
				}
			}
			finally
			{
				invalidHandle.Close();
			}
			return x509Certificate;
		}

		// Token: 0x0601B47B RID: 111739 RVA: 0x009605A0 File Offset: 0x0095E7A0
		private static ICspAsymmetricAlgorithm GetCertificatePrivateKeyAlgorithm(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (!certificate.HasPrivateKey)
			{
				throw new InvalidOperationException("The specified X.509 certificate does not have the required private key.");
			}
			ICspAsymmetricAlgorithm cspAsymmetricAlgorithm = certificate.PrivateKey as ICspAsymmetricAlgorithm;
			if (cspAsymmetricAlgorithm == null)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported X.509 certificate private key algorithm '{0}'.", new object[] { certificate.PrivateKey }));
			}
			return cspAsymmetricAlgorithm;
		}

		// Token: 0x0601B47C RID: 111740 RVA: 0x00960604 File Offset: 0x0095E804
		internal static void SetKeyContainerSecurity(X509Certificate2 certificate, CryptoKeySecurity security)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			ICspAsymmetricAlgorithm cspAsymmetricAlgorithm = certificate.PrivateKey as ICspAsymmetricAlgorithm;
			if (cspAsymmetricAlgorithm == null)
			{
				throw new NotSupportedException("Unsupported X.509 certificate private key algorithm.");
			}
			CertificateManager.SetKeyContainerSecurity(cspAsymmetricAlgorithm.CspKeyContainerInfo, security);
		}

		// Token: 0x0601B47D RID: 111741 RVA: 0x00960654 File Offset: 0x0095E854
		private static IntPtr GetPublicKeyInfo(CspKeyContainerInfo cspKeyContainerInfo)
		{
			if (cspKeyContainerInfo == null)
			{
				throw new ArgumentNullException("cspKeyContainerInfo");
			}
			uint num = 64U;
			if (cspKeyContainerInfo.MachineKeyStore)
			{
				num |= 32U;
			}
			CertificateManager.SafeCryptProvHandle invalidHandle = CertificateManager.SafeCryptProvHandle.InvalidHandle;
			if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			IntPtr intPtr;
			try
			{
				uint num2 = 0U;
				if (!CertificateManager.CAPI.CryptExportPublicKeyInfo(invalidHandle, (uint)cspKeyContainerInfo.KeyNumber, 1U, IntPtr.Zero, ref num2))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				intPtr = Marshal.AllocHGlobal((int)num2);
				if (!CertificateManager.CAPI.CryptExportPublicKeyInfo(invalidHandle, (uint)cspKeyContainerInfo.KeyNumber, 1U, intPtr, ref num2))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					Marshal.FreeHGlobal(intPtr);
					throw new CryptographicException(lastWin32Error);
				}
			}
			finally
			{
				invalidHandle.Close();
			}
			return intPtr;
		}

		// Token: 0x0601B47E RID: 111742 RVA: 0x00960718 File Offset: 0x0095E918
		private static void SetKeyContainerSecurity(CspKeyContainerInfo cspKeyContainerInfo, CryptoKeySecurity security)
		{
			if (cspKeyContainerInfo == null)
			{
				throw new ArgumentNullException("cspKeyContainerInfo");
			}
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			uint num = 64U;
			if (cspKeyContainerInfo.MachineKeyStore)
			{
				num |= 32U;
			}
			CertificateManager.SafeCryptProvHandle invalidHandle = CertificateManager.SafeCryptProvHandle.InvalidHandle;
			if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			try
			{
				uint num2 = 4U;
				if (null != security.GetOwner(typeof(SecurityIdentifier)))
				{
					num2 |= 1U;
				}
				byte[] securityDescriptorBinaryForm = security.GetSecurityDescriptorBinaryForm();
				if (!CertificateManager.CAPI.CryptSetProvParam(invalidHandle, 8U, securityDescriptorBinaryForm, num2))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			finally
			{
				invalidHandle.Close();
			}
		}

		// Token: 0x0601B47F RID: 111743 RVA: 0x009607D4 File Offset: 0x0095E9D4
		internal static void DeleteKeyContainer(CspKeyContainerInfo cspKeyContainerInfo)
		{
			if (cspKeyContainerInfo == null)
			{
				throw new ArgumentNullException("cspKeyContainerInfo");
			}
			uint num = 80U;
			if (cspKeyContainerInfo.MachineKeyStore)
			{
				num |= 32U;
			}
			CertificateManager.SafeCryptProvHandle invalidHandle = CertificateManager.SafeCryptProvHandle.InvalidHandle;
			if (!CertificateManager.CAPI.CryptAcquireContext(ref invalidHandle, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x0601B480 RID: 111744 RVA: 0x0096082C File Offset: 0x0095EA2C
		internal static bool CertificateExists(string storeName, StoreLocation storeLocation, X509FindType findType, object findValue)
		{
			if (storeName == null || findValue == null)
			{
				return false;
			}
			bool flag = false;
			X509Store x509Store = new X509Store(storeName, storeLocation);
			try
			{
				x509Store.Open(OpenFlags.ReadOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, findValue, false);
				if (x509Certificate2Collection != null && x509Certificate2Collection.Count > 0)
				{
					flag = true;
				}
			}
			finally
			{
				x509Store.Close();
			}
			return flag;
		}

		// Token: 0x0601B481 RID: 111745 RVA: 0x0096088C File Offset: 0x0095EA8C
		internal static X509Certificate2 GetCertificate(string storeName, StoreLocation storeLocation, X509FindType findType, object findValue)
		{
			if (storeName == null || findValue == null)
			{
				return null;
			}
			X509Certificate2 x509Certificate = null;
			X509Store x509Store = new X509Store(storeName, storeLocation);
			try
			{
				x509Store.Open(OpenFlags.ReadOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, findValue, false);
				if (x509Certificate2Collection != null && x509Certificate2Collection.Count > 0)
				{
					if (x509Certificate2Collection.Count != 1)
					{
						throw new ArgumentException("More than one X.509 certificate was found with the specified parameters.");
					}
					x509Certificate = x509Certificate2Collection[0];
				}
			}
			finally
			{
				x509Store.Close();
			}
			return x509Certificate;
		}

		// Token: 0x0601B482 RID: 111746 RVA: 0x00960908 File Offset: 0x0095EB08
		internal static string ExportCertificateToString(X509Certificate2 certificate, SecureString password)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			byte[] array = certificate.Export(X509ContentType.Pfx, password);
			return Convert.ToBase64String(array);
		}

		// Token: 0x0601B483 RID: 111747 RVA: 0x00960940 File Offset: 0x0095EB40
		internal static void ReleaseCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			AsymmetricAlgorithm privateKey = certificate.PrivateKey;
			if (privateKey != null)
			{
				privateKey.Clear();
			}
			certificate.PrivateKey = null;
			certificate.Reset();
		}

		// Token: 0x02002C36 RID: 11318
		[SuppressUnmanagedCodeSecurity]
		private static class CAPI
		{
			// Token: 0x0601B484 RID: 111748
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptAcquireContext([In] [Out] ref CertificateManager.SafeCryptProvHandle hCryptProv, [In] string pszContainer, [In] string pszProvider, [In] uint dwProvType, [In] uint dwFlags);

			// Token: 0x0601B485 RID: 111749
			[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern CertificateManager.SafeCertContextHandle CertCreateSelfSignCertificate([In] CertificateManager.SafeCryptProvHandle hProv, [In] ref CertificateManager.CAPI.CRYPTOAPI_BLOB pSubjectIssuerBlob, [In] uint dwFlags, [In] ref CertificateManager.CAPI.CRYPT_KEY_PROV_INFO pKeyProvInfo, [In] IntPtr pSignatureAlgorithm, [In] ref CertificateManager.CAPI.SYSTEMTIME pStartTime, [In] ref CertificateManager.CAPI.SYSTEMTIME pEndTime, [In] IntPtr pExtensions);

			// Token: 0x0601B486 RID: 111750
			[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptExportPublicKeyInfo([In] CertificateManager.SafeCryptProvHandle hCryptProvOrNCryptKey, [In] uint dwKeySpec, [In] uint dwCertEncodingType, [Out] IntPtr pInfo, [In] [Out] ref uint pcbInfo);

			// Token: 0x0601B487 RID: 111751
			[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptSignAndEncodeCertificate([In] CertificateManager.SafeCryptProvHandle hCryptProvOrNCryptKey, [In] uint dwKeySpec, [In] uint dwCertEncodingType, [In] IntPtr lpszStructType, [In] IntPtr pvStructInfo, [In] IntPtr pSignatureAlgorithm, [In] IntPtr pvHashAuxInfo, [Out] IntPtr pbEncoded, [In] [Out] ref uint pcbEncoded);

			// Token: 0x0601B488 RID: 111752
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptSetProvParam([In] CertificateManager.SafeCryptProvHandle hProv, [In] uint dwParam, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] pbData, [In] uint dwFlags);

			// Token: 0x04011F4E RID: 73550
			internal const string CRYPT32 = "crypt32.dll";

			// Token: 0x04011F4F RID: 73551
			internal const string ADVAPI32 = "advapi32.dll";

			// Token: 0x04011F50 RID: 73552
			internal const uint AT_KEYEXCHANGE = 1U;

			// Token: 0x04011F51 RID: 73553
			internal const uint AT_SIGNATURE = 2U;

			// Token: 0x04011F52 RID: 73554
			internal const uint CERT_SET_KEY_CONTEXT_PROP_ID = 1U;

			// Token: 0x04011F53 RID: 73555
			internal const uint CRYPT_VERIFYCONTEXT = 4026531840U;

			// Token: 0x04011F54 RID: 73556
			internal const uint CRYPT_NEWKEYSET = 8U;

			// Token: 0x04011F55 RID: 73557
			internal const uint CRYPT_DELETEKEYSET = 16U;

			// Token: 0x04011F56 RID: 73558
			internal const uint CRYPT_MACHINE_KEYSET = 32U;

			// Token: 0x04011F57 RID: 73559
			internal const uint CRYPT_SILENT = 64U;

			// Token: 0x04011F58 RID: 73560
			internal const uint CRYPT_USER_KEYSET = 4096U;

			// Token: 0x04011F59 RID: 73561
			internal const int NTE_BAD_KEYSET = -2146893802;

			// Token: 0x04011F5A RID: 73562
			internal const uint X509_ASN_ENCODING = 1U;

			// Token: 0x04011F5B RID: 73563
			internal const long X509_CERT_TO_BE_SIGNED = 2L;

			// Token: 0x04011F5C RID: 73564
			internal const uint CERT_V3 = 2U;

			// Token: 0x04011F5D RID: 73565
			internal const string szOID_RSA_SHA1RSA = "1.2.840.113549.1.1.5";

			// Token: 0x04011F5E RID: 73566
			internal const string szOID_RSA_SHA256RSA = "1.2.840.113549.1.1.11";

			// Token: 0x04011F5F RID: 73567
			internal const uint PP_KEYSET_SEC_DESCR = 8U;

			// Token: 0x04011F60 RID: 73568
			internal const uint OWNER_SECURITY_INFORMATION = 1U;

			// Token: 0x04011F61 RID: 73569
			internal const uint GROUP_SECURITY_INFORMATION = 2U;

			// Token: 0x04011F62 RID: 73570
			internal const uint DACL_SECURITY_INFORMATION = 4U;

			// Token: 0x04011F63 RID: 73571
			internal const uint SACL_SECURITY_INFORMATION = 8U;

			// Token: 0x02002C37 RID: 11319
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CRYPTOAPI_BLOB
			{
				// Token: 0x04011F64 RID: 73572
				internal uint cbData;

				// Token: 0x04011F65 RID: 73573
				internal IntPtr pbData;
			}

			// Token: 0x02002C38 RID: 11320
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CRYPT_KEY_PROV_INFO
			{
				// Token: 0x04011F66 RID: 73574
				internal string pwszContainerName;

				// Token: 0x04011F67 RID: 73575
				internal string pwszProvName;

				// Token: 0x04011F68 RID: 73576
				internal uint dwProvType;

				// Token: 0x04011F69 RID: 73577
				internal uint dwFlags;

				// Token: 0x04011F6A RID: 73578
				internal uint cProvParam;

				// Token: 0x04011F6B RID: 73579
				internal IntPtr rgProvParam;

				// Token: 0x04011F6C RID: 73580
				internal uint dwKeySpec;
			}

			// Token: 0x02002C39 RID: 11321
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct SYSTEMTIME
			{
				// Token: 0x0601B489 RID: 111753 RVA: 0x00960978 File Offset: 0x0095EB78
				public SYSTEMTIME(DateTime time)
				{
					this.wYear = (short)time.Year;
					this.wMonth = (short)time.Month;
					this.wDay = (short)time.Day;
					this.wDayOfWeek = 0;
					this.wHour = (short)time.Hour;
					this.wMinute = (short)time.Minute;
					this.wSecond = (short)time.Second;
					this.wMillisecond = (short)time.Millisecond;
				}

				// Token: 0x04011F6D RID: 73581
				internal short wYear;

				// Token: 0x04011F6E RID: 73582
				internal short wMonth;

				// Token: 0x04011F6F RID: 73583
				internal short wDayOfWeek;

				// Token: 0x04011F70 RID: 73584
				internal short wDay;

				// Token: 0x04011F71 RID: 73585
				internal short wHour;

				// Token: 0x04011F72 RID: 73586
				internal short wMinute;

				// Token: 0x04011F73 RID: 73587
				internal short wSecond;

				// Token: 0x04011F74 RID: 73588
				internal short wMillisecond;
			}

			// Token: 0x02002C3A RID: 11322
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CRYPT_ALGORITHM_IDENTIFIER
			{
				// Token: 0x04011F75 RID: 73589
				[MarshalAs(UnmanagedType.LPStr)]
				internal string pszObjId;

				// Token: 0x04011F76 RID: 73590
				internal CertificateManager.CAPI.CRYPTOAPI_BLOB Parameters;
			}

			// Token: 0x02002C3B RID: 11323
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CERT_PUBLIC_KEY_INFO
			{
				// Token: 0x04011F77 RID: 73591
				internal CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER Algorithm;

				// Token: 0x04011F78 RID: 73592
				internal CertificateManager.CAPI.CRYPT_BIT_BLOB PublicKey;
			}

			// Token: 0x02002C3C RID: 11324
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CRYPT_BIT_BLOB
			{
				// Token: 0x04011F79 RID: 73593
				internal uint cbData;

				// Token: 0x04011F7A RID: 73594
				internal IntPtr pbData;

				// Token: 0x04011F7B RID: 73595
				internal uint cUnusedBits;
			}

			// Token: 0x02002C3D RID: 11325
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CERT_EXTENSION
			{
				// Token: 0x04011F7C RID: 73596
				[MarshalAs(UnmanagedType.LPStr)]
				internal string pszObjId;

				// Token: 0x04011F7D RID: 73597
				[MarshalAs(UnmanagedType.Bool)]
				internal bool fCritical;

				// Token: 0x04011F7E RID: 73598
				internal CertificateManager.CAPI.CRYPTOAPI_BLOB Value;
			}

			// Token: 0x02002C3E RID: 11326
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct CERT_INFO
			{
				// Token: 0x04011F7F RID: 73599
				internal uint dwVersion;

				// Token: 0x04011F80 RID: 73600
				internal CertificateManager.CAPI.CRYPTOAPI_BLOB SerialNumber;

				// Token: 0x04011F81 RID: 73601
				internal CertificateManager.CAPI.CRYPT_ALGORITHM_IDENTIFIER SignatureAlgorithm;

				// Token: 0x04011F82 RID: 73602
				internal CertificateManager.CAPI.CRYPTOAPI_BLOB Issuer;

				// Token: 0x04011F83 RID: 73603
				internal long NotBefore;

				// Token: 0x04011F84 RID: 73604
				internal long NotAfter;

				// Token: 0x04011F85 RID: 73605
				internal CertificateManager.CAPI.CRYPTOAPI_BLOB Subject;

				// Token: 0x04011F86 RID: 73606
				internal CertificateManager.CAPI.CERT_PUBLIC_KEY_INFO SubjectPublicKeyInfo;

				// Token: 0x04011F87 RID: 73607
				internal CertificateManager.CAPI.CRYPT_BIT_BLOB IssuerUniqueId;

				// Token: 0x04011F88 RID: 73608
				internal CertificateManager.CAPI.CRYPT_BIT_BLOB SubjectUniqueId;

				// Token: 0x04011F89 RID: 73609
				internal uint cExtension;

				// Token: 0x04011F8A RID: 73610
				internal IntPtr rgExtension;
			}
		}

		// Token: 0x02002C3F RID: 11327
		[SecurityCritical]
		private sealed class SafeCryptProvHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x0601B48A RID: 111754 RVA: 0x009609EE File Offset: 0x0095EBEE
			private SafeCryptProvHandle()
				: base(true)
			{
			}

			// Token: 0x0601B48B RID: 111755 RVA: 0x009609F7 File Offset: 0x0095EBF7
			internal SafeCryptProvHandle(IntPtr handle)
				: base(true)
			{
				base.SetHandle(handle);
			}

			// Token: 0x17008A89 RID: 35465
			// (get) Token: 0x0601B48C RID: 111756 RVA: 0x00960A07 File Offset: 0x0095EC07
			internal static CertificateManager.SafeCryptProvHandle InvalidHandle
			{
				get
				{
					return new CertificateManager.SafeCryptProvHandle(IntPtr.Zero);
				}
			}

			// Token: 0x0601B48D RID: 111757 RVA: 0x00960A13 File Offset: 0x0095EC13
			[SecurityCritical]
			protected override bool ReleaseHandle()
			{
				return CertificateManager.SafeCryptProvHandle.CryptReleaseContext(this.handle, 0U);
			}

			// Token: 0x0601B48E RID: 111758
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[SuppressUnmanagedCodeSecurity]
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			private static extern bool CryptReleaseContext(IntPtr hCryptProv, uint dwFlags);
		}

		// Token: 0x02002C40 RID: 11328
		[SecurityCritical]
		private sealed class SafeCertContextHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x0601B48F RID: 111759 RVA: 0x00960A21 File Offset: 0x0095EC21
			private SafeCertContextHandle()
				: base(true)
			{
			}

			// Token: 0x0601B490 RID: 111760 RVA: 0x00960A2A File Offset: 0x0095EC2A
			internal SafeCertContextHandle(IntPtr handle)
				: base(true)
			{
				base.SetHandle(handle);
			}

			// Token: 0x17008A8A RID: 35466
			// (get) Token: 0x0601B491 RID: 111761 RVA: 0x00960A3A File Offset: 0x0095EC3A
			internal static CertificateManager.SafeCertContextHandle InvalidHandle
			{
				get
				{
					return new CertificateManager.SafeCertContextHandle(IntPtr.Zero);
				}
			}

			// Token: 0x0601B492 RID: 111762 RVA: 0x00960A46 File Offset: 0x0095EC46
			[SecurityCritical]
			protected override bool ReleaseHandle()
			{
				return CertificateManager.SafeCertContextHandle.CertFreeCertificateContext(this.handle);
			}

			// Token: 0x0601B493 RID: 111763
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[SuppressUnmanagedCodeSecurity]
			[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			private static extern bool CertFreeCertificateContext(IntPtr pCertContext);
		}
	}
}
