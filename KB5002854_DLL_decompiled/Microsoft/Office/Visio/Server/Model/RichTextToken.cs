namespace Microsoft.Office.Visio.Server.Model;

internal abstract class RichTextToken
{
	internal enum TypeCode
	{
		PlainText,
		TextField,
		CharacterFormat,
		ParagraphFormat,
		TabFormat
	}

	public abstract TypeCode GetTypeCode();
}
