using System.CodeDom;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal abstract class ActionCompilerBase
{
	protected const string RaiseErrorActionName = "RaiseError";

	protected const string SetLocalVarActionName = "SetLocalVar";

	protected const string SetFieldActionName = "SetField";

	protected const string StopMacroActionName = "StopMacro";

	protected const string OnErrorActionName = "OnError";

	protected const string ClearMacroErrorErrorActionName = "ClearMacroError";

	private static Dictionary<string, ActionCompilerBase> s_actionCompilers = new Dictionary<string, ActionCompilerBase>
	{
		{
			"RaiseError",
			new RaiseErrorCompiler()
		},
		{
			"SetLocalVar",
			new SetLocalVarCompiler()
		},
		{
			"StopMacro",
			new StopMacroCompiler()
		},
		{
			"OnError",
			new OnErrorCompiler()
		},
		{
			"ClearMacroError",
			new ClearMacroErrorCompiler()
		},
		{
			"SetField",
			new SetFieldCompiler()
		}
	};

	internal static Dictionary<string, ActionCompilerBase> ActionCompilers => s_actionCompilers;

	public abstract CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments);

	public abstract void EnsureArgumentsAreValid(Dictionary<string, string> arguments);

	protected static CodeExpressionStatement CompileActionMethodCall(string methodName, List<object> arguments)
	{
		return QuickflowCompilerBase.CompileQuickflowMethodCall(methodName, arguments);
	}
}
