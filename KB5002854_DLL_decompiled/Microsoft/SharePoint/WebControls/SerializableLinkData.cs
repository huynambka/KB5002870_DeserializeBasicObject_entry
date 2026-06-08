namespace Microsoft.SharePoint.WebControls;

internal class SerializableLinkData
{
	public string Id { get; private set; }

	public string Text { get; private set; }

	public string Url { get; private set; }

	public SerializableLinkData(string id, string text, string url)
	{
		Id = id;
		Text = text;
		Url = url;
	}
}
