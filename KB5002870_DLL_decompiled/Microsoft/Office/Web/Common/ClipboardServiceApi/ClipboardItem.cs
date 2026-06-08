namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

public class ClipboardItem
{
	public string Id { get; set; }

	public string ContentType { get; set; }

	public string UserToken { get; set; }

	public byte[] Data { get; set; }

	public ClipboardItem(string id, string contentType, string userToken, byte[] data)
	{
		Id = id;
		ContentType = contentType;
		UserToken = userToken;
		Data = data;
	}
}
