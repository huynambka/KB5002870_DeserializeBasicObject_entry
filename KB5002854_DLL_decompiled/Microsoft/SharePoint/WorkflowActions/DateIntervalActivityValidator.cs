using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public sealed class DateIntervalActivityValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		return base.Validate(manager, obj);
	}
}
