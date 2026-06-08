using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021C0 RID: 8640
	internal interface IThemeManager
	{
		// Token: 0x06015384 RID: 86916
		SPThemeManager.JsonTheme GetTenantTheme(string name);

		// Token: 0x06015385 RID: 86917
		string ApplyTheme(string name, string themeJson);
	}
}
