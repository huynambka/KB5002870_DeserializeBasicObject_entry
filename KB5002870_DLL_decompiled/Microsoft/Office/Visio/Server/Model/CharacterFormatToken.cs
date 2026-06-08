namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CharacterFormatToken : RichTextToken
{
	private readonly int index;

	public int Index => index;

	public CharacterFormatToken(int index)
	{
		this.index = index;
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.CharacterFormat;
	}

	public CharacterFormat GetCharacterFormat(VObject context)
	{
		Position position = new Position(CharacterFormatList.CharacterFormatProperty.Position.Group, index);
		PositionTreePath treePath = new PositionTreePath(VObject.CharactersProperty.Position, position);
		return (CharacterFormat)MetaObject.GetValue(context, treePath);
	}
}
