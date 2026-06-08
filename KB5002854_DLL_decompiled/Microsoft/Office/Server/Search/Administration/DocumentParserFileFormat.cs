namespace Microsoft.Office.Server.Search.Administration;

public sealed class DocumentParserFileFormat
{
	public string Identity { get; set; }

	public string Name { get; set; }

	public string MimeType { get; set; }

	public string Extension { get; set; }

	public bool BuiltIn { get; set; }

	public bool Enabled { get; set; }

	public bool UseIFilter { get; set; }
}
