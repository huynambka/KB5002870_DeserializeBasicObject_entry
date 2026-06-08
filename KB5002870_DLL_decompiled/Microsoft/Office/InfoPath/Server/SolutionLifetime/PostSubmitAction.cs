namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal enum PostSubmitAction
{
	None,
	ShowSuccessAlert,
	RedirectBlank,
	RedirectBlank_ShowSuccessAlert,
	RedirectToCustomMessagePage,
	RedirectToStandardMessagePage
}
