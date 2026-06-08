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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000791 RID: 1937
	[Guid("5D36EF19-16EA-41C3-8309-3260DAD290F7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPCertificate : SPPersistedObject
	{
		// Token: 0x06004B58 RID: 19288 RVA: 0x0024B75B File Offset: 0x0024995B
		public SPCertificate()
		{
		}

		// Token: 0x06004B59 RID: 19289 RVA: 0x0024B76E File Offset: 0x0024996E
		internal SPCertificate(string name, SPCertificateStore parent)
			: base(name, parent)
		{
		}

		// Token: 0x06004B5A RID: 19290 RVA: 0x0024B783 File Offset: 0x00249983
		public SPCertificate(string name, SPCertificateStore parent, X509Certificate2 Certificate)
			: this(name, parent, Certificate, null)
		{
		}

		// Token: 0x06004B5B RID: 19291 RVA: 0x0024B78F File Offset: 0x0024998F
		public SPCertificate(string name, SPCertificateStore parent, X509Certificate2 Certificate, SecureString password)
			: this(name, parent, Certificate, password, null)
		{
		}

		// Token: 0x06004B5C RID: 19292 RVA: 0x0024B79D File Offset: 0x0024999D
		public SPCertificate(string name, SPCertificateStore parent, X509Certificate2 Certificate, SecureString password, CryptoKeySecurity keySecurity)
			: this(name, parent)
		{
			this.Import(Certificate, password);
			parent.AddCertificate(this);
			this.m_alsoUpdateParent = true;
			this.m_keySecurity = keySecurity;
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06004B5D RID: 19293 RVA: 0x0024B7C7 File Offset: 0x002499C7
		public string Thumbprint
		{
			get
			{
				return this.m_thumbprint;
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x06004B5E RID: 19294 RVA: 0x0024B7CF File Offset: 0x002499CF
		public bool HasPrivateKey
		{
			get
			{
				return this.m_hasPrivateKey;
			}
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06004B5F RID: 19295 RVA: 0x0024B7D7 File Offset: 0x002499D7
		public DateTime NotValidAfter
		{
			get
			{
				return this.m_notValidAfter;
			}
		}

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06004B60 RID: 19296 RVA: 0x0024B7DF File Offset: 0x002499DF
		internal SPEncryptedString PrivateCertificate
		{
			get
			{
				return this.m_privateCertificate;
			}
		}

		// Token: 0x06004B61 RID: 19297 RVA: 0x0024B7E7 File Offset: 0x002499E7
		public void SetPassword(SecureString password)
		{
			if (null == this.m_password)
			{
				this.m_password = new SPEncryptedString(null, this);
			}
			this.m_passwordToUpdate = password;
		}

		// Token: 0x06004B62 RID: 19298 RVA: 0x0024B80B File Offset: 0x00249A0B
		internal bool Import(X509Certificate2 importedCertificate, SecureString password)
		{
			return this.Import(importedCertificate, password, null);
		}

		// Token: 0x06004B63 RID: 19299 RVA: 0x0024B818 File Offset: 0x00249A18
		internal bool Import(X509Certificate2 importedCertificate, SecureString password, CryptoKeySecurity keySecurity)
		{
			this.m_thumbprint = importedCertificate.Thumbprint;
			this.m_hasPrivateKey = importedCertificate.HasPrivateKey;
			this.m_notValidAfter = importedCertificate.NotAfter;
			X509ContentType x509ContentType = X509ContentType.Pfx;
			byte[] array;
			if (password == null)
			{
				array = importedCertificate.Export(x509ContentType);
			}
			else
			{
				this.SetPassword(password);
				array = importedCertificate.Export(x509ContentType, password);
			}
			this.m_privateCertificateToUpdate = SPSecureString.FromString(Convert.ToBase64String(array));
			this.m_privateCertificateToUpdate.MakeReadOnly();
			this.m_keySecurity = keySecurity;
			this.m_privateCertificate = new SPEncryptedString(null, this);
			return true;
		}

		// Token: 0x06004B64 RID: 19300 RVA: 0x0024B89C File Offset: 0x00249A9C
		public override void Update()
		{
			if (this.m_passwordToUpdate != null)
			{
				this.m_password.UpdateSecureStringValue(this.m_passwordToUpdate);
				this.m_passwordToUpdate = null;
			}
			if (this.m_privateCertificateToUpdate != null)
			{
				this.m_privateCertificate.UpdateSecureStringValue(this.m_privateCertificateToUpdate);
				this.m_privateCertificateToUpdate = null;
			}
			base.Update();
			if (this.m_alsoUpdateParent)
			{
				SPCertificateStore spcertificateStore = base.Parent as SPCertificateStore;
				if (null == spcertificateStore)
				{
					string @string = SPResource.GetString("InvalidArgumentShowValidArguments", new object[] { "Parent", "SPCertificateStore" });
					throw new SPException(@string);
				}
				spcertificateStore.AddCertificate(this);
				spcertificateStore.Update();
				this.m_alsoUpdateParent = false;
			}
		}

		// Token: 0x06004B65 RID: 19301 RVA: 0x0024B94A File Offset: 0x00249B4A
		public override void Delete()
		{
			base.Delete();
			if (null != this.m_privateCertificate)
			{
				this.m_privateCertificate.Delete();
			}
		}

		// Token: 0x06004B66 RID: 19302 RVA: 0x0024B96C File Offset: 0x00249B6C
		public override void Provision()
		{
			SPCertificateStore spcertificateStore = base.Parent as SPCertificateStore;
			if (null == spcertificateStore)
			{
				string @string = SPResource.GetString("InvalidArgumentShowValidArguments", new object[] { "Parent", "SPCertificateStore" });
				throw new SPException(@string);
			}
			int num;
			string text;
			switch (spcertificateStore.StoreType)
			{
			case SPCertificateStore.eStoreType.LOCAL_MACHINE:
				num = 131072;
				text = spcertificateStore.StoreName;
				break;
			case SPCertificateStore.eStoreType.SPECIFIC_SERVICE:
				num = 327680;
				text = spcertificateStore.StoreService + "\\" + spcertificateStore.StoreName;
				break;
			case SPCertificateStore.eStoreType.SPECIFIC_USER:
				num = 393216;
				text = spcertificateStore.StoreUserSid + "\\" + spcertificateStore.StoreName;
				break;
			default:
			{
				string string2 = SPResource.GetString("InvalidArgumentShowValidArguments", new object[] { "StoreType", "LOCAL_MACHINE, SPECIFIC_SERVICE, SPECIFIC_USER" });
				throw new SPException(string2);
			}
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("ArgumentIsEmptyString", new object[0]));
			}
			SecureString secureStringValue = this.m_privateCertificate.SecureStringValue;
			secureStringValue.MakeReadOnly();
			SecureString secureString = ((null == this.m_password) ? null : this.m_password.SecureStringValue);
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.AddCertificateToStore(num, text, secureStringValue, secureString, this.m_keySecurity);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				string text2 = null;
				if (this.m_keySecurity != null)
				{
					text2 = this.m_keySecurity.GetSecurityDescriptorSddlForm(AccessControlSections.All);
				}
				administrationOperation.DoProvisionCertificateStore(num, text, SPSecureString.ToString(secureStringValue), (secureString == null) ? null : SPSecureString.ToString(secureString), text2);
			}
			catch (RemotingException ex)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotContactAdminService", new object[] { ex.Message }));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1664183398U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Unable to add certificate {0} to store {1}. {2}", new object[] { this.DisplayName, text, ex2.Message });
				throw;
			}
		}

		// Token: 0x06004B67 RID: 19303 RVA: 0x0024BB84 File Offset: 0x00249D84
		internal static SPCertificate GetCertificateByName(string name, SPFarm farm)
		{
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			SPFarmCertificateCollection spfarmCertificateCollection = new SPFarmCertificateCollection(farm);
			foreach (SPCertificate spcertificate in spfarmCertificateCollection)
			{
				if (SPUtility.StsCompareStrings(spcertificate.Name, name))
				{
					return spcertificate;
				}
			}
			return null;
		}

		// Token: 0x06004B68 RID: 19304 RVA: 0x0024BBF4 File Offset: 0x00249DF4
		internal static Collection<SPCertificate> GetCertificateByThumbprint(string thumbprint, SPFarm farm)
		{
			Collection<SPCertificate> collection = new Collection<SPCertificate>();
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			SPFarmCertificateCollection spfarmCertificateCollection = new SPFarmCertificateCollection(farm);
			foreach (SPCertificate spcertificate in spfarmCertificateCollection)
			{
				if (SPUtility.StsCompareStrings(spcertificate.Thumbprint, thumbprint))
				{
					collection.Add(spcertificate);
				}
			}
			return collection;
		}

		// Token: 0x04002E9D RID: 11933
		[Persisted]
		private string m_thumbprint;

		// Token: 0x04002E9E RID: 11934
		[Persisted]
		private bool m_hasPrivateKey;

		// Token: 0x04002E9F RID: 11935
		[Persisted]
		private DateTime m_notValidAfter = DateTime.Now;

		// Token: 0x04002EA0 RID: 11936
		[Persisted]
		private SPEncryptedString m_privateCertificate;

		// Token: 0x04002EA1 RID: 11937
		[Persisted]
		private SPEncryptedString m_password;

		// Token: 0x04002EA2 RID: 11938
		private SecureString m_privateCertificateToUpdate;

		// Token: 0x04002EA3 RID: 11939
		private SecureString m_passwordToUpdate;

		// Token: 0x04002EA4 RID: 11940
		private bool m_alsoUpdateParent;

		// Token: 0x04002EA5 RID: 11941
		private CryptoKeySecurity m_keySecurity;
	}
}
