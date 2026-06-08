namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal abstract class ActionArgumentValue
{
	public abstract SqlString GetSqlString(AxlToTSqlContext context);

	public abstract SqlString GetSqlStringForTraceTable();
}
