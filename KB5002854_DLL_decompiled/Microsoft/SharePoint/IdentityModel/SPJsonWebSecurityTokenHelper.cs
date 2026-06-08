namespace Microsoft.SharePoint.IdentityModel;

internal class SPJsonWebSecurityTokenHelper
{
	public static string GetSafeForLoggingTokenString(string tokenString)
	{
		string result = string.Empty;
		if (!string.IsNullOrWhiteSpace(tokenString))
		{
			int num = tokenString.LastIndexOf('.') + 1;
			if (-1 == num)
			{
				num = tokenString.Length;
			}
			result = tokenString.Substring(0, num);
		}
		return result;
	}
}
