using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016C7 RID: 5831
	[ClientCallableType(Name = "ThemeInfo", ServerTypeId = "{1E0A65DD-0C5F-4d2c-AB41-A74312709124}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client", SampleUrl = "{apiroot}/web/ThemeInfo")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPThemeInfo
	{
		// Token: 0x0600ED56 RID: 60758 RVA: 0x005D0D74 File Offset: 0x005CEF74
		internal SPThemeInfo(SPWeb web)
		{
			this.m_web = web;
		}

		// Token: 0x17004897 RID: 18583
		// (get) Token: 0x0600ED57 RID: 60759 RVA: 0x005D0DA4 File Offset: 0x005CEFA4
		private SPTheme Theme
		{
			get
			{
				if (this.m_theme == null)
				{
					if (string.IsNullOrEmpty(this.m_web.ThemedCssFolderUrl))
					{
						this.m_theme = SPThemeInfo.DefaultTheme;
					}
					else
					{
						ThemingSecurity.GrantReadAccess(delegate
						{
							this.m_theme = SPTheme.OpenAppliedTheme(this.m_web, this.m_web.Site, true);
						});
					}
				}
				return this.m_theme;
			}
		}

		// Token: 0x17004898 RID: 18584
		// (get) Token: 0x0600ED58 RID: 60760 RVA: 0x005D0DF8 File Offset: 0x005CEFF8
		internal static SPTheme DefaultTheme
		{
			get
			{
				SPColor spcolor = SPColor.OpenFromLayouts("default.spcolor");
				SPFont spfont = SPFont.OpenFromLayouts("default.spfont");
				return SPTheme.Open("default", spcolor, spfont, true, false);
			}
		}

		// Token: 0x17004899 RID: 18585
		// (get) Token: 0x0600ED59 RID: 60761 RVA: 0x005D0E2C File Offset: 0x005CF02C
		internal string CanonicalId
		{
			get
			{
				return "ThemeInfo-" + this.m_web.ID.ToString("B");
			}
		}

		// Token: 0x0600ED5A RID: 60762 RVA: 0x005D0E5B File Offset: 0x005CF05B
		internal string ToJson()
		{
			return this.Theme.ToJson(this.m_web);
		}

		// Token: 0x0600ED5B RID: 60763 RVA: 0x005D0E70 File Offset: 0x005CF070
		private string GetStringFromThemeColor(Color color)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { color.ToArgb() });
		}

		// Token: 0x0600ED5C RID: 60764 RVA: 0x005D0EA4 File Offset: 0x005CF0A4
		public Color? GetThemeShadeColorByName(string name)
		{
			if (this.Theme == null)
			{
				return null;
			}
			Color? themeShadeByNameOrNull = this.Theme.GetThemeShadeByNameOrNull(name);
			if (themeShadeByNameOrNull != null)
			{
				return new Color?(themeShadeByNameOrNull.Value);
			}
			return null;
		}

		// Token: 0x0600ED5D RID: 60765 RVA: 0x005D0EF0 File Offset: 0x005CF0F0
		[ClientCallable]
		public string GetThemeShadeByName(string name)
		{
			Color? themeShadeColorByName = this.GetThemeShadeColorByName(name);
			if (themeShadeColorByName != null)
			{
				return this.GetStringFromThemeColor(themeShadeColorByName.Value);
			}
			return null;
		}

		// Token: 0x0600ED5E RID: 60766 RVA: 0x005D0F20 File Offset: 0x005CF120
		[ClientCallable]
		public string GetThemeFontByName(string name, uint lcid)
		{
			if (this.Theme != null)
			{
				ThemeFont themeFontByName = this.Theme.GetThemeFontByName(name);
				if (themeFontByName != null)
				{
					return themeFontByName.GetFontFaceForLanguage(lcid).Name;
				}
			}
			return null;
		}

		// Token: 0x1700489A RID: 18586
		// (get) Token: 0x0600ED5F RID: 60767 RVA: 0x005D0F53 File Offset: 0x005CF153
		[ClientCallable]
		public Uri ThemeBackgroundImageUri
		{
			get
			{
				if (this.Theme != null)
				{
					return this.Theme.BackgroundImageUri;
				}
				return null;
			}
		}

		// Token: 0x1700489B RID: 18587
		// (get) Token: 0x0600ED60 RID: 60768 RVA: 0x005D0F6A File Offset: 0x005CF16A
		[ClientCallable]
		public string AccessibleDescription
		{
			get
			{
				if (this.Theme != null)
				{
					return this.Theme.AccessibleDescription;
				}
				return string.Empty;
			}
		}

		// Token: 0x0400950B RID: 38155
		private SPWeb m_web;

		// Token: 0x0400950C RID: 38156
		private SPTheme m_theme;
	}
}
