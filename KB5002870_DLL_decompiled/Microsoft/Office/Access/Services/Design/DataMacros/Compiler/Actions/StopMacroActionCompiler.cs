using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class StopMacroActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_emptyArgumentList;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_StopMacro);

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized);
		SqlString sqlString = ((context.DataMacro.ObjectTypeDescription == SqlSourceType.Procedure) ? (MacroCompilationUtility.GetCommitTran() + SqlString.LineBreak) : SqlString.Empty);
		return traceStatement + SqlString.LineBreak + sqlString + SqlString.Constant("RETURN");
	}
}
