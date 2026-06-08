using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.ServiceModel.Security.Tokens;
using System.Threading;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B6C RID: 7020
	[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
	[Guid("6755FF56-EA9E-4a0b-A231-C963A5750226")]
	[SPSecurityTokenServiceApplication.BackupBehaviorAttribute]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSecurityTokenServiceApplication : SPIisWebServiceApplication, IBackupRestore
	{
		// Token: 0x06011739 RID: 71481 RVA: 0x006C914F File Offset: 0x006C734F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPSecurityTokenServiceApplication()
		{
		}

		// Token: 0x0601173A RID: 71482 RVA: 0x006C9160 File Offset: 0x006C7360
		internal SPSecurityTokenServiceApplication(SPSecurityTokenService service, SPIisWebServiceApplicationPool applicationPool)
			: base("SecurityTokenServiceApplication", service, applicationPool)
		{
			this.m_SigningCertificate = new SPSecurityTokenServiceCertificate("SharePoint", "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US");
			this.m_NextSigningCertificate = new SPSecurityTokenServiceCertificate("SharePoint", "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US");
			this.m_EncryptionCertificate = new SPSecurityTokenServiceCertificate("SharePoint", "CN=SharePoint Security Token Service Encryption, OU=SharePoint, O=Microsoft, C=US");
			this.m_SigningCertificate.ManageCertificate = true;
			this.m_EncryptionCertificate.ManageCertificate = true;
		}

		// Token: 0x0601173B RID: 71483 RVA: 0x006C91D8 File Offset: 0x006C73D8
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
		}

		// Token: 0x17005553 RID: 21843
		// (get) Token: 0x0601173C RID: 71484 RVA: 0x006C91E0 File Offset: 0x006C73E0
		protected override string InstallPath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("WebServices\\SecurityToken");
			}
		}

		// Token: 0x17005554 RID: 21844
		// (get) Token: 0x0601173D RID: 71485 RVA: 0x006C91EC File Offset: 0x006C73EC
		protected override string VirtualPath
		{
			get
			{
				return "securitytoken.svc";
			}
		}

		// Token: 0x17005555 RID: 21845
		// (get) Token: 0x0601173E RID: 71486 RVA: 0x006C91F3 File Offset: 0x006C73F3
		public override Guid ApplicationClassId
		{
			get
			{
				return new Guid("5B48C796-571F-45f5-B844-75E08CD22E1A");
			}
		}

		// Token: 0x17005556 RID: 21846
		// (get) Token: 0x0601173F RID: 71487 RVA: 0x006C91FF File Offset: 0x006C73FF
		// (set) Token: 0x06011740 RID: 71488 RVA: 0x006C9207 File Offset: 0x006C7407
		public override SPIisWebServiceApplicationPool ApplicationPool
		{
			get
			{
				return base.ApplicationPool;
			}
			set
			{
				if (this.disableAdminOperations)
				{
					throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationAppPool", new object[0]));
				}
				base.ApplicationPool = value;
			}
		}

		// Token: 0x17005557 RID: 21847
		// (get) Token: 0x06011741 RID: 71489 RVA: 0x006C922E File Offset: 0x006C742E
		public override Version ApplicationVersion
		{
			get
			{
				return new Version("1.0.0.0");
			}
		}

		// Token: 0x17005558 RID: 21848
		// (get) Token: 0x06011742 RID: 71490 RVA: 0x006C923A File Offset: 0x006C743A
		internal override string IisApplicationName
		{
			get
			{
				return "SecurityTokenServiceApplication";
			}
		}

		// Token: 0x17005559 RID: 21849
		// (get) Token: 0x06011743 RID: 71491 RVA: 0x006C9241 File Offset: 0x006C7441
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SecurityTokenServiceApplicationTypeName", new object[0]);
			}
		}

		// Token: 0x1700555A RID: 21850
		// (get) Token: 0x06011744 RID: 71492 RVA: 0x006C9253 File Offset: 0x006C7453
		protected override string DefaultEndpointName
		{
			get
			{
				return "http";
			}
		}

		// Token: 0x1700555B RID: 21851
		// (get) Token: 0x06011745 RID: 71493 RVA: 0x006C925A File Offset: 0x006C745A
		// (set) Token: 0x06011746 RID: 71494 RVA: 0x006C9262 File Offset: 0x006C7462
		public override SPIisWebServiceEndpoint DefaultEndpoint
		{
			get
			{
				return base.DefaultEndpoint;
			}
			set
			{
				if (this.disableAdminOperations)
				{
					throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationDefaultEndPoint", new object[0]));
				}
				base.DefaultEndpoint = value;
			}
		}

		// Token: 0x1700555C RID: 21852
		// (get) Token: 0x06011747 RID: 71495 RVA: 0x006C9289 File Offset: 0x006C7489
		public string SigningCertificateStoreName
		{
			get
			{
				return this.m_SigningCertificate.CertificateStoreName;
			}
		}

		// Token: 0x1700555D RID: 21853
		// (get) Token: 0x06011748 RID: 71496 RVA: 0x006C9296 File Offset: 0x006C7496
		public string SigningCertificateThumbprint
		{
			get
			{
				return this.m_SigningCertificate.CertificateThumbprint;
			}
		}

		// Token: 0x1700555E RID: 21854
		// (get) Token: 0x06011749 RID: 71497 RVA: 0x006C92A3 File Offset: 0x006C74A3
		public X509Certificate2 SigningCertificate
		{
			get
			{
				return this.m_SigningCertificate.Certificate;
			}
		}

		// Token: 0x1700555F RID: 21855
		// (get) Token: 0x0601174A RID: 71498 RVA: 0x006C92B0 File Offset: 0x006C74B0
		public string NextSigningCertificateStoreName
		{
			get
			{
				return this.m_NextSigningCertificate.CertificateStoreName;
			}
		}

		// Token: 0x17005560 RID: 21856
		// (get) Token: 0x0601174B RID: 71499 RVA: 0x006C92BD File Offset: 0x006C74BD
		public string NextSigningCertificateThumbprint
		{
			get
			{
				return this.m_NextSigningCertificate.CertificateThumbprint;
			}
		}

		// Token: 0x17005561 RID: 21857
		// (get) Token: 0x0601174C RID: 71500 RVA: 0x006C92CA File Offset: 0x006C74CA
		public X509Certificate2 NextSignginCertificate
		{
			get
			{
				if (this.m_NextSigningCertificate.IsInitialized)
				{
					return this.m_NextSigningCertificate.Certificate;
				}
				return null;
			}
		}

		// Token: 0x17005562 RID: 21858
		// (get) Token: 0x0601174D RID: 71501 RVA: 0x006C92E6 File Offset: 0x006C74E6
		public string EncryptionCertificateStoreName
		{
			get
			{
				return this.m_EncryptionCertificate.CertificateStoreName;
			}
		}

		// Token: 0x17005563 RID: 21859
		// (get) Token: 0x0601174E RID: 71502 RVA: 0x006C92F3 File Offset: 0x006C74F3
		public string EncryptionCertificateThumbprint
		{
			get
			{
				return this.m_EncryptionCertificate.CertificateThumbprint;
			}
		}

		// Token: 0x17005564 RID: 21860
		// (get) Token: 0x0601174F RID: 71503 RVA: 0x006C9300 File Offset: 0x006C7500
		public X509Certificate2 EncryptionCertificate
		{
			get
			{
				return this.m_EncryptionCertificate.Certificate;
			}
		}

		// Token: 0x06011750 RID: 71504 RVA: 0x006C9310 File Offset: 0x006C7510
		public void SetSigningAndQueuedCertificateReference(string signingCertificateThumbprint, string signingCertificateStoreName, string queuedCertificateThumbprint, string queuedCertificateStoreName, bool skipProvisionInstances)
		{
			if (string.IsNullOrEmpty(signingCertificateThumbprint))
			{
				throw new ArgumentNullException("signingCertificateThumbprint");
			}
			if (string.IsNullOrEmpty(signingCertificateStoreName))
			{
				throw new ArgumentNullException("signingCertificateStoreName");
			}
			if (string.IsNullOrEmpty(queuedCertificateThumbprint))
			{
				throw new ArgumentNullException("queuedCertificateThumbprint");
			}
			if (string.IsNullOrEmpty(queuedCertificateStoreName))
			{
				throw new ArgumentNullException("queuedCertificateStoreName");
			}
			if (string.Equals(signingCertificateThumbprint, queuedCertificateThumbprint, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(7976145U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Current and queued certificates cannot be identical. Current certificate: '{0}'. Queued certificate: '{1}'.", new object[] { signingCertificateThumbprint, queuedCertificateThumbprint });
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ConfigureClaims_InvalidCertificate", new object[0]));
			}
			ULS.SendTraceTag(7976146U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Overriding current and queued signing certificates . Current certificate: '{0}'. Queued certificate: '{1}'. Skip provision instances: '{2}'.", new object[] { signingCertificateThumbprint, queuedCertificateThumbprint, skipProvisionInstances });
			this.m_SigningCertificate.SetCertificateReference(signingCertificateStoreName, signingCertificateThumbprint);
			this.m_NextSigningCertificate.SetCertificateReference(queuedCertificateStoreName, queuedCertificateThumbprint);
			this.Update();
			if (!skipProvisionInstances)
			{
				this.ProvisionInstances();
			}
			ULS.SendTraceTag(7976147U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished overriding current and queued signing certificates. Current certificate: '{0}'. Queued certificate: '{1}'.", new object[]
			{
				this.m_SigningCertificate.CertificateThumbprint,
				this.m_NextSigningCertificate.CertificateThumbprint
			});
		}

		// Token: 0x06011751 RID: 71505 RVA: 0x006C944A File Offset: 0x006C764A
		public void SetSigningCertificateReference(string storeName, string thumbprint)
		{
			this.SetSigningCertificateReference(storeName, thumbprint, false);
		}

		// Token: 0x06011752 RID: 71506 RVA: 0x006C9458 File Offset: 0x006C7658
		public void SetSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
		{
			if (string.IsNullOrEmpty("storeName"))
			{
				throw new ArgumentNullException("storeName");
			}
			if (string.IsNullOrEmpty("thumbprint"))
			{
				throw new ArgumentNullException("thumbprint");
			}
			ULS.SendTraceTag(7976148U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Overriding current signing certificate. Thumbprint: '{0}'. Skip provision instances: '{1}'.", new object[] { thumbprint, skipProvisionInstances });
			this.m_SigningCertificate.SetCertificateReference(storeName, thumbprint);
			this.Update();
			if (!skipProvisionInstances)
			{
				this.ProvisionInstances();
			}
			ULS.SendTraceTag(7976149U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished overriding current signing certificate. Thumbprint: '{0}'.", new object[] { this.m_SigningCertificate.CertificateThumbprint });
		}

		// Token: 0x06011753 RID: 71507 RVA: 0x006C9508 File Offset: 0x006C7708
		public void ImportSigningCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (!certificate.HasPrivateKey)
			{
				throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired", new object[0]));
			}
			ULS.SendTraceTag(7976150U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Importing current signing certificate. Thumbprint: '{0}'.", new object[] { certificate.Thumbprint });
			this.m_SigningCertificate.ImportCertificate(this, certificate);
			this.Update();
			this.ProvisionInstances();
			ULS.SendTraceTag(7976151U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished importing current signing certificate. Thumbprint: '{0}'.", new object[] { this.m_SigningCertificate.CertificateThumbprint });
		}

		// Token: 0x06011754 RID: 71508 RVA: 0x006C95AD File Offset: 0x006C77AD
		public void QueueSigningCertificateReference(string storeName, string thumbprint)
		{
			this.QueueSigningCertificateReference(storeName, thumbprint, false);
		}

		// Token: 0x06011755 RID: 71509 RVA: 0x006C95B8 File Offset: 0x006C77B8
		public void QueueSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
		{
			if (string.IsNullOrEmpty("storeName"))
			{
				throw new ArgumentNullException("storeName");
			}
			if (string.IsNullOrEmpty("thumbprint"))
			{
				throw new ArgumentNullException("thumbprint");
			}
			if (this.m_NextSigningCertificate.Matches(storeName, thumbprint) || this.m_SigningCertificate.Matches(storeName, thumbprint))
			{
				ULS.SendTraceTag(1381268U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceApplication: Certificate already queued.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateAlreadyExists", new object[0]));
			}
			ULS.SendTraceTag(7976152U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Overriding queued signing certificate. Thumbprint: '{0}'. SkipProvisionInstances: '{1}'.", new object[] { thumbprint, skipProvisionInstances });
			this.m_NextSigningCertificate.SetCertificateReference(storeName, thumbprint);
			this.Update();
			if (!skipProvisionInstances)
			{
				this.ProvisionInstances();
			}
			ULS.SendTraceTag(7976153U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished overriding current queued certificate. Thumbprint: '{0}'.", new object[] { this.m_NextSigningCertificate.CertificateThumbprint });
		}

		// Token: 0x06011756 RID: 71510 RVA: 0x006C96B8 File Offset: 0x006C78B8
		public void QueueSigningCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (!certificate.HasPrivateKey)
			{
				ULS.SendTraceTag(7976154U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Provided certificate needs to include the private key in order to be successfully imported.");
				throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired", new object[0]));
			}
			ULS.SendTraceTag(7976155U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Importing queued signing certificate. Thumbprint: '{0}'.", new object[] { certificate.Thumbprint });
			if (this.m_NextSigningCertificate.Matches(certificate) || this.m_SigningCertificate.Matches(certificate))
			{
				ULS.SendTraceTag(1381269U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Certificate being imported already exists.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateAlreadyExists", new object[0]));
			}
			this.m_NextSigningCertificate.ImportCertificate(this, certificate);
			this.Update();
			this.ProvisionInstances();
			ULS.SendTraceTag(7976156U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished importing queued signing certificate. Thumbprint: '{0}'.", new object[] { this.m_NextSigningCertificate.CertificateThumbprint });
		}

		// Token: 0x06011757 RID: 71511 RVA: 0x006C97C0 File Offset: 0x006C79C0
		public void RevokeSigningCertificateReference(string storeName, string thumbprint)
		{
			this.RevokeSigningCertificateReference(storeName, thumbprint, false);
		}

		// Token: 0x06011758 RID: 71512 RVA: 0x006C97CC File Offset: 0x006C79CC
		public void RevokeSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
		{
			if (string.IsNullOrEmpty("storeName"))
			{
				throw new ArgumentNullException("storeName");
			}
			if (string.IsNullOrEmpty("thumbprint"))
			{
				throw new ArgumentNullException("thumbprint");
			}
			ULS.SendTraceTag(7976157U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Trying to revoke a signing certificate. Thumbprint: '{0}'. StoreName: '{1}'. SkipProvisionInstances: '{2}'.", new object[] { thumbprint, storeName, skipProvisionInstances });
			bool flag = false;
			if (this.m_NextSigningCertificate.IsInitialized && this.m_NextSigningCertificate.Matches(storeName, thumbprint))
			{
				this.m_NextSigningCertificate.RevokeCertificate();
				flag = true;
			}
			else if (this.m_SigningCertificate.Matches(storeName, thumbprint))
			{
				if (!this.m_NextSigningCertificate.IsInitialized)
				{
					ULS.SendTraceTag(1381270U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Cannot revoke the last signing certificate.");
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CanNotRevokeLastCertificate", new object[0]));
				}
				this.RollCurrentSigningCertificate();
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(7976158U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceApplication: Given certificate thumbprint/storename does not match with any of the current STS certificates. Skipping update.");
				return;
			}
			this.Update();
			if (!skipProvisionInstances)
			{
				this.ProvisionInstances();
			}
		}

		// Token: 0x06011759 RID: 71513 RVA: 0x006C98E1 File Offset: 0x006C7AE1
		public void RevokeSigningCertificate(X509Certificate2 certificate)
		{
			this.RevokeSigningCertificate(certificate, false);
		}

		// Token: 0x0601175A RID: 71514 RVA: 0x006C98EC File Offset: 0x006C7AEC
		public void RevokeSigningCertificate(X509Certificate2 certificate, bool skipProvisionInstances)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			ULS.SendTraceTag(7976159U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Trying to revoke a signing certificate. Thumbprint: '{0}'. SkipProvisionInstances: '{1}'.", new object[] { certificate.Thumbprint, skipProvisionInstances });
			bool flag = false;
			if (this.m_NextSigningCertificate.IsInitialized && this.m_NextSigningCertificate.Matches(certificate))
			{
				this.m_NextSigningCertificate.RevokeCertificate();
				flag = true;
			}
			else if (this.m_SigningCertificate.Matches(certificate))
			{
				if (!this.m_NextSigningCertificate.IsInitialized)
				{
					ULS.SendTraceTag(1381271U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Cannot revoke the last signing certificate.");
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CanNotRevokeLastCertificate", new object[0]));
				}
				this.RollCurrentSigningCertificate();
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(7976160U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceApplication: Given certificate does not match with any of the current STS certificates. Skipping update.");
				return;
			}
			this.Update();
			if (!skipProvisionInstances)
			{
				this.ProvisionInstances();
			}
		}

		// Token: 0x0601175B RID: 71515 RVA: 0x006C99E0 File Offset: 0x006C7BE0
		public void SetEncryptionCertificateReference(string storeName, string thumbprint)
		{
			if (string.IsNullOrEmpty("storeName"))
			{
				throw new ArgumentNullException("storeName");
			}
			if (string.IsNullOrEmpty("thumbprint"))
			{
				throw new ArgumentNullException("thumbprint");
			}
			this.m_EncryptionCertificate.SetCertificateReference(storeName, thumbprint);
			this.Update();
			this.ProvisionInstances();
		}

		// Token: 0x0601175C RID: 71516 RVA: 0x006C9A34 File Offset: 0x006C7C34
		public void ImportEncryptionCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (!certificate.HasPrivateKey)
			{
				throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired", new object[0]));
			}
			this.m_EncryptionCertificate.ImportCertificate(this, certificate);
			this.Update();
			this.ProvisionInstances();
		}

		// Token: 0x0601175D RID: 71517 RVA: 0x006C9A88 File Offset: 0x006C7C88
		private void RollCurrentSigningCertificate()
		{
			if (!this.m_NextSigningCertificate.IsInitialized)
			{
				ULS.SendTraceTag(7976161U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Cannot update the primary signing certificate without having a queued one available to roll.");
				return;
			}
			ULS.SendTraceTag(7976162U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Revoking the signing certificate. Replacing it with the queued certificate. Revoked Thumbprint: '{0}'. New thumbprint: '{1}'. ManageCertificate: '{2}'.", new object[]
			{
				this.m_SigningCertificate.CertificateThumbprint,
				this.m_NextSigningCertificate.CertificateThumbprint,
				this.m_NextSigningCertificate.ManageCertificate
			});
			if (this.m_NextSigningCertificate.ManageCertificate)
			{
				this.m_SigningCertificate.ImportCertificate(this, this.m_NextSigningCertificate.Certificate);
			}
			else
			{
				this.m_SigningCertificate.SetCertificateReference(this.m_NextSigningCertificate.CertificateStoreName, this.m_NextSigningCertificate.CertificateThumbprint);
			}
			this.m_NextSigningCertificate.RevokeCertificate();
		}

		// Token: 0x0601175E RID: 71518 RVA: 0x006C9B58 File Offset: 0x006C7D58
		private SPIisWebServiceEndpoint InternalAddServiceEndpoint(string name, SPIisWebServiceBindingType bindingType, string relativeAddress)
		{
			return base.AddServiceEndpoint(name, bindingType, relativeAddress);
		}

		// Token: 0x0601175F RID: 71519 RVA: 0x006C9B63 File Offset: 0x006C7D63
		public override SPIisWebServiceEndpoint AddServiceEndpoint(string name, SPIisWebServiceBindingType bindingType, string relativeAddress)
		{
			if (this.disableAdminOperations)
			{
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationAddServiceEndpoint", new object[0]));
			}
			return base.AddServiceEndpoint(name, bindingType, relativeAddress);
		}

		// Token: 0x06011760 RID: 71520 RVA: 0x006C9B8C File Offset: 0x006C7D8C
		public override void SetAccessControl(SPIisWebServiceApplicationSecurity security)
		{
			if (this.disableAdminOperations)
			{
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationSetAccessControl", new object[0]));
			}
			base.SetAccessControl(security);
		}

		// Token: 0x06011761 RID: 71521 RVA: 0x006C9BB3 File Offset: 0x006C7DB3
		public override void SetAdministrationAccessControl(SPCentralAdministrationSecurity security)
		{
			if (this.disableAdminOperations)
			{
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationSetAdministrationAccessControl", new object[0]));
			}
			base.SetAdministrationAccessControl(security);
		}

		// Token: 0x06011762 RID: 71522 RVA: 0x006C9BDC File Offset: 0x006C7DDC
		protected override void OnDependentProcessIdentityChanged()
		{
			bool flag = this.disableAdminOperations;
			try
			{
				this.disableAdminOperations = false;
				base.OnDependentProcessIdentityChanged();
			}
			finally
			{
				this.disableAdminOperations = flag;
			}
		}

		// Token: 0x06011763 RID: 71523 RVA: 0x006C9C18 File Offset: 0x006C7E18
		public override void Provision()
		{
			if (this.m_SigningCertificate.ManageCertificate)
			{
				this.m_SigningCertificate.Provision(this);
			}
			if (this.m_NextSigningCertificate.ManageCertificate)
			{
				this.m_NextSigningCertificate.Provision(this);
			}
			if (this.m_EncryptionCertificate.ManageCertificate)
			{
				this.m_EncryptionCertificate.Provision(this);
			}
			base.Provision();
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x06011764 RID: 71524 RVA: 0x006C9C84 File Offset: 0x006C7E84
		protected override void ProvisionLocal(SPServiceInstance serviceInstance)
		{
			ULS.SendTraceTag(7976163U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Begin ProvisionLocal.");
			base.ProvisionLocal(serviceInstance);
			Thread.Sleep(120000);
			SPIisApplicationPool.Stop(this.ApplicationPool.IisObjectName);
			if (!SPKillSwitch.IsActivated(SPSecurityTokenServiceApplication.appPoolCannotStartKillSwitch, "09/06/2018", "SPPOP_AuthAppPoolCannotStartKillSwitch"))
			{
				Thread.Sleep(10000);
			}
			SPIisApplicationPool.Start(this.ApplicationPool.IisObjectName, 0);
			if (this.m_SigningCertificate.ManageCertificate)
			{
				this.m_SigningCertificate.ProvisionLocal();
			}
			if (this.m_NextSigningCertificate.ManageCertificate)
			{
				this.m_NextSigningCertificate.ProvisionLocal();
			}
			if (this.m_EncryptionCertificate.ManageCertificate)
			{
				this.m_EncryptionCertificate.ProvisionLocal();
			}
			ULS.SendTraceTag(7976192U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: End ProvisionLocal");
		}

		// Token: 0x06011765 RID: 71525 RVA: 0x006C9D5C File Offset: 0x006C7F5C
		protected override void UnprovisionLocal(SPServiceInstance serviceInstance)
		{
			ULS.SendTraceTag(8778436U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Begin UnprovisionLocal");
			if (this.m_SigningCertificate.IsInitialized)
			{
				ULS.SendTraceTag(8778437U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Unprovisioning current signing certificate.");
				this.m_SigningCertificate.UnprovisionCertificates();
			}
			if (this.m_NextSigningCertificate.IsInitialized)
			{
				ULS.SendTraceTag(8778438U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Unprovisioning queued signing certificate.");
				this.m_NextSigningCertificate.UnprovisionCertificates();
			}
			if (this.m_EncryptionCertificate.IsInitialized)
			{
				ULS.SendTraceTag(8778439U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Unprovisioning encryption certificate.");
				this.m_EncryptionCertificate.UnprovisionCertificates();
			}
			base.UnprovisionLocal(serviceInstance);
			ULS.SendTraceTag(8778440U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: End UnprovisionLocal");
		}

		// Token: 0x17005565 RID: 21861
		// (get) Token: 0x06011766 RID: 71526 RVA: 0x006C9E26 File Offset: 0x006C8026
		public override string DisplayName
		{
			get
			{
				return this.TypeName;
			}
		}

		// Token: 0x06011767 RID: 71527 RVA: 0x006C9E2E File Offset: 0x006C802E
		public override void Unprovision(bool deleteData)
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted", new object[0]));
		}

		// Token: 0x06011768 RID: 71528 RVA: 0x006C9E45 File Offset: 0x006C8045
		public override void Delete()
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted", new object[0]));
		}

		// Token: 0x17005566 RID: 21862
		// (get) Token: 0x06011769 RID: 71529 RVA: 0x006C9E5C File Offset: 0x006C805C
		// (set) Token: 0x0601176A RID: 71530 RVA: 0x006C9E5F File Offset: 0x006C805F
		bool IBackupRestore.CanSelectForBackup
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17005567 RID: 21863
		// (get) Token: 0x0601176B RID: 71531 RVA: 0x006C9E61 File Offset: 0x006C8061
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17005568 RID: 21864
		// (get) Token: 0x0601176C RID: 71532 RVA: 0x006C9E65 File Offset: 0x006C8065
		// (set) Token: 0x0601176D RID: 71533 RVA: 0x006C9E68 File Offset: 0x006C8068
		bool IBackupRestore.CanSelectForRestore
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17005569 RID: 21865
		// (get) Token: 0x0601176E RID: 71534 RVA: 0x006C9E6A File Offset: 0x006C806A
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601176F RID: 71535 RVA: 0x006C9E6D File Offset: 0x006C806D
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06011770 RID: 71536 RVA: 0x006C9E70 File Offset: 0x006C8070
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x06011771 RID: 71537 RVA: 0x006C9E73 File Offset: 0x006C8073
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x06011772 RID: 71538 RVA: 0x006C9E76 File Offset: 0x006C8076
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x06011773 RID: 71539 RVA: 0x006C9E7C File Offset: 0x006C807C
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			SPSecurityTokenService local2 = SPSecurityTokenService.Local;
			SPClaimEncodingManager spclaimEncodingManager = local.GetObject("ClaimEncodingManager", local2.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
			if (spclaimEncodingManager != null)
			{
				IBackupRestore backupRestore = spclaimEncodingManager;
				if (backupRestore != null)
				{
					backupRestore.AddBackupObjects(spbackupRestoreObject);
				}
			}
			SPSecurityTokenServiceManager spsecurityTokenServiceManager = local.GetObject("SecurityTokenServiceManager", local2.Id, typeof(SPSecurityTokenServiceManager)) as SPSecurityTokenServiceManager;
			if (spsecurityTokenServiceManager != null)
			{
				IBackupRestore backupRestore2 = spsecurityTokenServiceManager;
				if (backupRestore2 != null)
				{
					backupRestore2.AddBackupObjects(spbackupRestoreObject);
				}
			}
			SPClaimProviderManager spclaimProviderManager = local.GetObject("ClaimProviderManager", local2.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
			if (spclaimProviderManager != null)
			{
				IBackupRestore backupRestore3 = spclaimProviderManager;
				if (backupRestore3 != null)
				{
					backupRestore3.AddBackupObjects(spbackupRestoreObject);
				}
			}
		}

		// Token: 0x06011774 RID: 71540 RVA: 0x006C9F58 File Offset: 0x006C8158
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06011775 RID: 71541 RVA: 0x006C9F5B File Offset: 0x006C815B
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06011776 RID: 71542 RVA: 0x006C9F5E File Offset: 0x006C815E
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06011777 RID: 71543 RVA: 0x006C9F64 File Offset: 0x006C8164
		internal static SPSecurityTokenServiceApplication EnsureDefaultApplication()
		{
			ULS.SendTraceTag(1651139641U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Provisioning the security token web service application");
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPSecurityTokenService local2 = SPSecurityTokenService.Local;
			SPSecurityTokenServiceManager spsecurityTokenServiceManager = local.GetObject("SecurityTokenServiceManager", local2.Id, typeof(SPSecurityTokenServiceManager)) as SPSecurityTokenServiceManager;
			if (null == spsecurityTokenServiceManager)
			{
				spsecurityTokenServiceManager = new SPSecurityTokenServiceManager(local2);
				spsecurityTokenServiceManager.Update();
				ULS.SendTraceTag(1667838322U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the security token service manager");
			}
			SPClaimEncodingManager spclaimEncodingManager = local.GetObject("ClaimEncodingManager", local2.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
			if (null == spclaimEncodingManager)
			{
				spclaimEncodingManager = new SPClaimEncodingManager(local2);
				spclaimEncodingManager.Update();
				ULS.SendTraceTag(1702326064U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the claim encoding manager");
			}
			SPClaimProviderManager spclaimProviderManager = local.GetObject("ClaimProviderManager", local2.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
			if (null == spclaimProviderManager)
			{
				spclaimProviderManager = new SPClaimProviderManager(local2);
				spclaimProviderManager.Update();
				ULS.SendTraceTag(1685075566U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the claim provider manager");
			}
			SPIdentityClaimMapperManager spidentityClaimMapperManager = local.GetObject(SPIdentityClaimMapperManager.ObjectName, local2.Id, typeof(SPIdentityClaimMapperManager)) as SPIdentityClaimMapperManager;
			if (null == spidentityClaimMapperManager)
			{
				spidentityClaimMapperManager = new SPIdentityClaimMapperManager(local2);
				spidentityClaimMapperManager.Update();
				ULS.SendTraceTag(1156304U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the identity claim mapper manager");
			}
			SPSecurityTokenServiceApplication spsecurityTokenServiceApplication = local2.Applications.GetValue<SPSecurityTokenServiceApplication>("SecurityTokenServiceApplication");
			if (null == spsecurityTokenServiceApplication)
			{
				SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.EnsureSecurityTokenServiceDefault();
				spsecurityTokenServiceApplication = new SPSecurityTokenServiceApplication(local2, spiisWebServiceApplicationPool);
				spsecurityTokenServiceApplication.Update(true);
				spsecurityTokenServiceApplication.InternalAddServiceEndpoint("http", SPIisWebServiceBindingType.Http, null);
				spsecurityTokenServiceApplication.InternalAddServiceEndpoint("net.pipe", SPIisWebServiceBindingType.NetPipe, null);
				ULS.SendTraceTag(963129963U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the security token web service application");
			}
			else
			{
				ULS.SendTraceTag(963129964U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "The security token web service application is already provisioned");
			}
			return spsecurityTokenServiceApplication;
		}

		// Token: 0x1700556A RID: 21866
		// (get) Token: 0x06011778 RID: 71544 RVA: 0x006CA1AC File Offset: 0x006C83AC
		internal static Binding Binding
		{
			get
			{
				if (SPSecurityTokenServiceApplication.s_CachedStsBinding == null)
				{
					lock (SPSecurityTokenServiceApplication.s_CachedStsBindingInitializationLock)
					{
						if (SPSecurityTokenServiceApplication.s_CachedStsBinding == null)
						{
							string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
							Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
							string text = "SecurityTokenService";
							ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(configuration);
							string text2 = "contractType:Microsoft.IdentityModel.Protocols.WSTrust.WSTrustServiceContract;name:" + text;
							ChannelEndpointElement endpointElement = sectionGroup.Client.Endpoints[text2];
							BindingCollectionElement bindingCollectionElement = sectionGroup.Bindings.BindingCollections.Find((BindingCollectionElement item) => item.BindingName == endpointElement.Binding);
							List<IBindingConfigurationElement> list = new List<IBindingConfigurationElement>(bindingCollectionElement.ConfiguredBindings);
							IBindingConfigurationElement bindingConfigurationElement = list.Find((IBindingConfigurationElement item) => item.Name == endpointElement.BindingConfiguration);
							ConstructorInfo constructor = bindingCollectionElement.BindingType.GetConstructor(new Type[0]);
							Binding binding = (Binding)constructor.Invoke(new object[0]);
							bindingConfigurationElement.ApplyConfiguration(binding);
							SPSecurityTokenServiceApplication.s_CachedStsBinding = binding;
						}
					}
				}
				return SPSecurityTokenServiceApplication.s_CachedStsBinding;
			}
		}

		// Token: 0x1700556B RID: 21867
		// (get) Token: 0x06011779 RID: 71545 RVA: 0x006CA304 File Offset: 0x006C8504
		internal static Binding ActAsBinding
		{
			get
			{
				if (SPSecurityTokenServiceApplication.s_CachedActAsStsBinding == null)
				{
					lock (SPSecurityTokenServiceApplication.s_CachedActAsStsBindingInitializationLock)
					{
						if (SPSecurityTokenServiceApplication.s_CachedActAsStsBinding == null)
						{
							string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
							Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
							string text = "SecurityTokenService_ActAs";
							ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(configuration);
							string text2 = "contractType:Microsoft.IdentityModel.Protocols.WSTrust.WSTrustServiceContract;name:" + text;
							ChannelEndpointElement endpointElement = sectionGroup.Client.Endpoints[text2];
							BindingCollectionElement bindingCollectionElement = sectionGroup.Bindings.BindingCollections.Find((BindingCollectionElement item) => item.BindingName == endpointElement.Binding);
							List<IBindingConfigurationElement> list = new List<IBindingConfigurationElement>(bindingCollectionElement.ConfiguredBindings);
							IBindingConfigurationElement bindingConfigurationElement = list.Find((IBindingConfigurationElement item) => item.Name == endpointElement.BindingConfiguration);
							ConstructorInfo constructor = bindingCollectionElement.BindingType.GetConstructor(new Type[0]);
							Binding binding = (Binding)constructor.Invoke(new object[0]);
							bindingConfigurationElement.ApplyConfiguration(binding);
							BindingElementCollection bindingElementCollection = binding.CreateBindingElements();
							SecurityBindingElement securityBindingElement = bindingElementCollection.Find<SecurityBindingElement>();
							securityBindingElement.EndpointSupportingTokenParameters.Endorsing.Clear();
							RsaSecurityTokenParameters rsaSecurityTokenParameters = new RsaSecurityTokenParameters();
							rsaSecurityTokenParameters.RequireDerivedKeys = false;
							rsaSecurityTokenParameters.InclusionMode = SecurityTokenInclusionMode.Never;
							securityBindingElement.EndpointSupportingTokenParameters.Endorsing.Add(rsaSecurityTokenParameters);
							SPSecurityTokenServiceApplication.s_CachedActAsStsBinding = new CustomBinding(bindingElementCollection);
						}
					}
				}
				return SPSecurityTokenServiceApplication.s_CachedActAsStsBinding;
			}
		}

		// Token: 0x0601177A RID: 71546 RVA: 0x006CA480 File Offset: 0x006C8680
		internal static ChannelFactory<IApplicationSecurityTokenServiceContract> CreateApplicationStsChannelFactory()
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
			Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
			return new ConfigurationChannelFactory<IApplicationSecurityTokenServiceContract>("SecurityTokenService_Application", configuration, SPSecurityTokenServiceApplication.ApplicationEndpointAddress);
		}

		// Token: 0x1700556C RID: 21868
		// (get) Token: 0x0601177B RID: 71547 RVA: 0x006CA4B4 File Offset: 0x006C86B4
		internal static EndpointAddress EndpointAddress
		{
			get
			{
				SPIisWebServiceSettings settings = SPSecurityTokenService.Local.Settings;
				Uri uri = new Uri("http://localhost:" + settings.HttpPort + "/SecurityTokenServiceApplication/securitytoken.svc");
				return new EndpointAddress(uri, new AddressHeader[0]);
			}
		}

		// Token: 0x1700556D RID: 21869
		// (get) Token: 0x0601177C RID: 71548 RVA: 0x006CA4FC File Offset: 0x006C86FC
		internal static EndpointAddress ActAsEndpointAddress
		{
			get
			{
				Uri uri = new Uri(SPSecurityTokenServiceApplication.EndpointAddress.Uri.OriginalString + "/actas");
				return new EndpointAddress(uri, new AddressHeader[0]);
			}
		}

		// Token: 0x1700556E RID: 21870
		// (get) Token: 0x0601177D RID: 71549 RVA: 0x006CA538 File Offset: 0x006C8738
		internal static EndpointAddress ApplicationEndpointAddress
		{
			get
			{
				Uri uri = new Uri("net.pipe://localhost/SecurityTokenServiceApplication/appsts.svc");
				return new EndpointAddress(uri, new AddressHeader[0]);
			}
		}

		// Token: 0x1700556F RID: 21871
		// (get) Token: 0x0601177E RID: 71550 RVA: 0x006CA560 File Offset: 0x006C8760
		internal static string RequestTypeIssue
		{
			get
			{
				return "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Issue";
			}
		}

		// Token: 0x17005570 RID: 21872
		// (get) Token: 0x0601177F RID: 71551 RVA: 0x006CA574 File Offset: 0x006C8774
		internal static string RequestTypeRenew
		{
			get
			{
				return "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Renew";
			}
		}

		// Token: 0x17005571 RID: 21873
		// (get) Token: 0x06011780 RID: 71552 RVA: 0x006CA588 File Offset: 0x006C8788
		internal static string KeyTypeBearer
		{
			get
			{
				return "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Bearer";
			}
		}

		// Token: 0x17005572 RID: 21874
		// (get) Token: 0x06011781 RID: 71553 RVA: 0x006CA59C File Offset: 0x006C879C
		internal static SPSecurityTokenServiceApplication Local
		{
			get
			{
				SPSecurityTokenService local = SPSecurityTokenService.Local;
				SPSecurityTokenServiceApplication value = local.Applications.GetValue<SPSecurityTokenServiceApplication>("SecurityTokenServiceApplication");
				if (null == value)
				{
					throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceApplicationObject", new object[0]));
				}
				return value;
			}
		}

		// Token: 0x17005573 RID: 21875
		// (get) Token: 0x06011782 RID: 71554 RVA: 0x006CA5E0 File Offset: 0x006C87E0
		internal static SPSecurityTokenServiceApplication LocalOrThrow
		{
			get
			{
				return SPSecurityTokenServiceApplication.Local;
			}
		}

		// Token: 0x0400B7AF RID: 47023
		internal const string DefaultLocalObjectName = "SecurityTokenServiceApplication";

		// Token: 0x0400B7B0 RID: 47024
		internal const string SvcFileName = "securitytoken.svc";

		// Token: 0x0400B7B1 RID: 47025
		internal const string DefaultSigningCertificateSubjectName = "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US";

		// Token: 0x0400B7B2 RID: 47026
		internal const string DefaultSigningCertificateStoreName = "SharePoint";

		// Token: 0x0400B7B3 RID: 47027
		internal const string DefaultEncryptionCertificateSubjectName = "CN=SharePoint Security Token Service Encryption, OU=SharePoint, O=Microsoft, C=US";

		// Token: 0x0400B7B4 RID: 47028
		internal const string DefaultEncryptionCertificateStoreName = "SharePoint";

		// Token: 0x0400B7B5 RID: 47029
		internal const string LocalApplicationSecurityTokenServiceName = "microsoft.sharepoint";

		// Token: 0x0400B7B6 RID: 47030
		internal const string LocalApplicationSecurityTokenServicePid = "00000003-0000-0ff1-ce00-000000000000";

		// Token: 0x0400B7B7 RID: 47031
		internal const string LocalApplicationIdentityProviderName = "microsoft.sharepoint";

		// Token: 0x0400B7B8 RID: 47032
		internal const string ApplicationTokenNamespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice";

		// Token: 0x0400B7B9 RID: 47033
		internal const string PrimaryCertificateThumbprintPropertyName = "Certificate_SharePointSTSSigning_PrimaryCertThumbprint";

		// Token: 0x0400B7BA RID: 47034
		internal const string SecondaryCertificateThumbprintPropertyName = "Certificate_SharePointSTSSigning_SecondaryCertThumbprint";

		// Token: 0x0400B7BB RID: 47035
		internal const string CertificateStorePropertyName = "STSCertification_StoreName";

		// Token: 0x0400B7BC RID: 47036
		private static readonly Guid appPoolCannotStartKillSwitch = new Guid("D349E97B-8444-4878-95B7-98A7586100F5");

		// Token: 0x0400B7BD RID: 47037
		[Persisted]
		private SPSecurityTokenServiceCertificate m_SigningCertificate;

		// Token: 0x0400B7BE RID: 47038
		[Persisted]
		private SPSecurityTokenServiceCertificate m_NextSigningCertificate;

		// Token: 0x0400B7BF RID: 47039
		[Persisted]
		private SPSecurityTokenServiceCertificate m_EncryptionCertificate;

		// Token: 0x0400B7C0 RID: 47040
		private static Binding s_CachedStsBinding;

		// Token: 0x0400B7C1 RID: 47041
		private static object s_CachedStsBindingInitializationLock = new object();

		// Token: 0x0400B7C2 RID: 47042
		private static Binding s_CachedActAsStsBinding;

		// Token: 0x0400B7C3 RID: 47043
		private static object s_CachedActAsStsBindingInitializationLock = new object();

		// Token: 0x0400B7C4 RID: 47044
		private bool disableAdminOperations = true;

		// Token: 0x02001B6D RID: 7021
		private enum CertificateType
		{
			// Token: 0x0400B7C6 RID: 47046
			Primary = 1,
			// Token: 0x0400B7C7 RID: 47047
			Queued
		}

		// Token: 0x02001B6E RID: 7022
		[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
		private sealed class BackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
		{
		}
	}
}
