using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public sealed class ExtractSubstringFromIndexLengthActivityValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		return base.Validate(manager, obj);
	}
}
