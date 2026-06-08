namespace Microsoft.Office.Access.Server;

public sealed class OpenWorkbookOutParameters
{
	public string ClientWorkbookUri { get; set; }

	public string WorkbookFileName { get; set; }

	public string PrivacyUri { get; set; }

	public string TermsUri { get; set; }
}
