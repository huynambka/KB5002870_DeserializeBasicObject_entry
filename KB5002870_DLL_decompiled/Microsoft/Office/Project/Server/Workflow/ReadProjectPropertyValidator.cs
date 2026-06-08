using System.Globalization;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class ReadProjectPropertyValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		ReadProjectProperty readProjectProperty = obj as ReadProjectProperty;
		Activity parent = readProjectProperty.Parent;
		while (parent != null && !(parent is ProjectSequence))
		{
			parent = parent.Parent;
		}
		if (parent == null)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_OUTSIDE_INTITIALIZE", readProjectProperty.Name), 2, isWarning: true));
		}
		if (readProjectProperty.WorkflowContext == null && !readProjectProperty.IsBindingSet(ReadProjectProperty.WorkflowContextProperty))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_CONTEXT_NULL"), 1, isWarning: true));
		}
		return validationErrorCollection;
	}
}
