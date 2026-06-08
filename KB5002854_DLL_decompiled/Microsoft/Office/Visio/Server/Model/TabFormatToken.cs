namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TabFormatToken : RichTextToken
{
	private readonly int index;

	public int Index => index;

	public TabFormatToken(int index)
	{
		this.index = index;
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.TabFormat;
	}

	public TabFormat GetTabFormat(VObject context)
	{
		Position position = new Position(TabFormatList.TabFormatProperty.Position.Group, index);
		PositionTreePath treePath = new PositionTreePath(VObject.TabsProperty.Position, position);
		return (TabFormat)MetaObject.GetValue(context, treePath);
	}
}
