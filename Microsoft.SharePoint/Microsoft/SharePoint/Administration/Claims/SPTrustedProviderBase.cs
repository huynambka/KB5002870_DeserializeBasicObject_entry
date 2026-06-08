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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B5C RID: 7004
	[Guid("5F98BA6B-DCB3-4117-A98B-279D9E294903")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPTrustedProviderBase : SPPersistedObject, IAccessProvider
	{
		// Token: 0x0601166A RID: 71274 RVA: 0x006C620C File Offset: 0x006C440C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedProviderBase()
		{
		}

		// Token: 0x0601166B RID: 71275 RVA: 0x006C6243 File Offset: 0x006C4443
		public SPTrustedProviderBase(SPPersistedObject parent, string name, string description)
			: this(parent, name, description, false)
		{
		}

		// Token: 0x0601166C RID: 71276 RVA: 0x006C6258 File Offset: 0x006C4458
		protected internal SPTrustedProviderBase(SPPersistedObject parent, string name, string description, bool isLocalIssuer)
			: base(name, parent)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!SPOriginalIssuers.IsValidIssuerIdentifier(name))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "name");
			}
			if (!isLocalIssuer && name.Equals("SharePoint"))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "name");
			}
			this.Description = description;
			this.m_IsUpdate = false;
		}

		// Token: 0x0601166D RID: 71277 RVA: 0x006C6307 File Offset: 0x006C4507
		public SPTrustedProviderBase(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
			: this(parent, name, description, certificate, null, null)
		{
		}

		// Token: 0x0601166E RID: 71278 RVA: 0x006C6316 File Offset: 0x006C4516
		public SPTrustedProviderBase(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
			: this(parent, name, description, null, metadataEndPoint, null)
		{
		}

		// Token: 0x0601166F RID: 71279 RVA: 0x006C6325 File Offset: 0x006C4525
		internal SPTrustedProviderBase(SPPersistedObject parent, string name, string description, Uri metadataEndPoint, SPSecurityTokenServiceMetadataDocument metadataDocument)
			: this(parent, name, description, null, metadataEndPoint, metadataDocument)
		{
		}

		// Token: 0x06011670 RID: 71280 RVA: 0x006C633C File Offset: 0x006C453C
		private SPTrustedProviderBase(SPPersistedObject parent, string name, string description, X509Certificate2 certificate, Uri metadataEndPoint, SPSecurityTokenServiceMetadataDocument metadataDocument)
			: base(name, parent)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (certificate == null && null == metadataEndPoint)
			{
				ULS.SendTraceTag(1381274U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Neither Certificate nor metadataEndPoint were supplied.");
				throw new ArgumentException(null, "certificate");
			}
			if (certificate != null && null != metadataEndPoint)
			{
				ULS.SendTraceTag(1381275U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Both Certificate and metadataEndPoint were supplied.");
				throw new ArgumentException(null, "certificate");
			}
			if (null == metadataEndPoint && metadataDocument != null)
			{
				ULS.SendTraceTag(1381276U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: No metadata endpoint supplied but a document is supplied.");
				throw new ArgumentException(null, "metadataDocument");
			}
			if (!SPOriginalIssuers.IsValidIssuerIdentifier(name))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "name");
			}
			if (name.Equals("SharePoint"))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "name");
			}
			if (certificate != null)
			{
				SPTrustedProviderBase.ValidatePublicCertificate(certificate);
				this.m_SigningCertificateRawData = certificate.RawData;
				this.m_SigningCertificate = certificate;
				this.Details["Issuer"] = certificate.Issuer;
				this.Details["Thumbprint"] = certificate.Thumbprint;
			}
			else
			{
				if (!(null != metadataEndPoint))
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateOrMetadataEndPointMustBeSet", new object[0]));
				}
				this.ValidateMetadataEndPoint(metadataEndPoint);
				this.m_MetadataEndPoint = metadataEndPoint;
				this.Details["MetadataEndPoint"] = Convert.ToString(metadataEndPoint);
				this.UpdateFromMetadataFeed(true);
			}
			this.Description = description;
			this.m_IsUpdate = false;
		}

		// Token: 0x17005500 RID: 21760
		// (get) Token: 0x06011671 RID: 71281 RVA: 0x006C651C File Offset: 0x006C471C
		// (set) Token: 0x06011672 RID: 71282 RVA: 0x006C6524 File Offset: 0x006C4724
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				if (this.m_Description != value)
				{
					this.m_Description = value;
					this.Details["Description"] = value;
				}
			}
		}

		// Token: 0x17005501 RID: 21761
		// (get) Token: 0x06011673 RID: 71283 RVA: 0x006C654C File Offset: 0x006C474C
		// (set) Token: 0x06011674 RID: 71284 RVA: 0x006C6554 File Offset: 0x006C4754
		public X509Certificate2 SigningCertificate
		{
			get
			{
				return this.GetSigningCertificate();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value != this.m_SigningCertificate)
				{
					this.SetSigningCertificate(value);
					this.Details["Issuer"] = value.Issuer;
					this.Details["Thumbprint"] = value.Thumbprint;
				}
			}
		}

		// Token: 0x17005502 RID: 21762
		// (get) Token: 0x06011675 RID: 71285 RVA: 0x006C65AB File Offset: 0x006C47AB
		public SPX509Certificate2ReadOnlyCollection AdditionalSigningCertificates
		{
			get
			{
				return this.GetAdditionalSigningCertificates();
			}
		}

		// Token: 0x17005503 RID: 21763
		// (get) Token: 0x06011676 RID: 71286 RVA: 0x006C65B3 File Offset: 0x006C47B3
		// (set) Token: 0x06011677 RID: 71287 RVA: 0x006C65BB File Offset: 0x006C47BB
		public Uri MetadataEndPoint
		{
			get
			{
				return this.m_MetadataEndPoint;
			}
			set
			{
				this.ValidateMetadataEndPoint(value);
				if (value != this.m_MetadataEndPoint)
				{
					this.m_MetadataEndPoint = value;
					this.UpdateFromMetadataFeed(true);
					this.Details["MetadataEndPoint"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x17005504 RID: 21764
		// (get) Token: 0x06011678 RID: 71288 RVA: 0x006C65F6 File Offset: 0x006C47F6
		// (set) Token: 0x06011679 RID: 71289 RVA: 0x006C65FE File Offset: 0x006C47FE
		public virtual string RegisteredIssuerName
		{
			get
			{
				return this.m_RegisteredIssuerName;
			}
			internal set
			{
				if (this.m_RegisteredIssuerName != value)
				{
					this.m_RegisteredIssuerName = value;
					this.Details["RegisteredIssuerName"] = value;
				}
			}
		}

		// Token: 0x17005505 RID: 21765
		// (get) Token: 0x0601167A RID: 71290 RVA: 0x006C6626 File Offset: 0x006C4826
		public bool IsAutomaticallyUpdated
		{
			get
			{
				return null != this.m_MetadataEndPoint;
			}
		}

		// Token: 0x17005506 RID: 21766
		// (get) Token: 0x0601167B RID: 71291 RVA: 0x006C6634 File Offset: 0x006C4834
		// (set) Token: 0x0601167C RID: 71292 RVA: 0x006C663C File Offset: 0x006C483C
		internal bool SkipIssuerIntegrityValidationOnUpdate
		{
			get
			{
				return this.m_SkipIssuerIntegirtyValidationOnUpdate;
			}
			set
			{
				this.m_SkipIssuerIntegirtyValidationOnUpdate = value;
			}
		}

		// Token: 0x17005507 RID: 21767
		// (get) Token: 0x0601167D RID: 71293 RVA: 0x006C6645 File Offset: 0x006C4845
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x17005508 RID: 21768
		// (get) Token: 0x0601167E RID: 71294 RVA: 0x006C6652 File Offset: 0x006C4852
		protected Uri AuthorizationEndPoint
		{
			get
			{
				return this.m_AuthorizationEndPoint;
			}
		}

		// Token: 0x17005509 RID: 21769
		// (get) Token: 0x0601167F RID: 71295 RVA: 0x006C665A File Offset: 0x006C485A
		protected Uri EndSessionEndPoint
		{
			get
			{
				return this.m_EndSessionEndPoint;
			}
		}

		// Token: 0x1700550A RID: 21770
		// (get) Token: 0x06011680 RID: 71296 RVA: 0x006C6662 File Offset: 0x006C4862
		protected Uri TokenEndPoint
		{
			get
			{
				return this.m_TokenEndPoint;
			}
		}

		// Token: 0x1700550B RID: 21771
		// (get) Token: 0x06011681 RID: 71297 RVA: 0x006C666A File Offset: 0x006C486A
		// (set) Token: 0x06011682 RID: 71298 RVA: 0x006C6685 File Offset: 0x006C4885
		private List<string> AutomaticallyRegisteredTrustedRootAuthorities
		{
			get
			{
				if (this.m_AutomaticallyRegisteredTrustedRootAuthorities == null)
				{
					this.m_AutomaticallyRegisteredTrustedRootAuthorities = new List<string>();
				}
				return this.m_AutomaticallyRegisteredTrustedRootAuthorities;
			}
			set
			{
				this.m_AutomaticallyRegisteredTrustedRootAuthorities = value;
			}
		}

		// Token: 0x06011683 RID: 71299 RVA: 0x006C668E File Offset: 0x006C488E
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

		// Token: 0x06011684 RID: 71300 RVA: 0x006C66B8 File Offset: 0x006C48B8
		private static void ValidatePublicCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (certificate.HasPrivateKey)
			{
				throw new ArgumentException(SPResource.GetString("Cert_CertificatePrivateKeyNotAllowed", new object[0]));
			}
		}

		// Token: 0x06011685 RID: 71301 RVA: 0x006C66E8 File Offset: 0x006C48E8
		private static bool TryValidatePublicCertificate(X509Certificate2 certificate)
		{
			bool flag;
			try
			{
				SPTrustedProviderBase.ValidatePublicCertificate(certificate);
				flag = true;
			}
			catch (ArgumentNullException)
			{
				flag = false;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011686 RID: 71302 RVA: 0x006C6728 File Offset: 0x006C4928
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
			{
				if (this.m_SigningCertificateRawData != null)
				{
					this.m_SigningCertificate = new X509Certificate2(this.m_SigningCertificateRawData);
				}
			}
			else
			{
				this.m_SigningCertificate = new X509Certificate2(this.m_SigningCertificateRawData);
			}
			this.m_AdditionalSigningCertificates = new X509Certificate2Collection();
			if (this.m_AdditionalCertificatesRawData != null)
			{
				foreach (byte[] array in this.m_AdditionalCertificatesRawData)
				{
					this.m_AdditionalSigningCertificates.Add(new X509Certificate2(array));
				}
			}
			if (this.m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData != null)
			{
				this.AutomaticallyRegisteredTrustedRootAuthorities = new List<string>(this.m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData);
			}
		}

		// Token: 0x06011687 RID: 71303 RVA: 0x006C67CA File Offset: 0x006C49CA
		protected internal virtual SPX509Certificate2ReadOnlyCollection GetAdditionalSigningCertificates()
		{
			if (this.m_AdditionalSigningCertificates == null)
			{
				this.m_AdditionalSigningCertificates = new X509Certificate2Collection();
			}
			return new SPX509Certificate2ReadOnlyCollection(this.m_AdditionalSigningCertificates);
		}

		// Token: 0x06011688 RID: 71304 RVA: 0x006C67EA File Offset: 0x006C49EA
		protected internal virtual X509Certificate2 GetSigningCertificate()
		{
			return this.m_SigningCertificate;
		}

		// Token: 0x06011689 RID: 71305 RVA: 0x006C67F2 File Offset: 0x006C49F2
		protected internal virtual void SetSigningCertificate(X509Certificate2 signingCertificate)
		{
			if (signingCertificate == null)
			{
				throw new ArgumentNullException("signingCertificate");
			}
			if (this.IsAutomaticallyUpdated)
			{
				this.m_MetadataEndPoint = null;
				if (this.m_AdditionalSigningCertificates != null)
				{
					this.m_AdditionalSigningCertificates.Clear();
				}
			}
			SPTrustedProviderBase.ValidatePublicCertificate(signingCertificate);
			this.m_SigningCertificate = signingCertificate;
		}

		// Token: 0x0601168A RID: 71306 RVA: 0x006C6834 File Offset: 0x006C4A34
		public override void Update()
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
			{
				if (this.m_SigningCertificate != null)
				{
					this.m_SigningCertificateRawData = this.m_SigningCertificate.RawData;
				}
				else
				{
					this.m_SigningCertificateRawData = null;
				}
			}
			else if (this.m_SigningCertificate != null)
			{
				this.m_SigningCertificateRawData = this.m_SigningCertificate.RawData;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
			{
				if (this.m_AdditionalSigningCertificates != null && this.m_AdditionalSigningCertificates.Count != 0)
				{
					this.m_AdditionalCertificatesRawData = new byte[this.m_AdditionalSigningCertificates.Count][];
					int num = 0;
					foreach (X509Certificate2 x509Certificate in this.m_AdditionalSigningCertificates)
					{
						this.m_AdditionalCertificatesRawData[num++] = x509Certificate.RawData;
					}
				}
				else
				{
					this.m_AdditionalCertificatesRawData = null;
				}
			}
			else if (this.m_AdditionalSigningCertificates != null)
			{
				this.m_AdditionalCertificatesRawData = new byte[this.m_AdditionalSigningCertificates.Count][];
				int num2 = 0;
				foreach (X509Certificate2 x509Certificate2 in this.m_AdditionalSigningCertificates)
				{
					this.m_AdditionalCertificatesRawData[num2++] = x509Certificate2.RawData;
				}
			}
			if (this.IsAutomaticallyUpdated)
			{
				SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition.EnsureJob();
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
			{
				if (this.m_AutomaticallyRegisteredTrustedRootAuthorities != null && this.m_AutomaticallyRegisteredTrustedRootAuthorities.Count != 0)
				{
					this.m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = this.AutomaticallyRegisteredTrustedRootAuthorities.ToArray();
				}
				else
				{
					this.m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = null;
				}
			}
			else if (this.m_AutomaticallyRegisteredTrustedRootAuthorities != null)
			{
				this.m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = this.AutomaticallyRegisteredTrustedRootAuthorities.ToArray();
			}
			base.Update();
			if (this.m_IsUpdate)
			{
				if (this.Details.Count != 0)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedSecurityTokenIssuer.Edit", this.Name, this.Details);
					return;
				}
			}
			else
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedSecurityTokenIssuer.New", this.Name, this.Details);
				this.m_IsUpdate = true;
			}
		}

		// Token: 0x0601168B RID: 71307 RVA: 0x006C6A04 File Offset: 0x006C4C04
		public override void Delete()
		{
			this.ClearAutomaticallyRegisteredTrustedRootAuthorities();
			base.Delete();
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedSecurityTokenIssuer.Remove", this.Name, null);
		}

		// Token: 0x0601168C RID: 71308 RVA: 0x006C6A23 File Offset: 0x006C4C23
		internal static bool IssuerNameMatches(string issuerName, string pattern)
		{
			return string.IsNullOrEmpty(issuerName) || string.IsNullOrEmpty(pattern) || SPTrustedIssuerComparer.MatchesWildCardAnyWhere(issuerName, pattern);
		}

		// Token: 0x0601168D RID: 71309 RVA: 0x006C6A40 File Offset: 0x006C4C40
		internal virtual void UpdateFromMetadataFeed(bool isFirstTime = false)
		{
			if (!this.IsAutomaticallyUpdated)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ProviderIsNotAutomaticallyUpdated", new object[0]));
			}
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = SPSecurityTokenServiceMetadataClient.DownloadMetadata(this.MetadataEndPoint);
			if (spsecurityTokenServiceMetadataDocument.Keys.Count == 0)
			{
				ULS.SendTraceTag(1381277U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Document contains no keys.");
				return;
			}
			this.UpdateFromMetadataFeed(isFirstTime, spsecurityTokenServiceMetadataDocument);
		}

		// Token: 0x0601168E RID: 71310 RVA: 0x006C6AA8 File Offset: 0x006C4CA8
		internal void UpdateFromMetadataFeed(bool isFirstTime, SPSecurityTokenServiceMetadataDocument document)
		{
			if (isFirstTime)
			{
				this.RegisteredIssuerName = this.CreateIssuerFromMetadataDocument(document);
			}
			else if (!this.SkipIssuerIntegrityValidationOnUpdate && !string.Equals(this.RegisteredIssuerName, this.CreateIssuerFromMetadataDocument(document), StringComparison.Ordinal))
			{
				ULS.SendTraceTag(1381278U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Registered Issuer Name is different from the one in the document. Will skip updating from metdata document. Registered Issuer:'{0}', Document's Issuer:'{1}'.", new object[] { this.RegisteredIssuerName, document.Issuer });
				return;
			}
			this.m_AuthorizationEndPoint = document.AuthorizationUri;
			ULS.SendTraceTag(7210647U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Setting the EndSessionEndPoint. RegisteredIssuer: '{0}', EndSessionUri: '{1}'.", new object[] { this.RegisteredIssuerName, document.EndSessionUri });
			this.m_EndSessionEndPoint = document.EndSessionUri;
			ULS.SendTraceTag(19678674U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Setting TokenEndPoint value. RegisteredIssuer: '{0}', TokenUri: '{1}'.", new object[] { this.RegisteredIssuerName, document.TokenUri });
			this.m_TokenEndPoint = document.TokenUri;
			bool flag = false;
			List<X509Certificate2> list = new List<X509Certificate2>();
			foreach (SPSecurityTokenServiceMetadataKey spsecurityTokenServiceMetadataKey in document.Keys)
			{
				byte[] array = Convert.FromBase64String(spsecurityTokenServiceMetadataKey.KeyValue.Value);
				X509Certificate2 x509Certificate = new X509Certificate2(array);
				if (SPTrustedProviderBase.TryValidatePublicCertificate(x509Certificate))
				{
					SPSecurityTokenServiceMetadataKeyUsage spsecurityTokenServiceMetadataKeyUsage;
					if (!Enum.TryParse<SPSecurityTokenServiceMetadataKeyUsage>(spsecurityTokenServiceMetadataKey.Usage, true, out spsecurityTokenServiceMetadataKeyUsage))
					{
						ULS.SendTraceTag(1676615U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Key Usage's unexpected value[{0}].", new object[] { spsecurityTokenServiceMetadataKey.Usage });
					}
					else
					{
						SPSecurityTokenServiceMetadataKeyUsage spsecurityTokenServiceMetadataKeyUsage2 = spsecurityTokenServiceMetadataKeyUsage;
						if (spsecurityTokenServiceMetadataKeyUsage2 == SPSecurityTokenServiceMetadataKeyUsage.Signing)
						{
							if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefresh))
							{
								list.Add(x509Certificate);
							}
							else
							{
								if (!flag)
								{
									ULS.SendTraceTag(1877086U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be the primary signing certificate for Trusted Security Token service with name '{1}'.", new object[] { x509Certificate.Subject, this.Name });
									this.m_SigningCertificate = x509Certificate;
									this.Details["Issuer"] = x509Certificate.Issuer;
									this.Details["Thumbprint"] = x509Certificate.Thumbprint;
									flag = true;
									this.m_AdditionalSigningCertificates = new X509Certificate2Collection();
									this.ClearAutomaticallyRegisteredTrustedRootAuthorities();
								}
								else
								{
									ULS.SendTraceTag(1877087U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be added to signing certificates for Trusted Security Token service with name '{1}'.", new object[] { x509Certificate.Subject, this.Name });
									this.m_AdditionalSigningCertificates.Add(x509Certificate);
								}
								this.ProvisionCertificateInTrustedAuthorities(x509Certificate);
							}
						}
					}
				}
				else
				{
					ULS.SendTraceTag(1877088U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Certificate with subject '{0}' contains private key, it won't be allowed as a signing certificate for Trusted Security Token service with name '{1}'.", new object[] { x509Certificate.Subject, this.Name });
				}
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefresh))
			{
				if (!flag)
				{
					ULS.SendTraceTag(1381279U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No valid certificate is found in the document, nothing updated.");
				}
				return;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthACSMetadataRefreshV2))
			{
				ULS.SendTraceTag(20992518U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Running UpdateRegisteredTrustedRootAuthorityV2.");
				this.UpdateRegisteredTrustedRootAuthorityV2(list);
				return;
			}
			if (this.AutomaticallyRegisteredTrustedRootAuthorities.Count != list.Count)
			{
				ULS.SendTraceTag(19255626U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Detected ACS metadata changed, updating Registered TrustedRootAuthority.");
				this.UpdateRegisteredTrustedRootAuthority(list);
				return;
			}
			if (this.AllTrustedRootAuthoritiesProvisoned(list))
			{
				ULS.SendTraceTag(19255627U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "TrustedRootAuthority existed, do NOT update.");
				return;
			}
			ULS.SendTraceTag(19255628U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Detected ACS metadata changed, updating Registered TrustedRootAuthority.");
			this.UpdateRegisteredTrustedRootAuthority(list);
		}

		// Token: 0x0601168F RID: 71311 RVA: 0x006C6E54 File Offset: 0x006C5054
		private bool AllTrustedRootAuthoritiesProvisoned(List<X509Certificate2> signingCertificatesFromMetadata)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19255629U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "signingCertificatesFromMetadata", signingCertificatesFromMetadata);
			foreach (X509Certificate2 x509Certificate in signingCertificatesFromMetadata)
			{
				if (!this.AutomaticallyRegisteredTrustedRootCertificateExists(x509Certificate.Thumbprint))
				{
					ULS.SendTraceTag(19255630U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Certificate {0} with thumbprint {1} not found in TrustedRootAuthorities", new object[] { x509Certificate.Subject, x509Certificate.Thumbprint });
					return false;
				}
				ULS.SendTraceTag(19255631U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Found certificate {0} with thumbprint {1} in TrustedRootAuthorities", new object[] { x509Certificate.Subject, x509Certificate.Thumbprint });
			}
			return true;
		}

		// Token: 0x06011690 RID: 71312 RVA: 0x006C6F34 File Offset: 0x006C5134
		private bool AutomaticallyRegisteredTrustedRootCertificateExists(string certThumprint)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19255632U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certThumprint", certThumprint);
			SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
			foreach (string text in this.AutomaticallyRegisteredTrustedRootAuthorities)
			{
				SPTrustedRootAuthority sptrustedRootAuthority = localOrThrow.RootAuthorities[text];
				if (null == sptrustedRootAuthority)
				{
					ULS.SendTraceTag(19255633U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. It means it's manually deleted. This might break ServerToServer Authentication.", new object[] { text });
				}
				else if (certThumprint.Equals(sptrustedRootAuthority.Certificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
				{
					ULS.SendTraceTag(19255634U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "RegisteredTrustedRootCertificate existed. Thumprint: '{0}'.", new object[] { sptrustedRootAuthority.Certificate.Thumbprint });
					return true;
				}
			}
			return false;
		}

		// Token: 0x06011691 RID: 71313 RVA: 0x006C7030 File Offset: 0x006C5230
		private void UpdateRegisteredTrustedRootAuthority(List<X509Certificate2> certificatesFromMetadata)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19255635U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certificatesFromMetadata", certificatesFromMetadata);
			bool flag = false;
			foreach (X509Certificate2 x509Certificate in certificatesFromMetadata)
			{
				if (!flag)
				{
					ULS.SendTraceTag(19255636U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be the primary signing certificate for Trusted Security Token service with name '{1}'.", new object[] { x509Certificate.Subject, this.Name });
					this.m_SigningCertificate = x509Certificate;
					flag = true;
					this.m_AdditionalSigningCertificates = new X509Certificate2Collection();
					this.ClearAutomaticallyRegisteredTrustedRootAuthorities();
				}
				else
				{
					ULS.SendTraceTag(19255637U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate with subject '{0}' will be added to signing certificates for Trusted Security Token service with name '{1}'.", new object[] { x509Certificate.Subject, this.Name });
					this.m_AdditionalSigningCertificates.Add(x509Certificate);
				}
				this.ProvisionCertificateInTrustedAuthorities(x509Certificate);
			}
		}

		// Token: 0x06011692 RID: 71314 RVA: 0x006C7130 File Offset: 0x006C5330
		private Dictionary<string, X509Certificate2> GetCertificatesFromAutomaticallyRegisteredTrustedRootAuthorities()
		{
			SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
			Dictionary<string, X509Certificate2> dictionary = new Dictionary<string, X509Certificate2>(StringComparer.InvariantCultureIgnoreCase);
			for (int i = this.AutomaticallyRegisteredTrustedRootAuthorities.Count - 1; i >= 0; i--)
			{
				string text = this.AutomaticallyRegisteredTrustedRootAuthorities[i];
				SPTrustedRootAuthority sptrustedRootAuthority = localOrThrow.RootAuthorities[text];
				if (null == sptrustedRootAuthority)
				{
					ULS.SendTraceTag(20992519U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. It means it's manually deleted. This might break ServerToServer Authentication.", new object[] { text });
				}
				else if (sptrustedRootAuthority.Certificate != null && !string.IsNullOrWhiteSpace(sptrustedRootAuthority.Certificate.Thumbprint))
				{
					ULS.SendTraceTag(20992520U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Finding Thumbprint '{0}' in Trusted Root Authority with name '{1}'.", new object[]
					{
						sptrustedRootAuthority.Certificate.Thumbprint,
						text
					});
					dictionary.Add(sptrustedRootAuthority.Certificate.Thumbprint, sptrustedRootAuthority.Certificate);
				}
				else
				{
					ULS.SendTraceTag(20992521U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: Certificate is null or empty in Trusted Root Authority found with name '{0}'.", new object[] { text });
				}
			}
			return dictionary;
		}

		// Token: 0x06011693 RID: 71315 RVA: 0x006C7268 File Offset: 0x006C5468
		private void UpdateRegisteredTrustedRootAuthorityV2(List<X509Certificate2> certificateListFromMetadata)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20992522U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certificateListFromMetadata", certificateListFromMetadata);
			Dictionary<string, X509Certificate2> dictionary = new Dictionary<string, X509Certificate2>(StringComparer.InvariantCultureIgnoreCase);
			foreach (X509Certificate2 x509Certificate in certificateListFromMetadata)
			{
				if (x509Certificate != null && !string.IsNullOrWhiteSpace(x509Certificate.Thumbprint))
				{
					if (!dictionary.ContainsKey(x509Certificate.Thumbprint))
					{
						dictionary.Add(x509Certificate.Thumbprint, x509Certificate);
					}
				}
				else
				{
					ULS.SendTraceTag(20992523U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Certificate from Metadata is Null or Empty.", new object[] { dictionary.Keys.Count });
				}
			}
			ULS.SendTraceTag(20992524U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Found '{0}' Certificates from Metadata.", new object[] { dictionary.Keys.Count });
			Dictionary<string, X509Certificate2> certificatesRegistered = this.GetCertificatesFromAutomaticallyRegisteredTrustedRootAuthorities();
			ULS.SendTraceTag(20992525U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Found '{0}' Certificates from AutomaticallyRegisteredTrustedRootAuthorities.", new object[] { certificatesRegistered.Keys.Count });
			Dictionary<string, X509Certificate2> dictionary2 = dictionary.Keys.Intersect<string>(certificatesRegistered.Keys).ToDictionary<string, string, X509Certificate2>((string x) => x, (string x) => certificatesRegistered[x]);
			ULS.SendTraceTag(20992526U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Found '{0}' common Certificates between Metadata and AutomaticallyRegisteredTrustedRootAuthorities.", new object[] { dictionary2.Keys.Count });
			try
			{
				if (this.m_SigningCertificate != null && this.m_SigningCertificate.Thumbprint != null && !certificatesRegistered.ContainsKey(this.m_SigningCertificate.Thumbprint))
				{
					ULS.SendTraceTag(20992527U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Didn't find '{0}' in Registered Certificates, clearing m_SigningCertificate.", new object[] { this.m_SigningCertificate.Thumbprint });
					this.m_SigningCertificate = null;
					this.Details["Issuer"] = null;
					this.Details["Thumbprint"] = null;
				}
			}
			catch (CryptographicException ex)
			{
				ULS.SendTraceTag(20992528U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: m_SigningCertificate is not valid. ErrorMessage: '{0}'.", new object[] { ex.ToString() });
				this.m_SigningCertificate = null;
				this.Details["Issuer"] = null;
				this.Details["Thumbprint"] = null;
			}
			foreach (string text in certificatesRegistered.Keys)
			{
				if (!dictionary2.ContainsKey(text))
				{
					if (this.m_SigningCertificate != null && this.m_SigningCertificate.Thumbprint != null && text.Equals(this.m_SigningCertificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
					{
						ULS.SendTraceTag(20992529U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Removing Primary Certificate to ConfigDB. Thumbprint: '{0}'.", new object[] { text });
						this.m_SigningCertificate = null;
						this.Details["Issuer"] = null;
						this.Details["Thumbprint"] = null;
						this.RemoveAutomaticallyRegisteredTrustedRootAuthority(certificatesRegistered[text]);
					}
					else if (this.m_AdditionalSigningCertificates != null)
					{
						for (int i = this.m_AdditionalSigningCertificates.Count - 1; i >= 0; i--)
						{
							X509Certificate2 x509Certificate2 = this.m_AdditionalSigningCertificates[i];
							if (x509Certificate2 != null && text.Equals(x509Certificate2.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
							{
								this.m_AdditionalSigningCertificates.RemoveAt(i);
								ULS.SendTraceTag(20992530U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Removing registered Trusted Root Authorities by certificate. Thumbprint: '{0}'.", new object[] { text });
								this.RemoveAutomaticallyRegisteredTrustedRootAuthority(certificatesRegistered[text]);
							}
						}
					}
					else
					{
						ULS.SendTraceTag(20992531U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Removing registered Trusted Root Authorities by certificate. Thumbprint: '{0}'.", new object[] { text });
						this.RemoveAutomaticallyRegisteredTrustedRootAuthority(certificatesRegistered[text]);
					}
				}
			}
			foreach (string text2 in dictionary.Keys)
			{
				if (text2 != null && !dictionary2.ContainsKey(text2))
				{
					if (this.m_SigningCertificate == null || this.m_SigningCertificate.Thumbprint == null)
					{
						ULS.SendTraceTag(20992532U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Adding primary certificate to ConfigDB. Thumbprint: '{0}'.", new object[] { text2 });
						this.m_SigningCertificate = dictionary[text2];
						this.Details["Issuer"] = this.m_SigningCertificate.Issuer;
						this.Details["Thumbprint"] = text2;
					}
					else
					{
						if (this.m_AdditionalSigningCertificates == null)
						{
							ULS.SendTraceTag(20992533U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: AdditionalSigningCertificates is null.");
							this.m_AdditionalSigningCertificates = new X509Certificate2Collection();
						}
						ULS.SendTraceTag(20992534U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Adding additional certificate to ConfigDB. Thumbprint: '{0}'.", new object[] { text2 });
						this.m_AdditionalSigningCertificates.Add(dictionary[text2]);
					}
					ULS.SendTraceTag(20992535U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Adding registered Trusted Root Authorities by certificate. Thumbprint: '{0}'.", new object[] { text2 });
					this.ProvisionCertificateInTrustedAuthorities(dictionary[text2]);
				}
			}
		}

		// Token: 0x06011694 RID: 71316 RVA: 0x006C786C File Offset: 0x006C5A6C
		private void RemoveAutomaticallyRegisteredTrustedRootAuthority(X509Certificate2 certificate)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20992536U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "certificate", certificate);
			SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
			for (int i = this.AutomaticallyRegisteredTrustedRootAuthorities.Count - 1; i >= 0; i--)
			{
				string text = this.AutomaticallyRegisteredTrustedRootAuthorities[i];
				SPTrustedRootAuthority sptrustedRootAuthority = localOrThrow.RootAuthorities[text];
				if (null == sptrustedRootAuthority)
				{
					ULS.SendTraceTag(20992537U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. Removing it from AutomaticallyRegisteredTrustedRootAuthorities.", new object[] { text });
					this.AutomaticallyRegisteredTrustedRootAuthorities.Remove(text);
				}
				else if (certificate.Thumbprint.Equals(sptrustedRootAuthority.Certificate.Thumbprint, StringComparison.InvariantCultureIgnoreCase))
				{
					sptrustedRootAuthority.Delete();
					this.AutomaticallyRegisteredTrustedRootAuthorities.Remove(text);
					ULS.SendTraceTag(20992538U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Trusted Root Authority with name '{0}' is removed. Thumbprint: '{1}'.", new object[] { text, certificate.Thumbprint });
					return;
				}
			}
		}

		// Token: 0x06011695 RID: 71317 RVA: 0x006C796C File Offset: 0x006C5B6C
		private string CreateIssuerFromMetadataDocument(SPSecurityTokenServiceMetadataDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			string text = document.CreateIssuerOrIssuerTemplate();
			ULS.SendTraceTag(2487949U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Created Issuer: '{0}' for Trusted Provider: '{1}'", new object[] { text, this.Name });
			return text;
		}

		// Token: 0x06011696 RID: 71318 RVA: 0x006C79BC File Offset: 0x006C5BBC
		private void ClearAutomaticallyRegisteredTrustedRootAuthorities()
		{
			ULS.SendTraceTag(1877089U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Clearing any previously registered Trusted Root Authorities.");
			SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
			foreach (string text in this.AutomaticallyRegisteredTrustedRootAuthorities)
			{
				SPTrustedRootAuthority sptrustedRootAuthority = localOrThrow.RootAuthorities[text];
				if (null == sptrustedRootAuthority)
				{
					ULS.SendTraceTag(1877090U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: No Trusted Root Authority found with name '{0}'. It means it's manually deleted. This might break ServerToServer Authentication.", new object[] { text });
				}
				else
				{
					sptrustedRootAuthority.Delete();
					ULS.SendTraceTag(1877091U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTrustedAccessProvider: Trusted Root Authority with name '{0}' is deleted.", new object[] { text });
				}
			}
			this.AutomaticallyRegisteredTrustedRootAuthorities = new List<string>();
			this.m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData = new string[0];
		}

		// Token: 0x06011697 RID: 71319 RVA: 0x006C7AA4 File Offset: 0x006C5CA4
		private void ProvisionCertificateInTrustedAuthorities(X509Certificate2 certificate)
		{
			string text = this.Name + "_" + Guid.NewGuid().ToString();
			SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
			SPTrustedRootAuthority sptrustedRootAuthority = new SPTrustedRootAuthority(text, localOrThrow, certificate);
			sptrustedRootAuthority.Update();
			this.AutomaticallyRegisteredTrustedRootAuthorities.Add(text);
		}

		// Token: 0x0400B778 RID: 46968
		[Persisted]
		private byte[] m_SigningCertificateRawData;

		// Token: 0x0400B779 RID: 46969
		[Persisted]
		private byte[][] m_AdditionalCertificatesRawData;

		// Token: 0x0400B77A RID: 46970
		[Persisted]
		private string[] m_AutomaticallyRegisteredTrustedRootAuthoritiesRawData;

		// Token: 0x0400B77B RID: 46971
		[Persisted]
		private string m_Description;

		// Token: 0x0400B77C RID: 46972
		[Persisted]
		private Uri m_MetadataEndPoint;

		// Token: 0x0400B77D RID: 46973
		[Persisted]
		private string m_RegisteredIssuerName;

		// Token: 0x0400B77E RID: 46974
		[Persisted]
		private bool m_SkipIssuerIntegirtyValidationOnUpdate;

		// Token: 0x0400B77F RID: 46975
		[Persisted]
		private Uri m_AuthorizationEndPoint;

		// Token: 0x0400B780 RID: 46976
		[Persisted]
		private Uri m_EndSessionEndPoint;

		// Token: 0x0400B781 RID: 46977
		[Persisted]
		private Uri m_TokenEndPoint;

		// Token: 0x0400B782 RID: 46978
		private X509Certificate2 m_SigningCertificate;

		// Token: 0x0400B783 RID: 46979
		private X509Certificate2Collection m_AdditionalSigningCertificates;

		// Token: 0x0400B784 RID: 46980
		private List<string> m_AutomaticallyRegisteredTrustedRootAuthorities;

		// Token: 0x0400B785 RID: 46981
		private bool m_IsUpdate = true;

		// Token: 0x0400B786 RID: 46982
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());
	}
}
