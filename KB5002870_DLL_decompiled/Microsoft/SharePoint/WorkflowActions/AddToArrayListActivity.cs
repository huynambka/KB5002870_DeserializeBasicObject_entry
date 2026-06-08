using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(AddToArrayListActivityValidator))]
[ToolboxItem(false)]
public class AddToArrayListActivity : Activity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(ArrayList), typeof(AddToArrayListActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(AddToArrayListActivity));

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

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		ArrayList arrayList = ReturnValue;
		if (arrayList == null)
		{
			arrayList = (ReturnValue = new ArrayList());
		}
		string value = Value;
		arrayList.Add(value);
		return ActivityExecutionStatus.Closed;
	}
}
