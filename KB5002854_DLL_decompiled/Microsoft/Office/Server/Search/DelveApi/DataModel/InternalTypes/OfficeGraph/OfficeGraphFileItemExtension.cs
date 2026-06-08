namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;

internal sealed class OfficeGraphFileItemExtension : OfficeGraphItem
{
	public string Id { get; set; }

	public string FileName { get; set; }

	public string FileType { get; set; }

	public string FileExtension { get; set; }

	public ulong FileSize { get; set; }

	public string FilePath { get; set; }
}
