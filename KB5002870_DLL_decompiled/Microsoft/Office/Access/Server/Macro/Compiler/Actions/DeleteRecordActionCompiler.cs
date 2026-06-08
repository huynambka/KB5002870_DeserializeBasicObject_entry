using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class DeleteRecordActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_optionalAliasArgumentList;

	public override string ActionName => "DeleteRecord";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		DeleteRecordActivity deleteRecordActivity = AxlFragmentCompiler.CreateActionActivity<DeleteRecordActivity>(context);
		if (arguments.ContainsKey("Alias"))
		{
			deleteRecordActivity.Alias = arguments["Alias"];
		}
		return deleteRecordActivity;
	}
}
