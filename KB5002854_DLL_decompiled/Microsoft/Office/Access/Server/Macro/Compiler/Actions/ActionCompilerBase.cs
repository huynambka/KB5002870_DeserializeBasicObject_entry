using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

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

	public abstract string ActionName { get; }

	public abstract Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments);

	public virtual Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments, string parameters)
	{
		ULS.SendTraceTag(1635351093u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "This action does not take any parameters.");
		throw new NotImplementedException();
	}

	public virtual void EnsureArgumentsAreValid(Dictionary<string, string> givenArguments)
	{
		foreach (KeyValuePair<string, string> givenArgument in givenArguments)
		{
			if (!TakenArguments.ContainsKey(givenArgument.Key))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, givenArgument.Key, ActionName);
			}
			if (string.IsNullOrEmpty(givenArgument.Value))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ArgumentValueNotSpecified, givenArgument.Key, ActionName);
			}
		}
		foreach (ActionArgument value in TakenArguments.Values)
		{
			if (value.IsRequired && !givenArguments.ContainsKey(value.ArgumentName))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_RequiredArgumentMissing, value.ArgumentName, ActionName);
			}
		}
	}

	protected static T CreateActionActivity<T>(AxlMacroCompilationContext context) where T : BaseAccessServicesActionActivity, new()
	{
		T result = new T();
		string nextActivityID = context.GetNextActivityID();
		result.Name = nextActivityID;
		DependencyProperty _ContextProperty = BaseAccessServicesActionActivity.__ContextProperty;
		ActivityBind bind = new ActivityBind(((Activity)(object)context.RootActivity).Name, "__context");
		result.SetBinding(_ContextProperty, bind);
		DependencyProperty _MacroExecutionContextProperty = BaseAccessServicesActionActivity.__MacroExecutionContextProperty;
		ActivityBind bind2 = new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext");
		result.SetBinding(_MacroExecutionContextProperty, bind2);
		return result;
	}
}
