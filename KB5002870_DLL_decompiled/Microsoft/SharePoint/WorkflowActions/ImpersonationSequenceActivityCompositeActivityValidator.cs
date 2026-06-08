using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public class ImpersonationSequenceActivityCompositeActivityValidator : NoImpersonationSequenceCompositeActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		if (obj is ImpersonationSequenceActivity impersonationSequenceActivity)
		{
			if (impersonationSequenceActivity.EnabledActivities.Count > 0 && !(impersonationSequenceActivity.EnabledActivities[0] is PersistOnCloseActivity))
			{
				validationErrorCollection.Add(new ValidationError("ImpersonationSequenceActivity must have PersistOnCloseActivity as the first child activity.", 102, isWarning: false));
			}
			if (impersonationSequenceActivity.Parent != null && impersonationSequenceActivity.Parent.Parent != null)
			{
				validationErrorCollection.Add(new ValidationError("ImpersonationSequenceActivity must be the child of the ROOT activity.", 102, isWarning: false));
			}
		}
		return validationErrorCollection;
	}
}
