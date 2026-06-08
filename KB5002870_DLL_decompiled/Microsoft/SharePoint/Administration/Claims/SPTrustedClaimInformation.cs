using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Administration.Claims;

internal class SPTrustedClaimInformation : SPAutoSerializingObject
{
	[Persisted]
	private List<string> m_ClaimTypes;

	[Persisted]
	private string m_IdentityClaimType;

	[Persisted]
	private Dictionary<string, SPTrustedClaimTypeInformation> m_ClaimTypeInformation;

	internal IEnumerable<string> ClaimTypes => m_ClaimTypes;

	internal bool HasClaimTypeInformation => m_ClaimTypeInformation.Values.Count > 0;

	internal IEnumerable<SPTrustedClaimTypeInformation> ClaimTypeInformation => m_ClaimTypeInformation.Values;

	internal SPTrustedClaimTypeInformation IdentityClaimTypeInformation => m_ClaimTypeInformation[m_IdentityClaimType];

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedClaimInformation()
	{
	}

	public SPTrustedClaimInformation(string[] claimTypes, string identityClaimType)
		: this(claimTypes, new SPTrustedClaimTypeInformation(identityClaimType, identityClaimType))
	{
	}

	public SPTrustedClaimInformation(string[] claimTypes, SPTrustedClaimTypeInformation identityClaimType)
	{
		if (claimTypes == null)
		{
			throw new ArgumentNullException("claimTypes");
		}
		if (claimTypes.Length == 0)
		{
			throw new ArgumentException(null, "claimTypes");
		}
		if (identityClaimType == null)
		{
			throw new ArgumentNullException("identityClaimType");
		}
		if (identityClaimType.AcceptOnlyKnownClaimValues)
		{
			throw new ArgumentException(null, "identityClaimType");
		}
		m_ClaimTypes = new List<string>(claimTypes);
		if (!m_ClaimTypes.Contains(identityClaimType.InputClaimType))
		{
			throw new ArgumentException(null, "identityClaimType");
		}
		m_IdentityClaimType = identityClaimType.InputClaimType;
		m_ClaimTypeInformation = new Dictionary<string, SPTrustedClaimTypeInformation>();
		m_ClaimTypeInformation.Add(identityClaimType.InputClaimType, identityClaimType);
		identityClaimType.SetIdentityClaimStatus(value: true);
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		if (m_ClaimTypeInformation.ContainsKey(m_IdentityClaimType))
		{
			m_ClaimTypeInformation[m_IdentityClaimType].SetIdentityClaimStatus(value: true);
		}
	}

	internal void AddClaimTypeInformation(SPTrustedClaimTypeInformation claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (!m_ClaimTypes.Contains(claimType.InputClaimType))
		{
			throw new ArgumentException(SPResource.GetString("TrustedProviderClaimTypeIsNotIncomindClaimType", claimType.InputClaimType), "claimType");
		}
		if (m_ClaimTypeInformation.ContainsKey(claimType.InputClaimType))
		{
			throw new ArgumentException(SPResource.GetString("TrustedProviderAlreadyHasClaimTypeInformation", claimType.InputClaimType), "claimType");
		}
		if (claimType.IsIdentityClaim)
		{
			throw new ArgumentException(null, "claimType");
		}
		m_ClaimTypeInformation[claimType.InputClaimType] = claimType;
	}

	internal SPTrustedClaimTypeInformation GetClaimTypeInformationFromInputClaimType(string inputClaimType)
	{
		SPTrustedClaimTypeInformation result = null;
		if (inputClaimType == null)
		{
			throw new ArgumentNullException("inputClaimType");
		}
		if (string.IsNullOrEmpty(inputClaimType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "inputClaimType");
		}
		if (m_ClaimTypeInformation.ContainsKey(inputClaimType))
		{
			result = m_ClaimTypeInformation[inputClaimType];
		}
		return result;
	}

	internal SPTrustedClaimTypeInformation GetClaimTypeInformationFromMappedClaimType(string mappedClaimType)
	{
		SPTrustedClaimTypeInformation result = null;
		if (mappedClaimType == null)
		{
			throw new ArgumentNullException("mappedClaimType");
		}
		if (string.IsNullOrEmpty(mappedClaimType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "mappedClaimTypee");
		}
		foreach (SPTrustedClaimTypeInformation value in m_ClaimTypeInformation.Values)
		{
			if (string.Equals(value.MappedClaimType, mappedClaimType, StringComparison.Ordinal))
			{
				result = value;
				break;
			}
		}
		return result;
	}

	internal void RemoveClaimTypeInformation(string inputClaimType)
	{
		if (inputClaimType == null)
		{
			throw new ArgumentNullException("inputClaimType");
		}
		if (string.IsNullOrEmpty(inputClaimType))
		{
			throw new ArgumentException(null, "inputClaimType");
		}
		if (m_ClaimTypeInformation.ContainsKey(inputClaimType))
		{
			if (m_ClaimTypeInformation[inputClaimType].IsIdentityClaim)
			{
				throw new ArgumentException(null, "inputClaimType");
			}
			m_ClaimTypeInformation.Remove(inputClaimType);
		}
	}

	internal void ClearClaimTypeInfo()
	{
		SPTrustedClaimTypeInformation identityClaimTypeInformation = IdentityClaimTypeInformation;
		m_ClaimTypeInformation.Clear();
		m_ClaimTypeInformation[identityClaimTypeInformation.InputClaimType] = identityClaimTypeInformation;
	}

	internal void CopyFrom(SPTrustedLoginProvider settings)
	{
		if (!IdentityClaimTypeInformation.Equals(settings.IdentityClaimTypeInformation))
		{
			throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly"), "settings");
		}
		ClearClaimTypeInfo();
		foreach (SPTrustedClaimTypeInformation item in settings.ClaimTypeInformation)
		{
			if (!m_ClaimTypeInformation.ContainsKey(item.InputClaimType))
			{
				m_ClaimTypeInformation[item.InputClaimType] = item;
			}
		}
	}
}
