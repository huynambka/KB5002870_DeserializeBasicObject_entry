using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ClearArrayListActivityValidator))]
[ToolboxItem(false)]
public class ClearArrayListActivity : Activity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(ArrayList), typeof(ClearArrayListActivity));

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

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		ArrayList arrayList = ReturnValue;
		if (arrayList == null)
		{
			arrayList = (ReturnValue = new ArrayList());
		}
		arrayList.Clear();
		return ActivityExecutionStatus.Closed;
	}
}
