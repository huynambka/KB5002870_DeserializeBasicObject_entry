namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class ReadSecureStoreResult
{
	public string UserName { get; set; }

	public string Password { get; set; }

	public bool IsWindowsCredentials { get; set; }

	public bool IsGroup { get; set; }
}
