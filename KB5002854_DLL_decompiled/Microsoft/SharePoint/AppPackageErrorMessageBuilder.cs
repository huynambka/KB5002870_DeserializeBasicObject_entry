using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint;

internal class AppPackageErrorMessageBuilder
{
	internal static string BuildNoErrorsMessage()
	{
		return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageNoErrors");
	}

	internal static string BuildErrorMessage(Exception exception)
	{
		if (exception is AppPackageValidationException)
		{
			return BuildAppPackageValidationErrorMessage(exception);
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageGenericErrorMessage");
	}

	private static string BuildAppPackageValidationErrorMessage(Exception ex)
	{
		AppPackageValidationException ex2 = ex as AppPackageValidationException;
		if (ex2 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Exception type is not AppPackageValidationException. Exception Type: '{0}'", new object[1] { ex2.GetType() }));
		}
		if (!string.IsNullOrWhiteSpace(ex2.Message))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ex2.Message);
			if (ex2.ErrorContext != null && ex2.ErrorContext.ErrorMessageCount > 0)
			{
				stringBuilder.Append(": ");
				stringBuilder.Append(string.Join(", ", ex2.ErrorContext.ErrorMessages));
			}
			return stringBuilder.ToString();
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageGenericValidationFailed");
	}
}
