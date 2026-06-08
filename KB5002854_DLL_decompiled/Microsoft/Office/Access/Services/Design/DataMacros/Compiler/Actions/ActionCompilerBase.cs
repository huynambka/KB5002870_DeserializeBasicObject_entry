using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal abstract class ActionCompilerBase
{
	protected const string AliasActionArgumentName = "Alias";

	protected static Dictionary<string, ActionArgument> s_emptyArgumentList = new Dictionary<string, ActionArgument>();

	protected static Dictionary<string, ActionArgument> s_optionalAliasArgumentList = new Dictionary<string, ActionArgument> { 
	{
		"Alias",
		new ActionArgument("Alias", isRequired: false)
	} };

	public abstract Dictionary<string, ActionArgument> TakenArguments { get; }

	public abstract string ActionNameLocalized { get; }

	public abstract SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments);

	public virtual SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments, XElement parameters)
	{
		ULS.SendTraceTag(128450u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "This action does not take any parameters.");
		throw new NotImplementedException();
	}

	public virtual void EnsureArgumentsAreValid(Dictionary<string, ActionArgumentValue> givenArguments)
	{
		foreach (KeyValuePair<string, ActionArgumentValue> givenArgument in givenArguments)
		{
			if (!TakenArguments.ContainsKey(givenArgument.Key))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, givenArgument.Key, ActionNameLocalized);
			}
			if (givenArgument.Value is ActionArgumentStringValue actionArgumentStringValue && string.IsNullOrEmpty(actionArgumentStringValue.Value))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ArgumentValueNotSpecified, givenArgument.Key, ActionNameLocalized);
			}
		}
		foreach (ActionArgument value in TakenArguments.Values)
		{
			if (value.IsRequired && !givenArguments.ContainsKey(value.ArgumentName))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_RequiredArgumentMissing, value.ArgumentName, ActionNameLocalized);
			}
		}
	}
}
