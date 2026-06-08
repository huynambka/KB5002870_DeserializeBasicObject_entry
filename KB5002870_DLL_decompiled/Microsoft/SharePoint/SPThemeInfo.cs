using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ThemeInfo", ServerTypeId = "{1E0A65DD-0C5F-4d2c-AB41-A74312709124}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client", SampleUrl = "{apiroot}/web/ThemeInfo")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPThemeInfo
{
	private SPWeb m_web;

	private SPTheme m_theme;

	private SPTheme Theme
	{
		get
		{
			if (m_theme == null)
			{
				if (string.IsNullOrEmpty(m_web.ThemedCssFolderUrl))
				{
					m_theme = DefaultTheme;
				}
				else
				{
					ThemingSecurity.GrantReadAccess(delegate
					{
						m_theme = SPTheme.OpenAppliedTheme(m_web, m_web.Site, alreadyElevated: true);
					});
				}
			}
			return m_theme;
		}
	}

	internal static SPTheme DefaultTheme
	{
		get
		{
			SPColor colorPalette = SPColor.OpenFromLayouts("default.spcolor");
			SPFont fontScheme = SPFont.OpenFromLayouts("default.spfont");
			return SPTheme.Open("default", colorPalette, fontScheme, isDefault: true);
		}
	}

	internal string CanonicalId => "ThemeInfo-" + m_web.ID.ToString("B");

	[ClientCallable]
	public Uri ThemeBackgroundImageUri
	{
		get
		{
			if (Theme != null)
			{
				return Theme.BackgroundImageUri;
			}
			return null;
		}
	}

	[ClientCallable]
	public string AccessibleDescription
	{
		get
		{
			if (Theme != null)
			{
				return Theme.AccessibleDescription;
			}
			return string.Empty;
		}
	}

	internal SPThemeInfo(SPWeb web)
	{
		m_web = web;
	}

	internal string ToJson()
	{
		return Theme.ToJson(m_web);
	}

	private string GetStringFromThemeColor(Color color)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { color.ToArgb() });
	}

	public Color? GetThemeShadeColorByName(string name)
	{
		if (Theme == null)
		{
			return null;
		}
		Color? themeShadeByNameOrNull = Theme.GetThemeShadeByNameOrNull(name);
		if (themeShadeByNameOrNull.HasValue)
		{
			return themeShadeByNameOrNull.Value;
		}
		return null;
	}

	[ClientCallable]
	public string GetThemeShadeByName(string name)
	{
		Color? themeShadeColorByName = GetThemeShadeColorByName(name);
		if (themeShadeColorByName.HasValue)
		{
			return GetStringFromThemeColor(themeShadeColorByName.Value);
		}
		return null;
	}

	[ClientCallable]
	public string GetThemeFontByName(string name, uint lcid)
	{
		if (Theme != null)
		{
			ThemeFont themeFontByName = Theme.GetThemeFontByName(name);
			if (themeFontByName != null)
			{
				return themeFontByName.GetFontFaceForLanguage(lcid).Name;
			}
		}
		return null;
	}
}
