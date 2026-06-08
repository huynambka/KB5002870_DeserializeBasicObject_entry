namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TextFieldToken : RichTextToken
{
	private readonly int index;

	public int Index => index;

	public TextFieldToken(int index)
	{
		this.index = index;
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.TextField;
	}

	public TextField GetTextField(VObject context)
	{
		Position position = new Position(TextFieldList.TextFieldProperty.Position.Group, index);
		PositionTreePath treePath = new PositionTreePath(VObject.TextFieldsProperty.Position, position);
		return (TextField)MetaObject.GetValue(context, treePath);
	}

	public string GetText(VObject context, long renderingPageID)
	{
		Position position = new Position(TextFieldList.TextFieldProperty.Position.Group, index);
		PositionTreePath positionTreePath = new PositionTreePath(VObject.TextFieldsProperty.Position, position, TextField.ValueProperty.Position);
		PositionTreePath positionTreePath2 = new PositionTreePath(VObject.TextFieldsProperty.Position, position, TextField.FormatProperty.Position);
		PositionTreePath positionTreePath3 = new PositionTreePath(VObject.TextFieldsProperty.Position, position, TextField.CalendarProperty.Position);
		PositionTreePath positionTreePath4 = new PositionTreePath(VObject.CharactersProperty.Position, CharacterFormatList.CharacterFormatProperty.CreatePosition(0), CharacterFormat.LangIDProperty.Position);
		FormulaToken token = context.RetrieveToken(positionTreePath);
		string format = (string)context.RetrieveValue(positionTreePath2);
		int calendarID = (int)context.RetrieveValue(positionTreePath3);
		int languageID = (int)context.RetrieveValue(positionTreePath4);
		Page page = Helper.GetPage(context);
		if (page.IsBackground && page.ID != renderingPageID)
		{
			FormulaBase formulaBase = context.RetrieveFormula(positionTreePath);
			if (checked((short)(formulaBase.FormulaType & FormulaType.ForegroundPage)) != 0 && context.OwnerDocument.Pages.IdTable.TryGetItem(renderingPageID, out var item))
			{
				token = formulaBase.Evaluate(new EntryContext(item));
			}
		}
		DataFormatter dataFormatter = new DataFormatter(new EntryContext(context));
		return dataFormatter.Format(token, format, languageID, calendarID);
	}
}
