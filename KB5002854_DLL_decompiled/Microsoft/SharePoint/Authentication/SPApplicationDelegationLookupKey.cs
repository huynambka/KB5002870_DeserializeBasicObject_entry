using System;
using System.Globalization;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationDelegationLookupKey
{
	private SPApplicationDelegationLookupKeyType m_LookupKeyType;

	private SPApplicationDelegationApplicationPrincipal m_ApplicationPrincipal;

	private SPApplicationDelegationUserPrincipal m_UserPrincipal;

	internal SPApplicationDelegationLookupKeyType LookupKeyType => m_LookupKeyType;

	internal SPApplicationDelegationApplicationPrincipal ApplicationPrincipal => m_ApplicationPrincipal;

	internal SPApplicationDelegationUserPrincipal UserPrincipal => m_UserPrincipal;

	internal string DiagnosticString
	{
		get
		{
			string result = null;
			if (SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser == m_LookupKeyType)
			{
				result = string.Format(CultureInfo.InvariantCulture, "LookupKeyType: '{0}', ApplicationPrincipal: '{1}', UserPrincipal: [{2}]", new object[3]
				{
					m_LookupKeyType.ToString(),
					m_ApplicationPrincipal.ToString(),
					m_UserPrincipal.DiagnosticString
				});
			}
			else if (SPApplicationDelegationLookupKeyType.LookupByApplication == m_LookupKeyType)
			{
				result = string.Format(CultureInfo.InvariantCulture, "LookupKeyType: '{0}', ApplicationIdentifier: '{1}'", new object[2]
				{
					m_LookupKeyType.ToString(),
					m_ApplicationPrincipal.ToString()
				});
			}
			else if (m_LookupKeyType == SPApplicationDelegationLookupKeyType.LookupByUser)
			{
				result = string.Format(CultureInfo.InvariantCulture, "LookupKeyType: '{0}', UserIdentifier: [{1}]", new object[2]
				{
					m_LookupKeyType.ToString(),
					m_UserPrincipal.DiagnosticString
				});
			}
			return result;
		}
	}

	private SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType lookupKeyType)
	{
		ValidateLookupKeyType(lookupKeyType);
		m_LookupKeyType = lookupKeyType;
	}

	internal static SPApplicationDelegationLookupKey LookupByUser(SPApplicationDelegationUserPrincipal userPrincipal)
	{
		if (userPrincipal == null)
		{
			throw new ArgumentNullException("userPrincipal");
		}
		SPApplicationDelegationLookupKey sPApplicationDelegationLookupKey = new SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType.LookupByUser);
		sPApplicationDelegationLookupKey.m_UserPrincipal = userPrincipal;
		return sPApplicationDelegationLookupKey;
	}

	internal static SPApplicationDelegationLookupKey LookupByApplication(SPApplicationDelegationApplicationPrincipal applicationPrincipal)
	{
		if (applicationPrincipal == null)
		{
			throw new ArgumentNullException("applicationPrincipal");
		}
		SPApplicationDelegationLookupKey sPApplicationDelegationLookupKey = new SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType.LookupByApplication);
		sPApplicationDelegationLookupKey.m_ApplicationPrincipal = applicationPrincipal;
		return sPApplicationDelegationLookupKey;
	}

	internal static SPApplicationDelegationLookupKey LookupByApplicationAndUser(SPApplicationDelegationApplicationPrincipal applicationPrincipal, SPApplicationDelegationUserPrincipal userPrincipal)
	{
		if (applicationPrincipal == null)
		{
			throw new ArgumentNullException("applicationPrincipal");
		}
		if (userPrincipal == null)
		{
			throw new ArgumentNullException("userPrincipal");
		}
		SPApplicationDelegationLookupKey sPApplicationDelegationLookupKey = new SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser);
		sPApplicationDelegationLookupKey.m_ApplicationPrincipal = applicationPrincipal;
		sPApplicationDelegationLookupKey.m_UserPrincipal = userPrincipal;
		return sPApplicationDelegationLookupKey;
	}

	private static void ValidateLookupKeyType(SPApplicationDelegationLookupKeyType lookupKeyType)
	{
		if (lookupKeyType != SPApplicationDelegationLookupKeyType.LookupByUser && SPApplicationDelegationLookupKeyType.LookupByApplication != lookupKeyType && SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser != lookupKeyType)
		{
			throw new ArgumentOutOfRangeException("lookupKeyType");
		}
	}
}
