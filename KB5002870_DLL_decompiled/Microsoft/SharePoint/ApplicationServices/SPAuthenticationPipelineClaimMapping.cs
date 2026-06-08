using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationServices;

[Guid("8E29F184-C592-49B7-9F1C-0AF01D60A7A1")]
[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAuthenticationPipelineClaimMapping : SPPersistedObject
{
	[Persisted]
	private string m_InternalClaimType;

	[Persisted]
	private string m_ExternalClaimType;

	[Persisted]
	private string m_InternalClaimValue;

	[Persisted]
	private string m_ExternalClaimValue;

	[Persisted]
	private bool m_IsInternalClaimTypeSet;

	[Persisted]
	private bool m_IsExternalClaimTypeSet;

	[Persisted]
	private bool m_IsInternalClaimValueSet;

	[Persisted]
	private bool m_IsExternalClaimValueSet;

	public string InternalClaimType
	{
		get
		{
			return m_InternalClaimType;
		}
		private set
		{
			m_InternalClaimType = value;
		}
	}

	public string ExternalClaimType
	{
		get
		{
			return m_ExternalClaimType;
		}
		private set
		{
			m_ExternalClaimType = value;
		}
	}

	public string InternalClaimValue
	{
		get
		{
			return m_InternalClaimValue;
		}
		private set
		{
			m_InternalClaimValue = value;
		}
	}

	public string ExternalClaimValue
	{
		get
		{
			return m_ExternalClaimValue;
		}
		private set
		{
			m_ExternalClaimValue = value;
		}
	}

	private bool IsInternalClaimTypeSet
	{
		get
		{
			return m_IsInternalClaimTypeSet;
		}
		set
		{
			m_IsInternalClaimTypeSet = value;
		}
	}

	private bool IsInternalClaimValueSet
	{
		get
		{
			return m_IsInternalClaimValueSet;
		}
		set
		{
			m_IsInternalClaimValueSet = value;
		}
	}

	private bool IsExternalClaimTypeSet
	{
		get
		{
			return m_IsExternalClaimTypeSet;
		}
		set
		{
			m_IsExternalClaimTypeSet = value;
		}
	}

	private bool IsExternalClaimValueSet
	{
		get
		{
			return m_IsExternalClaimValueSet;
		}
		set
		{
			m_IsExternalClaimValueSet = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPAuthenticationPipelineClaimMapping()
	{
	}

	internal SPAuthenticationPipelineClaimMapping(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	internal void SetInternalClaimTypeValue(string internalClaimType)
	{
		InternalClaimType = internalClaimType;
		IsInternalClaimTypeSet = true;
	}

	internal void SetInternalClaimValueValue(string internalClaimValue)
	{
		InternalClaimValue = internalClaimValue;
		IsInternalClaimValueSet = true;
	}

	internal void SetExternalClaimTypeValue(string externalClaimType)
	{
		ExternalClaimType = externalClaimType;
		IsExternalClaimTypeSet = true;
	}

	internal void SetExternalClaimValueValue(string externalClaimValue)
	{
		ExternalClaimValue = externalClaimValue;
		IsExternalClaimValueSet = true;
	}

	internal bool IsClaimTransformationToInternalApplicable(Claim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (IsExternalClaimTypeSet && !SPClaimTypes.Equals(ExternalClaimType, claim.ClaimType))
		{
			return false;
		}
		if (IsExternalClaimValueSet && !string.Equals(ExternalClaimValue, claim.Value, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	internal bool IsClaimTransformationToExternalApplicable(Claim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (IsInternalClaimTypeSet && !SPClaimTypes.Equals(InternalClaimType, claim.ClaimType))
		{
			return false;
		}
		if (IsInternalClaimValueSet && !string.Equals(InternalClaimValue, claim.Value, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	internal bool TryClaimTransformationToInternal(Claim claim, out Claim newClaim)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		newClaim = null;
		if (!IsClaimTransformationToInternalApplicable(claim))
		{
			return false;
		}
		string text = claim.ClaimType;
		string text2 = claim.Value;
		if (IsInternalClaimTypeSet)
		{
			text = InternalClaimType;
		}
		if (IsInternalClaimValueSet)
		{
			text2 = InternalClaimValue;
		}
		newClaim = new Claim(text, text2, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
		return true;
	}

	internal bool TryClaimTransformationToExternal(Claim claim, out Claim newClaim)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		newClaim = null;
		if (!IsClaimTransformationToExternalApplicable(claim))
		{
			return false;
		}
		string text = claim.ClaimType;
		string text2 = claim.Value;
		if (IsExternalClaimTypeSet)
		{
			text = ExternalClaimType;
		}
		if (IsExternalClaimValueSet)
		{
			text2 = ExternalClaimValue;
		}
		newClaim = new Claim(text, text2, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
		return true;
	}
}
