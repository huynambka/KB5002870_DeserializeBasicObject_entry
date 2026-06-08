using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.Security;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001DE1 RID: 7649
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPClaimsAuthMembershipProvider : MembershipProvider
	{
		// Token: 0x17005B2A RID: 23338
		// (get) Token: 0x06012E3A RID: 77370 RVA: 0x0074501D File Offset: 0x0074321D
		public override string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x06012E3B RID: 77371 RVA: 0x00745025 File Offset: 0x00743225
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
			this.m_Name = name;
		}

		// Token: 0x17005B2B RID: 23339
		// (get) Token: 0x06012E3C RID: 77372 RVA: 0x0074504A File Offset: 0x0074324A
		// (set) Token: 0x06012E3D RID: 77373 RVA: 0x00745052 File Offset: 0x00743252
		public override string ApplicationName
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17005B2C RID: 23340
		// (get) Token: 0x06012E3E RID: 77374 RVA: 0x0074505B File Offset: 0x0074325B
		public override bool EnablePasswordReset
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().EnablePasswordReset;
			}
		}

		// Token: 0x17005B2D RID: 23341
		// (get) Token: 0x06012E3F RID: 77375 RVA: 0x00745067 File Offset: 0x00743267
		public override bool EnablePasswordRetrieval
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().EnablePasswordRetrieval;
			}
		}

		// Token: 0x17005B2E RID: 23342
		// (get) Token: 0x06012E40 RID: 77376 RVA: 0x00745073 File Offset: 0x00743273
		public override int MaxInvalidPasswordAttempts
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().MaxInvalidPasswordAttempts;
			}
		}

		// Token: 0x17005B2F RID: 23343
		// (get) Token: 0x06012E41 RID: 77377 RVA: 0x0074507F File Offset: 0x0074327F
		public override int MinRequiredPasswordLength
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().MinRequiredPasswordLength;
			}
		}

		// Token: 0x17005B30 RID: 23344
		// (get) Token: 0x06012E42 RID: 77378 RVA: 0x0074508B File Offset: 0x0074328B
		public override int MinRequiredNonAlphanumericCharacters
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().MinRequiredNonAlphanumericCharacters;
			}
		}

		// Token: 0x17005B31 RID: 23345
		// (get) Token: 0x06012E43 RID: 77379 RVA: 0x00745097 File Offset: 0x00743297
		public override int PasswordAttemptWindow
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().PasswordAttemptWindow;
			}
		}

		// Token: 0x17005B32 RID: 23346
		// (get) Token: 0x06012E44 RID: 77380 RVA: 0x007450A3 File Offset: 0x007432A3
		public override MembershipPasswordFormat PasswordFormat
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().PasswordFormat;
			}
		}

		// Token: 0x17005B33 RID: 23347
		// (get) Token: 0x06012E45 RID: 77381 RVA: 0x007450AF File Offset: 0x007432AF
		public override string PasswordStrengthRegularExpression
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().PasswordStrengthRegularExpression;
			}
		}

		// Token: 0x17005B34 RID: 23348
		// (get) Token: 0x06012E46 RID: 77382 RVA: 0x007450BB File Offset: 0x007432BB
		public override bool RequiresQuestionAndAnswer
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().RequiresQuestionAndAnswer;
			}
		}

		// Token: 0x17005B35 RID: 23349
		// (get) Token: 0x06012E47 RID: 77383 RVA: 0x007450C7 File Offset: 0x007432C7
		public override bool RequiresUniqueEmail
		{
			get
			{
				return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().RequiresUniqueEmail;
			}
		}

		// Token: 0x06012E48 RID: 77384 RVA: 0x007450D3 File Offset: 0x007432D3
		public override bool ChangePassword(string name, string oldPwd, string newPwd)
		{
			name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ChangePassword(name, oldPwd, newPwd);
		}

		// Token: 0x06012E49 RID: 77385 RVA: 0x007450EA File Offset: 0x007432EA
		public override bool ChangePasswordQuestionAndAnswer(string name, string password, string newPwdQuestion, string newPwdAnswer)
		{
			name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ChangePasswordQuestionAndAnswer(name, password, newPwdQuestion, newPwdAnswer);
		}

		// Token: 0x06012E4A RID: 77386 RVA: 0x00745104 File Offset: 0x00743304
		public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
		{
			username = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(username);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().CreateUser(username, password, email, passwordQuestion, passwordAnswer, isApproved, providerUserKey, out status);
		}

		// Token: 0x06012E4B RID: 77387 RVA: 0x00745130 File Offset: 0x00743330
		public override bool DeleteUser(string name, bool deleteAllRelatedData)
		{
			name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().DeleteUser(name, deleteAllRelatedData);
		}

		// Token: 0x06012E4C RID: 77388 RVA: 0x00745146 File Offset: 0x00743346
		public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012E4D RID: 77389 RVA: 0x0074514D File Offset: 0x0074334D
		public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012E4E RID: 77390 RVA: 0x00745154 File Offset: 0x00743354
		public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
		{
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetAllUsers(pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06012E4F RID: 77391 RVA: 0x00745163 File Offset: 0x00743363
		public override int GetNumberOfUsersOnline()
		{
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetNumberOfUsersOnline();
		}

		// Token: 0x06012E50 RID: 77392 RVA: 0x0074516F File Offset: 0x0074336F
		public override string GetPassword(string name, string answer)
		{
			name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetPassword(name, answer);
		}

		// Token: 0x06012E51 RID: 77393 RVA: 0x00745185 File Offset: 0x00743385
		public override MembershipUser GetUser(object userId, bool userIsOnline)
		{
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().GetUser(userId, userIsOnline);
		}

		// Token: 0x06012E52 RID: 77394 RVA: 0x00745193 File Offset: 0x00743393
		public override MembershipUser GetUser(string name, bool userIsOnline)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012E53 RID: 77395 RVA: 0x0074519A File Offset: 0x0074339A
		public override string GetUserNameByEmail(string email)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012E54 RID: 77396 RVA: 0x007451A1 File Offset: 0x007433A1
		public override string ResetPassword(string name, string answer)
		{
			name = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(name);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ResetPassword(name, answer);
		}

		// Token: 0x06012E55 RID: 77397 RVA: 0x007451B7 File Offset: 0x007433B7
		public override bool UnlockUser(string userName)
		{
			userName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(userName);
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().UnlockUser(userName);
		}

		// Token: 0x06012E56 RID: 77398 RVA: 0x007451CC File Offset: 0x007433CC
		public override void UpdateUser(MembershipUser user)
		{
			SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().UpdateUser(user);
		}

		// Token: 0x06012E57 RID: 77399 RVA: 0x007451D9 File Offset: 0x007433D9
		public override bool ValidateUser(string name, string password)
		{
			return SPClaimsAuthProviderUtility.GetPassthroughMembershipProvider().ValidateUser(name, password);
		}

		// Token: 0x0400C635 RID: 50741
		private string m_Name = string.Empty;
	}
}
