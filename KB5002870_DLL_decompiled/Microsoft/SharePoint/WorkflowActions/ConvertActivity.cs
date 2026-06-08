using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ConvertActivityValidator))]
[ToolboxItem(false)]
public class ConvertActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ConvertActivity));

	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(object), typeof(ConvertActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(ConvertActivity));

	private string valuetype = null;

	[ValidationOption(ValidationOption.Required)]
	public object ReturnValue
	{
		get
		{
			return GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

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

	[ValidationOption(ValidationOption.Required)]
	public string ValueType
	{
		get
		{
			return valuetype;
		}
		set
		{
			if (!base.DesignMode)
			{
				throw new InvalidOperationException();
			}
			valuetype = value;
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		object obj = Value;
		Type type = Type.GetType(ValueType);
		if (obj != null && !type.IsAssignableFrom(obj.GetType()))
		{
			bool flag = false;
			if (obj.GetType() == typeof(DateTime) && ValueType.GetType() == typeof(string))
			{
				DateTime dtOrig = (DateTime)obj;
				dtOrig = Helper.ConvertDateTimeToLocal(__Context, dtOrig);
				obj = ((__Context == null) ? dtOrig.ToString() : dtOrig.ToString(__Context.Web.Locale));
				flag = true;
			}
			if (!flag)
			{
				obj = TypeDescriptor.GetConverter(obj).ConvertTo(obj, type);
				flag = true;
			}
		}
		ReturnValue = obj;
		return ActivityExecutionStatus.Closed;
	}
}
