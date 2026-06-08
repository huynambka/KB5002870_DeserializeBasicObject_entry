using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5D36EF19-16EA-41C3-8309-3260DAD290F7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPCertificate : SPPersistedObject
{
	[Persisted]
	private string m_thumbprint;

	[Persisted]
	private bool m_hasPrivateKey;

	[Persisted]
	private DateTime m_notValidAfter = DateTime.Now;

	[Persisted]
	private SPEncryptedString m_privateCertificate;

	[Persisted]
	private SPEncryptedString m_password;

	private SecureString m_privateCertificateToUpdate;

	private SecureString m_passwordToUpdate;

	private bool m_alsoUpdateParent;

	private CryptoKeySecurity m_keySecurity;

	public string Thumbprint => m_thumbprint;

	public bool HasPrivateKey => m_hasPrivateKey;

	public DateTime NotValidAfter => m_notValidAfter;

	internal SPEncryptedString PrivateCertificate => m_privateCertificate;

	public SPCertificate()
	{
	}

	internal SPCertificate(string name, SPCertificateStore parent)
		: base(name, parent)
	{
	}

	public SPCertificate(string name, SPCertificateStore parent, X509Certificate2 Certificate)
		: this(name, parent, Certificate, null)
	{
	}

	public SPCertificate(string name, SPCertificateStore parent, X509Certificate2 Certificate, SecureString password)
		: this(name, parent, Certificate, password, null)
	{
	}

	public SPCertificate(string name, SPCertificateStore parent, X509Certificate2 Certificate, SecureString password, CryptoKeySecurity keySecurity)
		: this(name, parent)
	{
		Import(Certificate, password);
		parent.AddCertificate(this);
		m_alsoUpdateParent = true;
		m_keySecurity = keySecurity;
	}

	public void SetPassword(SecureString password)
	{
		if (null == m_password)
		{
			m_password = new SPEncryptedString(null, this);
		}
		m_passwordToUpdate = password;
	}

	internal bool Import(X509Certificate2 importedCertificate, SecureString password)
	{
		return Import(importedCertificate, password, null);
	}

	internal bool Import(X509Certificate2 importedCertificate, SecureString password, CryptoKeySecurity keySecurity)
	{
		m_thumbprint = importedCertificate.Thumbprint;
		m_hasPrivateKey = importedCertificate.HasPrivateKey;
		m_notValidAfter = importedCertificate.NotAfter;
		X509ContentType contentType = X509ContentType.Pfx;
		byte[] inArray;
		if (password == null)
		{
			inArray = importedCertificate.Export(contentType);
		}
		else
		{
			SetPassword(password);
			inArray = importedCertificate.Export(contentType, password);
		}
		m_privateCertificateToUpdate = SPSecureString.FromString(Convert.ToBase64String(inArray));
		m_privateCertificateToUpdate.MakeReadOnly();
		m_keySecurity = keySecurity;
		m_privateCertificate = new SPEncryptedString(null, this);
		return true;
	}

	public override void Update()
	{
		if (m_passwordToUpdate != null)
		{
			m_password.UpdateSecureStringValue(m_passwordToUpdate);
			m_passwordToUpdate = null;
		}
		if (m_privateCertificateToUpdate != null)
		{
			m_privateCertificate.UpdateSecureStringValue(m_privateCertificateToUpdate);
			m_privateCertificateToUpdate = null;
		}
		base.Update();
		if (m_alsoUpdateParent)
		{
			SPCertificateStore sPCertificateStore = base.Parent as SPCertificateStore;
			if (null == sPCertificateStore)
			{
				string strMessage = SPResource.GetString("InvalidArgumentShowValidArguments", "Parent", "SPCertificateStore");
				throw new SPException(strMessage);
			}
			sPCertificateStore.AddCertificate(this);
			sPCertificateStore.Update();
			m_alsoUpdateParent = false;
		}
	}

	public override void Delete()
	{
		base.Delete();
		if (null != m_privateCertificate)
		{
			m_privateCertificate.Delete();
		}
	}

	public override void Provision()
	{
		SPCertificateStore sPCertificateStore = base.Parent as SPCertificateStore;
		if (null == sPCertificateStore)
		{
			string strMessage = SPResource.GetString("InvalidArgumentShowValidArguments", "Parent", "SPCertificateStore");
			throw new SPException(strMessage);
		}
		int num;
		string text;
		switch (sPCertificateStore.StoreType)
		{
		case SPCertificateStore.eStoreType.LOCAL_MACHINE:
			num = 131072;
			text = sPCertificateStore.StoreName;
			break;
		case SPCertificateStore.eStoreType.SPECIFIC_SERVICE:
			num = 327680;
			text = sPCertificateStore.StoreService + "\\" + sPCertificateStore.StoreName;
			break;
		case SPCertificateStore.eStoreType.SPECIFIC_USER:
			num = 393216;
			text = sPCertificateStore.StoreUserSid + "\\" + sPCertificateStore.StoreName;
			break;
		default:
		{
			string strMessage2 = SPResource.GetString("InvalidArgumentShowValidArguments", "StoreType", "LOCAL_MACHINE, SPECIFIC_SERVICE, SPECIFIC_USER");
			throw new SPException(strMessage2);
		}
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new SPException(SPResource.GetString("ArgumentIsEmptyString"));
		}
		SecureString secureStringValue = m_privateCertificate.SecureStringValue;
		secureStringValue.MakeReadOnly();
		SecureString secureString = ((null == m_password) ? null : m_password.SecureStringValue);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.AddCertificateToStore(num, text, secureStringValue, secureString, m_keySecurity);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		try
		{
			string text2 = null;
			if (m_keySecurity != null)
			{
				text2 = m_keySecurity.GetSecurityDescriptorSddlForm(AccessControlSections.All);
			}
			administrationOperation.DoProvisionCertificateStore(num, text, SPSecureString.ToString(secureStringValue), (secureString == null) ? null : SPSecureString.ToString(secureString), text2);
		}
		catch (RemotingException ex)
		{
			throw new InvalidOperationException(SPResource.GetString("CannotContactAdminService", ex.Message));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1664183398u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Unable to add certificate {0} to store {1}. {2}", DisplayName, text, ex2.Message);
			throw;
		}
	}

	internal static SPCertificate GetCertificateByName(string name, SPFarm farm)
	{
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		SPFarmCertificateCollection sPFarmCertificateCollection = new SPFarmCertificateCollection(farm);
		foreach (SPCertificate item in sPFarmCertificateCollection)
		{
			if (SPUtility.StsCompareStrings(item.Name, name))
			{
				return item;
			}
		}
		return null;
	}

	internal static Collection<SPCertificate> GetCertificateByThumbprint(string thumbprint, SPFarm farm)
	{
		Collection<SPCertificate> collection = new Collection<SPCertificate>();
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		SPFarmCertificateCollection sPFarmCertificateCollection = new SPFarmCertificateCollection(farm);
		foreach (SPCertificate item in sPFarmCertificateCollection)
		{
			if (SPUtility.StsCompareStrings(item.Thumbprint, thumbprint))
			{
				collection.Add(item);
			}
		}
		return collection;
	}
}
