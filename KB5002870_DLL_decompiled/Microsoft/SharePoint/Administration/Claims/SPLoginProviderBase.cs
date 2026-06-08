using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("3F7E3481-64A3-4610-A94F-8DBD66385217")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPLoginProviderBase : SPTrustedProviderBase
{
	[Persisted]
	private SPTrustedClaimInformation m_ClaimInformation;

	private SPTrustedClaimProvider m_ClaimProvider;

	public SPTrustedClaimTypeInformation IdentityClaimTypeInformation => m_ClaimInformation.IdentityClaimTypeInformation;

	internal virtual SPClaimProvider ClaimProvider
	{
		get
		{
			m_ClaimProvider = new SPTrustedClaimProvider(Name, m_ClaimInformation);
			return m_ClaimProvider;
		}
	}

	internal SPTrustedClaimInformation ClaimInformation
	{
		get
		{
			return m_ClaimInformation;
		}
		set
		{
			m_ClaimInformation = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal SPLoginProviderBase()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal SPLoginProviderBase(SPPersistedObject parent, string name, string description, bool isLocalIssuer)
		: base(parent, name, description, isLocalIssuer)
	{
	}

	internal SPLoginProviderBase(SPPersistedObject parent, string name, string description)
		: base(parent, name, description)
	{
	}

	internal SPLoginProviderBase(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
		: base(parent, name, description, metadataEndPoint)
	{
	}

	internal SPLoginProviderBase(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
		: base(parent, name, description, certificate)
	{
	}

	public SPTrustedClaimTypeInformation GetClaimTypeInformationFromInputClaimType(string inputClaimType)
	{
		return ClaimInformation.GetClaimTypeInformationFromInputClaimType(inputClaimType);
	}

	public void AddClaimTypeInformation(SPTrustedClaimTypeInformation claimType)
	{
		ClaimInformation.AddClaimTypeInformation(claimType);
	}

	public SPTrustedClaimTypeInformation GetClaimTypeInformationFromMappedClaimType(string mappedClaimType)
	{
		return ClaimInformation.GetClaimTypeInformationFromMappedClaimType(mappedClaimType);
	}

	public void RemoveClaimTypeInformation(string inputClaimType)
	{
		ClaimInformation.RemoveClaimTypeInformation(inputClaimType);
	}
}
