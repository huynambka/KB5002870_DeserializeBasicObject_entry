using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("DCE22903-87CB-4179-AAFF-AF7C7B65B351")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTrustedSecurityTokenService : SPLoginProviderBase
{
	[Persisted]
	private bool m_IsSelfIssuer = true;

	[Persisted]
	private string m_DefaultClientIdentifier;

	[Persisted]
	private Dictionary<Uri, string> m_ScopedClientIdentifier;

	public bool IsSelfIssuer
	{
		get
		{
			return m_IsSelfIssuer;
		}
		set
		{
			ValidateCanSelfIssue(value);
			m_IsSelfIssuer = value;
		}
	}

	public string NameId
	{
		get
		{
			if (IsSelfIssuer)
			{
				return RegisteredIssuerName;
			}
			return string.Empty;
		}
	}

	public override string RegisteredIssuerName
	{
		get
		{
			return base.RegisteredIssuerName;
		}
		internal set
		{
			if (!string.Equals(RegisteredIssuerName, value, StringComparison.Ordinal))
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				if (null != localOrThrow.TrustedSecurityTokenServices.GetProviderBySigningCertificate(base.SigningCertificate, value))
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate"));
				}
			}
			base.RegisteredIssuerName = value;
		}
	}

	public Uri AuthorizationEndPointUri => base.AuthorizationEndPoint;

	public Uri EndSessionEndPointUri => base.EndSessionEndPoint;

	public Uri TokenEndPointUri => base.TokenEndPoint;

	public string DefaultClientIdentifier
	{
		get
		{
			return m_DefaultClientIdentifier;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_DefaultClientIdentifier = value;
		}
	}

	public Dictionary<Uri, string> ScopedClientIdentifier => m_ScopedClientIdentifier;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedSecurityTokenService()
	{
	}

	protected internal SPTrustedSecurityTokenService(SPPersistedObject parent, string name, string description, bool isLocalIssuer)
		: base(parent, name, description, isLocalIssuer)
	{
		Initialize();
	}

	internal SPTrustedSecurityTokenService(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
		: base(parent, name, description, certificate)
	{
		Initialize();
	}

	internal SPTrustedSecurityTokenService(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
		: base(parent, name, description, metadataEndPoint)
	{
		Initialize();
	}

	private void Initialize()
	{
		m_ScopedClientIdentifier = new Dictionary<Uri, string>();
		ULS.SendTraceTag(1381280u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPLocalLoginProvider: Initializing and creating S2S Claim Mappings");
		string[] claimTypes = new string[1] { "nameid" };
		SPTrustedClaimTypeInformation sPTrustedClaimTypeInformation = new SPTrustedClaimTypeInformation("nameid", "nameid", SPServerToServerProtocolConstants.InternalNameIdClaimType);
		base.ClaimInformation = new SPTrustedClaimInformation(claimTypes, sPTrustedClaimTypeInformation);
		sPTrustedClaimTypeInformation.SetIdentityClaimStatus(value: true);
		ULS.SendTraceTag(1381281u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPLocalLoginProvider: Initialized S2S Claim Mappings.");
	}

	private void ValidateCanSelfIssue(bool isSelfIssuer)
	{
		if (!isSelfIssuer || !string.IsNullOrWhiteSpace(RegisteredIssuerName))
		{
			return;
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "RegisteredIssuerNameIsEmpty"));
	}

	public override void Update()
	{
		ValidateCanSelfIssue(IsSelfIssuer);
		base.Update();
	}
}
