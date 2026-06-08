using System.DirectoryServices;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "PrincipalInfo", ServerTypeId = "{c88e4d2e-768d-4065-9da4-d2880e08733e}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPPrincipalInfo
{
	private MatchType m_matchType;

	private SPPrincipalType m_principalType;

	private string m_loginName;

	private int m_principalId;

	private string m_email;

	private string m_mobile;

	private string m_sip;

	private string m_displayName;

	private string m_department;

	private string m_jobTitle;

	private bool m_isShareByEmailGuestUser;

	private string m_sid;

	private string m_userPrincipalName;

	private string m_otherMail;

	internal string SID
	{
		get
		{
			return m_sid;
		}
		set
		{
			m_sid = value;
		}
	}

	internal MatchType MatchType
	{
		get
		{
			return m_matchType;
		}
		set
		{
			m_matchType = value;
		}
	}

	internal string UserPrincipalName => m_userPrincipalName;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT be a combination of more than one member of the PrincipalType enumeration. It MUST NOT be PrincipalType.All.", FixedId = "1")]
	[ClientCallable]
	public SPPrincipalType PrincipalType => m_principalType;

	[ClientCallable]
	public string LoginName => m_loginName;

	public bool IsSharePointGroup => PrincipalType == SPPrincipalType.SharePointGroup;

	[ClientCallable]
	public int PrincipalId => m_principalId;

	[ClientCallable]
	public string Email => m_email;

	[ClientCallable]
	public string SIPAddress => m_sip;

	[ClientCallable]
	public string Mobile => m_mobile;

	[ClientCallable]
	public string DisplayName => m_displayName;

	[ClientCallable]
	public string Department => m_department;

	[ClientCallable]
	public string JobTitle => m_jobTitle;

	internal bool IsShareByEmailGuestUser => m_isShareByEmailGuestUser;

	internal string OtherMails => m_otherMail;

	internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle)
		: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser: false)
	{
	}

	internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, string sid)
		: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser: false, sid)
	{
	}

	internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, bool isShareByEmailGuestUser)
		: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser, null)
	{
	}

	internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, bool isShareByEmailGuestUser, string sid)
		: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser, sid, null)
	{
	}

	internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, bool isShareByEmailGuestUser, string sid, string userPrincipalName, string otherMail = null)
	{
		m_matchType = matchType;
		m_principalType = principalType;
		m_loginName = loginName;
		m_principalId = principalId;
		m_email = email;
		m_sip = sip;
		m_mobile = mobile;
		m_displayName = displayName;
		m_department = department;
		m_jobTitle = jobTitle;
		m_isShareByEmailGuestUser = isShareByEmailGuestUser;
		m_sid = sid;
		m_userPrincipalName = userPrincipalName;
		m_otherMail = otherMail;
	}

	internal static SPPrincipalInfo CreateFromMembershipUser(MatchType matchType, string loginName, MembershipUser membershipUser, int principalId)
	{
		return new SPPrincipalInfo(matchType, SPPrincipalType.User, loginName, principalId, membershipUser.Email, string.Empty, string.Empty, membershipUser.UserName, string.Empty, string.Empty);
	}

	internal static SPPrincipalInfo CreateFromAccountName(MatchType matchType, SPPrincipalType principalType, string loginName, SPPrincipal principal)
	{
		return new SPPrincipalInfo(matchType, principalType, loginName, principal?.ID ?? (-1), string.Empty, string.Empty, string.Empty, (principal == null) ? loginName : principal.Name, string.Empty, string.Empty);
	}

	internal static SPPrincipalInfo CreateFromSPUser(SPUser user)
	{
		return new SPPrincipalInfo(MatchType.AccountName, user.PrincipalType, user.LoginName, user.ID, user.Email, string.Empty, string.Empty, user.Name, string.Empty, string.Empty, user.IsShareByEmailGuestUser);
	}

	internal static SPPrincipalInfo CreateFromResultPropertyCollection(MatchType matchType, SPPrincipalType principalType, string accountName, ResultPropertyCollection props, SPUser user)
	{
		string stringProp = SPLDAP.GetStringProp(props, "mail");
		string stringProp2 = SPLDAP.GetStringProp(props, "mobile");
		string text = SPLDAP.GetStringProp(props, "displayName");
		if (string.IsNullOrEmpty(text))
		{
			text = accountName;
		}
		byte[] array = SPLDAP.GetObjectProp(props, "objectSID") as byte[];
		return new SPPrincipalInfo(matchType, principalType, accountName, user?.ID ?? (-1), stringProp, SPLDAP.GetStringPropInProxyAddress(props, "sip:"), stringProp2, text, SPLDAP.GetStringProp(props, "department"), SPLDAP.GetStringProp(props, "title"), isShareByEmailGuestUser: false, (array == null) ? "" : SPGlobal.ConvertSidToStringSid(array), SPLDAP.GetStringProp(props, "userPrincipalName"));
	}

	internal static SPPrincipalInfo CreateFromADResult(MatchType matchType, SPPrincipalType principalType, PeopleEditor.SearchedADResult adResult)
	{
		ResultPropertyCollection aDResult = adResult.ADResult;
		string text = SPLDAP.GetStringProp(aDResult, "displayName");
		if (string.IsNullOrEmpty(text))
		{
			text = adResult.AccountName;
		}
		byte[] array = SPLDAP.GetObjectProp(aDResult, "objectSID") as byte[];
		return new SPPrincipalInfo(matchType, principalType, adResult.AccountName, string.IsNullOrEmpty(adResult.SPUserID) ? (-1) : int.Parse(adResult.SPUserID, CultureInfo.InvariantCulture), SPLDAP.GetStringProp(aDResult, "mail"), SPLDAP.GetStringPropInProxyAddress(aDResult, "sip:"), SPLDAP.GetStringProp(aDResult, "mobile"), text, SPLDAP.GetStringProp(aDResult, "department"), SPLDAP.GetStringProp(aDResult, "title"), isShareByEmailGuestUser: false, (array == null) ? "" : SPGlobal.ConvertSidToStringSid(array), SPLDAP.GetStringProp(aDResult, "userPrincipalName"));
	}
}
