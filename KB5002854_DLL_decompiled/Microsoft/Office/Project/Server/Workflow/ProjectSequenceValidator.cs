using System.Globalization;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class ProjectSequenceValidator : CompositeActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		ProjectSequence projectSequence = obj as ProjectSequence;
		CompositeActivity parent = projectSequence.Parent;
		if (projectSequence.InitiationData == null && !projectSequence.IsBindingSet(ProjectSequence.InitiationDataProperty))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_INITIATION_DATA_NULL"), 5, isWarning: true));
		}
		if (parent == null)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_TYPE"), 6, isWarning: true));
			return validationErrorCollection;
		}
		bool flag = true;
		if (projectSequence.Activities.Count > 0 && projectSequence.Activities[0] is SetProjectStage { Enabled: not false })
		{
			flag = false;
		}
		if (flag)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_INTITIALIZE_SET_STAGE", projectSequence.Name), 7, isWarning: true));
		}
		return validationErrorCollection;
	}
}
