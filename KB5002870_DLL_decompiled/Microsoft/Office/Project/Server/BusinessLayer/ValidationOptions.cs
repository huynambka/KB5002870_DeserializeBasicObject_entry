using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class ValidationOptions
{
	private bool isAutoValidate;

	private bool isTimesheetValidationDisabledByCaller;

	public bool IsAutoValidate => isAutoValidate;

	public bool IsTimesheetValidationDisabledByCaller => isTimesheetValidationDisabledByCaller;

	private ValidationOptions(bool isAutoValidation, bool disableTimephasedValidation)
	{
		isAutoValidate = isAutoValidation;
		isTimesheetValidationDisabledByCaller = disableTimephasedValidation;
	}

	internal static ValidationOptions GetInstance(IPlatformContext context)
	{
		string text = (string)context.GetCustomPropertyValue("INVARIANT_VALIDATION_CONTEXT");
		bool flag = string.IsNullOrEmpty(text);
		return new ValidationOptions(!flag && text.Contains("AUTO_VALIDATION"), !flag && text.Contains("DISABLE_TIMEPHASED_DATA_VALIDATION"));
	}
}
