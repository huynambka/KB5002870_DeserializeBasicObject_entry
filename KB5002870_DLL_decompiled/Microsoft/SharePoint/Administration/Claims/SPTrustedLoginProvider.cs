using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("63CE7235-3B49-43cf-B0D0-99967FAB0390")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedLoginProvider : SPLoginProviderBase
{
	[Persisted]
	private Uri m_ProviderUri;

	[Persisted]
	private Uri m_ProviderSignOutUri;

	[Persisted]
	private string m_ProviderRealm;

	[Persisted]
	private Dictionary<Uri, string> m_ProviderRealms;

	[Persisted]
	private bool m_UseWReplyParameter;

	[Persisted]
	private bool m_UseWHomeRealmParameter;

	[Persisted]
	private string m_ClaimProviderName;

	private SPClaimProvider m_ClaimProvider;

	[Persisted]
	private string m_GroupClaimType;

	internal override SPClaimProvider ClaimProvider
	{
		get
		{
			if (!string.IsNullOrEmpty(m_ClaimProviderName))
			{
				if (m_ClaimProvider == null)
				{
					SPClaimProviderDefinition claimProvider = SPClaimProviderManager.Local.GetClaimProvider(m_ClaimProviderName);
					if (claimProvider != null)
					{
						m_ClaimProvider = claimProvider.ClaimProvider;
					}
					else
					{
						ULS.SendTraceTag(5326146u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Trusted login provider is configured to use claim provider but it is not found in configuration. LoginProvider: '{0}', ClaimProvider: '{1}'.", Name, m_ClaimProviderName);
					}
				}
			}
			else if (m_ClaimProvider == null)
			{
				m_ClaimProvider = new SPTrustedClaimProvider(Name, base.ClaimInformation);
			}
			return m_ClaimProvider;
		}
	}

	public Uri ProviderUri
	{
		get
		{
			return m_ProviderUri;
		}
		set
		{
			if (null == value)
			{
				throw new ArgumentNullException("value");
			}
			m_ProviderUri = value;
		}
	}

	public Uri ProviderSignOutUri
	{
		get
		{
			return m_ProviderSignOutUri;
		}
		set
		{
			m_ProviderSignOutUri = value;
		}
	}

	public string DefaultProviderRealm
	{
		get
		{
			return m_ProviderRealm;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_ProviderRealm = value;
		}
	}

	public Dictionary<Uri, string> ProviderRealms => m_ProviderRealms;

	public IEnumerable<string> ClaimTypes => base.ClaimInformation.ClaimTypes;

	public bool HasClaimTypeInformation => base.ClaimInformation.HasClaimTypeInformation;

	public IEnumerable<SPTrustedClaimTypeInformation> ClaimTypeInformation => base.ClaimInformation.ClaimTypeInformation;

	public string ClaimProviderName
	{
		get
		{
			return m_ClaimProviderName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			if (!local.DoesClaimProviderExist(value))
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderDoesNotExist", value));
			}
			m_ClaimProviderName = value;
			m_ClaimProvider = null;
		}
	}

	public bool UseWReplyParameter
	{
		get
		{
			return m_UseWReplyParameter;
		}
		set
		{
			m_UseWReplyParameter = value;
		}
	}

	public bool UseWHomeRealmParameter
	{
		get
		{
			return m_UseWHomeRealmParameter;
		}
		set
		{
			m_UseWHomeRealmParameter = value;
		}
	}

	public string GroupClaimType
	{
		get
		{
			return m_GroupClaimType;
		}
		set
		{
			if (SPClaimTypes.Equals(value, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(value, SPClaimTypes.Role) || string.IsNullOrEmpty(value))
			{
				m_GroupClaimType = value;
				return;
			}
			ULS.SendTraceTag(24262352u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Cannot set GroupClaimType with claim type '{0}'", value);
			throw new ArgumentOutOfRangeException(null, value);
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
			if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				foreach (SPTrustedLoginProvider item in localOrThrow.TrustedLoginProviders.GetProvidersBySigningCertificate(base.SigningCertificate))
				{
					if (item.Id != base.Id)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate"));
					}
				}
				base.RegisteredIssuerName = null;
			}
			else
			{
				if (!string.IsNullOrEmpty(RegisteredIssuerName) && string.Equals(RegisteredIssuerName, value, StringComparison.Ordinal))
				{
					return;
				}
				SPSecurityTokenServiceManager localOrThrow2 = SPSecurityTokenServiceManager.LocalOrThrow;
				foreach (SPTrustedLoginProvider item2 in localOrThrow2.TrustedLoginProviders.GetProvidersBySigningCertificate(base.SigningCertificate))
				{
					if (item2.Id != base.Id && string.IsNullOrEmpty(item2.RegisteredIssuerName))
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate"));
					}
					if (item2.Id != base.Id && string.Equals(value, item2.RegisteredIssuerName, StringComparison.OrdinalIgnoreCase))
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate"));
					}
				}
				base.RegisteredIssuerName = value;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedLoginProvider()
	{
	}

	public SPTrustedLoginProvider(SPPersistedObject parent, string name, string description, Uri providerUri, string providerRealm, string[] claimTypes, string identityClaimType)
		: this(parent, name, description, providerUri, providerRealm, claimTypes, new SPTrustedClaimTypeInformation(identityClaimType, identityClaimType))
	{
	}

	public SPTrustedLoginProvider(SPPersistedObject parent, string name, string description, Uri providerUri, string providerRealm, string[] claimTypes, SPTrustedClaimTypeInformation identityClaimType)
		: base(parent, name, description)
	{
		if (null == providerUri)
		{
			throw new ArgumentNullException("providerUri");
		}
		if (providerRealm == null)
		{
			throw new ArgumentNullException("providerRealm");
		}
		m_ProviderUri = providerUri;
		m_ProviderRealm = providerRealm;
		m_ProviderRealms = new Dictionary<Uri, string>();
		base.ClaimInformation = new SPTrustedClaimInformation(claimTypes, identityClaimType);
		identityClaimType.SetIdentityClaimStatus(value: true);
	}

	internal void CopyFrom(SPTrustedLoginProvider settings)
	{
		if (null == settings)
		{
			throw new ArgumentNullException("settings");
		}
		if (!string.Equals(Name, settings.Name, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(null, "settings");
		}
		base.ClaimInformation.CopyFrom(settings);
		base.Description = settings.Description;
		base.SigningCertificate = settings.SigningCertificate;
		m_ProviderUri = settings.ProviderUri;
		m_ProviderSignOutUri = settings.ProviderSignOutUri;
		m_ProviderRealm = settings.DefaultProviderRealm;
		m_ProviderRealms = new Dictionary<Uri, string>(settings.ProviderRealms);
		m_ClaimProviderName = settings.ClaimProviderName;
	}

	public bool IsInUse()
	{
		bool flag = false;
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		foreach (SPWebApplication webApplication in localOrThrow.Services.GetValue<SPWebService>(string.Empty).WebApplications)
		{
			foreach (SPIisSettings value in webApplication.IisSettings.Values)
			{
				if (value.GetTrustedAuthenticationProvider(Name) != null)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (!flag)
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			SPTrustedClaimProviderDefinition sPTrustedClaimProviderDefinition = null;
			foreach (SPClaimProviderDefinition claimProvider in local.ClaimProviders)
			{
				if (claimProvider is SPTrustedClaimProviderDefinition { TrustedLoginProviderName: not null } sPTrustedClaimProviderDefinition2 && string.Equals(Name, sPTrustedClaimProviderDefinition2.TrustedLoginProviderName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	public override void Delete()
	{
		if (IsInUse())
		{
			throw new InvalidOperationException(SPResource.GetString("TrustedProviderCannotDeleteIsInUse"));
		}
		base.Delete();
	}

	public override void Update()
	{
		base.Update();
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		local.Update();
	}

	public void AddCustomClaimProvider(SPClaimProviderDefinitionArguments arguments)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		SPClaimProviderDefinition sPClaimProviderDefinition = null;
		try
		{
			sPClaimProviderDefinition = new SPClaimProviderDefinition(arguments);
			if (!sPClaimProviderDefinition.IsValid)
			{
				sPClaimProviderDefinition = null;
			}
		}
		catch (SPClaimProviderException)
		{
			sPClaimProviderDefinition = null;
		}
		catch (MissingMethodException)
		{
			sPClaimProviderDefinition = null;
		}
		if (sPClaimProviderDefinition == null)
		{
			sPClaimProviderDefinition = new SPTrustedClaimProviderDefinition(arguments, this);
		}
		if (sPClaimProviderDefinition != null)
		{
			sPClaimProviderDefinition.IsUsedByDefault = false;
			sPClaimProviderDefinition.IsVisible = true;
			sPClaimProviderDefinition.IsEnabled = true;
			m_ClaimProviderName = sPClaimProviderDefinition.ClaimProvider.Name;
			m_ClaimProvider = null;
			local.AddClaimProvider(sPClaimProviderDefinition);
			local.Update();
		}
		Update();
	}
}
