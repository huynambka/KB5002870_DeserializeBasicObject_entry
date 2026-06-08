using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ClearHashtableActivityValidator))]
[ToolboxItem(false)]
public class ClearHashtableActivity : Activity
{
	public static DependencyProperty CollectionProperty = DependencyProperty.Register("Collection", typeof(Hashtable), typeof(ClearHashtableActivity));

	[ValidationOption(ValidationOption.Required)]
	public Hashtable Collection
	{
		get
		{
			return (Hashtable)GetValue(CollectionProperty);
		}
		set
		{
			SetValue(CollectionProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		Hashtable hashtable = Collection;
		if (hashtable == null)
		{
			hashtable = (Collection = new Hashtable());
		}
		hashtable.Clear();
		return ActivityExecutionStatus.Closed;
	}
}
