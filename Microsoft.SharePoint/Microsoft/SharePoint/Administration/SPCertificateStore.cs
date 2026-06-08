using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000797 RID: 1943
	[Guid("8102D511-0BEC-4B88-A729-A3C86F9A3BA5")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPCertificateStore : SPPersistedObject
	{
		// Token: 0x06004B87 RID: 19335 RVA: 0x0024C932 File Offset: 0x0024AB32
		public SPCertificateStore()
		{
		}

		// Token: 0x06004B88 RID: 19336 RVA: 0x0024C945 File Offset: 0x0024AB45
		public SPCertificateStore(string storeName, SPPersistedObject parent)
			: base("CertStoreName=" + storeName, parent)
		{
			this.m_storeType = SPCertificateStore.eStoreType.LOCAL_MACHINE;
			this.m_storeName = storeName;
		}

		// Token: 0x06004B89 RID: 19337 RVA: 0x0024C972 File Offset: 0x0024AB72
		public SPCertificateStore(string storeName, string serviceName, SPPersistedObject parent)
			: base("CertStoreName=" + storeName + ",Service=" + serviceName, parent)
		{
			this.m_storeType = SPCertificateStore.eStoreType.SPECIFIC_SERVICE;
			this.m_storeName = storeName;
			this.m_serviceName = serviceName;
		}

		// Token: 0x06004B8A RID: 19338 RVA: 0x0024C9AC File Offset: 0x0024ABAC
		public SPCertificateStore(string storeName, SecurityIdentifier userSid, SPPersistedObject parent)
			: base("CertStoreName=" + storeName + ",SID=" + userSid.Value, parent)
		{
			this.m_storeType = SPCertificateStore.eStoreType.SPECIFIC_USER;
			this.m_storeName = storeName;
			this.m_userSid = userSid.Value;
		}

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x06004B8B RID: 19339 RVA: 0x0024C9FB File Offset: 0x0024ABFB
		public SPCertificateStore.eStoreType StoreType
		{
			get
			{
				return this.m_storeType;
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x06004B8C RID: 19340 RVA: 0x0024CA03 File Offset: 0x0024AC03
		public string StoreUserSid
		{
			get
			{
				return this.m_userSid;
			}
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x06004B8D RID: 19341 RVA: 0x0024CA0B File Offset: 0x0024AC0B
		public string StoreService
		{
			get
			{
				return this.m_serviceName;
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x06004B8E RID: 19342 RVA: 0x0024CA13 File Offset: 0x0024AC13
		public string StoreName
		{
			get
			{
				return this.m_storeName;
			}
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x06004B8F RID: 19343 RVA: 0x0024CA1C File Offset: 0x0024AC1C
		public List<SPCertificate> Certificates
		{
			get
			{
				List<SPCertificate> list = new List<SPCertificate>();
				foreach (SPCertificate spcertificate in this.m_Certificates)
				{
					list.Add(spcertificate);
				}
				return list;
			}
		}

		// Token: 0x06004B90 RID: 19344 RVA: 0x0024CA78 File Offset: 0x0024AC78
		internal void AddCertificate(SPCertificate cert)
		{
			if (cert == null)
			{
				throw new ArgumentNullException("cert");
			}
			foreach (SPCertificate spcertificate in this.m_Certificates)
			{
				if (!(spcertificate == null) && spcertificate.Id == cert.Id)
				{
					return;
				}
			}
			this.m_Certificates.Add(cert);
		}

		// Token: 0x06004B91 RID: 19345 RVA: 0x0024CB04 File Offset: 0x0024AD04
		internal void RemoveCertificate(SPCertificate cert)
		{
			if (cert == null)
			{
				throw new ArgumentNullException("cert");
			}
			if (this.m_Certificates.Contains(cert))
			{
				this.m_Certificates.Remove(cert);
				cert.Delete();
			}
		}

		// Token: 0x06004B92 RID: 19346 RVA: 0x0024CB3C File Offset: 0x0024AD3C
		public void ClearCertificates()
		{
			foreach (SPCertificate spcertificate in this.m_Certificates)
			{
				if (!(spcertificate == null))
				{
					spcertificate.Delete();
				}
			}
			this.m_Certificates.Clear();
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x0024CBA4 File Offset: 0x0024ADA4
		public void Deploy()
		{
			this.Provision();
			SPCertificateStoreDeploymentJobDefinition spcertificateStoreDeploymentJobDefinition = new SPCertificateStoreDeploymentJobDefinition(this);
			spcertificateStoreDeploymentJobDefinition.Update();
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x0024CBC4 File Offset: 0x0024ADC4
		public override void Provision()
		{
			foreach (SPCertificate spcertificate in this.m_Certificates)
			{
				if (!(spcertificate == null))
				{
					spcertificate.Provision();
				}
			}
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x0024CC20 File Offset: 0x0024AE20
		public override void Delete()
		{
			this.ClearCertificates();
			base.Delete();
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x0024CC30 File Offset: 0x0024AE30
		public SPCertificate GetCertificateByThumbprint(string thumbprint)
		{
			foreach (SPCertificate spcertificate in this.Certificates)
			{
				if (!(spcertificate == null) && SPUtility.StsCompareStrings(spcertificate.Thumbprint, thumbprint))
				{
					return spcertificate;
				}
			}
			return null;
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x0024CC9C File Offset: 0x0024AE9C
		internal static SPCertificateStore GetCertificateStore(Guid id, SPFarm farm)
		{
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			return farm.GetObject(id) as SPCertificateStore;
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x0024CCC8 File Offset: 0x0024AEC8
		internal static SPCertificateStore GetMachineCertificateStore(string name, SPFarm farm)
		{
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			SPFarmCertificateStoreCollection spfarmCertificateStoreCollection = new SPFarmCertificateStoreCollection(farm);
			foreach (SPCertificateStore spcertificateStore in spfarmCertificateStoreCollection)
			{
				if (spcertificateStore.StoreType == SPCertificateStore.eStoreType.LOCAL_MACHINE && SPUtility.StsCompareStrings(spcertificateStore.StoreName, name))
				{
					return spcertificateStore;
				}
			}
			return null;
		}

		// Token: 0x06004B99 RID: 19353 RVA: 0x0024CD40 File Offset: 0x0024AF40
		internal static SPCertificateStore EnsureMachineCertificateStore(string name, SPFarm farm)
		{
			SPCertificateStore machineCertificateStore = SPCertificateStore.GetMachineCertificateStore(name, farm);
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

		// Token: 0x06004B9A RID: 19354 RVA: 0x0024CD78 File Offset: 0x0024AF78
		internal static SPCertificateStore GetServiceCertificateStore(string serviceName, string name, SPFarm farm)
		{
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			SPFarmCertificateStoreCollection spfarmCertificateStoreCollection = new SPFarmCertificateStoreCollection(farm);
			foreach (SPCertificateStore spcertificateStore in spfarmCertificateStoreCollection)
			{
				if (SPCertificateStore.eStoreType.SPECIFIC_SERVICE == spcertificateStore.StoreType && SPUtility.StsCompareStrings(spcertificateStore.StoreService, serviceName) && SPUtility.StsCompareStrings(spcertificateStore.StoreName, name))
				{
					return spcertificateStore;
				}
			}
			return null;
		}

		// Token: 0x06004B9B RID: 19355 RVA: 0x0024CDFC File Offset: 0x0024AFFC
		internal static SPCertificateStore EnsureServiceCertificateStore(string serviceName, string name, SPFarm farm)
		{
			SPCertificateStore serviceCertificateStore = SPCertificateStore.GetServiceCertificateStore(serviceName, name, farm);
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

		// Token: 0x06004B9C RID: 19356 RVA: 0x0024CE38 File Offset: 0x0024B038
		internal static SPCertificateStore GetUserCertificateStore(SecurityIdentifier sid, string name, SPFarm farm)
		{
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			SPFarmCertificateStoreCollection spfarmCertificateStoreCollection = new SPFarmCertificateStoreCollection(farm);
			string value = sid.Value;
			foreach (SPCertificateStore spcertificateStore in spfarmCertificateStoreCollection)
			{
				if (SPCertificateStore.eStoreType.SPECIFIC_USER == spcertificateStore.StoreType && SPUtility.StsCompareStrings(spcertificateStore.StoreUserSid, value) && SPUtility.StsCompareStrings(spcertificateStore.StoreName, name))
				{
					return spcertificateStore;
				}
			}
			return null;
		}

		// Token: 0x06004B9D RID: 19357 RVA: 0x0024CEC8 File Offset: 0x0024B0C8
		internal static SPCertificateStore EnsureUserCertificateStore(SecurityIdentifier sid, string name, SPFarm farm)
		{
			SPCertificateStore userCertificateStore = SPCertificateStore.GetUserCertificateStore(sid, name, farm);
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

		// Token: 0x04002EAD RID: 11949
		internal const int CERT_SYSTEM_STORE_CURRENT_USER = 65536;

		// Token: 0x04002EAE RID: 11950
		internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE = 131072;

		// Token: 0x04002EAF RID: 11951
		internal const int CERT_SYSTEM_STORE_CURRENT_SERVICE = 262144;

		// Token: 0x04002EB0 RID: 11952
		internal const int CERT_SYSTEM_STORE_SERVICES = 327680;

		// Token: 0x04002EB1 RID: 11953
		internal const int CERT_SYSTEM_STORE_USERS = 393216;

		// Token: 0x04002EB2 RID: 11954
		internal const int CERT_SYSTEM_STORE_CURRENT_USER_GROUP_POLICY = 458752;

		// Token: 0x04002EB3 RID: 11955
		internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE_GROUP_POLICY = 524288;

		// Token: 0x04002EB4 RID: 11956
		internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE_ENTERPRISE = 589824;

		// Token: 0x04002EB5 RID: 11957
		private const string nameLabel = "CertStoreName=";

		// Token: 0x04002EB6 RID: 11958
		[Persisted]
		private string m_serviceName;

		// Token: 0x04002EB7 RID: 11959
		[Persisted]
		private string m_userSid;

		// Token: 0x04002EB8 RID: 11960
		[Persisted]
		private SPCertificateStore.eStoreType m_storeType;

		// Token: 0x04002EB9 RID: 11961
		[Persisted]
		private string m_storeName;

		// Token: 0x04002EBA RID: 11962
		[Persisted]
		private List<SPCertificate> m_Certificates = new List<SPCertificate>();

		// Token: 0x02000798 RID: 1944
		public enum eStoreType
		{
			// Token: 0x04002EBC RID: 11964
			LOCAL_MACHINE,
			// Token: 0x04002EBD RID: 11965
			SPECIFIC_SERVICE,
			// Token: 0x04002EBE RID: 11966
			SPECIFIC_USER
		}
	}
}
