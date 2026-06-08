using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal static class InitializeWSSValidator
{
	public static void InitializeValidator(BaseValidator validator)
	{
		SetupCSS(validator);
	}

	private static void SetupCSS(BaseValidator validator)
	{
		if (SPUtility.IsCompatibilityLevel15Up && string.IsNullOrWhiteSpace(validator.CssClass))
		{
			validator.CssClass = "ms-error";
		}
	}
}
