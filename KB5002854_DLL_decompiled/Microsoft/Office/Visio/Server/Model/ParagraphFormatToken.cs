namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ParagraphFormatToken : RichTextToken
{
	private readonly int index;

	public int Index => index;

	public ParagraphFormatToken(int index)
	{
		this.index = index;
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.ParagraphFormat;
	}

	public ParagraphFormat GetParagraphFormat(VObject context)
	{
		Position position = new Position(ParagraphFormatList.ParagraphFormatProperty.Position.Group, index);
		PositionTreePath treePath = new PositionTreePath(VObject.ParagraphsProperty.Position, position);
		return (ParagraphFormat)MetaObject.GetValue(context, treePath);
	}
}
