using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D49 RID: 3401
	internal static class InitializeWSSValidator
	{
		// Token: 0x0600920D RID: 37389 RVA: 0x003EF409 File Offset: 0x003ED609
		public static void InitializeValidator(BaseValidator validator)
		{
			InitializeWSSValidator.SetupCSS(validator);
		}

		// Token: 0x0600920E RID: 37390 RVA: 0x003EF411 File Offset: 0x003ED611
		private static void SetupCSS(BaseValidator validator)
		{
			if (SPUtility.IsCompatibilityLevel15Up && string.IsNullOrWhiteSpace(validator.CssClass))
			{
				validator.CssClass = "ms-error";
			}
		}
	}
}
