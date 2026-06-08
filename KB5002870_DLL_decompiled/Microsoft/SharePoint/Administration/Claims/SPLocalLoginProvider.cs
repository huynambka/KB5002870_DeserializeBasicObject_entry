using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("050088CC-CE2A-4AE7-90D4-5E34A85F2EAC")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPLocalLoginProvider : SPTrustedSecurityTokenService
{
	internal const string Issuer = "SharePoint";

	private SPSecurityTokenServiceMetadataDocument m_GlobalMetadataDocument;

	private SPSecurityTokenServiceMetadataDocument m_RootCertificateMetadataDocument;

	public string SigningCertificateStoreName
	{
		get
		{
			string result = null;
			SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
			if (null != local)
			{
				result = local.SigningCertificateStoreName;
			}
			return result;
		}
	}

	public string SigningCertificateThumbprint
	{
		get
		{
			string result = null;
			SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
			if (null != local)
			{
				result = local.SigningCertificateThumbprint;
			}
			return result;
		}
	}

	public X509Certificate2 EncryptionCertificate
	{
		get
		{
			X509Certificate2 result = null;
			SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
			if (null != local)
			{
				result = local.EncryptionCertificate;
			}
			return result;
		}
	}

	public override string RegisteredIssuerName
	{
		get
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			return localOrThrow.NameIdentifier;
		}
		internal set
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			localOrThrow.NameIdentifier = value;
		}
	}

	internal SPSecurityTokenServiceMetadataDocument GlobalMetadataDocument
	{
		get
		{
			if (m_GlobalMetadataDocument == null)
			{
				m_GlobalMetadataDocument = BuildGlobalMetadataDocument();
			}
			return m_GlobalMetadataDocument.Clone();
		}
	}

	internal SPSecurityTokenServiceMetadataDocument RootCertificateMetadataDocument
	{
		get
		{
			if (m_RootCertificateMetadataDocument == null)
			{
				m_RootCertificateMetadataDocument = BuildRootCertificateMetadataDocument();
			}
			return m_RootCertificateMetadataDocument;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPLocalLoginProvider()
		: base(SPSecurityTokenServiceManager.LocalOrThrow, "SharePoint", "SharePoint", isLocalIssuer: true)
	{
		base.IsSelfIssuer = true;
	}

	protected internal override X509Certificate2 GetSigningCertificate()
	{
		X509Certificate2 result = null;
		SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
		if (null != local)
		{
			result = local.SigningCertificate;
		}
		return result;
	}

	protected internal override SPX509Certificate2ReadOnlyCollection GetAdditionalSigningCertificates()
	{
		X509Certificate2 x509Certificate = null;
		SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
		if (null != local)
		{
			x509Certificate = local.NextSignginCertificate;
		}
		if (x509Certificate != null)
		{
			return new SPX509Certificate2ReadOnlyCollection(x509Certificate);
		}
		return new SPX509Certificate2ReadOnlyCollection();
	}

	private SPSecurityTokenServiceMetadataKey CreateKeyMetadata(X509Certificate2 certificate, SPSecurityTokenServiceMetadataKeyUsage usage)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (usage == SPSecurityTokenServiceMetadataKeyUsage.Signing && !certificate.HasPrivateKey)
		{
			ULS.SendTraceTag(1381266u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPLocalLoginProvider: Certficate supplied doesn't have a private key.");
			throw new ArgumentException(null, "certificate");
		}
		SPSecurityTokenServiceMetadataKey sPSecurityTokenServiceMetadataKey = new SPSecurityTokenServiceMetadataKey();
		sPSecurityTokenServiceMetadataKey.Usage = usage.ToString();
		sPSecurityTokenServiceMetadataKey.KeyValue = new SPSecurityTokenServiceMetadataKeyValue
		{
			Type = "x509certificate",
			Value = Convert.ToBase64String(certificate.Export(X509ContentType.Cert))
		};
		return sPSecurityTokenServiceMetadataKey;
	}

	public override void Update()
	{
		m_GlobalMetadataDocument = null;
		base.Update();
	}

	internal SPSecurityTokenServiceMetadataDocument BuildGlobalMetadataDocument()
	{
		SPSecurityTokenServiceMetadataDocument sPSecurityTokenServiceMetadataDocument = new SPSecurityTokenServiceMetadataDocument();
		string serviceName = (sPSecurityTokenServiceMetadataDocument.Name = SPApplicationPrincipalName.SharePointApplicationName);
		sPSecurityTokenServiceMetadataDocument.ServiceName = serviceName;
		sPSecurityTokenServiceMetadataDocument.Keys = new List<SPSecurityTokenServiceMetadataKey>();
		AddCertificiateToMetadata(sPSecurityTokenServiceMetadataDocument, base.SigningCertificate);
		foreach (X509Certificate2 additionalSigningCertificate in base.AdditionalSigningCertificates)
		{
			AddCertificiateToMetadata(sPSecurityTokenServiceMetadataDocument, additionalSigningCertificate);
		}
		return sPSecurityTokenServiceMetadataDocument;
	}

	private SPSecurityTokenServiceMetadataDocument BuildRootCertificateMetadataDocument()
	{
		SPSecurityTokenServiceMetadataDocument sPSecurityTokenServiceMetadataDocument = new SPSecurityTokenServiceMetadataDocument();
		sPSecurityTokenServiceMetadataDocument.Name = "SharePoint";
		sPSecurityTokenServiceMetadataDocument.Keys = new List<SPSecurityTokenServiceMetadataKey>();
		AddRootCertificateToMetadata(sPSecurityTokenServiceMetadataDocument, base.SigningCertificate);
		foreach (X509Certificate2 additionalSigningCertificate in base.AdditionalSigningCertificates)
		{
			AddRootCertificateToMetadata(sPSecurityTokenServiceMetadataDocument, additionalSigningCertificate);
		}
		return sPSecurityTokenServiceMetadataDocument;
	}

	private void AddRootCertificateToMetadata(SPSecurityTokenServiceMetadataDocument metadataDocument, X509Certificate2 certificate)
	{
		if (metadataDocument == null)
		{
			throw new ArgumentNullException("metadataDocument");
		}
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		X509Certificate2 x509Certificate = SPJsonMetadataUtilities.GetRootCertificate(certificate);
		if (x509Certificate == null)
		{
			x509Certificate = certificate;
		}
		metadataDocument.Keys.Add(CreateKeyMetadata(x509Certificate, SPSecurityTokenServiceMetadataKeyUsage.RootSigningCertificate));
	}

	private void AddCertificiateToMetadata(SPSecurityTokenServiceMetadataDocument metadataDocument, X509Certificate2 certificate)
	{
		if (metadataDocument == null)
		{
			throw new ArgumentNullException("metadataDocument");
		}
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		metadataDocument.Keys.Add(CreateKeyMetadata(certificate, SPSecurityTokenServiceMetadataKeyUsage.Signing));
	}
}
