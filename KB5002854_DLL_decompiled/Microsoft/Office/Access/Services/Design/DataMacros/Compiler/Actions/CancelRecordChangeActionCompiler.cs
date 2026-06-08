using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class CancelRecordChangeActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_emptyArgumentList;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_CancelRecordChange);

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized);
		return SqlScript.SetClauseWithAmphere(SqlString.Constant("_dm_cancelRecordChange"), SqlString.Constant("1")) + SqlString.LineBreak + traceStatement;
	}
}
