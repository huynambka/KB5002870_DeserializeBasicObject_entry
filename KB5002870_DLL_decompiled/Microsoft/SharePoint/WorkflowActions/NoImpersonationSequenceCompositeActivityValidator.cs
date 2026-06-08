using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public class NoImpersonationSequenceCompositeActivityValidator : CompositeActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		if (obj is Activity { Parent: not null } activity && ImpersonationSequenceActivity.IsParentOfActivity(activity))
		{
			validationErrorCollection.Add(new ValidationError("Activity must not be the descendant of a ImpersonationSequenceActivity activity.", 111, isWarning: false));
		}
		return validationErrorCollection;
	}
}
