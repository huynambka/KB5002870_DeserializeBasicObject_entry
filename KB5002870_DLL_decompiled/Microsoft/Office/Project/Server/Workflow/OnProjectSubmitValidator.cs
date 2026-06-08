using System.Globalization;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class OnProjectSubmitValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		OnProjectSubmit onProjectSubmit = obj as OnProjectSubmit;
		Activity parent = onProjectSubmit.Parent;
		while (parent != null && !(parent is ProjectSequence))
		{
			parent = parent.Parent;
		}
		if (parent == null)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_OUTSIDE_INTITIALIZE", onProjectSubmit.Name), 2, isWarning: true));
		}
		if (onProjectSubmit.WorkflowContext == null && !onProjectSubmit.IsBindingSet(OnProjectSubmit.WorkflowContextProperty))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_CONTEXT_NULL"), 1, isWarning: true));
		}
		return validationErrorCollection;
	}
}
