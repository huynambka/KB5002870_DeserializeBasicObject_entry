using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class OnErrorActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty OnErrorBehaviorProperty = DependencyProperty.Register("OnErrorBehavior", typeof(string), typeof(OnErrorActivity));

	[ValidationOption(ValidationOption.Required)]
	public string OnErrorBehavior
	{
		get
		{
			return (string)GetValue(OnErrorBehaviorProperty);
		}
		set
		{
			SetValue(OnErrorBehaviorProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			OnErrorBehavior onErrorBehavior = (OnErrorBehavior)Enum.Parse(typeof(OnErrorBehavior), OnErrorBehavior, ignoreCase: false);
			MacroExecutionContextFrame macroExecutionContextFrame = base.__MacroExecutionContext.Stack.Peek();
			macroExecutionContextFrame.OnErrorBehavior = onErrorBehavior;
			if (onErrorBehavior == Microsoft.Office.Access.Server.Macro.Runtime.OnErrorBehavior.OnErrorGoTo)
			{
				throw new NotImplementedException();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1650995257u, ULSCat.msoulscat_ACCSRV14_Data, ex, "OnErrorActivity {0} failed.", base.Name);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_OnError, null, -20324, AccessServerMessageId.MacroExecutionError_FailedToSetOnErrorBehavior);
		}
		return ActivityExecutionStatus.Closed;
	}
}
