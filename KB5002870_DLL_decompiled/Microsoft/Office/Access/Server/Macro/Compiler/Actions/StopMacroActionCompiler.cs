using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class StopMacroActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_emptyArgumentList;

	public override string ActionName => "StopMacro";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		return AxlFragmentCompiler.CreateActionActivity<StopMacroActivity>(context);
	}
}
