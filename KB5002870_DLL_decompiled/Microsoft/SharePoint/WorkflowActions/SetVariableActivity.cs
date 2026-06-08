using System;
using System.ComponentModel;
using System.Reflection;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(SetVariableActivityValidator))]
[ToolboxItem(false)]
public class SetVariableActivity : Activity
{
	public static DependencyProperty VariableProperty = DependencyProperty.Register("Variable", typeof(object), typeof(SetVariableActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(SetVariableActivity));

	private string valuetype = null;

	[ValidationOption(ValidationOption.Required)]
	public object Variable
	{
		get
		{
			return GetValue(VariableProperty);
		}
		set
		{
			SetValue(VariableProperty, value);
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
			try
			{
				obj = TypeDescriptor.GetConverter(obj).ConvertTo(obj, type);
			}
			catch (NotSupportedException)
			{
				if (obj is string)
				{
					ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(string) });
					if (constructor != null)
					{
						obj = constructor.Invoke(new object[1] { obj });
					}
				}
			}
		}
		Variable = obj;
		return ActivityExecutionStatus.Closed;
	}
}
