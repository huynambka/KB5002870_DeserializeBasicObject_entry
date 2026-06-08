using System.Globalization;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class SetProjectStageValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		SetProjectStage originalStage = obj as SetProjectStage;
		Activity parent = originalStage.Parent;
		while (parent != null && !(parent is ProjectSequence))
		{
			parent = parent.Parent;
		}
		if (parent == null)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_OUTSIDE_INTITIALIZE", originalStage.Name), 2, isWarning: true));
		}
		if (originalStage.WorkflowContext == null && !originalStage.IsBindingSet(SetProjectStage.WorkflowContextProperty))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_CONTEXT_NULL"), 1, isWarning: true));
		}
		for (Activity parent2 = originalStage.Parent; parent2 != null; parent2 = parent2.Parent)
		{
			if (parent2 is ParallelActivity)
			{
				validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_SETSTAGE_PARALLEL", originalStage.Name), 3, isWarning: true));
				break;
			}
		}
		if (HasDuplicateStageUid(parent, ref originalStage))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_SETSTAGE_DUPLICATE_STAGE", originalStage.Name), 4, isWarning: true));
		}
		return validationErrorCollection;
	}

	private bool HasDuplicateStageUid(Activity root, ref SetProjectStage originalStage)
	{
		if (root is SetProjectStage setProjectStage && setProjectStage != originalStage && setProjectStage.StageUid == originalStage.StageUid && !setProjectStage.IsBindingSet(SetProjectStage.StageUidProperty))
		{
			return true;
		}
		if (root is CompositeActivity compositeActivity)
		{
			foreach (Activity activity in compositeActivity.Activities)
			{
				if (HasDuplicateStageUid(activity, ref originalStage))
				{
					return true;
				}
			}
		}
		return false;
	}
}
