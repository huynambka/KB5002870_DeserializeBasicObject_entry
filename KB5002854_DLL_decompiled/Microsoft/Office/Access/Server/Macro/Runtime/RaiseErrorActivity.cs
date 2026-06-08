using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class RaiseErrorActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty NumberProperty = DependencyProperty.Register("Number", typeof(string), typeof(RaiseErrorActivity));

	public static DependencyProperty ErrorDescriptionProperty = DependencyProperty.Register("ErrorDescription", typeof(string), typeof(RaiseErrorActivity));

	[ValidationOption(ValidationOption.Required)]
	public string Number
	{
		get
		{
			return (string)GetValue(NumberProperty);
		}
		set
		{
			SetValue(NumberProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ErrorDescription
	{
		get
		{
			return (string)GetValue(ErrorDescriptionProperty);
		}
		set
		{
			SetValue(ErrorDescriptionProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			base.__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_RaiseError);
			int errorNumber = MacroExecutionHelper.EvaluateActionArgumentAsInt(Number, base.__Context.Web, base.__MacroExecutionContext);
			string text = null;
			if (!string.IsNullOrEmpty(ErrorDescription))
			{
				text = MacroExecutionHelper.EvaluateActionArgumentAsString(ErrorDescription, base.__Context.Web, base.__MacroExecutionContext);
			}
			base.__MacroExecutionContext.MacroError.RaiseError(base.__MacroExecutionContext.GetFullMacroName(), MacroExecutionException.CreateMacroExecutionException(errorNumber, AccessServerMessageId.DataException_DataOperationFailed, text));
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "RaiseErrorActivity '{0}' failed trying to raise error with number '{1}' and description '{2}'", base.Name, Number, ErrorDescription);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_RaiseError, new List<string>(2) { Number, ErrorDescription }, -20324, AccessServerMessageId.MacroExecutionException_FailedToRaiseError, Number, base.Description);
		}
		return ActivityExecutionStatus.Closed;
	}
}
