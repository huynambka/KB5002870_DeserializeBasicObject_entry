using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class SetReturnVarActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty VariableNameProperty = DependencyProperty.Register("VariableName", typeof(string), typeof(SetReturnVarActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(SetReturnVarActivity));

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
			MacroExecutionHelper.SetReturnVar(base.__Context.Web, base.__MacroExecutionContext, VariableName, Value);
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "SetReturnVar '{0}' failed trying to set return var '{1}' to expression '{2}'", base.Name, VariableName, Value);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_SetReturnVar, new List<string>(2) { VariableName, Value }, -20324, AccessServerMessageId.MacroExecutionException_FailedToSetReturnVar, VariableName, Value);
		}
		return ActivityExecutionStatus.Closed;
	}
}
