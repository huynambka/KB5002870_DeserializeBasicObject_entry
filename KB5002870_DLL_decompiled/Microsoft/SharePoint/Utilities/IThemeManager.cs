namespace Microsoft.SharePoint.Utilities;

internal interface IThemeManager
{
	SPThemeManager.JsonTheme GetTenantTheme(string name);

	string ApplyTheme(string name, string themeJson);
}
