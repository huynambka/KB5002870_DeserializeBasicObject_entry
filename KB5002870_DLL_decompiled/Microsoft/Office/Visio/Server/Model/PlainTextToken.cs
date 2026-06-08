namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PlainTextToken : RichTextToken
{
	private readonly string text;

	public string Text => text;

	public PlainTextToken(string text)
	{
		this.text = text.Replace("\r\n", "\n");
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.PlainText;
	}
}
