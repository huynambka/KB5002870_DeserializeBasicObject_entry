namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class ActionArgumentStringValue : ActionArgumentValue
{
	public string Value { get; private set; }

	public ActionArgumentStringValue(string value)
	{
		Value = value;
	}

	public override SqlString GetSqlString(AxlToTSqlContext context)
	{
		return SqlString.Value(Value);
	}

	public override SqlString GetSqlStringForTraceTable()
	{
		return GetSqlString(null);
	}
}
