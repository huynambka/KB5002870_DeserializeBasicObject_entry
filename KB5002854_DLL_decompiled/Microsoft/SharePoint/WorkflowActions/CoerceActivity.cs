using System;
using System.Reflection;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public abstract class CoerceActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(CoerceActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(CoerceActivity));

	public static DependencyProperty CoercionFunctionProperty = DependencyProperty.Register("CoercionFunction", typeof(string), typeof(CoerceActivity));

	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[ValidationOption(ValidationOption.None)]
	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.None)]
	public string CoercionFunction
	{
		get
		{
			return (string)GetValue(CoercionFunctionProperty);
		}
		set
		{
			SetValue(CoercionFunctionProperty, value);
		}
	}

	private void Coerce()
	{
		MethodInfo method = new Helper().GetType().GetMethod(CoercionFunction);
		if (method == null)
		{
			method = GetType().GetMethod(CoercionFunction);
		}
		if (method == null)
		{
			throw new ArgumentException();
		}
		SetReturnValue(method.Invoke(null, new object[2] { __Context, Value }));
	}

	protected abstract void SetReturnValue(object obj);

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		Coerce();
		return ActivityExecutionStatus.Closed;
	}
}
