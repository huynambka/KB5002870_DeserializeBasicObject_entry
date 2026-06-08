using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Administration.UserLicensing;

[Guid("C8980A5C-4D40-4b1e-B6D0-C0742CB3E1DB")]
internal sealed class SPLicenseClaimInfo : SPAutoSerializingObject, IComparable
{
	[Persisted]
	private Guid m_id;

	[Persisted]
	private string m_claimType;

	[Persisted]
	private string m_valueType;

	[Persisted]
	private string m_value;

	[Persisted]
	private string m_originalIssuer;

	[Persisted]
	private string m_friendlyName;

	internal Guid ID => m_id;

	internal string ClaimType => m_claimType;

	internal string ValueType => m_valueType;

	internal string Value => m_value;

	internal string OriginalIssuer => m_originalIssuer;

	internal string FriendlyName => m_friendlyName;

	public SPLicenseClaimInfo()
	{
	}

	internal SPLicenseClaimInfo(SPClaim claim, string friendlyName)
	{
		m_id = Guid.NewGuid();
		m_friendlyName = friendlyName;
		m_value = claim.Value;
		m_originalIssuer = claim.OriginalIssuer;
		m_valueType = claim.ValueType;
		m_claimType = claim.ClaimType;
	}

	internal SPLicenseClaimInfo(string value, string valueType, string claimType, string originalIssuer, string friendlyName)
	{
		m_id = Guid.NewGuid();
		m_friendlyName = friendlyName;
		m_value = value;
		m_originalIssuer = originalIssuer;
		m_valueType = valueType;
		m_claimType = claimType;
	}

	public int CompareTo(object obj)
	{
		SPLicenseClaimInfo sPLicenseClaimInfo = obj as SPLicenseClaimInfo;
		if (Equals(obj))
		{
			return 0;
		}
		return m_id.CompareTo(sPLicenseClaimInfo.m_id);
	}

	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is SPLicenseClaimInfo sPLicenseClaimInfo)
		{
			result = SPClaimTypes.Equals(ClaimType, sPLicenseClaimInfo.ClaimType) && SPClaimValueTypes.Equals(ValueType, sPLicenseClaimInfo.ValueType) && string.Equals(Value, sPLicenseClaimInfo.Value, StringComparison.Ordinal) && SPOriginalIssuers.Equals(OriginalIssuer, sPLicenseClaimInfo.OriginalIssuer);
		}
		return result;
	}

	public override int GetHashCode()
	{
		string text = ClaimType + Value + ValueType + OriginalIssuer;
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return text.GetHashCode();
	}
}
