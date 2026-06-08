namespace Microsoft.AnalysisServices.Turtle;

public enum ImpersonationMode
{
	Default = 1,
	ImpersonateAccount,
	ImpersonateAnonymous,
	ImpersonateCurrentUser,
	ImpersonateServiceAccount,
	ImpersonateUnattendedAccount
}
