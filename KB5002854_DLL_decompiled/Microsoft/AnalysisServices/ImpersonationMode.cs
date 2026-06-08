namespace Microsoft.AnalysisServices;

public enum ImpersonationMode
{
	Default,
	ImpersonateServiceAccount,
	ImpersonateAnonymous,
	ImpersonateCurrentUser,
	ImpersonateAccount,
	ImpersonateUnattendedAccount
}
