using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManualAddQueries : Page
{
	protected const string addQueriesMsg = "Add queries";

	protected const string cancelMsg = "Cancel";

	protected Button buttonAddQueries;

	protected Button buttonCancelSampling;

	protected TextBox txtboxQueries;

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction AddQueries()\r\n{\r\n    var retVal = null;\r\n    var allQ = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxQueries.ClientID));
		stringBuilder.Append("');\r\n    if (allQ != null)    \r\n    {\r\n        retVal = allQ.value;\r\n    }    \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(1, retVal);\r\n    }\r\n}\r\nfunction Cancel()\r\n{               \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(0, null);\r\n    }      \r\n}     \r\n                </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__ManualQueries__", stringBuilder.ToString());
	}

	protected override void OnInit(EventArgs e)
	{
		RegisterScripts();
		txtboxQueries.Height = Unit.Point(250);
		txtboxQueries.Width = Unit.Point(250);
		txtboxQueries.TextMode = TextBoxMode.MultiLine;
		txtboxQueries.Wrap = false;
		buttonAddQueries.Text = "Add queries";
		buttonAddQueries.Attributes.Add("onclick", "javascript:AddQueries();return false;");
		buttonCancelSampling.Text = "Cancel";
		buttonCancelSampling.Attributes.Add("onclick", "javascript:Cancel();return false;");
	}
}
