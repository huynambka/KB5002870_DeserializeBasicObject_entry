using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.6.0")]
internal class UpdateCustomUploadPage : SPWebWssAction
{
	public override string Description => "Update CustomUploadPage for all webs.";

	public override void Upgrade()
	{
		Regex regex = new Regex("^/_layouts/(\\d{2}/)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		base.Log.InfoTag(2458646u, "Updating CustomUploadPage in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		string customUploadPage = Web.CustomUploadPage;
		if (!string.IsNullOrEmpty(customUploadPage))
		{
			Web.CustomUploadPage = regex.Replace(customUploadPage, "/_layouts/15/");
			Web.Update();
		}
	}
}
