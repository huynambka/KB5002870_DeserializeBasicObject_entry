using System.Collections;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

public sealed class LookupActivityValidator : ActivityValidator
{
	public override ValidationErrorCollection Validate(ValidationManager manager, object obj)
	{
		ArrayList arrayList = new ArrayList(new string[9] { "LookupUser", "LookupDateTime", "LookupString", "LookupInt", "LookupDouble", "LookupBool", "WILookupUser", "WILookupString", "WILookupDatetime" });
		ValidationErrorCollection validationErrorCollection = base.Validate(manager, obj);
		LookupActivity lookupActivity = obj as LookupActivity;
		if (!arrayList.Contains(lookupActivity.LookupFunction))
		{
			validationErrorCollection.Add(ValidationError.GetNotSetValidationError("LookupFunction"));
		}
		return validationErrorCollection;
	}
}
