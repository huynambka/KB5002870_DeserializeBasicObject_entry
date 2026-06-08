using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

public sealed class CheckOutItemActivityValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		return base.Validate(manager, obj);
	}
}
