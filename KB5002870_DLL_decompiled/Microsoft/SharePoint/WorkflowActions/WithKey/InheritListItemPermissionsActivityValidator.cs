using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

public sealed class InheritListItemPermissionsActivityValidator : ImpersonationSequenceActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		return base.Validate(manager, obj);
	}
}
