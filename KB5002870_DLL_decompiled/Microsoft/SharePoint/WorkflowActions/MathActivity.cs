using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(MathActivityValidator))]
[ToolboxItem(false)]
public class MathActivity : Activity
{
	public static DependencyProperty VariableProperty = DependencyProperty.Register("Variable", typeof(object), typeof(MathActivity));

	public static DependencyProperty Operand1Property = DependencyProperty.Register("Operand1", typeof(object), typeof(MathActivity));

	public static DependencyProperty OperatorProperty = DependencyProperty.Register("Operator", typeof(string), typeof(MathActivity));

	public static DependencyProperty Operand2Property = DependencyProperty.Register("Operand2", typeof(object), typeof(MathActivity));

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

	[ValidationOption(ValidationOption.Required)]
	public object Operand1
	{
		get
		{
			return GetValue(Operand1Property);
		}
		set
		{
			SetValue(Operand1Property, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public object Operand2
	{
		get
		{
			return GetValue(Operand2Property);
		}
		set
		{
			SetValue(Operand2Property, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Operator
	{
		get
		{
			return (string)GetValue(OperatorProperty);
		}
		set
		{
			SetValue(OperatorProperty, value);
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
		Type type = Type.GetType(ValueType);
		if (type == null)
		{
			throw new InvalidOperationException();
		}
		if (type.FullName == "System.Int32")
		{
			int num = 0;
			int num2 = ((Operand1 is int) ? ((int)Operand1) : ((int)TypeDescriptor.GetConverter(Operand1).ConvertTo(Operand1, type)));
			int num3 = ((Operand2 is int) ? ((int)Operand2) : ((int)TypeDescriptor.GetConverter(Operand2).ConvertTo(Operand2, type)));
			if (Operator == "add")
			{
				num = num2 + num3;
			}
			else if (Operator == "times")
			{
				num = num2 * num3;
			}
			else if (Operator == "sub")
			{
				num = num2 - num3;
			}
			else if (Operator == "divide")
			{
				num = num2 / num3;
			}
			else if (Operator == "mod")
			{
				num = num2 % num3;
			}
			Variable = num;
		}
		else if (type.FullName == "System.Int64")
		{
			long num4 = 0L;
			long num5 = ((Operand1 is long) ? ((long)Operand1) : ((long)TypeDescriptor.GetConverter(Operand1).ConvertTo(Operand1, type)));
			long num6 = ((Operand2 is long) ? ((long)Operand2) : ((long)TypeDescriptor.GetConverter(Operand2).ConvertTo(Operand2, type)));
			if (Operator == "add")
			{
				num4 = num5 + num6;
			}
			else if (Operator == "times")
			{
				num4 = num5 * num6;
			}
			else if (Operator == "sub")
			{
				num4 = num5 - num6;
			}
			else if (Operator == "divide")
			{
				num4 = num5 / num6;
			}
			else if (Operator == "mod")
			{
				num4 = num5 % num6;
			}
			Variable = num4;
		}
		else if (type.FullName == "System.Double")
		{
			double num7 = 0.0;
			double num8 = ((Operand1 is double) ? ((double)Operand1) : ((double)TypeDescriptor.GetConverter(Operand1).ConvertTo(Operand1, type)));
			double num9 = ((Operand2 is double) ? ((double)Operand2) : ((double)TypeDescriptor.GetConverter(Operand2).ConvertTo(Operand2, type)));
			if (Operator == "add")
			{
				num7 = num8 + num9;
			}
			else if (Operator == "times")
			{
				num7 = num8 * num9;
			}
			else if (Operator == "sub")
			{
				num7 = num8 - num9;
			}
			else if (Operator == "divide")
			{
				num7 = num8 / num9;
			}
			else if (Operator == "mod")
			{
				num7 = num8 % num9;
			}
			Variable = num7;
		}
		else if (type.FullName == "System.Single")
		{
			float num10 = 0f;
			float num11 = ((Operand1 is float) ? ((float)Operand1) : ((float)TypeDescriptor.GetConverter(Operand1).ConvertTo(Operand1, type)));
			float num12 = ((Operand2 is float) ? ((float)Operand2) : ((float)TypeDescriptor.GetConverter(Operand1).ConvertTo(Operand2, type)));
			if (Operator == "add")
			{
				num10 = num11 + num12;
			}
			else if (Operator == "times")
			{
				num10 = num11 * num12;
			}
			else if (Operator == "sub")
			{
				num10 = num11 - num12;
			}
			else if (Operator == "divide")
			{
				num10 = num11 / num12;
			}
			else if (Operator == "mod")
			{
				num10 = num11 % num12;
			}
			Variable = num10;
		}
		else if (type.FullName == "System.String")
		{
			string variable = "";
			string text = ((Operand1 == null) ? "" : ((Operand1 is string) ? ((string)Operand1) : ((string)TypeDescriptor.GetConverter(Operand1).ConvertTo(Operand1, type))));
			string text2 = ((Operand2 == null) ? "" : ((Operand2 is string) ? ((string)Operand2) : ((string)TypeDescriptor.GetConverter(Operand2).ConvertTo(Operand2, type))));
			if (Operator == "add")
			{
				variable = text + text2;
			}
			Variable = variable;
		}
		return ActivityExecutionStatus.Closed;
	}
}
