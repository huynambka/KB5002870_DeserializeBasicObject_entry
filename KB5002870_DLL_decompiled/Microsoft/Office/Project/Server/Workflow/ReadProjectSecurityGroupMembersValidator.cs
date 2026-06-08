using System.Globalization;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class ReadProjectSecurityGroupMembersValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		ReadProjectSecurityGroupMembers readProjectSecurityGroupMembers = obj as ReadProjectSecurityGroupMembers;
		Activity parent = readProjectSecurityGroupMembers.Parent;
		while (parent != null && !(parent is ProjectSequence))
		{
			parent = parent.Parent;
		}
		if (parent == null)
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_OUTSIDE_INTITIALIZE", readProjectSecurityGroupMembers.Name), 2, isWarning: true));
		}
		if (readProjectSecurityGroupMembers.WorkflowContext == null && !readProjectSecurityGroupMembers.IsBindingSet(ReadProjectSecurityGroupMembers.WorkflowContextProperty))
		{
			validationErrorCollection.Add(new ValidationError(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "VALIDATION_WORKFLOW_CONTEXT_NULL"), 1, isWarning: true));
		}
		return validationErrorCollection;
	}
}
