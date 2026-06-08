using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public class CoerceBooleanActivity : CoerceActivity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(bool), typeof(CoerceBooleanActivity));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Required)]
	public bool ReturnValue
	{
		get
		{
			return (bool)GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

	protected override void SetReturnValue(object obj)
	{
		ReturnValue = (bool)obj;
	}
}
