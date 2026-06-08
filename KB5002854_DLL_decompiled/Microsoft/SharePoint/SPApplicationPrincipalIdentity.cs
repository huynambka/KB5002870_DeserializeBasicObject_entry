using System;
using System.Security.Principal;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPApplicationPrincipalIdentity : IIdentity
{
	private IIdentity m_identity;

	private SPUserToken m_delegatedUserToken;

	private SPUserToken m_applicationPrincipalUserToken;

	private SPApplicationPrincipalInfoFromUserInfoTable m_appPrincipalInfo;

	private ClientExternalApplicationRequestToken m_requestToken;

	private byte[] m_systemId;

	public string AuthenticationType => m_identity.AuthenticationType;

	public bool IsAuthenticated => m_identity.IsAuthenticated;

	public string Name => m_identity.Name;

	public string LoginName
	{
		get
		{
			if (m_identity is WindowsIdentity)
			{
				return m_identity.Name;
			}
			return SPUtility.FormatAccountName(m_identity.Name);
		}
	}

	public byte[] SystemId
	{
		get
		{
			if (m_systemId == null)
			{
				if (m_identity is WindowsIdentity)
				{
					m_systemId = SPSecurity.GetSidFromAccountName(m_identity.Name);
				}
				else
				{
					m_systemId = SPUtility.GetBinaryUserId(SPUtility.FormatAccountName(m_identity.Name));
				}
			}
			return m_systemId;
		}
	}

	public SPUserToken DelegatedUserToken => m_delegatedUserToken;

	public SPUserToken UserToken => m_applicationPrincipalUserToken;

	public ClientExternalApplicationRequestToken RequestToken => m_requestToken;

	internal SPApplicationPrincipalIdentity(IIdentity applicationPrincipalIdentity, SPUserToken applicationPrincipalUserToken, SPUserToken delegatedUserToken, SPApplicationPrincipalInfoFromUserInfoTable appPrincipalInfo, ClientExternalApplicationRequestToken requestToken)
	{
		if (applicationPrincipalIdentity == null)
		{
			throw new ArgumentNullException("applicationPrincipalIdentity");
		}
		if (applicationPrincipalUserToken == null)
		{
			throw new ArgumentNullException("applicationPrincipalUserToken");
		}
		if (delegatedUserToken == null)
		{
			throw new ArgumentNullException("delegatedUserToken");
		}
		if (appPrincipalInfo == null)
		{
			throw new ArgumentNullException("appPrincipalInfo");
		}
		if (requestToken == null)
		{
			throw new ArgumentNullException("requestToken");
		}
		m_identity = applicationPrincipalIdentity;
		m_applicationPrincipalUserToken = applicationPrincipalUserToken;
		m_delegatedUserToken = delegatedUserToken;
		m_appPrincipalInfo = appPrincipalInfo;
		m_requestToken = requestToken;
	}

	internal ApplicationPrincipalInfo ConvertToUnmanaged()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		return new ApplicationPrincipalInfo
		{
			bAppUserIsActive = (short)(m_appPrincipalInfo.IsActive ? 1 : 0),
			bstrAppUserEmail = m_appPrincipalInfo.Email,
			bstrAppUserLogin = LoginName,
			bstrAppUserTitle = m_appPrincipalInfo.Title,
			lAppUserFlags = m_appPrincipalInfo.Flags,
			lUserId = m_appPrincipalInfo.Id,
			varAppUserStsToken = m_appPrincipalInfo.STSToken,
			varAppUserUserToken = UserToken.BinaryToken
		};
	}
}
