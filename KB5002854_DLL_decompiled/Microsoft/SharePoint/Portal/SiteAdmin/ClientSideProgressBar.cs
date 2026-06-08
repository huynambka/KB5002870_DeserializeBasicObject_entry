using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

internal class ClientSideProgressBar
{
	private const string ScriptKey = "ClientSideProgressScript";

	public Image ProgressImage;

	public string GetProgressBarScript()
	{
		return "\r\n            function ProgressBar_Init(totalUnits)\r\n            {\r\n            }\r\n\r\n            function ProgressBar_Advance(completedUnits)\r\n            {                 \r\n            }\r\n            \r\n            function ProgressBar_Finish()\r\n            {\r\n                var progressImage = document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ProgressImage.ClientID) + "');\r\n                progressImage.style.display = 'none';                \r\n            }\r\n            ";
	}

	public ClientSideProgressBar(Image progressImage)
	{
		ProgressImage = progressImage;
	}

	public void Register(Page currentPage)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(currentPage, "ClientSideProgressScript"))
		{
			SPPageContentManager.RegisterClientScriptBlock(currentPage, currentPage.GetType(), "ClientSideProgressScript", GetProgressBarScript());
		}
	}
}
