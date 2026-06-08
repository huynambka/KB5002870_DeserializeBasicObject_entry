using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public abstract class BaseAccessServicesActionActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(BaseAccessServicesActionActivity));

	public static DependencyProperty __MacroExecutionContextProperty = DependencyProperty.Register("__MacroExecutionContext", typeof(MacroExecutionContext), typeof(BaseAccessServicesActionActivity));

	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public MacroExecutionContext __MacroExecutionContext
	{
		get
		{
			return (MacroExecutionContext)GetValue(__MacroExecutionContextProperty);
		}
		set
		{
			SetValue(__MacroExecutionContextProperty, value);
		}
	}
}
