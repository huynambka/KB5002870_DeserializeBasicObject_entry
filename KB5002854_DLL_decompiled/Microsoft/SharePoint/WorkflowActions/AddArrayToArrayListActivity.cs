using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(AddArrayToArrayListActivityValidator))]
[ToolboxItem(false)]
public class AddArrayToArrayListActivity : Activity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(ArrayList), typeof(AddArrayToArrayListActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(ArrayList), typeof(AddArrayToArrayListActivity));

	[ValidationOption(ValidationOption.Required)]
	public ArrayList ReturnValue
	{
		get
		{
			return (ArrayList)GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public ArrayList Value
	{
		get
		{
			return (ArrayList)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		ArrayList arrayList = ReturnValue;
		if (arrayList == null)
		{
			arrayList = (ReturnValue = new ArrayList());
		}
		ArrayList value = Value;
		arrayList.AddRange(value);
		return ActivityExecutionStatus.Closed;
	}
}
