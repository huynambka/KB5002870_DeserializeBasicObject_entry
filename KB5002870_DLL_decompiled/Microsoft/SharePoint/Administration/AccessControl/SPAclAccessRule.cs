using System;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAclAccessRule<TRightsEnum> : SPAccessRule where TRightsEnum : struct
{
	private string m_Name;

	private string m_Description;

	private bool m_HasIdData;

	private byte[] m_BinaryId;

	private SPIdentifierType m_BinaryIdType;

	private TRightsEnum m_AllowedRights;

	public override string Name => m_Name;

	public override string Description
	{
		get
		{
			if (m_Description != null)
			{
				return m_Description;
			}
			return m_Name;
		}
	}

	public TRightsEnum AllowedRights => m_AllowedRights;

	public override SPObjectRights AllowedObjectRights => new SPAclRights<TRightsEnum>(m_AllowedRights);

	internal string PrincipalName => m_Name;

	internal TRightsEnum GrantRightsMask => m_AllowedRights;

	internal TRightsEnum DenyRightsMask => default(TRightsEnum);

	internal bool HasIdData => m_HasIdData;

	internal byte[] BinaryId => m_BinaryId;

	internal SPIdentifierType BinaryIdType => m_BinaryIdType;

	internal SPAclAccessRule(SPAce<TRightsEnum> ace)
	{
		if (ace == null)
		{
			throw new ArgumentNullException("ace");
		}
		if (0 != (ulong)(object)ace.DenyRightsMask)
		{
			throw new NotSupportedException();
		}
		m_Name = ace.PrincipalName;
		m_Description = ace.DisplayName;
		m_HasIdData = true;
		m_BinaryId = ace.BinaryId;
		m_BinaryIdType = ace.BinaryIdType;
		m_AllowedRights = ace.GrantRightsMask;
	}

	internal SPAclAccessRule(string principalName, TRightsEnum allowedRights)
	{
		if (principalName == null)
		{
			throw new ArgumentNullException("principalName");
		}
		m_Name = principalName;
		m_AllowedRights = allowedRights;
	}

	public SPAclAccessRule(SPClaim claim, TRightsEnum allowedRights)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		m_Name = SPClaimEncodingManager.EncodeClaim(claim);
		m_AllowedRights = allowedRights;
	}

	public SPAclAccessRule(IdentityReference identityReference, TRightsEnum allowedRights)
	{
		if (null == identityReference)
		{
			throw new ArgumentNullException("identityReference");
		}
		NTAccount nTAccount = (NTAccount)identityReference.Translate(typeof(NTAccount));
		SecurityIdentifier securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		m_Name = nTAccount.Value;
		m_BinaryId = new byte[securityIdentifier.BinaryLength];
		securityIdentifier.GetBinaryForm(m_BinaryId, 0);
		m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
		m_AllowedRights = allowedRights;
	}
}
