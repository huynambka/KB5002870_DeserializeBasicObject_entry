using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.27.0")]
internal class UnthemeSite : SPWebWssAction
{
	public override string Description => "Removes the applied theme.";

	public override void Upgrade()
	{
		try
		{
			ThmxTheme.SetThemeUrlForWeb(Web, null);
		}
		catch (SPException ex)
		{
			base.Log.ErrorTag(2458702u, string.Format(CultureInfo.InvariantCulture, "Failed to untheme site with URL \"{0}\". Error was: {1}", new object[2]
			{
				Web.Url,
				ex.ToString()
			}));
		}
		Web.Invalidate();
	}
}
