using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5BB71AD9-3FF4-4C94-AF0B-069B26CBD836")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SPCertificateAuthority : SPPersistedObject
{
	private const string RootCertName = "CN=SharePoint Root Authority, OU=SharePoint, O=Microsoft, C=US";

	private const int RootKeyLength = 4096;

	[Persisted]
	private SPEncryptedString m_ExportedRootCertificate;

	public static SPCertificateAuthority Local => GetLocal(SPFarm.Local);

	internal static SPCertificateAuthority LocalOrThrow
	{
		get
		{
			SPCertificateAuthority local = Local;
			if (null == local)
			{
				throw new SPException(SPResource.GetString("Cert_CertificateAuthorityNotFound"));
			}
			return local;
		}
	}

	public X509Certificate2 RootCertificate => GetRootCertificate(includePrivateKey: false);

	private static bool ProvisionLocally => SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPCertificateAuthority()
	{
	}

	private SPCertificateAuthority(string name, SPFarm parent)
		: base(name, parent)
	{
		Status = SPObjectStatus.Disabled;
	}

	internal static SPCertificateAuthority EnsureLocal(SPFarm farm)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		SPCertificateAuthority sPCertificateAuthority = GetLocal(farm);
		if (null == sPCertificateAuthority)
		{
			sPCertificateAuthority = new SPCertificateAuthority(SPConstants.DefaultLocalObjectName, farm);
			sPCertificateAuthority.Update(ensure: true);
		}
		return sPCertificateAuthority;
	}

	private static SPCertificateAuthority GetLocal(SPFarm farm)
	{
		if (null == farm)
		{
			return null;
		}
		return (SPCertificateAuthority)farm.GetObject(SPConstants.DefaultLocalObjectName, farm.Id, typeof(SPCertificateAuthority));
	}

	public override void Provision()
	{
		bool flag = false;
		if (null == m_ExportedRootCertificate)
		{
			X500DistinguishedName name = new X500DistinguishedName("CN=SharePoint Root Authority, OU=SharePoint, O=Microsoft, C=US");
			DateTime notBefore = DateTime.UtcNow - TimeSpan.FromHours(24.0);
			DateTime notAfter = new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			CspParameters cspParameters = new CspParameters();
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			cspParameters.ProviderType = 1;
			cspParameters.KeyNumber = 2;
			cspParameters.KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
			using (RSACryptoServiceProvider csp = new RSACryptoServiceProvider(4096, cspParameters))
			{
				X509Certificate2 certificate = CertificateManager.IssueSelfSignedCertificate(csp, name, notBefore, notAfter, null);
				try
				{
					SecureString value = ExportCertificateToSecureString(certificate);
					m_ExportedRootCertificate = new SPEncryptedString(null, this);
					m_ExportedRootCertificate.UpdateSecureStringValue(value);
				}
				finally
				{
					CertificateManager.ReleaseCertificate(certificate);
				}
			}
			flag = true;
		}
		if (Status != SPObjectStatus.Online)
		{
			Status = SPObjectStatus.Online;
			flag = true;
		}
		if (flag)
		{
			Update();
		}
	}

	internal X509Certificate2 Issue(string subjectName)
	{
		return Issue(subjectName, null);
	}

	internal X509Certificate2 Issue(string subjectName, X509ExtensionCollection extensions)
	{
		DateTime notBefore = DateTime.UtcNow - TimeSpan.FromHours(24.0);
		DateTime notAfter = new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		X500DistinguishedName subjectName2 = new X500DistinguishedName(subjectName);
		return Issue(subjectName2, notBefore, notAfter, extensions);
	}

	private X509Certificate2 Issue(X500DistinguishedName subjectName, DateTime notBefore, DateTime notAfter, X509ExtensionCollection extensions)
	{
		if (subjectName == null)
		{
			throw new ArgumentNullException("subjectName");
		}
		CspParameters cspParameters = new CspParameters();
		cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		cspParameters.ProviderType = 1;
		cspParameters.KeyNumber = 1;
		cspParameters.KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				X509Certificate2 rootCertificate = GetRootCertificate(includePrivateKey: true);
				try
				{
					RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParameters);
					try
					{
						return CertificateManager.IssueCertificate(rootCertificate, rSACryptoServiceProvider, subjectName, notBefore, notAfter, extensions);
					}
					catch
					{
						rSACryptoServiceProvider.Clear();
						throw;
					}
				}
				finally
				{
					CertificateManager.ReleaseCertificate(rootCertificate);
				}
			}
		}
		catch
		{
			throw;
		}
	}

	private X509Certificate2 GetRootCertificate(bool includePrivateKey)
	{
		if (null == m_ExportedRootCertificate)
		{
			return null;
		}
		X509Certificate2 x509Certificate;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				byte[] rawData = Convert.FromBase64String(SPSecureString.ToString(m_ExportedRootCertificate.SecureStringValue));
				x509Certificate = new X509Certificate2(rawData, (SecureString)null, X509KeyStorageFlags.MachineKeySet);
				if (!includePrivateKey)
				{
					byte[] rawData2 = x509Certificate.RawData;
					CertificateManager.ReleaseCertificate(x509Certificate);
					x509Certificate = new X509Certificate2(rawData2);
				}
			}
		}
		catch
		{
			throw;
		}
		return x509Certificate;
	}

	public static void ProvisionCertificate(string storeName, StoreLocation storeLocation, SecureString exportedCertificate, CryptoKeySecurity security)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPCertificateProvisioningAssistant.ProvisionCertificate(storeName, storeLocation, exportedCertificate, security);
			return;
		}
		string securityDescriptorSddlForm = security.GetSecurityDescriptorSddlForm(AccessControlSections.All);
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoProvisionCertificate(storeName, storeLocation, SPSecureString.ToString(exportedCertificate), securityDescriptorSddlForm);
	}

	public static void UnprovisionCertificates(string storeName, StoreLocation storeLocation, X509FindType findType, string findValue)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPCertificateProvisioningAssistant.UnprovisionCertificates(storeName, storeLocation, findType, findValue);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionCertificates(storeName, storeLocation, findType, findValue);
	}

	internal static void ClearSharePointCertificateStore()
	{
		try
		{
			UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, X509FindType.FindBySubjectName, string.Empty);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731622778u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "A failure occurred while clearing the SharePoint certificate store: {0}", ex.ToString());
		}
	}

	internal static SecureString ExportCertificateToSecureString(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		byte[] inArray = certificate.Export(X509ContentType.Pfx);
		return SPSecureString.FromString(Convert.ToBase64String(inArray));
	}
}
