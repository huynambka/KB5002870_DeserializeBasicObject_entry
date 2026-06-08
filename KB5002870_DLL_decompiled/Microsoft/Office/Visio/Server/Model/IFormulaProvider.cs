namespace Microsoft.Office.Visio.Server.Model;

internal interface IFormulaProvider
{
	FormulaBase FromBuffer(FormulaBuffer buffer);

	FormulaBase TryParse(string str, EntryContext context);
}
