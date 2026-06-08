namespace Microsoft.AnalysisServices.Tabular;

public enum ImpersonationMode
{
	Default = 1,
	ImpersonateAccount,
	ImpersonateAnonymous,
	ImpersonateCurrentUser,
	ImpersonateServiceAccount,
	ImpersonateUnattendedAccount
}
