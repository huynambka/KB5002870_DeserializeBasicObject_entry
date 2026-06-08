using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class SetLocalVarActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty VariableNameProperty = DependencyProperty.Register("VariableName", typeof(string), typeof(SetLocalVarActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(SetLocalVarActivity));

	[ValidationOption(ValidationOption.Required)]
	public string VariableName
	{
		get
		{
			return (string)GetValue(VariableNameProperty);
		}
		set
		{
			SetValue(VariableNameProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Value
	{
		get
		{
			return (string)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			MacroExecutionHelper.SetLocalVar(base.__Context.Web, base.__MacroExecutionContext, VariableName, Value);
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "SetLocalVar '{0}' failed trying to set local var '{1}' to expression '{2}'", base.Name, VariableName, Value);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_SetLocalVar, new List<string>(2) { VariableName, Value }, -20324, AccessServerMessageId.MacroExecutionException_FailedToSetLocalVar, VariableName, Value);
		}
		return ActivityExecutionStatus.Closed;
	}
}
