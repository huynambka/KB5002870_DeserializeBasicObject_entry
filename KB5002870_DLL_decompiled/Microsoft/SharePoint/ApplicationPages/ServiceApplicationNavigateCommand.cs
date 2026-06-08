using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal sealed class ServiceApplicationNavigateCommand : SPRibbonCommand
{
	private static string ToClientScript(bool value)
	{
		if (!value)
		{
			return "false";
		}
		return "true";
	}

	public ServiceApplicationNavigateCommand(string commandId, string selectedItemAttribute, string targetUrl, ServiceApplicationNavigateOptions options)
		: base(commandId, (string)null, (string)null)
	{
		bool flag = null == targetUrl;
		bool value = ServiceApplicationNavigateOptions.AppendSelectionIdParameter == (options & ServiceApplicationNavigateOptions.AppendSelectionIdParameter);
		bool value2 = ServiceApplicationNavigateOptions.ModalDialog == (options & ServiceApplicationNavigateOptions.ModalDialog);
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(flag ? selectedItemAttribute : targetUrl);
		((SPRibbonCommand)this).HandlerStatement = "SP.UI.Admin.ServiceApplicationPageComponent.navigate('" + text + "', " + ToClientScript(flag) + ", " + ToClientScript(value) + ", " + ToClientScript(value2) + ")";
		if (selectedItemAttribute != null)
		{
			((SPRibbonCommand)this).EnabledStatement = "SP.UI.Admin.ServiceApplicationPageComponent.selectedAttributeExists('" + SPHttpUtility.EcmaScriptStringLiteralEncode(selectedItemAttribute) + "')";
		}
	}
}
