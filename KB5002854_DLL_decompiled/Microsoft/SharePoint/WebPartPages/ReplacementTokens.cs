namespace Microsoft.SharePoint.WebPartPages;

internal class ReplacementTokens
{
	internal interface ITokenLookup
	{
		bool LookupToken(string token, out string value);
	}

	public const string StorageKey = "WPID";

	public const string WebPartQualifierID = "WPQ";

	public const string WebPartResourcePath = "WPR";

	public const string WebPartServerRelativeResourcePath = "WPSRR";

	public const string LogonUser = "LogonUser";

	public const string WebLocaleId = "WebLocaleId";

	internal const string ReplacementTokensPrefix = "_";

	internal static string MakeTokenString(string token)
	{
		return "_" + token + "_";
	}
}
