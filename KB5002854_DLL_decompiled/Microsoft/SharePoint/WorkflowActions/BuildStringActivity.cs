using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(BuildStringActivityValidator))]
[ToolboxItem(false)]
public class BuildStringActivity : Activity
{
	public static DependencyProperty VariableProperty = DependencyProperty.Register("Variable", typeof(string), typeof(BuildStringActivity));

	public static DependencyProperty StringValueProperty = DependencyProperty.Register("StringValue", typeof(string), typeof(BuildStringActivity));

	[ValidationOption(ValidationOption.Required)]
	public string Variable
	{
		get
		{
			return (string)GetValue(VariableProperty);
		}
		set
		{
			SetValue(VariableProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Optional)]
	public string StringValue
	{
		get
		{
			return (string)GetValue(StringValueProperty);
		}
		set
		{
			SetValue(StringValueProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		string variable = null;
		if (null != StringValue)
		{
			variable = Helper.DynamicString(context.Activity, StringValue);
		}
		Variable = variable;
		return ActivityExecutionStatus.Closed;
	}
}
