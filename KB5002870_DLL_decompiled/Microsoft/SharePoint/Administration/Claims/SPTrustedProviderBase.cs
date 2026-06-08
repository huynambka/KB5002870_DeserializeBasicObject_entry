using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("5F98BA6B-DCB3-4117-A98B-279D9E294903")]
[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTrustedProviderBase : SPPersistedObject, IAccessProvider
{
	[Persisted]
	private byte[] m_SigningCertificateRawData;

	[Persisted]
	private byte[][] m_AdditionalCertificatesRawData;

	[Persisted]
	private string[] m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData;

	[Persisted]
	private string m_Description;

	[Persisted]
	private Uri m_MetadataEndPoint;

	[Persisted]
	private string m_RegisteredIssuerName;

	[Persisted]
	private bool m_SkipIssuerIntegirtyValidationOnUpdate;

	[Persisted]
	private Uri m_AuthorizationEndPoint;

	[Persisted]
	private Uri m_EndSessionEndPoint;

	[Persisted]
	private Uri m_TokenEndPoint;

	private X509Certificate2 m_SigningCertificate;

	private X509Certificate2Collection m_AdditionalSigningCertificates;

	private List<string> m_AutomaticallyRegisteredTrustedRootAuthorities;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			if (m_Description != value)
			{
				m_Description = value;
				Details["Description"] = value;
			}
		}
	}

	public X509Certificate2 SigningCertificate
	{
		get
		{
			return GetSigningCertificate();
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value != m_SigningCertificate)
			{
				SetSigningCertificate(value);
				Details["Issuer"] = value.Issuer;
				Details["Thumbprint"] = value.Thumbprint;
			}
		}
	}

	public SPX509Certificate2ReadOnlyCollection AdditionalSigningCertificates => GetAdditionalSigningCertificates();

	public Uri MetadataEndPoint
	{
		get
		{
			return m_MetadataEndPoint;
		}
		set
		{
			ValidateMetadataEndPoint(value);
			if (value != m_MetadataEndPoint)
			{
				m_MetadataEndPoint = value;
				UpdateFromMetadataFeed(isFirstTime: true);
				Details["MetadataEndPoint"] = Convert.ToString(value);
			}
		}
	}

	public virtual string RegisteredIssuerName
	{
		get
		{
			return m_RegisteredIssuerName;
		}
		internal set
		{
			if (m_RegisteredIssuerName != value)
			{
				m_RegisteredIssuerName = value;
				Details["RegisteredIssuerName"] = value;
			}
		}
	}

	public bool IsAutomaticallyUpdated => null != m_MetadataEndPoint;

	internal bool SkipIssuerIntegrityValidationOnUpdate
	{
		get
		{
			return m_SkipIssuerIntegirtyValidationOnUpdate;
		}
		set
		{
			m_SkipIssuerIntegirtyValidationOnUpdate = value;
		}
	}

	private Dictionary<string, string> Details => m_Details.Value;

	protected Uri AuthorizationEndPoint => m_AuthorizationEndPoint;

	protected Uri EndSessionEndPoint => m_EndSessionEndPoint;

	protected Uri TokenEndPoint => m_TokenEndPoint;

	private List<string> AutomaticallyRegisteredTrustedRootAuthorities
	{
		get
		{
			if (m_AutomaticallyRegisteredTrustedRootAuthorities == null)
			{
				m_AutomaticallyRegisteredTrustedRootAuthorities = new List<string>();
			}
			return m_AutomaticallyRegisteredTrustedRootAuthorities;
		}
		set
		{
			m_AutomaticallyRegisteredTrustedRootAuthorities = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedProviderBase()
	{
	}

	public SPTrustedProviderBase(SPPersistedObject parent, string name, string description)
		: this(parent, name, description, isLocalIssuer: false)
	{
	}

	protected internal SPTrustedProviderBase(SPPersistedObject parent, string name, string description, bool isLocalIssuer)
		: base(name, parent)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (!SPOriginalIssuers.IsValidIssuerIdentifier(name))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "name");
		}
		if (!isLocalIssuer && name.Equals("SharePoint"))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "name");
		}
		Description = description;
		m_IsUpdate = false;
	}

	public SPTrustedProviderBase(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
		: this(parent, name, description, certificate, null, null)
	{
	}

	public SPTrustedProviderBase(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
		: this(parent, name, description, null, metadataEndPoint, null)
	{
	}

	internal SPTrustedProviderBase(SPPersistedObject parent, string name, string description, Uri metadataEndPoint, SPSecurityTokenServiceMetadataDocument metadataDocument)
		: this(parent, name, description, null, metadataEndPoint, metadataDocument)
	{
	}

	private SPTrustedProviderBase(SPPersistedObject parent, string name, string description, X509Certificate2 certificate, Uri metadataEndPoint, SPSecurityTokenServiceMetadataDocument metadataDocument)
		: base(name, parent)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (certificate == null && null == metadataEndPoint)
		{
			ULS.SendTraceTag(1381274u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Neither Certificate nor metadataEndPoint were supplied.");
			throw new ArgumentException(null, "certificate");
		}
		if (certificate != null && null != metadataEndPoint)
		{
			ULS.SendTraceTag(1381275u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Both Certificate and metadataEndPoint were supplied.");
			throw new ArgumentException(null, "certificate");
		}
		if (null == metadataEndPoint && metadataDocument != null)
		{
			ULS.SendTraceTag(1381276u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: No metadata endpoint supplied but a document is supplied.");
			throw new ArgumentException(null, "metadataDocument");
		}
		if (!SPOriginalIssuers.IsValidIssuerIdentifier(name))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "name");
		}
		if (name.Equals("SharePoint"))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "name");
		}
		if (certificate != null)
		{
			ValidatePublicCertificate(certificate);
			m_SigningCertificateRawData = certificate.RawData;
			m_SigningCertificate = certificate;
			Details["Issuer"] = certificate.Issuer;
			Details["Thumbprint"] = certificate.Thumbprint;
		}
		else
		{
			if (!(null != metadataEndPoint))
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateOrMetadataEndPointMustBeSet"));
			}
			ValidateMetadataEndPoint(metadataEndPoint);
			m_MetadataEndPoint = metadataEndPoint;
			Details["MetadataEndPoint"] = Convert.ToString(metadataEndPoint);
			UpdateFromMetadataFeed(isFirstTime: true);
		}
		Description = description;
		m_IsUpdate = false;
	}

	private void ValidateMetadataEndPoint(Uri metadataEndPoint)
	{
		if (null == metadataEndPoint)
		{
			throw new ArgumentNullException("metadataEndPoint");
		}
		if (!metadataEndPoint.IsAbsoluteUri)
		{
			throw new ArgumentException(null, "metadataEndPoint");
		}
	}

	private static void ValidatePublicCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (certificate.HasPrivateKey)
		{
			throw new ArgumentException(SPResource.GetString("Cert_CertificatePrivateKeyNotAllowed"));
		}
	}

	private static bool TryValidatePublicCertificate(X509Certificate2 certificate)
	{
		try
		{
			ValidatePublicCertificate(certificate);
			return true;
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
		{
			if (m_SigningCertificateRawData != null)
			{
				m_SigningCertificate = new X509Certificate2(m_SigningCertificateRawData);
			}
		}
		else
		{
			m_SigningCertificate = new X509Certificate2(m_SigningCertificateRawData);
		}
		m_AdditionalSigningCertificates = new X509Certificate2Collection();
		if (m_AdditionalCertificatesRawData != null)
		{
			byte[][] additionalCertificatesRawData = m_AdditionalCertificatesRawData;
			foreach (byte[] rawData in additionalCertificatesRawData)
			{
				m_AdditionalSigningCertificates.Add(new X509Certificate2(rawData));
			}
		}
		if (m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData != null)
		{
			AutomaticallyRegisteredTrustedRootAuthorities = new List<string>(m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData);
		}
	}

	protected internal virtual SPX509Certificate2ReadOnlyCollection GetAdditionalSigningCertificates()
	{
		if (m_AdditionalSigningCertificates == null)
		{
			m_AdditionalSigningCertificates = new X509Certificate2Collection();
		}
		return new SPX509Certificate2ReadOnlyCollection(m_AdditionalSigningCertificates);
	}

	protected internal virtual X509Certificate2 GetSigningCertificate()
	{
		return m_SigningCertificate;
	}

	protected internal virtual void SetSigningCertificate(X509Certificate2 signingCertificate)
	{
		if (signingCertificate == null)
		{
			throw new ArgumentNullException("signingCertificate");
		}
		if (IsAutomaticallyUpdated)
		{
			m_MetadataEndPoint = null;
			if (m_AdditionalSigningCertificates != null)
			{
				m_AdditionalSigningCertificates.Clear();
			}
		}
		ValidatePublicCertificate(signingCertificate);
		m_SigningCertificate = signingCertificate;
	}

	public override void Update()
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
		{
			if (m_SigningCertificate != null)
			{
				m_SigningCertificateRawData = m_SigningCertificate.RawData;
			}
			else
			{
				m_SigningCertificateRawData = null;
			}
		}
		else if (m_SigningCertificate != null)
		{
			m_SigningCertificateRawData = m_SigningCertificate.RawData;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
		{
			if (m_AdditionalSigningCertificates != null && m_AdditionalSigningCertificates.Count != 0)
			{
				m_AdditionalCertificatesRawData = new byte[m_AdditionalSigningCertificates.Count][];
				int num = 0;
				X509Certificate2Enumerator enumerator = m_AdditionalSigningCertificates.GetEnumerator();
				while (enumerator.MoveNext())
				{
					X509Certificate2 current = enumerator.Current;
					m_AdditionalCertificatesRawData[num++] = current.RawData;
				}
			}
			else
			{
				m_AdditionalCertificatesRawData = null;
			}
		}
		else if (m_AdditionalSigningCertificates != null)
		{
			m_AdditionalCertificatesRawData = new byte[m_AdditionalSigningCertificates.Count][];
			int num2 = 0;
			X509Certificate2Enumerator enumerator2 = m_AdditionalSigningCertificates.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				X509Certificate2 current2 = enumerator2.Current;
				m_AdditionalCertificatesRawData[num2++] = current2.RawData;
			}
		}
		if (IsAutomaticallyUpdated)
		{
			SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition.EnsureJob();
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
		{
			if (m_AutomaticallyRegisteredTrustedRootAuthorities != null && m_AutomaticallyRegisteredTrustedRootAuthorities.Count != 0)
			{
				m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = AutomaticallyRegisteredTrustedRootAuthorities.ToArray();
			}
			else
			{
				m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = null;
			}
		}
		else if (m_AutomaticallyRegisteredTrustedRootAuthorities != null)
		{
			m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = AutomaticallyRegisteredTrustedRootAuthorities.ToArray();
		}
		base.Update();
		if (m_IsUpdate)
		{
			if (Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedSecurityTokenIssuer.Edit", Name, Details);
			}
		}
		else
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedSecurityTokenIssuer.New", Name, Details);
			m_IsUpdate = true;
		}
	}

	public override void Delete()
	{
		ClearAutomaticallyRegisteredTrustedRootAuthorities();
		base.Delete();
		SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedSecurityTokenIssuer.Remove", Name, null);
	}

	internal static bool IssuerNameMatches(string issuerName, string pattern)
	{
		if (string.IsNullOrEmpty(issuerName) || string.IsNullOrEmpty(pattern))
		{
			return true;
		}
		return SPTrustedIssuerComparer.MatchesWildCardAnyWhere(issuerName, pattern);
	}

	internal virtual void UpdateFromMetadataFeed(bool isFirstTime = false)
	{
		if (!IsAutomaticallyUpdated)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ProviderIsNotAutomaticallyUpdated"));
		}
		SPSecurityTokenServiceMetadataDocument sPSecurityTokenServiceMetadataDocument = SPSecurityTokenServiceMetadataClient.DownloadMetadata(MetadataEndPoint);
		if (sPSecurityTokenServiceMetadataDocument.Keys.Count == 0)
		{
			ULS.SendTraceTag(1381277u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Document contains no keys.");
		}
		else
		{
			UpdateFromMetadataFeed(isFirstTime, sPSecurityTokenServiceMetadataDocument);
		}
	}

	internal void UpdateFromMetadataFeed(bool isFirstTime, SPSecurityTokenServiceMetadataDocument document)
	{
		if (isFirstTime)
		{
			RegisteredIssuerName = CreateIssuerFromMetadataDocument(document);
		}
		else if (!SkipIssuerIntegrityValidationOnUpdate && !string.Equals(RegisteredIssuerName, CreateIssuerFromMetadataDocument(document), StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1381278u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Registered Issuer Name is different from the one in the document. Will skip updating from metdata document. Registered Issuer:'{0}', Document's Issuer:'{1}'.", RegisteredIssuerName, document.Issuer);
			return;
		}
		m_AuthorizationEndPoint = document.AuthorizationUri;
		ULS.SendTraceTag(7210647u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Setting the EndSessionEndPoint. RegisteredIssuer: '{0}', EndSessionUri: '{1}'.", RegisteredIssuerName, document.EndSessionUri);
		m_EndSessionEndPoint = document.EndSessionUri;
		ULS.SendTraceTag(19678674u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Setting TokenEndPoint value. RegisteredIssuer: '{0}', TokenUri: '{1}'.", RegisteredIssuerName, document.TokenUri);
		m_TokenEndPoint = document.TokenUri;
		bool flag = false;
		List<X509Certificate2> list = new List<X509Certificate2>();
		foreach (SPSecurityTokenServiceMetadataKey key in document.Keys)
		{
			byte[] rawData = Convert.FromBase64String(key.KeyValue.Value);
			X509Certificate2 x509Certificate = new X509Certificate2(rawData);
			if (TryValidatePublicCertificate(x509Certificate))
			{
				if (!Enum.TryParse<SPSecurityTokenServiceMetadataKeyUsage>(key.Usage, ignoreCase: true, out var result))
				{
					ULS.SendTraceTag(1676615u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Key Usage's unexpected value[{0}].", key.Usage);
				}
				else
				{
					if (result != SPSecurityTokenServiceMetadataKeyUsage.Signing)
					{
						continue;
					}
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefresh))
					{
						list.Add(x509Certificate);
						continue;
					}
					if (!flag)
					{
						ULS.SendTraceTag(1877086u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be the primary signing certificate for Trusted Security Token service with name '{1}'.", x509Certificate.Subject, Name);
						m_SigningCertificate = x509Certificate;
						Details["Issuer"] = x509Certificate.Issuer;
						Details["Thumbprint"] = x509Certificate.Thumbprint;
						flag = true;
						m_AdditionalSigningCertificates = new X509Certificate2Collection();
						ClearAutomaticallyRegisteredTrustedRootAuthorities();
					}
					else
					{
						ULS.SendTraceTag(1877087u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be added to signing certificates for Trusted Security Token service with name '{1}'.", x509Certificate.Subject, Name);
						m_AdditionalSigningCertificates.Add(x509Certificate);
					}
					ProvisionCertificateInTrustedAuthorities(x509Certificate);
				}
			}
			else
			{
				ULS.SendTraceTag(1877088u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Certificate with subject '{0}' contains private key, it won't be allowed as a signing certificate for Trusted Security Token service with name '{1}'.", x509Certificate.Subject, Name);
			}
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefresh))
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
			{
				ULS.SendTraceTag(20992518u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Running UpdateRegisteredTrustedRootAuthorityV2.");
				UpdateRegisteredTrustedRootAuthorityV2(list);
			}
			else if (AutomaticallyRegisteredTrustedRootAuthorities.Count != list.Count)
			{
				ULS.SendTraceTag(19255626u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Detected ACS metadata changed, updating Registered TrustedRootAuthority.");
				UpdateRegisteredTrustedRootAuthority(list);
			}
			else if (AllTrustedRootAuthoritiesProvisoned(list))
			{
				ULS.SendTraceTag(19255627u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "TrustedRootAuthority existed, do NOT update.");
			}
			else
			{
				ULS.SendTraceTag(19255628u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Detected ACS metadata changed, updating Registered TrustedRootAuthority.");
				UpdateRegisteredTrustedRootAuthority(list);
			}
		}
		else if (!flag)
		{
			ULS.SendTraceTag(1381279u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No valid certificate is found in the document, nothing updated.");
		}
	}

	private bool AllTrustedRootAuthoritiesProvisoned(List<X509Certificate2> signingCertificatesFromMetadata)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19255629u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "signingCertificatesFromMetadata", signingCertificatesFromMetadata);
		foreach (X509Certificate2 signingCertificatesFromMetadatum in signingCertificatesFromMetadata)
		{
			if (!AutomaticallyRegisteredTrustedRootCertificateExists(signingCertificatesFromMetadatum.Thumbprint))
			{
				ULS.SendTraceTag(19255630u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Certificate {0} with thumbprint {1} not found in TrustedRootAuthorities", signingCertificatesFromMetadatum.Subject, signingCertificatesFromMetadatum.Thumbprint);
				return false;
			}
			ULS.SendTraceTag(19255631u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Found certificate {0} with thumbprint {1} in TrustedRootAuthorities", signingCertificatesFromMetadatum.Subject, signingCertificatesFromMetadatum.Thumbprint);
		}
		return true;
	}

	private bool AutomaticallyRegisteredTrustedRootCertificateExists(string certThumprint)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19255632u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certThumprint", certThumprint);
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		foreach (string automaticallyRegisteredTrustedRootAuthority in AutomaticallyRegisteredTrustedRootAuthorities)
		{
			SPTrustedRootAuthority sPTrustedRootAuthority = localOrThrow.RootAuthorities[automaticallyRegisteredTrustedRootAuthority];
			if (null == sPTrustedRootAuthority)
			{
				ULS.SendTraceTag(19255633u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. It means it's manually deleted. This might break ServerToServer Authentication.", automaticallyRegisteredTrustedRootAuthority);
			}
			else if (certThumprint.Equals(sPTrustedRootAuthority.Certificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(19255634u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "RegisteredTrustedRootCertificate existed. Thumprint: '{0}'.", sPTrustedRootAuthority.Certificate.Thumbprint);
				return true;
			}
		}
		return false;
	}

	private void UpdateRegisteredTrustedRootAuthority(List<X509Certificate2> certificatesFromMetadata)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19255635u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certificatesFromMetadata", certificatesFromMetadata);
		bool flag = false;
		foreach (X509Certificate2 certificatesFromMetadatum in certificatesFromMetadata)
		{
			if (!flag)
			{
				ULS.SendTraceTag(19255636u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be the primary signing certificate for Trusted Security Token service with name '{1}'.", certificatesFromMetadatum.Subject, Name);
				m_SigningCertificate = certificatesFromMetadatum;
				flag = true;
				m_AdditionalSigningCertificates = new X509Certificate2Collection();
				ClearAutomaticallyRegisteredTrustedRootAuthorities();
			}
			else
			{
				ULS.SendTraceTag(19255637u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be added to signing certificates for Trusted Security Token service with name '{1}'.", certificatesFromMetadatum.Subject, Name);
				m_AdditionalSigningCertificates.Add(certificatesFromMetadatum);
			}
			ProvisionCertificateInTrustedAuthorities(certificatesFromMetadatum);
		}
	}

	private Dictionary<string, X509Certificate2> GetCertificatesFromAutomaticallyRegisteredTrustedRootAuthorities()
	{
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		Dictionary<string, X509Certificate2> dictionary = new Dictionary<string, X509Certificate2>(StringComparer.InvariantCultureIgnoreCase);
		for (int num = AutomaticallyRegisteredTrustedRootAuthorities.Count - 1; num >= 0; num--)
		{
			string text = AutomaticallyRegisteredTrustedRootAuthorities[num];
			SPTrustedRootAuthority sPTrustedRootAuthority = localOrThrow.RootAuthorities[text];
			if (null == sPTrustedRootAuthority)
			{
				ULS.SendTraceTag(20992519u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. It means it's manually deleted. This might break ServerToServer Authentication.", text);
			}
			else if (sPTrustedRootAuthority.Certificate != null && !string.IsNullOrWhiteSpace(sPTrustedRootAuthority.Certificate.Thumbprint))
			{
				ULS.SendTraceTag(20992520u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Finding Thumbprint '{0}' in Trusted Root Authority with name '{1}'.", sPTrustedRootAuthority.Certificate.Thumbprint, text);
				dictionary.Add(sPTrustedRootAuthority.Certificate.Thumbprint, sPTrustedRootAuthority.Certificate);
			}
			else
			{
				ULS.SendTraceTag(20992521u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Certificate is null or empty in Trusted Root Authority found with name '{0}'.", text);
			}
		}
		return dictionary;
	}

	private void UpdateRegisteredTrustedRootAuthorityV2(List<X509Certificate2> certificateListFromMetadata)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20992522u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certificateListFromMetadata", certificateListFromMetadata);
		Dictionary<string, X509Certificate2> dictionary = new Dictionary<string, X509Certificate2>(StringComparer.InvariantCultureIgnoreCase);
		foreach (X509Certificate2 certificateListFromMetadatum in certificateListFromMetadata)
		{
			if (certificateListFromMetadatum != null && !string.IsNullOrWhiteSpace(certificateListFromMetadatum.Thumbprint))
			{
				if (!dictionary.ContainsKey(certificateListFromMetadatum.Thumbprint))
				{
					dictionary.Add(certificateListFromMetadatum.Thumbprint, certificateListFromMetadatum);
				}
			}
			else
			{
				ULS.SendTraceTag(20992523u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate from Metadata is Null or Empty.", dictionary.Keys.Count);
			}
		}
		ULS.SendTraceTag(20992524u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Found '{0}' Certificates from Metadata.", dictionary.Keys.Count);
		Dictionary<string, X509Certificate2> certificatesRegistered = GetCertificatesFromAutomaticallyRegisteredTrustedRootAuthorities();
		ULS.SendTraceTag(20992525u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Found '{0}' Certificates from AutomaticallyRegisteredTrustedRootAuthorities.", certificatesRegistered.Keys.Count);
		Dictionary<string, X509Certificate2> dictionary2 = dictionary.Keys.Intersect(certificatesRegistered.Keys).ToDictionary((string x) => x, (string x) => certificatesRegistered[x]);
		ULS.SendTraceTag(20992526u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Found '{0}' common Certificates between Metadata and AutomaticallyRegisteredTrustedRootAuthorities.", dictionary2.Keys.Count);
		try
		{
			if (m_SigningCertificate != null && m_SigningCertificate.Thumbprint != null && !certificatesRegistered.ContainsKey(m_SigningCertificate.Thumbprint))
			{
				ULS.SendTraceTag(20992527u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Didn't find '{0}' in Registered Certificates, clearing m_SigningCertificate.", m_SigningCertificate.Thumbprint);
				m_SigningCertificate = null;
				Details["Issuer"] = null;
				Details["Thumbprint"] = null;
			}
		}
		catch (CryptographicException ex)
		{
			ULS.SendTraceTag(20992528u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: m_SigningCertificate is not valid. ErrorMessage: '{0}'.", ex.ToString());
			m_SigningCertificate = null;
			Details["Issuer"] = null;
			Details["Thumbprint"] = null;
		}
		foreach (string key in certificatesRegistered.Keys)
		{
			if (dictionary2.ContainsKey(key))
			{
				continue;
			}
			if (m_SigningCertificate != null && m_SigningCertificate.Thumbprint != null && key.Equals(m_SigningCertificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(20992529u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Removing Primary Certificate to ConfigDB. Thumbprint: '{0}'.", key);
				m_SigningCertificate = null;
				Details["Issuer"] = null;
				Details["Thumbprint"] = null;
				RemoveAutomaticallyRegisteredTrustedRootAuthority(certificatesRegistered[key]);
			}
			else if (m_AdditionalSigningCertificates != null)
			{
				for (int num = m_AdditionalSigningCertificates.Count - 1; num >= 0; num--)
				{
					X509Certificate2 x509Certificate = m_AdditionalSigningCertificates[num];
					if (x509Certificate != null && key.Equals(x509Certificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
					{
						m_AdditionalSigningCertificates.RemoveAt(num);
						ULS.SendTraceTag(20992530u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Removing registered Trusted Root Authorities by certificate. Thumbprint: '{0}'.", key);
						RemoveAutomaticallyRegisteredTrustedRootAuthority(certificatesRegistered[key]);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(20992531u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Removing registered Trusted Root Authorities by certificate. Thumbprint: '{0}'.", key);
				RemoveAutomaticallyRegisteredTrustedRootAuthority(certificatesRegistered[key]);
			}
		}
		foreach (string key2 in dictionary.Keys)
		{
			if (key2 == null || dictionary2.ContainsKey(key2))
			{
				continue;
			}
			if (m_SigningCertificate == null || m_SigningCertificate.Thumbprint == null)
			{
				ULS.SendTraceTag(20992532u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Adding primary certificate to ConfigDB. Thumbprint: '{0}'.", key2);
				m_SigningCertificate = dictionary[key2];
				Details["Issuer"] = m_SigningCertificate.Issuer;
				Details["Thumbprint"] = key2;
			}
			else
			{
				if (m_AdditionalSigningCertificates == null)
				{
					ULS.SendTraceTag(20992533u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: AdditionalSigningCertificates is null.");
					m_AdditionalSigningCertificates = new X509Certificate2Collection();
				}
				ULS.SendTraceTag(20992534u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Adding additional certificate to ConfigDB. Thumbprint: '{0}'.", key2);
				m_AdditionalSigningCertificates.Add(dictionary[key2]);
			}
			ULS.SendTraceTag(20992535u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Adding registered Trusted Root Authorities by certificate. Thumbprint: '{0}'.", key2);
			ProvisionCertificateInTrustedAuthorities(dictionary[key2]);
		}
	}

	private void RemoveAutomaticallyRegisteredTrustedRootAuthority(X509Certificate2 certificate)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20992536u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certificate", certificate);
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		for (int num = AutomaticallyRegisteredTrustedRootAuthorities.Count - 1; num >= 0; num--)
		{
			string text = AutomaticallyRegisteredTrustedRootAuthorities[num];
			SPTrustedRootAuthority sPTrustedRootAuthority = localOrThrow.RootAuthorities[text];
			if (null == sPTrustedRootAuthority)
			{
				ULS.SendTraceTag(20992537u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. Removing it from AutomaticallyRegisteredTrustedRootAuthorities.", text);
				AutomaticallyRegisteredTrustedRootAuthorities.Remove(text);
			}
			else if (certificate.Thumbprint.Equals(sPTrustedRootAuthority.Certificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
			{
				sPTrustedRootAuthority.Delete();
				AutomaticallyRegisteredTrustedRootAuthorities.Remove(text);
				ULS.SendTraceTag(20992538u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Trusted Root Authority with name '{0}' is removed. Thumbprint: '{1}'.", text, certificate.Thumbprint);
				break;
			}
		}
	}

	private string CreateIssuerFromMetadataDocument(SPSecurityTokenServiceMetadataDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		string text = document.CreateIssuerOrIssuerTemplate();
		ULS.SendTraceTag(2487949u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Created Issuer: '{0}' for Trusted Provider: '{1}'", text, Name);
		return text;
	}

	private void ClearAutomaticallyRegisteredTrustedRootAuthorities()
	{
		ULS.SendTraceTag(1877089u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Clearing any previously registered Trusted Root Authorities.");
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		foreach (string automaticallyRegisteredTrustedRootAuthority in AutomaticallyRegisteredTrustedRootAuthorities)
		{
			SPTrustedRootAuthority sPTrustedRootAuthority = localOrThrow.RootAuthorities[automaticallyRegisteredTrustedRootAuthority];
			if (null == sPTrustedRootAuthority)
			{
				ULS.SendTraceTag(1877090u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. It means it's manually deleted. This might break ServerToServer Authentication.", automaticallyRegisteredTrustedRootAuthority);
			}
			else
			{
				sPTrustedRootAuthority.Delete();
				ULS.SendTraceTag(1877091u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Trusted Root Authority with name '{0}' is deleted.", automaticallyRegisteredTrustedRootAuthority);
			}
		}
		AutomaticallyRegisteredTrustedRootAuthorities = new List<string>();
		m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = new string[0];
	}

	private void ProvisionCertificateInTrustedAuthorities(X509Certificate2 certificate)
	{
		string text = Name + "_" + Guid.NewGuid().ToString();
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		SPTrustedRootAuthority sPTrustedRootAuthority = new SPTrustedRootAuthority(text, localOrThrow, certificate);
		sPTrustedRootAuthority.Update();
		AutomaticallyRegisteredTrustedRootAuthorities.Add(text);
	}
}
