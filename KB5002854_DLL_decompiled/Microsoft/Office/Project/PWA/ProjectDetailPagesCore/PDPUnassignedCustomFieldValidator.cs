namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPUnassignedCustomFieldValidator : PDPValidation
{
	public static PDPUnassignedCustomFieldValidator GetInstance()
	{
		return new PDPUnassignedCustomFieldValidator();
	}

	protected PDPUnassignedCustomFieldValidator()
		: base(string.Empty, string.Empty)
	{
	}

	public void HandleInvalidField(string customFieldName)
	{
		AddInvalidItem(customFieldName);
	}
}
