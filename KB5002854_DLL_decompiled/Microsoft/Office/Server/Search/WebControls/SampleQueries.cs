using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SampleQueries : Page
{
	protected const string numQueriesMsg = "Number of queries to sample";

	protected const string frequencySampleMsg = "Sample queries based on frequency";

	protected const string randomSampleMsg = "Sample random queries";

	protected const string addQueriesMsg = "Add queries";

	protected const string cancelMsg = "Cancel";

	protected const string sampleInfoMsg = "Selects a mix of your most common and rarer queries";

	protected Button buttonAddQueries;

	protected Button buttonCancelSampling;

	protected Label labelNumQueries;

	protected TextBox txtboxNumQueries;

	protected Label labelSampleMessage;

	protected static string radioButtonGroupName = "samplingOptions";

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction AddQueries()\r\n{\r\n    var arrRetVal = new Array();\r\n    var numQ = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxNumQueries.ClientID));
		stringBuilder.Append("');\r\n    if (numQ == null)\r\n    {\r\n        arrRetVal[0] = '0';\r\n    }\r\n    else\r\n    {\r\n        arrRetVal[0] = numQ.value;\r\n    }\r\n    arrRetVal[1] = '0';               \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(1, arrRetVal);\r\n    }\r\n}\r\nfunction Cancel()\r\n{               \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(0, null);\r\n    }      \r\n}     \r\n                </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__AddQueries__", stringBuilder.ToString());
	}

	protected override void OnInit(EventArgs e)
	{
		labelNumQueries.Text = "Number of queries to sample";
		txtboxNumQueries.Text = 100.ToString();
		RegisterScripts();
		buttonAddQueries.Text = "Add queries";
		buttonAddQueries.Attributes.Add("onclick", "javascript:AddQueries();return false;");
		buttonCancelSampling.Text = "Cancel";
		buttonCancelSampling.Attributes.Add("onclick", "javascript:Cancel();return false;");
	}
}
