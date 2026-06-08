using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class ExitForEachRecordActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_optionalAliasArgumentList;

	public override string ActionName => "ExitForEachRecord";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		return AxlFragmentCompiler.CreateActionActivity<ExitForEachRecordActivity>(context);
	}
}
