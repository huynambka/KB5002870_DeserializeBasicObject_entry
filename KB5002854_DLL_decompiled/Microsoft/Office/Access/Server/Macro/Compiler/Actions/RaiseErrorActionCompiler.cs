using System.Collections.Generic;
using System.Globalization;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class RaiseErrorActionCompiler : ActionCompilerBase
{
	private const string ErrorNumberArgumentName = "Number";

	private const string DescriptionArgumentName = "Description";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"Number",
			new ActionArgument("Number", isRequired: true)
		},
		{
			"Description",
			new ActionArgument("Description", isRequired: false)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionName => "RaiseError";

	public override void EnsureArgumentsAreValid(Dictionary<string, string> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
		string text = givenArguments["Number"].Trim();
		if (text[0] != '=' && !int.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var _))
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Number", ActionName);
		}
	}

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		RaiseErrorActivity raiseErrorActivity = AxlFragmentCompiler.CreateActionActivity<RaiseErrorActivity>(context);
		raiseErrorActivity.Number = arguments["Number"];
		if (arguments.ContainsKey("Description"))
		{
			raiseErrorActivity.ErrorDescription = arguments["Description"];
		}
		return raiseErrorActivity;
	}
}
