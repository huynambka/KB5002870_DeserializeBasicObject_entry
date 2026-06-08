namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CheckPolicyResult
{
	public bool Warn { get; set; }

	public bool Block { get; set; }

	public string[] BlockedWords { get; set; }
}
