using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal static class Oauth
{
	private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static bool ValidateAccessToken(string token)
	{
		string[] array = token.Split('.');
		if (array.Length != 3)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.OAuthInvalidAccessToken, "Invalid access token.");
		}
		string text = array[1];
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		string text2 = text.Replace("=", string.Empty).Replace('-', '+').Replace('_', '/');
		try
		{
			byte[] bytes = Convert.FromBase64String(text2.PadRight(text2.Length + (4 - text2.Length % 4) % 4, '='));
			string text3 = uTF8Encoding.GetString(bytes);
			JObject val = JObject.Parse(text3);
			string s = ((object)val.GetValue("exp")).ToString();
			long num = long.Parse(s, CultureInfo.InvariantCulture);
			if (DateTime.UtcNow < Epoch.AddSeconds(num))
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8402650u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to parse the access token: {0} {1}", ex, ex.InnerException);
			throw new MiddleTierBadRequestException(DelveApiErrorCode.OAuthInvalidAccessToken, "Failed to parse the access token.");
		}
	}
}
