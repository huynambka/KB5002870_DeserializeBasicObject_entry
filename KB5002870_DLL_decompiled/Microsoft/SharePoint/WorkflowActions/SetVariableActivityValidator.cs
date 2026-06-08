using System;
using System.Globalization;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public sealed class SetVariableActivityValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		if (obj is SetVariableActivity setVariableActivity && null != setVariableActivity.ValueType)
		{
			Type type = Type.GetType(setVariableActivity.ValueType);
			if (!Helper.IsWorkflowCompilerTypeAuthorized(type))
			{
				validationErrorCollection.Add(new ValidationError(string.Format(CultureInfo.InvariantCulture, "Type {0} is not authorized", new object[1] { setVariableActivity.ValueType }), 363));
			}
		}
		return validationErrorCollection;
	}
}
