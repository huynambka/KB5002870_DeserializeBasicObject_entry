namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

internal sealed class DelveAttachment
{
	public byte[] Content { get; private set; }

	public string ContentType { get; private set; }

	public int FileSize { get; private set; }

	public DelveAttachment(byte[] content, string contentType, int fileSize)
	{
		FileSize = fileSize;
		ContentType = contentType;
		Content = content;
	}
}
