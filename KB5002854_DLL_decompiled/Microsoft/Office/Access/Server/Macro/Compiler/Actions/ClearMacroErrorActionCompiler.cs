using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class ClearMacroErrorActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_emptyArgumentList;

	public override string ActionName => "ClearMacroError";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		return AxlFragmentCompiler.CreateActionActivity<ClearMacroErrorActivity>(context);
	}
}
