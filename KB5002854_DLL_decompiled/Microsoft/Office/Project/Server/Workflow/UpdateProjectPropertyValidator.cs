using System.Globalization;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class UpdateProjectPropertyValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		UpdateProjectProperty updateProjectProperty = obj as UpdateProjectProperty;
		Activity parent = updateProjectProperty.Parent;
		while (parent != null && !(parent is ProjectSequence))
		{
			parent = parent.Parent;
		}
		if (parent == null)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_OUTSIDE_INTITIALIZE", updateProjectProperty.Name), 2, isWarning: true));
		}
		if (updateProjectProperty.WorkflowContext == null && !updateProjectProperty.IsBindingSet(UpdateProjectProperty.WorkflowContextProperty))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_CONTEXT_NULL"), 1, isWarning: true));
		}
		return validationErrorCollection;
	}
}
