using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

internal sealed class PreAuthenticatedAuthenticator : IAuthenticator
{
	private PSAuthentication _presetAuthInfo;

	public string UserAccount => _presetAuthInfo.UserAccount;

	public bool IsCheapToAuthenticate => true;

	public PreAuthenticatedAuthenticator(Guid userId, string userAccount, Guid delegateId, string delegateName)
	{
		_presetAuthInfo = new PSAuthentication
		{
			UserUid = userId,
			UserAccount = userAccount,
			DelegateUid = delegateId,
			DelegateName = delegateName
		};
	}

	public PSAuthentication AuthenticateUser()
	{
		PSAuthentication pSAuthentication = new PSAuthentication();
		pSAuthentication.UserUid = _presetAuthInfo.UserUid;
		pSAuthentication.UserAccount = _presetAuthInfo.UserAccount;
		pSAuthentication.DelegateUid = _presetAuthInfo.DelegateUid;
		pSAuthentication.DelegateName = _presetAuthInfo.DelegateName;
		return pSAuthentication;
	}
}
