using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(CoerceActivityValidator))]
[ToolboxItem(false)]
public class CoerceDateTimeActivity : CoerceActivity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(DateTime), typeof(CoerceDateTimeActivity));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Required)]
	public DateTime ReturnValue
	{
		get
		{
			return (DateTime)GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

	protected override void SetReturnValue(object obj)
	{
		ReturnValue = (DateTime)obj;
	}
}
