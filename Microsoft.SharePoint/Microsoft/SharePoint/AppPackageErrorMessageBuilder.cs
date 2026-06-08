using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D70 RID: 7536
	internal class AppPackageErrorMessageBuilder
	{
		// Token: 0x06012A35 RID: 76341 RVA: 0x0072462A File Offset: 0x0072282A
		internal static string BuildNoErrorsMessage()
		{
			return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageNoErrors", new object[0]);
		}

		// Token: 0x06012A36 RID: 76342 RVA: 0x00724644 File Offset: 0x00722844
		internal static string BuildErrorMessage(Exception exception)
		{
			string text;
			if (exception is AppPackageValidationException)
			{
				text = AppPackageErrorMessageBuilder.BuildAppPackageValidationErrorMessage(exception);
			}
			else
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageGenericErrorMessage", new object[0]);
			}
			return text;
		}

		// Token: 0x06012A37 RID: 76343 RVA: 0x0072467C File Offset: 0x0072287C
		private static string BuildAppPackageValidationErrorMessage(Exception ex)
		{
			AppPackageValidationException ex2 = ex as AppPackageValidationException;
			if (ex2 == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Exception type is not AppPackageValidationException. Exception Type: '{0}'", new object[] { ex2.GetType() }));
			}
			string text;
			if (!string.IsNullOrWhiteSpace(ex2.Message))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(ex2.Message);
				if (ex2.ErrorContext != null && ex2.ErrorContext.ErrorMessageCount > 0)
				{
					stringBuilder.Append(": ");
					stringBuilder.Append(string.Join(", ", ex2.ErrorContext.ErrorMessages));
				}
				text = stringBuilder.ToString();
			}
			else
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageGenericValidationFailed", new object[0]);
			}
			return text;
		}
	}
}
