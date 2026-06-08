using System;
using System.Globalization;

namespace Microsoft.SharePoint.MobileMessage;

internal class SPOmsUtil
{
	public static int StringToInt32(string valueText, int defValue, int min, int max)
	{
		int num = defValue;
		try
		{
			num = Convert.ToInt32(valueText, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			num = defValue;
		}
		if (num >= min && num <= max)
		{
			return num;
		}
		return defValue;
	}

	public static void ValidateServiceUrl(string serviceUrl)
	{
		Uri uri = new Uri(serviceUrl, UriKind.Absolute);
		if (uri.Scheme != Uri.UriSchemeHttps)
		{
			throw new SPException(SPResource.GetString("XmsConfigInvalidXmsSPUrlDetail"));
		}
	}

	public static bool TryValidateServiceUrl(string serviceUrl)
	{
		Uri result = null;
		if (Uri.TryCreate(serviceUrl, UriKind.Absolute, out result))
		{
			return result.Scheme == Uri.UriSchemeHttps;
		}
		return false;
	}

	public static bool TryValidateSignUpPageUrl(string signUpPageUrl)
	{
		Uri result = null;
		if (Uri.TryCreate(signUpPageUrl, UriKind.Absolute, out result))
		{
			if (!(result.Scheme == Uri.UriSchemeHttp))
			{
				return result.Scheme == Uri.UriSchemeHttps;
			}
			return true;
		}
		return false;
	}
}
