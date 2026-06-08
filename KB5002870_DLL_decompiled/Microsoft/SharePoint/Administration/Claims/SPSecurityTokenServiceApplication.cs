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

namespace Microsoft.SharePoint.Administration.Claims;

[BackupBehavior]
[Guid("6755FF56-EA9E-4a0b-A231-C963A5750226")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSecurityTokenServiceApplication : SPIisWebServiceApplication, IBackupRestore
{
	private enum CertificateType
	{
		Primary = 1,
		Queued
	}

	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	private sealed class BackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
	{
	}

	internal const string DefaultLocalObjectName = "SecurityTokenServiceApplication";

	internal const string SvcFileName = "securitytoken.svc";

	internal const string DefaultSigningCertificateSubjectName = "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US";

	internal const string DefaultSigningCertificateStoreName = "SharePoint";

	internal const string DefaultEncryptionCertificateSubjectName = "CN=SharePoint Security Token Service Encryption, OU=SharePoint, O=Microsoft, C=US";

	internal const string DefaultEncryptionCertificateStoreName = "SharePoint";

	internal const string LocalApplicationSecurityTokenServiceName = "microsoft.sharepoint";

	internal const string LocalApplicationSecurityTokenServicePid = "00000003-0000-0ff1-ce00-000000000000";

	internal const string LocalApplicationIdentityProviderName = "microsoft.sharepoint";

	internal const string ApplicationTokenNamespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice";

	internal const string PrimaryCertificateThumbprintPropertyName = "Certificate_SharePointSTSSigning_PrimaryCertThumbprint";

	internal const string SecondaryCertificateThumbprintPropertyName = "Certificate_SharePointSTSSigning_SecondaryCertThumbprint";

	internal const string CertificateStorePropertyName = "STSCertification_StoreName";

	private static readonly Guid appPoolCannotStartKillSwitch = new Guid("D349E97B-8444-4878-95B7-98A7586100F5");

	[Persisted]
	private SPSecurityTokenServiceCertificate m_SigningCertificate;

	[Persisted]
	private SPSecurityTokenServiceCertificate m_NextSigningCertificate;

	[Persisted]
	private SPSecurityTokenServiceCertificate m_EncryptionCertificate;

	private static Binding s_CachedStsBinding;

	private static object s_CachedStsBindingInitializationLock = new object();

	private static Binding s_CachedActAsStsBinding;

	private static object s_CachedActAsStsBindingInitializationLock = new object();

	private bool disableAdminOperations = true;

	protected override string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\SecurityToken");

	protected override string VirtualPath => "securitytoken.svc";

	public override Guid ApplicationClassId => new Guid("5B48C796-571F-45f5-B844-75E08CD22E1A");

	public override SPIisWebServiceApplicationPool ApplicationPool
	{
		get
		{
			return base.ApplicationPool;
		}
		set
		{
			if (disableAdminOperations)
			{
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationAppPool"));
			}
			base.ApplicationPool = value;
		}
	}

	public override Version ApplicationVersion => new Version("1.0.0.0");

	internal override string IisApplicationName => "SecurityTokenServiceApplication";

	public override string TypeName => SPResource.GetString("SecurityTokenServiceApplicationTypeName");

	protected override string DefaultEndpointName => "http";

	public override SPIisWebServiceEndpoint DefaultEndpoint
	{
		get
		{
			return base.DefaultEndpoint;
		}
		set
		{
			if (disableAdminOperations)
			{
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationDefaultEndPoint"));
			}
			base.DefaultEndpoint = value;
		}
	}

	public string SigningCertificateStoreName => m_SigningCertificate.CertificateStoreName;

	public string SigningCertificateThumbprint => m_SigningCertificate.CertificateThumbprint;

	public X509Certificate2 SigningCertificate => m_SigningCertificate.Certificate;

	public string NextSigningCertificateStoreName => m_NextSigningCertificate.CertificateStoreName;

	public string NextSigningCertificateThumbprint => m_NextSigningCertificate.CertificateThumbprint;

	public X509Certificate2 NextSignginCertificate
	{
		get
		{
			if (m_NextSigningCertificate.IsInitialized)
			{
				return m_NextSigningCertificate.Certificate;
			}
			return null;
		}
	}

	public string EncryptionCertificateStoreName => m_EncryptionCertificate.CertificateStoreName;

	public string EncryptionCertificateThumbprint => m_EncryptionCertificate.CertificateThumbprint;

	public X509Certificate2 EncryptionCertificate => m_EncryptionCertificate.Certificate;

	public override string DisplayName => TypeName;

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

	ulong IBackupRestore.DiskSizeRequired => 0uL;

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

	bool IBackupRestore.CanRenameOnRestore => false;

	internal static Binding Binding
	{
		get
		{
			if (s_CachedStsBinding == null)
			{
				lock (s_CachedStsBindingInitializationLock)
				{
					if (s_CachedStsBinding == null)
					{
						string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
						Configuration config = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
						string text = "SecurityTokenService";
						ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(config);
						string key = "contractType:Microsoft.IdentityModel.Protocols.WSTrust.WSTrustServiceContract;name:" + text;
						ChannelEndpointElement endpointElement = sectionGroup.Client.Endpoints[key];
						BindingCollectionElement bindingCollectionElement = sectionGroup.Bindings.BindingCollections.Find((BindingCollectionElement item) => item.BindingName == endpointElement.Binding);
						List<IBindingConfigurationElement> list = new List<IBindingConfigurationElement>(bindingCollectionElement.ConfiguredBindings);
						IBindingConfigurationElement bindingConfigurationElement = list.Find((IBindingConfigurationElement item) => item.Name == endpointElement.BindingConfiguration);
						ConstructorInfo constructor = bindingCollectionElement.BindingType.GetConstructor(new Type[0]);
						Binding binding = (Binding)constructor.Invoke(new object[0]);
						bindingConfigurationElement.ApplyConfiguration(binding);
						s_CachedStsBinding = binding;
					}
				}
			}
			return s_CachedStsBinding;
		}
	}

	internal static Binding ActAsBinding
	{
		get
		{
			if (s_CachedActAsStsBinding == null)
			{
				lock (s_CachedActAsStsBindingInitializationLock)
				{
					if (s_CachedActAsStsBinding == null)
					{
						string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
						Configuration config = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
						string text = "SecurityTokenService_ActAs";
						ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(config);
						string key = "contractType:Microsoft.IdentityModel.Protocols.WSTrust.WSTrustServiceContract;name:" + text;
						ChannelEndpointElement endpointElement = sectionGroup.Client.Endpoints[key];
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
						s_CachedActAsStsBinding = new CustomBinding(bindingElementCollection);
					}
				}
			}
			return s_CachedActAsStsBinding;
		}
	}

	internal static EndpointAddress EndpointAddress
	{
		get
		{
			SPIisWebServiceSettings settings = SPSecurityTokenService.Local.Settings;
			Uri uri = new Uri("http://localhost:" + settings.HttpPort + "/SecurityTokenServiceApplication/securitytoken.svc");
			return new EndpointAddress(uri);
		}
	}

	internal static EndpointAddress ActAsEndpointAddress
	{
		get
		{
			Uri uri = new Uri(EndpointAddress.Uri.OriginalString + "/actas");
			return new EndpointAddress(uri);
		}
	}

	internal static EndpointAddress ApplicationEndpointAddress
	{
		get
		{
			Uri uri = new Uri("net.pipe://localhost/SecurityTokenServiceApplication/appsts.svc");
			return new EndpointAddress(uri);
		}
	}

	internal static string RequestTypeIssue => "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Issue";

	internal static string RequestTypeRenew => "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Renew";

	internal static string KeyTypeBearer => "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Bearer";

	internal static SPSecurityTokenServiceApplication Local
	{
		get
		{
			SPSecurityTokenService local = SPSecurityTokenService.Local;
			SPSecurityTokenServiceApplication value = local.Applications.GetValue<SPSecurityTokenServiceApplication>("SecurityTokenServiceApplication");
			if (null == value)
			{
				throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceApplicationObject"));
			}
			return value;
		}
	}

	internal static SPSecurityTokenServiceApplication LocalOrThrow => Local;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPSecurityTokenServiceApplication()
	{
	}

	internal SPSecurityTokenServiceApplication(SPSecurityTokenService service, SPIisWebServiceApplicationPool applicationPool)
		: base("SecurityTokenServiceApplication", service, applicationPool)
	{
		m_SigningCertificate = new SPSecurityTokenServiceCertificate("SharePoint", "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US");
		m_NextSigningCertificate = new SPSecurityTokenServiceCertificate("SharePoint", "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US");
		m_EncryptionCertificate = new SPSecurityTokenServiceCertificate("SharePoint", "CN=SharePoint Security Token Service Encryption, OU=SharePoint, O=Microsoft, C=US");
		m_SigningCertificate.ManageCertificate = true;
		m_EncryptionCertificate.ManageCertificate = true;
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
	}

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
			ULS.SendTraceTag(7976145u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Current and queued certificates cannot be identical. Current certificate: '{0}'. Queued certificate: '{1}'.", signingCertificateThumbprint, queuedCertificateThumbprint);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ConfigureClaims_InvalidCertificate"));
		}
		ULS.SendTraceTag(7976146u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Overriding current and queued signing certificates . Current certificate: '{0}'. Queued certificate: '{1}'. Skip provision instances: '{2}'.", signingCertificateThumbprint, queuedCertificateThumbprint, skipProvisionInstances);
		m_SigningCertificate.SetCertificateReference(signingCertificateStoreName, signingCertificateThumbprint);
		m_NextSigningCertificate.SetCertificateReference(queuedCertificateStoreName, queuedCertificateThumbprint);
		Update();
		if (!skipProvisionInstances)
		{
			ProvisionInstances();
		}
		ULS.SendTraceTag(7976147u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished overriding current and queued signing certificates. Current certificate: '{0}'. Queued certificate: '{1}'.", m_SigningCertificate.CertificateThumbprint, m_NextSigningCertificate.CertificateThumbprint);
	}

	public void SetSigningCertificateReference(string storeName, string thumbprint)
	{
		SetSigningCertificateReference(storeName, thumbprint, skipProvisionInstances: false);
	}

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
		ULS.SendTraceTag(7976148u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Overriding current signing certificate. Thumbprint: '{0}'. Skip provision instances: '{1}'.", thumbprint, skipProvisionInstances);
		m_SigningCertificate.SetCertificateReference(storeName, thumbprint);
		Update();
		if (!skipProvisionInstances)
		{
			ProvisionInstances();
		}
		ULS.SendTraceTag(7976149u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished overriding current signing certificate. Thumbprint: '{0}'.", m_SigningCertificate.CertificateThumbprint);
	}

	public void ImportSigningCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (!certificate.HasPrivateKey)
		{
			throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired"));
		}
		ULS.SendTraceTag(7976150u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Importing current signing certificate. Thumbprint: '{0}'.", certificate.Thumbprint);
		m_SigningCertificate.ImportCertificate(this, certificate);
		Update();
		ProvisionInstances();
		ULS.SendTraceTag(7976151u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished importing current signing certificate. Thumbprint: '{0}'.", m_SigningCertificate.CertificateThumbprint);
	}

	public void QueueSigningCertificateReference(string storeName, string thumbprint)
	{
		QueueSigningCertificateReference(storeName, thumbprint, skipProvisionInstances: false);
	}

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
		if (m_NextSigningCertificate.Matches(storeName, thumbprint) || m_SigningCertificate.Matches(storeName, thumbprint))
		{
			ULS.SendTraceTag(1381268u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceApplication: Certificate already queued.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateAlreadyExists"));
		}
		ULS.SendTraceTag(7976152u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Overriding queued signing certificate. Thumbprint: '{0}'. SkipProvisionInstances: '{1}'.", thumbprint, skipProvisionInstances);
		m_NextSigningCertificate.SetCertificateReference(storeName, thumbprint);
		Update();
		if (!skipProvisionInstances)
		{
			ProvisionInstances();
		}
		ULS.SendTraceTag(7976153u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished overriding current queued certificate. Thumbprint: '{0}'.", m_NextSigningCertificate.CertificateThumbprint);
	}

	public void QueueSigningCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (!certificate.HasPrivateKey)
		{
			ULS.SendTraceTag(7976154u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Provided certificate needs to include the private key in order to be successfully imported.");
			throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired"));
		}
		ULS.SendTraceTag(7976155u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Importing queued signing certificate. Thumbprint: '{0}'.", certificate.Thumbprint);
		if (m_NextSigningCertificate.Matches(certificate) || m_SigningCertificate.Matches(certificate))
		{
			ULS.SendTraceTag(1381269u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Certificate being imported already exists.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateAlreadyExists"));
		}
		m_NextSigningCertificate.ImportCertificate(this, certificate);
		Update();
		ProvisionInstances();
		ULS.SendTraceTag(7976156u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceApplication: Finished importing queued signing certificate. Thumbprint: '{0}'.", m_NextSigningCertificate.CertificateThumbprint);
	}

	public void RevokeSigningCertificateReference(string storeName, string thumbprint)
	{
		RevokeSigningCertificateReference(storeName, thumbprint, skipProvisionInstances: false);
	}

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
		ULS.SendTraceTag(7976157u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Trying to revoke a signing certificate. Thumbprint: '{0}'. StoreName: '{1}'. SkipProvisionInstances: '{2}'.", thumbprint, storeName, skipProvisionInstances);
		bool flag = false;
		if (m_NextSigningCertificate.IsInitialized && m_NextSigningCertificate.Matches(storeName, thumbprint))
		{
			m_NextSigningCertificate.RevokeCertificate();
			flag = true;
		}
		else if (m_SigningCertificate.Matches(storeName, thumbprint))
		{
			if (!m_NextSigningCertificate.IsInitialized)
			{
				ULS.SendTraceTag(1381270u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Cannot revoke the last signing certificate.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CanNotRevokeLastCertificate"));
			}
			RollCurrentSigningCertificate();
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(7976158u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceApplication: Given certificate thumbprint/storename does not match with any of the current STS certificates. Skipping update.");
			return;
		}
		Update();
		if (!skipProvisionInstances)
		{
			ProvisionInstances();
		}
	}

	public void RevokeSigningCertificate(X509Certificate2 certificate)
	{
		RevokeSigningCertificate(certificate, skipProvisionInstances: false);
	}

	public void RevokeSigningCertificate(X509Certificate2 certificate, bool skipProvisionInstances)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		ULS.SendTraceTag(7976159u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Trying to revoke a signing certificate. Thumbprint: '{0}'. SkipProvisionInstances: '{1}'.", certificate.Thumbprint, skipProvisionInstances);
		bool flag = false;
		if (m_NextSigningCertificate.IsInitialized && m_NextSigningCertificate.Matches(certificate))
		{
			m_NextSigningCertificate.RevokeCertificate();
			flag = true;
		}
		else if (m_SigningCertificate.Matches(certificate))
		{
			if (!m_NextSigningCertificate.IsInitialized)
			{
				ULS.SendTraceTag(1381271u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Cannot revoke the last signing certificate.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CanNotRevokeLastCertificate"));
			}
			RollCurrentSigningCertificate();
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(7976160u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceApplication: Given certificate does not match with any of the current STS certificates. Skipping update.");
			return;
		}
		Update();
		if (!skipProvisionInstances)
		{
			ProvisionInstances();
		}
	}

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
		m_EncryptionCertificate.SetCertificateReference(storeName, thumbprint);
		Update();
		ProvisionInstances();
	}

	public void ImportEncryptionCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (!certificate.HasPrivateKey)
		{
			throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired"));
		}
		m_EncryptionCertificate.ImportCertificate(this, certificate);
		Update();
		ProvisionInstances();
	}

	private void RollCurrentSigningCertificate()
	{
		if (!m_NextSigningCertificate.IsInitialized)
		{
			ULS.SendTraceTag(7976161u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Cannot update the primary signing certificate without having a queued one available to roll.");
			return;
		}
		ULS.SendTraceTag(7976162u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Revoking the signing certificate. Replacing it with the queued certificate. Revoked Thumbprint: '{0}'. New thumbprint: '{1}'. ManageCertificate: '{2}'.", m_SigningCertificate.CertificateThumbprint, m_NextSigningCertificate.CertificateThumbprint, m_NextSigningCertificate.ManageCertificate);
		if (m_NextSigningCertificate.ManageCertificate)
		{
			m_SigningCertificate.ImportCertificate(this, m_NextSigningCertificate.Certificate);
		}
		else
		{
			m_SigningCertificate.SetCertificateReference(m_NextSigningCertificate.CertificateStoreName, m_NextSigningCertificate.CertificateThumbprint);
		}
		m_NextSigningCertificate.RevokeCertificate();
	}

	private SPIisWebServiceEndpoint InternalAddServiceEndpoint(string name, SPIisWebServiceBindingType bindingType, string relativeAddress)
	{
		return base.AddServiceEndpoint(name, bindingType, relativeAddress);
	}

	public override SPIisWebServiceEndpoint AddServiceEndpoint(string name, SPIisWebServiceBindingType bindingType, string relativeAddress)
	{
		if (disableAdminOperations)
		{
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationAddServiceEndpoint"));
		}
		return base.AddServiceEndpoint(name, bindingType, relativeAddress);
	}

	public override void SetAccessControl(SPIisWebServiceApplicationSecurity security)
	{
		if (disableAdminOperations)
		{
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationSetAccessControl"));
		}
		base.SetAccessControl(security);
	}

	public override void SetAdministrationAccessControl(SPCentralAdministrationSecurity security)
	{
		if (disableAdminOperations)
		{
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidOperationSetAdministrationAccessControl"));
		}
		base.SetAdministrationAccessControl(security);
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		bool flag = disableAdminOperations;
		try
		{
			disableAdminOperations = false;
			base.OnDependentProcessIdentityChanged();
		}
		finally
		{
			disableAdminOperations = flag;
		}
	}

	public override void Provision()
	{
		if (m_SigningCertificate.ManageCertificate)
		{
			m_SigningCertificate.Provision(this);
		}
		if (m_NextSigningCertificate.ManageCertificate)
		{
			m_NextSigningCertificate.Provision(this);
		}
		if (m_EncryptionCertificate.ManageCertificate)
		{
			m_EncryptionCertificate.Provision(this);
		}
		base.Provision();
		Status = SPObjectStatus.Online;
		Update();
	}

	protected override void ProvisionLocal(SPServiceInstance serviceInstance)
	{
		ULS.SendTraceTag(7976163u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Begin ProvisionLocal.");
		base.ProvisionLocal(serviceInstance);
		Thread.Sleep(120000);
		SPIisApplicationPool.Stop(ApplicationPool.IisObjectName);
		if (!SPKillSwitch.IsActivated(appPoolCannotStartKillSwitch, "09/06/2018", "SPPOP_AuthAppPoolCannotStartKillSwitch"))
		{
			Thread.Sleep(10000);
		}
		SPIisApplicationPool.Start(ApplicationPool.IisObjectName);
		if (m_SigningCertificate.ManageCertificate)
		{
			m_SigningCertificate.ProvisionLocal();
		}
		if (m_NextSigningCertificate.ManageCertificate)
		{
			m_NextSigningCertificate.ProvisionLocal();
		}
		if (m_EncryptionCertificate.ManageCertificate)
		{
			m_EncryptionCertificate.ProvisionLocal();
		}
		ULS.SendTraceTag(7976192u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: End ProvisionLocal");
	}

	protected override void UnprovisionLocal(SPServiceInstance serviceInstance)
	{
		ULS.SendTraceTag(8778436u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Begin UnprovisionLocal");
		if (m_SigningCertificate.IsInitialized)
		{
			ULS.SendTraceTag(8778437u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Unprovisioning current signing certificate.");
			m_SigningCertificate.UnprovisionCertificates();
		}
		if (m_NextSigningCertificate.IsInitialized)
		{
			ULS.SendTraceTag(8778438u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Unprovisioning queued signing certificate.");
			m_NextSigningCertificate.UnprovisionCertificates();
		}
		if (m_EncryptionCertificate.IsInitialized)
		{
			ULS.SendTraceTag(8778439u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: Unprovisioning encryption certificate.");
			m_EncryptionCertificate.UnprovisionCertificates();
		}
		base.UnprovisionLocal(serviceInstance);
		ULS.SendTraceTag(8778440u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceApplication: End UnprovisionLocal");
	}

	public override void Unprovision(bool deleteData)
	{
		throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted"));
	}

	public override void Delete()
	{
		throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted"));
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		return true;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPFarm local = SPFarm.Local;
		if (!(null == local))
		{
			SPBackupRestoreObject parent2 = parent.AddChild(this);
			SPSecurityTokenService local2 = SPSecurityTokenService.Local;
			SPClaimEncodingManager sPClaimEncodingManager = local.GetObject("ClaimEncodingManager", local2.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
			if (sPClaimEncodingManager != null)
			{
				((IBackupRestore)sPClaimEncodingManager)?.AddBackupObjects(parent2);
			}
			SPSecurityTokenServiceManager sPSecurityTokenServiceManager = local.GetObject("SecurityTokenServiceManager", local2.Id, typeof(SPSecurityTokenServiceManager)) as SPSecurityTokenServiceManager;
			if (sPSecurityTokenServiceManager != null)
			{
				((IBackupRestore)sPSecurityTokenServiceManager)?.AddBackupObjects(parent2);
			}
			SPClaimProviderManager sPClaimProviderManager = local.GetObject("ClaimProviderManager", local2.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
			if (sPClaimProviderManager != null)
			{
				((IBackupRestore)sPClaimProviderManager)?.AddBackupObjects(parent2);
			}
		}
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	internal static SPSecurityTokenServiceApplication EnsureDefaultApplication()
	{
		ULS.SendTraceTag(1651139641u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Provisioning the security token web service application");
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPSecurityTokenService local2 = SPSecurityTokenService.Local;
		SPSecurityTokenServiceManager sPSecurityTokenServiceManager = local.GetObject("SecurityTokenServiceManager", local2.Id, typeof(SPSecurityTokenServiceManager)) as SPSecurityTokenServiceManager;
		if (null == sPSecurityTokenServiceManager)
		{
			sPSecurityTokenServiceManager = new SPSecurityTokenServiceManager(local2);
			sPSecurityTokenServiceManager.Update();
			ULS.SendTraceTag(1667838322u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the security token service manager");
		}
		SPClaimEncodingManager sPClaimEncodingManager = local.GetObject("ClaimEncodingManager", local2.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
		if (null == sPClaimEncodingManager)
		{
			sPClaimEncodingManager = new SPClaimEncodingManager(local2);
			sPClaimEncodingManager.Update();
			ULS.SendTraceTag(1702326064u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the claim encoding manager");
		}
		SPClaimProviderManager sPClaimProviderManager = local.GetObject("ClaimProviderManager", local2.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
		if (null == sPClaimProviderManager)
		{
			sPClaimProviderManager = new SPClaimProviderManager(local2);
			sPClaimProviderManager.Update();
			ULS.SendTraceTag(1685075566u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the claim provider manager");
		}
		SPIdentityClaimMapperManager sPIdentityClaimMapperManager = local.GetObject(SPIdentityClaimMapperManager.ObjectName, local2.Id, typeof(SPIdentityClaimMapperManager)) as SPIdentityClaimMapperManager;
		if (null == sPIdentityClaimMapperManager)
		{
			sPIdentityClaimMapperManager = new SPIdentityClaimMapperManager(local2);
			sPIdentityClaimMapperManager.Update();
			ULS.SendTraceTag(1156304u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the identity claim mapper manager");
		}
		SPSecurityTokenServiceApplication sPSecurityTokenServiceApplication = local2.Applications.GetValue<SPSecurityTokenServiceApplication>("SecurityTokenServiceApplication");
		if (null == sPSecurityTokenServiceApplication)
		{
			SPIisWebServiceApplicationPool applicationPool = SPIisWebServiceApplicationPool.EnsureSecurityTokenServiceDefault();
			sPSecurityTokenServiceApplication = new SPSecurityTokenServiceApplication(local2, applicationPool);
			sPSecurityTokenServiceApplication.Update(ensure: true);
			sPSecurityTokenServiceApplication.InternalAddServiceEndpoint("http", SPIisWebServiceBindingType.Http, null);
			sPSecurityTokenServiceApplication.InternalAddServiceEndpoint("net.pipe", SPIisWebServiceBindingType.NetPipe, null);
			ULS.SendTraceTag(963129963u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Successfully provisioned the security token web service application");
		}
		else
		{
			ULS.SendTraceTag(963129964u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "The security token web service application is already provisioned");
		}
		return sPSecurityTokenServiceApplication;
	}

	internal static ChannelFactory<IApplicationSecurityTokenServiceContract> CreateApplicationStsChannelFactory()
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
		Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
		return new ConfigurationChannelFactory<IApplicationSecurityTokenServiceContract>("SecurityTokenService_Application", configuration, ApplicationEndpointAddress);
	}
}
