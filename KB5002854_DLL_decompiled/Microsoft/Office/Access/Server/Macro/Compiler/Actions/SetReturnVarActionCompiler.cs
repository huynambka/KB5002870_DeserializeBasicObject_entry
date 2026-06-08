using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class SetReturnVarActionCompiler : ActionCompilerBase
{
	private const string NameArgumentName = "Name";

	private const string ValueArgumentName = "Value";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"Name",
			new ActionArgument("Name", isRequired: true)
		},
		{
			"Value",
			new ActionArgument("Value", isRequired: true)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionName => "SetReturnVar";

	public override void EnsureArgumentsAreValid(Dictionary<string, string> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
		string text = givenArguments["Name"];
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(text, allowProperties: false);
		}
		catch
		{
			ULS.SendTraceTag(1731227768u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'.", text);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Name", ActionName);
		}
	}

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		SetReturnVarActivity setReturnVarActivity = AxlFragmentCompiler.CreateActionActivity<SetReturnVarActivity>(context);
		setReturnVarActivity.VariableName = arguments["Name"];
		setReturnVarActivity.Value = arguments["Value"].Trim();
		return setReturnVarActivity;
	}
}
