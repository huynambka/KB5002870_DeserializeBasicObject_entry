using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class ExitForEachRecordActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_emptyArgumentList;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_ExitForEachRecord);

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized);
		return traceStatement + SqlString.LineBreak + SqlString.Constant("BREAK");
	}
}
