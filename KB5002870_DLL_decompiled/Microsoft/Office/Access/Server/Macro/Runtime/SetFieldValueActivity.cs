using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class SetFieldValueActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty FieldNameProperty = DependencyProperty.Register("FieldName", typeof(string), typeof(SetFieldValueActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(SetFieldValueActivity));

	[ValidationOption(ValidationOption.Required)]
	public string FieldName
	{
		get
		{
			return (string)GetValue(FieldNameProperty);
		}
		set
		{
			SetValue(FieldNameProperty, value);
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
			DataItemStackEntry dataItemStackEntry = base.__MacroExecutionContext.ItemStack.TryGetUnlockedItem();
			if (dataItemStackEntry == null)
			{
				throw MacroExecutionException.CreateMacroExecutionException(-8419, AccessServerMessageId.MacroExecutionException_OperationMustBeInEditRecordBlock, StringManager.StringId.DataMacroActionName_SetField);
			}
			MacroExecutionHelper.SetField(base.__Context.Web, base.__MacroExecutionContext, FieldName, Value);
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "SetFieldActivity '{0}' failed trying to set field '{1}' to expression '{2}'.", base.Name, FieldName, Value);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_SetField, new List<string>(2) { FieldName, Value }, -20324, AccessServerMessageId.MacroExecutionException_FailedToSetField, FieldName, Value);
		}
		return ActivityExecutionStatus.Closed;
	}
}
