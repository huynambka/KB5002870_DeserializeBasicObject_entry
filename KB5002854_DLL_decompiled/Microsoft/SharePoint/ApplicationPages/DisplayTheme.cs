using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal sealed class DisplayTheme
{
	private string _title;

	private string _description;

	private string _url;

	private ThmxTheme _theme;

	public string Title => _title;

	public string Description => _description;

	public string Url => _url;

	public DisplayTheme(ThmxTheme theme, bool includeUrl)
	{
		_title = ThemeWebForm.GetThemeTitle(theme, includeUrl);
		_description = ThemeWebForm.GetThemeDescription(theme);
		_url = theme.ServerRelativeUrl;
		_theme = theme;
	}

	public void UpdateDisplayTheme(bool includeUrl)
	{
		_title = ThemeWebForm.GetThemeTitle(_theme, includeUrl);
	}
}
