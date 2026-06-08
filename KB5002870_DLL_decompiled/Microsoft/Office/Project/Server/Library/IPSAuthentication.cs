using System;

namespace Microsoft.Office.Project.Server.Library;

public interface IPSAuthentication
{
	Guid UserUid { get; }

	string UserAccount { get; }

	Guid DelegateUid { get; }

	string DelegateName { get; }
}
