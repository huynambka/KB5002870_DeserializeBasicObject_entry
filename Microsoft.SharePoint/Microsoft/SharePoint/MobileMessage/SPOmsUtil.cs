using System;
using System.Globalization;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200159B RID: 5531
	internal class SPOmsUtil
	{
		// Token: 0x0600E1D6 RID: 57814 RVA: 0x0058F080 File Offset: 0x0058D280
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

		// Token: 0x0600E1D7 RID: 57815 RVA: 0x0058F0C0 File Offset: 0x0058D2C0
		public static void ValidateServiceUrl(string serviceUrl)
		{
			Uri uri = new Uri(serviceUrl, UriKind.Absolute);
			bool flag = uri.Scheme != Uri.UriSchemeHttps;
			if (flag)
			{
				throw new SPException(SPResource.GetString("XmsConfigInvalidXmsSPUrlDetail", new object[0]));
			}
		}

		// Token: 0x0600E1D8 RID: 57816 RVA: 0x0058F100 File Offset: 0x0058D300
		public static bool TryValidateServiceUrl(string serviceUrl)
		{
			Uri uri = null;
			return Uri.TryCreate(serviceUrl, UriKind.Absolute, out uri) && uri.Scheme == Uri.UriSchemeHttps;
		}

		// Token: 0x0600E1D9 RID: 57817 RVA: 0x0058F12C File Offset: 0x0058D32C
		public static bool TryValidateSignUpPageUrl(string signUpPageUrl)
		{
			Uri uri = null;
			return Uri.TryCreate(signUpPageUrl, UriKind.Absolute, out uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
		}
	}
}
