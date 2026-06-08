using System;

namespace Microsoft.Office.Project.Server.Library;

[Obsolete("in o15")]
public interface IPjMembershipUser
{
	Guid UserId { get; }

	string UserName { get; }

	string PasswordQuestion { get; }

	string Comment { get; }

	string Email { get; }

	bool IsOnline { get; }

	DateTime LastLoginDate { get; }

	DateTime LastActivityDate { get; }

	bool IsLockedOut { get; }

	DateTime LastLockoutDate { get; }

	bool IsApproved { get; }

	DateTime LastPasswordChangeDate { get; }

	DateTime CreationDate { get; }

	Guid DelegateGuid { get; }

	string DelegateName { get; }
}
