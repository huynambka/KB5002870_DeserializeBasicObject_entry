using System;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class WeatherControlDialog : WebHostingDialogBase
{
	protected override string ResourcePrefix => "WeatherControlDialog";

	protected void Page_Load(object sender, EventArgs e)
	{
	}

	protected override string GetString(string resourceKey)
	{
		if (GetCultureId() != 1033 && resourceKey.Equals("SearchLabel2.Text"))
		{
			return string.Empty;
		}
		return base.GetString(resourceKey);
	}
}
