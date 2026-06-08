using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("8102D511-0BEC-4B88-A729-A3C86F9A3BA5")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPCertificateStore : SPPersistedObject
{
	public enum eStoreType
	{
		LOCAL_MACHINE,
		SPECIFIC_SERVICE,
		SPECIFIC_USER
	}

	internal const int CERT_SYSTEM_STORE_CURRENT_USER = 65536;

	internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE = 131072;

	internal const int CERT_SYSTEM_STORE_CURRENT_SERVICE = 262144;

	internal const int CERT_SYSTEM_STORE_SERVICES = 327680;

	internal const int CERT_SYSTEM_STORE_USERS = 393216;

	internal const int CERT_SYSTEM_STORE_CURRENT_USER_GROUP_POLICY = 458752;

	internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE_GROUP_POLICY = 524288;

	internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE_ENTERPRISE = 589824;

	private const string nameLabel = "CertStoreName=";

	[Persisted]
	private string m_serviceName;

	[Persisted]
	private string m_userSid;

	[Persisted]
	private eStoreType m_storeType;

	[Persisted]
	private string m_storeName;

	[Persisted]
	private List<SPCertificate> m_Certificates = new List<SPCertificate>();

	public eStoreType StoreType => m_storeType;

	public string StoreUserSid => m_userSid;

	public string StoreService => m_serviceName;

	public string StoreName => m_storeName;

	public List<SPCertificate> Certificates
	{
		get
		{
			List<SPCertificate> list = new List<SPCertificate>();
			foreach (SPCertificate certificate in m_Certificates)
			{
				list.Add(certificate);
			}
			return list;
		}
	}

	public SPCertificateStore()
	{
	}

	public SPCertificateStore(string storeName, SPPersistedObject parent)
		: base("CertStoreName=" + storeName, parent)
	{
		m_storeType = eStoreType.LOCAL_MACHINE;
		m_storeName = storeName;
	}

	public SPCertificateStore(string storeName, string serviceName, SPPersistedObject parent)
		: base("CertStoreName=" + storeName + ",Service=" + serviceName, parent)
	{
		m_storeType = eStoreType.SPECIFIC_SERVICE;
		m_storeName = storeName;
		m_serviceName = serviceName;
	}

	public SPCertificateStore(string storeName, SecurityIdentifier userSid, SPPersistedObject parent)
		: base("CertStoreName=" + storeName + ",SID=" + userSid.Value, parent)
	{
		m_storeType = eStoreType.SPECIFIC_USER;
		m_storeName = storeName;
		m_userSid = userSid.Value;
	}

	internal void AddCertificate(SPCertificate cert)
	{
		if (cert == null)
		{
			throw new ArgumentNullException("cert");
		}
		foreach (SPCertificate certificate in m_Certificates)
		{
			if (!(certificate == null) && certificate.Id == cert.Id)
			{
				return;
			}
		}
		m_Certificates.Add(cert);
	}

	internal void RemoveCertificate(SPCertificate cert)
	{
		if (cert == null)
		{
			throw new ArgumentNullException("cert");
		}
		if (m_Certificates.Contains(cert))
		{
			m_Certificates.Remove(cert);
			cert.Delete();
		}
	}

	public void ClearCertificates()
	{
		foreach (SPCertificate certificate in m_Certificates)
		{
			if (!(certificate == null))
			{
				certificate.Delete();
			}
		}
		m_Certificates.Clear();
	}

	public void Deploy()
	{
		Provision();
		SPCertificateStoreDeploymentJobDefinition sPCertificateStoreDeploymentJobDefinition = new SPCertificateStoreDeploymentJobDefinition(this);
		sPCertificateStoreDeploymentJobDefinition.Update();
	}

	public override void Provision()
	{
		foreach (SPCertificate certificate in m_Certificates)
		{
			if (!(certificate == null))
			{
				certificate.Provision();
			}
		}
	}

	public override void Delete()
	{
		ClearCertificates();
		base.Delete();
	}

	public SPCertificate GetCertificateByThumbprint(string thumbprint)
	{
		foreach (SPCertificate certificate in Certificates)
		{
			if (!(certificate == null) && SPUtility.StsCompareStrings(certificate.Thumbprint, thumbprint))
			{
				return certificate;
			}
		}
		return null;
	}

	internal static SPCertificateStore GetCertificateStore(Guid id, SPFarm farm)
	{
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		return farm.GetObject(id) as SPCertificateStore;
	}

	internal static SPCertificateStore GetMachineCertificateStore(string name, SPFarm farm)
	{
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		SPFarmCertificateStoreCollection sPFarmCertificateStoreCollection = new SPFarmCertificateStoreCollection(farm);
		foreach (SPCertificateStore item in sPFarmCertificateStoreCollection)
		{
			if (item.StoreType == eStoreType.LOCAL_MACHINE && SPUtility.StsCompareStrings(item.StoreName, name))
			{
				return item;
			}
		}
		return null;
	}

	internal static SPCertificateStore EnsureMachineCertificateStore(string name, SPFarm farm)
	{
		SPCertificateStore machineCertificateStore = GetMachineCertificateStore(name, farm);
		if (null != machineCertificateStore)
		{
			return machineCertificateStore;
		}
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		return new SPCertificateStore(name, farm);
	}

	internal static SPCertificateStore GetServiceCertificateStore(string serviceName, string name, SPFarm farm)
	{
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		SPFarmCertificateStoreCollection sPFarmCertificateStoreCollection = new SPFarmCertificateStoreCollection(farm);
		foreach (SPCertificateStore item in sPFarmCertificateStoreCollection)
		{
			if (eStoreType.SPECIFIC_SERVICE == item.StoreType && SPUtility.StsCompareStrings(item.StoreService, serviceName) && SPUtility.StsCompareStrings(item.StoreName, name))
			{
				return item;
			}
		}
		return null;
	}

	internal static SPCertificateStore EnsureServiceCertificateStore(string serviceName, string name, SPFarm farm)
	{
		SPCertificateStore serviceCertificateStore = GetServiceCertificateStore(serviceName, name, farm);
		if (null != serviceCertificateStore)
		{
			return serviceCertificateStore;
		}
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		return new SPCertificateStore(name, serviceName, farm);
	}

	internal static SPCertificateStore GetUserCertificateStore(SecurityIdentifier sid, string name, SPFarm farm)
	{
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		SPFarmCertificateStoreCollection sPFarmCertificateStoreCollection = new SPFarmCertificateStoreCollection(farm);
		string value = sid.Value;
		foreach (SPCertificateStore item in sPFarmCertificateStoreCollection)
		{
			if (eStoreType.SPECIFIC_USER == item.StoreType && SPUtility.StsCompareStrings(item.StoreUserSid, value) && SPUtility.StsCompareStrings(item.StoreName, name))
			{
				return item;
			}
		}
		return null;
	}

	internal static SPCertificateStore EnsureUserCertificateStore(SecurityIdentifier sid, string name, SPFarm farm)
	{
		SPCertificateStore userCertificateStore = GetUserCertificateStore(sid, name, farm);
		if (null != userCertificateStore)
		{
			return userCertificateStore;
		}
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		return new SPCertificateStore(name, sid, farm);
	}
}
