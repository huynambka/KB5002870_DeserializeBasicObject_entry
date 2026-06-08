namespace Microsoft.Office.Project.Server.BusinessLayer;

public class RemoteTextConverterResult
{
	public bool Success { get; set; }

	public object Data { get; set; }

	public string Localized { get; set; }

	public int FormatType { get; set; }
}
