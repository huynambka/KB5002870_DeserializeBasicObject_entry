using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4F1B7C41-242B-4375-9683-AC496E448B98")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTrustedRootAuthority : SPPersistedObject
{
	[Persisted]
	private byte[] m_CertificateRawData;

	private X509Certificate2 m_Certificate;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private Dictionary<string, string> Details => m_Details.Value;

	public X509Certificate2 Certificate
	{
		get
		{
			return m_Certificate;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.HasPrivateKey)
			{
				throw new ArgumentException(SPResource.GetString("Cert_CertificatePrivateKeyNotAllowed"), "value");
			}
			if (m_Certificate != value)
			{
				m_Certificate = value;
				Details["Issuer"] = value.Issuer;
				Details["Thumbprint"] = value.Thumbprint;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedRootAuthority()
	{
	}

	internal SPTrustedRootAuthority(string name, SPTrustedRootAuthorityManager parent, X509Certificate2 certificate)
		: base(name, parent)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (certificate.HasPrivateKey)
		{
			throw new ArgumentException(SPResource.GetString("Cert_CertificatePrivateKeyNotAllowed"), "certificate");
		}
		m_CertificateRawData = certificate.RawData;
		Certificate = certificate;
		Status = SPObjectStatus.Online;
		m_IsUpdate = false;
	}

	public override void Update()
	{
		if (m_Certificate != null)
		{
			m_CertificateRawData = m_Certificate.RawData;
		}
		base.Update();
		if (m_IsUpdate)
		{
			if (Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedRootAuthority.Edit", Name, Details);
			}
		}
		else
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedRootAuthority.New", Name, Details);
			m_IsUpdate = true;
		}
	}

	public override void Delete()
	{
		base.Delete();
		SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedRootAuthority.Remove", Name, Details);
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		m_Certificate = new X509Certificate2(m_CertificateRawData);
	}
}
