using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal sealed class WebApplicationNavigateCommand : SPRibbonCommand
{
	internal static string ToClientScript(bool value)
	{
		if (!value)
		{
			return "false";
		}
		return "true";
	}

	public WebApplicationNavigateCommand(string commandId, string target, WebApplicationNavigateOptions options, bool admin)
		: base(commandId, (string)null, (string)null)
	{
		if (string.IsNullOrEmpty(target))
		{
			throw new ArgumentNullException("target");
		}
		bool value = WebApplicationNavigateOptions.AppendSelectionIdParameter == (options & WebApplicationNavigateOptions.AppendSelectionIdParameter);
		bool value2 = WebApplicationNavigateOptions.ModalDialog == (options & WebApplicationNavigateOptions.ModalDialog);
		bool flag = WebApplicationNavigateOptions.Privileged == (options & WebApplicationNavigateOptions.Privileged);
		bool flag2 = WebApplicationNavigateOptions.NoSelect == (options & WebApplicationNavigateOptions.NoSelect);
		bool flag3 = WebApplicationNavigateOptions.DisableForCentralAdmin == (options & WebApplicationNavigateOptions.DisableForCentralAdmin);
		((SPRibbonCommand)this).HandlerStatement = string.Format(CultureInfo.InvariantCulture, "SP.UI.Admin.WebApplicationPageComponent.navigate('{0}', {1}, {2})", new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(target),
			ToClientScript(value),
			ToClientScript(value2)
		});
		int num = (flag ? 1 : 0) | (flag2 ? 2 : 0) | (admin ? 16 : 0) | (flag3 ? 32 : 0);
		((SPRibbonCommand)this).EnabledStatement = string.Format(CultureInfo.InvariantCulture, "SP.UI.Admin.WebApplicationPageComponent.isEnabled({0})", new object[1] { num });
	}
}
