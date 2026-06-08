using System;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class IFramesTest : LayoutsPageBase
{
	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		string text = "serverJS";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, GetInitializeJavascript());
		}
	}

	private static string GetInitializeJavascript()
	{
		return "window.addEventListener('message', receiveMessage, false);\r\n\r\n                    var eventData;\r\n                    function receiveMessage(event)\r\n                    {\r\n                        eventData = event;\r\n                        ExecuteOrDelayUntilScriptLoaded(closeWindow, 'sp.ui.dialog.js');\r\n                    }\r\n                function closeWindow()\r\n                {\r\n                        var results = {};\r\n                        results['result'] = eventData.data[0].PrimarySmtpAddress;\r\n                        results['controlId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['controlId'];\r\n                        results['validationMessage'] = 'This is from Exchange';\r\n                        SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                        SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK); \r\n                }\r\n                function ensureSP()\r\n                {\r\n                    EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n                }\r\n                _spBodyOnLoadFunctionNames.push('ensureSP');";
	}
}
