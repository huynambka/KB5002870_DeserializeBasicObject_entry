using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedClaimTypeInformation : SPAutoSerializingObject
{
	[Persisted]
	private string m_DisplayName;

	[Persisted]
	private string m_InputClaimType;

	[Persisted]
	private string m_MappedClaimType;

	private bool m_IsIdentityClaim;

	[Persisted]
	private bool m_AcceptOnlyKnownClaimValues;

	[Persisted]
	private List<string> m_KnownClaimValues;

	[Persisted]
	private SPMappingAction m_ClaimValueModificationAction;

	[Persisted]
	private string m_ClaimValueModificationArgument;

	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
			}
			m_DisplayName = value;
		}
	}

	public string InputClaimType => m_InputClaimType;

	public string MappedClaimType
	{
		get
		{
			string text = m_MappedClaimType;
			if (text == null)
			{
				text = InputClaimType;
			}
			return text;
		}
		set
		{
			if (IsIdentityClaim)
			{
				throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly"), "value");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
			}
			if (IsClaimTypeReserved(value))
			{
				throw new ArgumentException(null, "value");
			}
			m_MappedClaimType = value;
		}
	}

	public bool IsIdentityClaim => m_IsIdentityClaim;

	public bool AcceptOnlyKnownClaimValues
	{
		get
		{
			return m_AcceptOnlyKnownClaimValues;
		}
		set
		{
			if (IsIdentityClaim)
			{
				throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly"), "value");
			}
			m_AcceptOnlyKnownClaimValues = value;
		}
	}

	public SPMappingAction ClaimValueModificationAction => m_ClaimValueModificationAction;

	public string ClaimValueModificationArgument => m_ClaimValueModificationArgument;

	public IEnumerable<string> KnownClaimValues => m_KnownClaimValues;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedClaimTypeInformation()
	{
	}

	public SPTrustedClaimTypeInformation(string name, string claimType)
		: this(name, claimType, claimType)
	{
	}

	public SPTrustedClaimTypeInformation(string name, string claimType, string mappedClaimType)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "name");
		}
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "claimType");
		}
		if (mappedClaimType == null)
		{
			throw new ArgumentNullException("mappedClaimType");
		}
		if (string.IsNullOrEmpty(mappedClaimType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "mappedClaimType");
		}
		if (IsClaimTypeReserved(mappedClaimType))
		{
			throw new ArgumentException(SPResource.GetString("ClaimTypeIsReserved"), "mappedClaimType");
		}
		if (!SPClaimTypes.IsValid(mappedClaimType))
		{
			throw new ArgumentException(SPResource.GetString("ClaimTypeIsInvalid"), "mappedClaimType");
		}
		m_DisplayName = name;
		m_InputClaimType = claimType;
		m_MappedClaimType = mappedClaimType;
		m_AcceptOnlyKnownClaimValues = false;
		m_KnownClaimValues = new List<string>();
		m_ClaimValueModificationArgument = string.Empty;
	}

	internal void SetIdentityClaimStatus(bool value)
	{
		if (AcceptOnlyKnownClaimValues)
		{
			throw new InvalidOperationException();
		}
		m_IsIdentityClaim = value;
	}

	internal string ApplyClaimValueModificationAction(string claimValue)
	{
		string result = null;
		switch (ClaimValueModificationAction)
		{
		case SPMappingAction.None:
			result = claimValue;
			break;
		case SPMappingAction.Prefix:
			result = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { ClaimValueModificationArgument, claimValue });
			break;
		case SPMappingAction.Suffix:
			result = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { claimValue, ClaimValueModificationArgument });
			break;
		case SPMappingAction.Replace:
			result = ClaimValueModificationArgument;
			break;
		}
		return result;
	}

	public void DisableClaimValueModification()
	{
		m_ClaimValueModificationAction = SPMappingAction.None;
		m_ClaimValueModificationArgument = string.Empty;
	}

	public void SetClaimValueModification(SPMappingAction action, string argument)
	{
		if (IsIdentityClaim)
		{
			throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly"), "value");
		}
		if (action == SPMappingAction.None)
		{
			DisableClaimValueModification();
		}
		else
		{
			if (argument == null)
			{
				throw new ArgumentNullException("argument");
			}
			if (string.IsNullOrEmpty(argument))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "argument");
			}
		}
		m_ClaimValueModificationAction = action;
		m_ClaimValueModificationArgument = argument;
	}

	public void AddKnownClaimValue(string value)
	{
		if (IsIdentityClaim)
		{
			throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly"), "value");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		if (m_KnownClaimValues.Contains(value))
		{
			throw new ArgumentException(null, "value");
		}
		m_KnownClaimValues.Add(value);
	}

	public void RemoveKnownClaimValue(string value)
	{
		if (IsIdentityClaim)
		{
			throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly"), "value");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		if (!m_KnownClaimValues.Contains(value))
		{
			throw new ArgumentException(null, "value");
		}
		m_KnownClaimValues.Remove(value);
	}

	public bool IsKnownClaimValue(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		return m_KnownClaimValues.Contains(value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		bool result = false;
		if (other is SPTrustedClaimTypeInformation sPTrustedClaimTypeInformation && string.Equals(DisplayName, sPTrustedClaimTypeInformation.DisplayName) && string.Equals(InputClaimType, sPTrustedClaimTypeInformation.InputClaimType) && string.Equals(MappedClaimType, sPTrustedClaimTypeInformation.MappedClaimType) && IsIdentityClaim == sPTrustedClaimTypeInformation.m_IsIdentityClaim && AcceptOnlyKnownClaimValues == sPTrustedClaimTypeInformation.AcceptOnlyKnownClaimValues && ClaimValueModificationAction == sPTrustedClaimTypeInformation.ClaimValueModificationAction && string.Equals(ClaimValueModificationArgument, sPTrustedClaimTypeInformation.ClaimValueModificationArgument))
		{
			if (AcceptOnlyKnownClaimValues)
			{
				HashSet<string> hashSet = new HashSet<string>(m_KnownClaimValues);
				if (hashSet.SetEquals(sPTrustedClaimTypeInformation.KnownClaimValues))
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool IsClaimTypeReserved(string claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		bool result = false;
		if (SPClaimTypes.Equals(ClaimTypes.NameIdentifier, claimType) || SPClaimTypes.Equals(SPClaimTypes.DefaultNameClaimType, claimType) || SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claimType) || SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType) || SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType))
		{
			result = true;
		}
		return result;
	}
}
