using System;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAce<T>
{
	private static readonly int MaximumDisplayNameLength = 512;

	internal string m_DisplayName;

	private string m_PrincipalName;

	private T m_GrantRightsMask;

	private T m_DenyRightsMask;

	private byte[] m_BinaryId;

	private SPIdentifierType m_BinaryIdType;

	private string m_Id;

	public T DenyRightsMask
	{
		get
		{
			return m_DenyRightsMask;
		}
		set
		{
			m_DenyRightsMask = value;
		}
	}

	public T GrantRightsMask
	{
		get
		{
			return m_GrantRightsMask;
		}
		set
		{
			m_GrantRightsMask = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (IsWindowsAuthenticationMode)
			{
				string text = null;
				try
				{
					text = SPUtility.GetFullNameFromLoginEx(PrincipalName, out var _);
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(text) && !SPUtility.StsCompareStrings(m_DisplayName, text))
				{
					ULS.SendTraceTag(1630615140u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce DisplayName found {0} display name renamed to {1}. Using new display name.", m_DisplayName, text);
					m_DisplayName = text;
				}
			}
			else if (SPClaimEncodingManager.IsEncodedClaim(m_PrincipalName))
			{
				string text2 = null;
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(m_PrincipalName);
				if (sPClaim != null)
				{
					if (SPActiveDirectoryClaimProvider.IsUserClaim(sPClaim))
					{
						try
						{
							text2 = SPUtility.GetFullNameFromLoginEx(sPClaim.Value, out var _);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1718448182u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce encoded user claim {0} cannot be resolved. {1}", m_PrincipalName, ex.ToString());
							text2 = sPClaim.Value;
						}
					}
					else if (SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(sPClaim))
					{
						NTAccount nTAccount = null;
						try
						{
							SecurityIdentifier securityIdentifier = new SecurityIdentifier(sPClaim.Value);
							nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
							text2 = SPUtility.GetFullNameFromLoginEx(nTAccount.ToString(), out var _);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1718448183u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce encoded security group claim {0} cannot be resolved. {1}", m_PrincipalName, ex2.ToString());
							if (null != nTAccount)
							{
								text2 = nTAccount.ToString();
							}
						}
					}
					else if (SPSystemClaimProvider.IsFarmClaim(sPClaim))
					{
						text2 = SPSystemClaimProvider.GetFarmClaimDisplayValue(sPClaim);
					}
					else if (object.Equals(sPClaim, SPAllUserClaimProvider.CreateAuthenticatedUserClaim(authenticated: true)))
					{
						text2 = SPResource.GetString("AllUsersAuthenticatedClaimValue");
					}
					else if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.IdentityProvider))
					{
						text2 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { sPClaim.Value });
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = m_PrincipalName;
				}
				m_DisplayName = text2;
			}
			return m_DisplayName;
		}
		set
		{
			if (value != null && value.Length > MaximumDisplayNameLength)
			{
				throw new ArgumentException();
			}
			m_DisplayName = value;
		}
	}

	internal string Id => m_Id;

	public bool IsWindowsAuthenticationMode => SPIdentifierType.SecurityIdentifier == m_BinaryIdType;

	public string PrincipalName
	{
		get
		{
			if (IsWindowsAuthenticationMode)
			{
				string text = null;
				try
				{
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(RawSid, 0);
					NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
					text = nTAccount.ToString();
				}
				catch (IdentityNotMappedException ex)
				{
					ULS.SendTraceTag(1647539555u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce PrincipalName {0} cannot be resolved. This ACE will not be effective. {1}", m_PrincipalName, ex.ToString());
				}
				if (text != null && !SPUtility.StsCompareStrings(m_PrincipalName, text))
				{
					ULS.SendTraceTag(1630615141u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce PrincipalName found {0} account renamed to {1}. Using new name.", m_PrincipalName, text);
					m_PrincipalName = text;
				}
			}
			return m_PrincipalName;
		}
	}

	public byte[] RawSid
	{
		get
		{
			byte[] result = null;
			if (IsWindowsAuthenticationMode)
			{
				result = m_BinaryId;
			}
			return result;
		}
	}

	internal string StringSid
	{
		get
		{
			string result = null;
			if (RawSid != null)
			{
				result = SPGlobal.ConvertSidToStringSid(RawSid);
			}
			return result;
		}
	}

	public byte[] BinaryId => m_BinaryId;

	public SPIdentifierType BinaryIdType => m_BinaryIdType;

	internal SPAce(string principalName, string displayName, SPIdentifierType identifierType, byte[] identifier)
	{
		if (identifier == null)
		{
			throw new ArgumentNullException("identifier");
		}
		if (identifierType != SPIdentifierType.SecurityIdentifier && SPIdentifierType.UserKey != identifierType)
		{
			throw new ArgumentException(null, "identifierType");
		}
		m_PrincipalName = principalName.ToLowerInvariant();
		m_DisplayName = displayName;
		m_BinaryIdType = identifierType;
		m_BinaryId = identifier;
		StringBuilder stringBuilder = new StringBuilder(m_BinaryId.Length * 2);
		for (int i = 0; i < m_BinaryId.Length; i++)
		{
			stringBuilder.AppendFormat("{0:X2}", m_BinaryId[i]);
		}
		m_Id = stringBuilder.ToString();
	}
}
