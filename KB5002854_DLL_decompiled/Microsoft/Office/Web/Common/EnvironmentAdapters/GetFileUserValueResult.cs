namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class GetFileUserValueResult
{
	public string Key { get; set; }

	public string Value { get; set; }

	public FileUserValueOperationStatusCode Status { get; set; }
}
