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

namespace Microsoft.Office.Server.Security;

internal static class CertificateManager
{
	[SuppressUnmanagedCodeSecurity]
	private static class CAPI
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CRYPTOAPI_BLOB
		{
			internal uint cbData;

			internal IntPtr pbData;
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

			public SYSTEMTIME(DateTime time)
			{
				checked
				{
					wYear = (short)time.Year;
					wMonth = (short)time.Month;
					wDay = (short)time.Day;
					wDayOfWeek = 0;
					wHour = (short)time.Hour;
					wMinute = (short)time.Minute;
					wSecond = (short)time.Second;
					wMillisecond = (short)time.Millisecond;
				}
			}
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CRYPT_ALGORITHM_IDENTIFIER
		{
			[MarshalAs(UnmanagedType.LPStr)]
			internal string pszObjId;

			internal CRYPTOAPI_BLOB Parameters;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CERT_PUBLIC_KEY_INFO
		{
			internal CRYPT_ALGORITHM_IDENTIFIER Algorithm;

			internal CRYPT_BIT_BLOB PublicKey;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CRYPT_BIT_BLOB
		{
			internal uint cbData;

			internal IntPtr pbData;

			internal uint cUnusedBits;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CERT_EXTENSION
		{
			[MarshalAs(UnmanagedType.LPStr)]
			internal string pszObjId;

			[MarshalAs(UnmanagedType.Bool)]
			internal bool fCritical;

			internal CRYPTOAPI_BLOB Value;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CERT_INFO
		{
			internal uint dwVersion;

			internal CRYPTOAPI_BLOB SerialNumber;

			internal CRYPT_ALGORITHM_IDENTIFIER SignatureAlgorithm;

			internal CRYPTOAPI_BLOB Issuer;

			internal long NotBefore;

			internal long NotAfter;

			internal CRYPTOAPI_BLOB Subject;

			internal CERT_PUBLIC_KEY_INFO SubjectPublicKeyInfo;

			internal CRYPT_BIT_BLOB IssuerUniqueId;

			internal CRYPT_BIT_BLOB SubjectUniqueId;

			internal uint cExtension;

			internal IntPtr rgExtension;
		}

		internal const string CRYPT32 = "crypt32.dll";

		internal const string ADVAPI32 = "advapi32.dll";

		internal const uint AT_KEYEXCHANGE = 1u;

		internal const uint AT_SIGNATURE = 2u;

		internal const uint CERT_SET_KEY_CONTEXT_PROP_ID = 1u;

		internal const uint CRYPT_VERIFYCONTEXT = 4026531840u;

		internal const uint CRYPT_NEWKEYSET = 8u;

		internal const uint CRYPT_DELETEKEYSET = 16u;

		internal const uint CRYPT_MACHINE_KEYSET = 32u;

		internal const uint CRYPT_SILENT = 64u;

		internal const uint CRYPT_USER_KEYSET = 4096u;

		internal const int NTE_BAD_KEYSET = -2146893802;

		internal const uint X509_ASN_ENCODING = 1u;

		internal const long X509_CERT_TO_BE_SIGNED = 2L;

		internal const uint CERT_V3 = 2u;

		internal const string szOID_RSA_SHA1RSA = "1.2.840.113549.1.1.5";

		internal const string szOID_RSA_SHA256RSA = "1.2.840.113549.1.1.11";

		internal const uint PP_KEYSET_SEC_DESCR = 8u;

		internal const uint OWNER_SECURITY_INFORMATION = 1u;

		internal const uint GROUP_SECURITY_INFORMATION = 2u;

		internal const uint DACL_SECURITY_INFORMATION = 4u;

		internal const uint SACL_SECURITY_INFORMATION = 8u;

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptAcquireContext([In][Out] ref SafeCryptProvHandle hCryptProv, [In] string pszContainer, [In] string pszProvider, [In] uint dwProvType, [In] uint dwFlags);

		[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern SafeCertContextHandle CertCreateSelfSignCertificate([In] SafeCryptProvHandle hProv, [In] ref CRYPTOAPI_BLOB pSubjectIssuerBlob, [In] uint dwFlags, [In] ref CRYPT_KEY_PROV_INFO pKeyProvInfo, [In] IntPtr pSignatureAlgorithm, [In] ref SYSTEMTIME pStartTime, [In] ref SYSTEMTIME pEndTime, [In] IntPtr pExtensions);

		[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptExportPublicKeyInfo([In] SafeCryptProvHandle hCryptProvOrNCryptKey, [In] uint dwKeySpec, [In] uint dwCertEncodingType, [Out] IntPtr pInfo, [In][Out] ref uint pcbInfo);

		[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptSignAndEncodeCertificate([In] SafeCryptProvHandle hCryptProvOrNCryptKey, [In] uint dwKeySpec, [In] uint dwCertEncodingType, [In] IntPtr lpszStructType, [In] IntPtr pvStructInfo, [In] IntPtr pSignatureAlgorithm, [In] IntPtr pvHashAuxInfo, [Out] IntPtr pbEncoded, [In][Out] ref uint pcbEncoded);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptSetProvParam([In] SafeCryptProvHandle hProv, [In] uint dwParam, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, [In] uint dwFlags);
	}

	[SecurityCritical]
	private sealed class SafeCryptProvHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		internal static SafeCryptProvHandle InvalidHandle => new SafeCryptProvHandle(IntPtr.Zero);

		private SafeCryptProvHandle()
			: base(ownsHandle: true)
		{
		}

		internal SafeCryptProvHandle(IntPtr handle)
			: base(ownsHandle: true)
		{
			SetHandle(handle);
		}

		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			return CryptReleaseContext(handle, 0u);
		}

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SuppressUnmanagedCodeSecurity]
		private static extern bool CryptReleaseContext(IntPtr hCryptProv, uint dwFlags);
	}

	[SecurityCritical]
	private sealed class SafeCertContextHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		internal static SafeCertContextHandle InvalidHandle => new SafeCertContextHandle(IntPtr.Zero);

		private SafeCertContextHandle()
			: base(ownsHandle: true)
		{
		}

		internal SafeCertContextHandle(IntPtr handle)
			: base(ownsHandle: true)
		{
			SetHandle(handle);
		}

		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			return CertFreeCertificateContext(handle);
		}

		[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SuppressUnmanagedCodeSecurity]
		private static extern bool CertFreeCertificateContext(IntPtr pCertContext);
	}

	internal static X509Certificate2 CreateSelfSignedSslCertificate(CspParameters parameters, X500DistinguishedName name, DateTime expiresAfter)
	{
		X509Certificate2 x509Certificate = null;
		parameters.KeyNumber = 1;
		parameters.KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
		checked
		{
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(parameters);
			uint num = 0u;
			if ((parameters.Flags & CspProviderFlags.UseMachineKeyStore) != CspProviderFlags.NoFlags)
			{
				num |= 0x20;
			}
			parameters.KeyContainerName = rSACryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
			parameters.ProviderName = rSACryptoServiceProvider.CspKeyContainerInfo.ProviderName;
			parameters.ProviderType = rSACryptoServiceProvider.CspKeyContainerInfo.ProviderType;
			SafeCryptProvHandle hCryptProv = SafeCryptProvHandle.InvalidHandle;
			if (!CAPI.CryptAcquireContext(ref hCryptProv, parameters.KeyContainerName, parameters.ProviderName, (uint)parameters.ProviderType, num))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (-2146893802 != lastWin32Error)
				{
					throw new CryptographicException(lastWin32Error);
				}
				if (!CAPI.CryptAcquireContext(ref hCryptProv, parameters.KeyContainerName, parameters.ProviderName, (uint)parameters.ProviderType, num | 8))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			try
			{
				SafeCertContextHandle safeCertContextHandle = SafeCertContextHandle.InvalidHandle;
				CAPI.CRYPT_KEY_PROV_INFO pKeyProvInfo = new CAPI.CRYPT_KEY_PROV_INFO
				{
					pwszProvName = parameters.ProviderName,
					pwszContainerName = parameters.KeyContainerName,
					dwProvType = (uint)parameters.ProviderType,
					dwKeySpec = (uint)parameters.KeyNumber,
					dwFlags = (((parameters.Flags & CspProviderFlags.UseMachineKeyStore) != CspProviderFlags.UseMachineKeyStore) ? 1u : 33u)
				};
				CAPI.SYSTEMTIME pStartTime = new CAPI.SYSTEMTIME(DateTime.Now.ToUniversalTime());
				CAPI.SYSTEMTIME pEndTime = new CAPI.SYSTEMTIME(expiresAfter);
				CAPI.CRYPTOAPI_BLOB pSubjectIssuerBlob = new CAPI.CRYPTOAPI_BLOB
				{
					cbData = (uint)name.RawData.Length,
					pbData = Marshal.AllocHGlobal(name.RawData.Length)
				};
				try
				{
					Marshal.Copy(name.RawData, 0, pSubjectIssuerBlob.pbData, name.RawData.Length);
					safeCertContextHandle = CAPI.CertCreateSelfSignCertificate(hCryptProv, ref pSubjectIssuerBlob, 0u, ref pKeyProvInfo, IntPtr.Zero, ref pStartTime, ref pEndTime, IntPtr.Zero);
					if (safeCertContextHandle == null || safeCertContextHandle.IsInvalid)
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					x509Certificate = new X509Certificate2(safeCertContextHandle.DangerousGetHandle());
				}
				finally
				{
					Marshal.FreeHGlobal(pSubjectIssuerBlob.pbData);
					if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
					{
						safeCertContextHandle.Dispose();
					}
				}
			}
			finally
			{
				hCryptProv.Close();
			}
			x509Certificate.PrivateKey = rSACryptoServiceProvider;
			X509Store x509Store = new X509Store(parameters.KeyContainerName, ((parameters.Flags & CspProviderFlags.UseMachineKeyStore) == 0) ? StoreLocation.CurrentUser : StoreLocation.LocalMachine);
			x509Store.Open(OpenFlags.ReadWrite);
			try
			{
				x509Store.Add(x509Certificate);
				return x509Certificate;
			}
			finally
			{
				x509Store.Close();
			}
		}
	}

	internal static X509Certificate2 IssueSelfSignedCertificate(ICspAsymmetricAlgorithm csp, X500DistinguishedName name, DateTime notBefore, DateTime notAfter, X509ExtensionCollection extensions)
	{
		return IssueCertificate(null, csp, name, notBefore, notAfter, extensions);
	}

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
		ICspAsymmetricAlgorithm cspAsymmetricAlgorithm = ((issuer != null) ? GetCertificatePrivateKeyAlgorithm(issuer) : csp);
		checked
		{
			if (cspAsymmetricAlgorithm is RSACryptoServiceProvider)
			{
				string text = "1.2.840.113549.1.1.11";
				CspKeyContainerInfo cspKeyContainerInfo = cspAsymmetricAlgorithm.CspKeyContainerInfo;
				if (cspKeyContainerInfo == null)
				{
					throw new InvalidOperationException("CspKeyContainerInfo is null.");
				}
				X509Certificate2 x509Certificate = null;
				uint num = 64u;
				if (cspKeyContainerInfo.MachineKeyStore)
				{
					num |= 0x20;
				}
				SafeCryptProvHandle hCryptProv = SafeCryptProvHandle.InvalidHandle;
				if (!CAPI.CryptAcquireContext(ref hCryptProv, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (-2146893802 != lastWin32Error)
					{
						throw new CryptographicException(lastWin32Error);
					}
					if (!CAPI.CryptAcquireContext(ref hCryptProv, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num | 8))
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
					CAPI.CERT_EXTENSION[] array = null;
					IntPtr intPtr6 = IntPtr.Zero;
					IntPtr intPtr7 = IntPtr.Zero;
					IntPtr intPtr8 = IntPtr.Zero;
					try
					{
						X500DistinguishedName x500DistinguishedName;
						string pszObjId;
						if (issuer == null)
						{
							x500DistinguishedName = name;
							pszObjId = text;
						}
						else
						{
							x500DistinguishedName = issuer.SubjectName;
							pszObjId = issuer.SignatureAlgorithm.Value;
						}
						intPtr = Marshal.AllocHGlobal(x500DistinguishedName.RawData.Length);
						Marshal.Copy(x500DistinguishedName.RawData, 0, intPtr, x500DistinguishedName.RawData.Length);
						CAPI.CRYPTOAPI_BLOB issuer2 = new CAPI.CRYPTOAPI_BLOB
						{
							cbData = (uint)x500DistinguishedName.RawData.Length,
							pbData = intPtr
						};
						CAPI.CRYPT_ALGORITHM_IDENTIFIER cRYPT_ALGORITHM_IDENTIFIER = default(CAPI.CRYPT_ALGORITHM_IDENTIFIER);
						cRYPT_ALGORITHM_IDENTIFIER.pszObjId = pszObjId;
						cRYPT_ALGORITHM_IDENTIFIER.Parameters = default(CAPI.CRYPTOAPI_BLOB);
						cRYPT_ALGORITHM_IDENTIFIER.Parameters.cbData = 0u;
						cRYPT_ALGORITHM_IDENTIFIER.Parameters.pbData = IntPtr.Zero;
						intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER)));
						Marshal.StructureToPtr((object)cRYPT_ALGORITHM_IDENTIFIER, intPtr2, fDeleteOld: false);
						intPtr3 = Marshal.AllocHGlobal(name.RawData.Length);
						Marshal.Copy(name.RawData, 0, intPtr3, name.RawData.Length);
						CAPI.CRYPTOAPI_BLOB subject = new CAPI.CRYPTOAPI_BLOB
						{
							cbData = (uint)name.RawData.Length,
							pbData = intPtr3
						};
						CAPI.CRYPT_ALGORITHM_IDENTIFIER signatureAlgorithm = default(CAPI.CRYPT_ALGORITHM_IDENTIFIER);
						signatureAlgorithm.pszObjId = text;
						signatureAlgorithm.Parameters = default(CAPI.CRYPTOAPI_BLOB);
						signatureAlgorithm.Parameters.cbData = 0u;
						signatureAlgorithm.Parameters.pbData = IntPtr.Zero;
						intPtr5 = GetPublicKeyInfo(csp.CspKeyContainerInfo);
						CAPI.CERT_PUBLIC_KEY_INFO subjectPublicKeyInfo = (CAPI.CERT_PUBLIC_KEY_INFO)Marshal.PtrToStructure(intPtr5, typeof(CAPI.CERT_PUBLIC_KEY_INFO));
						byte[] array2 = Guid.NewGuid().ToByteArray();
						intPtr4 = Marshal.AllocHGlobal(array2.Length);
						Marshal.Copy(array2, 0, intPtr4, array2.Length);
						CAPI.CERT_INFO cERT_INFO = default(CAPI.CERT_INFO);
						cERT_INFO.dwVersion = 2u;
						cERT_INFO.SerialNumber = default(CAPI.CRYPTOAPI_BLOB);
						cERT_INFO.SerialNumber.cbData = (uint)array2.Length;
						cERT_INFO.SerialNumber.pbData = intPtr4;
						cERT_INFO.SignatureAlgorithm = signatureAlgorithm;
						cERT_INFO.NotBefore = notBefore.ToFileTimeUtc();
						cERT_INFO.NotAfter = notAfter.ToFileTimeUtc();
						cERT_INFO.Subject = subject;
						cERT_INFO.Issuer = issuer2;
						cERT_INFO.SubjectPublicKeyInfo = subjectPublicKeyInfo;
						cERT_INFO.cExtension = 0u;
						if (extensions != null)
						{
							array = new CAPI.CERT_EXTENSION[extensions.Count];
							X509ExtensionEnumerator enumerator = extensions.GetEnumerator();
							while (enumerator.MoveNext())
							{
								X509Extension current = enumerator.Current;
								array[cERT_INFO.cExtension].pszObjId = current.Oid.Value;
								array[cERT_INFO.cExtension].fCritical = current.Critical;
								array[cERT_INFO.cExtension].Value = default(CAPI.CRYPTOAPI_BLOB);
								array[cERT_INFO.cExtension].Value.cbData = (uint)current.RawData.Length;
								if (array[cERT_INFO.cExtension].Value.cbData != 0)
								{
									array[cERT_INFO.cExtension].Value.pbData = Marshal.AllocCoTaskMem((int)array[cERT_INFO.cExtension].Value.cbData);
									Marshal.Copy(current.RawData, 0, array[cERT_INFO.cExtension].Value.pbData, (int)array[cERT_INFO.cExtension].Value.cbData);
								}
								cERT_INFO.cExtension++;
							}
							if (array.Length > 0)
							{
								intPtr6 = (cERT_INFO.rgExtension = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(CAPI.CERT_EXTENSION)) * array.Length));
								ulong num2 = unchecked((ulong)cERT_INFO.rgExtension.ToInt64());
								for (int i = 0; i < array.Length; i++)
								{
									Marshal.StructureToPtr((object)array[i], new IntPtr(unchecked((long)num2)), fDeleteOld: false);
									num2 += (uint)Marshal.SizeOf(typeof(CAPI.CERT_EXTENSION));
								}
							}
						}
						intPtr7 = Marshal.AllocHGlobal(Marshal.SizeOf((object)cERT_INFO));
						Marshal.StructureToPtr((object)cERT_INFO, intPtr7, fDeleteOld: false);
						uint pcbEncoded = 0u;
						if (!CAPI.CryptSignAndEncodeCertificate(hCryptProv, (uint)cspKeyContainerInfo.KeyNumber, 1u, new IntPtr(2L), intPtr7, intPtr2, IntPtr.Zero, IntPtr.Zero, ref pcbEncoded))
						{
							throw new CryptographicException(Marshal.GetLastWin32Error());
						}
						intPtr8 = Marshal.AllocHGlobal((int)pcbEncoded);
						if (!CAPI.CryptSignAndEncodeCertificate(hCryptProv, (uint)cspKeyContainerInfo.KeyNumber, 1u, new IntPtr(2L), intPtr7, intPtr2, IntPtr.Zero, intPtr8, ref pcbEncoded))
						{
							throw new CryptographicException(Marshal.GetLastWin32Error());
						}
						byte[] array3 = new byte[pcbEncoded];
						Marshal.Copy(intPtr8, array3, 0, (int)pcbEncoded);
						x509Certificate = new X509Certificate2(array3);
						x509Certificate.PrivateKey = (AsymmetricAlgorithm)csp;
						return x509Certificate;
					}
					finally
					{
						if (IntPtr.Zero != intPtr)
						{
							Marshal.FreeHGlobal(intPtr);
						}
						if (IntPtr.Zero != intPtr2)
						{
							Marshal.DestroyStructure(intPtr2, typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER));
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
							CAPI.CERT_EXTENSION[] array4 = array;
							for (int j = 0; j < array4.Length; j = unchecked(j + 1))
							{
								CAPI.CERT_EXTENSION cERT_EXTENSION = array4[j];
								if (IntPtr.Zero != cERT_EXTENSION.Value.pbData)
								{
									Marshal.FreeCoTaskMem(cERT_EXTENSION.Value.pbData);
								}
							}
						}
						if (IntPtr.Zero != intPtr6)
						{
							if (array != null)
							{
								ulong num3 = unchecked((ulong)intPtr6.ToInt64());
								for (int k = 0; k < array.Length; k++)
								{
									Marshal.DestroyStructure(new IntPtr(unchecked((long)num3)), typeof(CAPI.CERT_EXTENSION));
									num3 += (uint)Marshal.SizeOf(typeof(CAPI.CERT_EXTENSION));
								}
							}
							Marshal.FreeCoTaskMem(intPtr6);
						}
						if (IntPtr.Zero != intPtr7)
						{
							Marshal.DestroyStructure(intPtr7, typeof(CAPI.CERT_INFO));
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
					hCryptProv.Close();
				}
			}
			throw new NotSupportedException("Unsupported cryptographic service provider.");
		}
	}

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
		if (!(certificate.PrivateKey is ICspAsymmetricAlgorithm result))
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported X.509 certificate private key algorithm '{0}'.", new object[1] { certificate.PrivateKey }));
		}
		return result;
	}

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
		if (!(certificate.PrivateKey is ICspAsymmetricAlgorithm cspAsymmetricAlgorithm))
		{
			throw new NotSupportedException("Unsupported X.509 certificate private key algorithm.");
		}
		SetKeyContainerSecurity(cspAsymmetricAlgorithm.CspKeyContainerInfo, security);
	}

	private static IntPtr GetPublicKeyInfo(CspKeyContainerInfo cspKeyContainerInfo)
	{
		if (cspKeyContainerInfo == null)
		{
			throw new ArgumentNullException("cspKeyContainerInfo");
		}
		uint num = 64u;
		if (cspKeyContainerInfo.MachineKeyStore)
		{
			num |= 0x20;
		}
		SafeCryptProvHandle hCryptProv = SafeCryptProvHandle.InvalidHandle;
		checked
		{
			if (!CAPI.CryptAcquireContext(ref hCryptProv, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, (uint)cspKeyContainerInfo.ProviderType, num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			try
			{
				uint pcbInfo = 0u;
				if (!CAPI.CryptExportPublicKeyInfo(hCryptProv, (uint)cspKeyContainerInfo.KeyNumber, 1u, IntPtr.Zero, ref pcbInfo))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				IntPtr intPtr = Marshal.AllocHGlobal((int)pcbInfo);
				if (!CAPI.CryptExportPublicKeyInfo(hCryptProv, (uint)cspKeyContainerInfo.KeyNumber, 1u, intPtr, ref pcbInfo))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					Marshal.FreeHGlobal(intPtr);
					throw new CryptographicException(lastWin32Error);
				}
				return intPtr;
			}
			finally
			{
				hCryptProv.Close();
			}
		}
	}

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
		uint num = 64u;
		if (cspKeyContainerInfo.MachineKeyStore)
		{
			num |= 0x20;
		}
		SafeCryptProvHandle hCryptProv = SafeCryptProvHandle.InvalidHandle;
		if (!CAPI.CryptAcquireContext(ref hCryptProv, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, checked((uint)cspKeyContainerInfo.ProviderType), num))
		{
			throw new CryptographicException(Marshal.GetLastWin32Error());
		}
		try
		{
			uint num2 = 4u;
			if (null != security.GetOwner(typeof(SecurityIdentifier)))
			{
				num2 |= 1;
			}
			byte[] securityDescriptorBinaryForm = security.GetSecurityDescriptorBinaryForm();
			if (!CAPI.CryptSetProvParam(hCryptProv, 8u, securityDescriptorBinaryForm, num2))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}
		finally
		{
			hCryptProv.Close();
		}
	}

	internal static void DeleteKeyContainer(CspKeyContainerInfo cspKeyContainerInfo)
	{
		if (cspKeyContainerInfo == null)
		{
			throw new ArgumentNullException("cspKeyContainerInfo");
		}
		uint num = 80u;
		if (cspKeyContainerInfo.MachineKeyStore)
		{
			num |= 0x20;
		}
		SafeCryptProvHandle hCryptProv = SafeCryptProvHandle.InvalidHandle;
		if (!CAPI.CryptAcquireContext(ref hCryptProv, cspKeyContainerInfo.KeyContainerName, cspKeyContainerInfo.ProviderName, checked((uint)cspKeyContainerInfo.ProviderType), num))
		{
			throw new CryptographicException(Marshal.GetLastWin32Error());
		}
	}

	internal static bool CertificateExists(string storeName, StoreLocation storeLocation, X509FindType findType, object findValue)
	{
		if (storeName == null || findValue == null)
		{
			return false;
		}
		bool result = false;
		X509Store x509Store = new X509Store(storeName, storeLocation);
		try
		{
			x509Store.Open(OpenFlags.ReadOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, findValue, validOnly: false);
			if (x509Certificate2Collection != null && x509Certificate2Collection.Count > 0)
			{
				result = true;
			}
		}
		finally
		{
			x509Store.Close();
		}
		return result;
	}

	internal static X509Certificate2 GetCertificate(string storeName, StoreLocation storeLocation, X509FindType findType, object findValue)
	{
		if (storeName == null || findValue == null)
		{
			return null;
		}
		X509Certificate2 result = null;
		X509Store x509Store = new X509Store(storeName, storeLocation);
		try
		{
			x509Store.Open(OpenFlags.ReadOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, findValue, validOnly: false);
			if (x509Certificate2Collection != null && x509Certificate2Collection.Count > 0)
			{
				if (x509Certificate2Collection.Count != 1)
				{
					throw new ArgumentException("More than one X.509 certificate was found with the specified parameters.");
				}
				result = x509Certificate2Collection[0];
			}
		}
		finally
		{
			x509Store.Close();
		}
		return result;
	}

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
		byte[] inArray = certificate.Export(X509ContentType.Pfx, password);
		return Convert.ToBase64String(inArray);
	}

	internal static void ReleaseCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		certificate.PrivateKey?.Clear();
		certificate.PrivateKey = null;
		certificate.Reset();
	}
}
