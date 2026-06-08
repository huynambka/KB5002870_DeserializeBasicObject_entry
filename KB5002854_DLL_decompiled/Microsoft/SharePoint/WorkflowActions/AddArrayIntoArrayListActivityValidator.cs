using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public sealed class AddArrayIntoArrayListActivityValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		return base.Validate(manager, obj);
	}
}
