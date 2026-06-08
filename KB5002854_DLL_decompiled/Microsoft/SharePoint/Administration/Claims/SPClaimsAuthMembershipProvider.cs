using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.Security;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPClaimsAuthMembershipProvider : MembershipProvider
{
	private string m_Name = string.Empty;

	public override string Name => m_Name;

	public override string ApplicationName
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public override bool EnablePasswordReset => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().EnablePasswordReset;

	public override bool EnablePasswordRetrieval => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().EnablePasswordRetrieval;

	public override int MaxInvalidPasswordAttempts => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().MaxInvalidPasswordAttempts;

	public override int MinRequiredPasswordLength => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().MinRequiredPasswordLength;

	public override int MinRequiredNonAlphanumericCharacters => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().MinRequiredNonAlphanumericCharacters;

	public override int PasswordAttemptWindow => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().PasswordAttemptWindow;

	public override MembershipPasswordFormat PasswordFormat => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().PasswordFormat;

	public override string PasswordStrengthRegularExpression => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().PasswordStrengthRegularExpression;

	public override bool RequiresQuestionAndAnswer => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().RequiresQuestionAndAnswer;

	public override bool RequiresUniqueEmail => SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().RequiresUniqueEmail;

	public override void Initialize(string name, NameValueCollection config)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		m_Name = name;
	}

	public override bool ChangePassword(string name, string oldPwd, string newPwd)
	{
		name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ChangePassword(name, oldPwd, newPwd);
	}

	public override bool ChangePasswordQuestionAndAnswer(string name, string password, string newPwdQuestion, string newPwdAnswer)
	{
		name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ChangePasswordQuestionAndAnswer(name, password, newPwdQuestion, newPwdAnswer);
	}

	public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
	{
		username = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(username);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().CreateUser(username, password, email, passwordQuestion, passwordAnswer, isApproved, providerUserKey, out status);
	}

	public override bool DeleteUser(string name, bool deleteAllRelatedData)
	{
		name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().DeleteUser(name, deleteAllRelatedData);
	}

	public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
	{
		throw new NotImplementedException();
	}

	public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
	{
		throw new NotImplementedException();
	}

	public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
	{
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetAllUsers(pageIndex, pageSize, out totalRecords);
	}

	public override int GetNumberOfUsersOnline()
	{
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetNumberOfUsersOnline();
	}

	public override string GetPassword(string name, string answer)
	{
		name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetPassword(name, answer);
	}

	public override MembershipUser GetUser(object userId, bool userIsOnline)
	{
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetUser(userId, userIsOnline);
	}

	public override MembershipUser GetUser(string name, bool userIsOnline)
	{
		throw new NotImplementedException();
	}

	public override string GetUserNameByEmail(string email)
	{
		throw new NotImplementedException();
	}

	public override string ResetPassword(string name, string answer)
	{
		name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ResetPassword(name, answer);
	}

	public override bool UnlockUser(string userName)
	{
		userName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(userName);
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().UnlockUser(userName);
	}

	public override void UpdateUser(MembershipUser user)
	{
		SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().UpdateUser(user);
	}

	public override bool ValidateUser(string name, string password)
	{
		return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ValidateUser(name, password);
	}
}
