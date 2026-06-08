using System.Threading;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class BuilderButton : HtmlInputButton
{
	private const string BuilderVisibilityFunctionTemplate = "MSOPGrid_BuilderVisible({0})";

	private const string DoBuilderFunctionTemplate = "MSOPGrid_doBuilder('{0}?culture={1}', {2}, '{3}')";

	private const string FPBuilderFunctionTemplate = "MSOPGrid_InvokeFPBuilder('{0}', '{1}', {2})";

	private const string HidePrevBuilderFunctionTemplate = "MSOPGrid_HidePrevBuilder()";

	internal string EventHandler
	{
		set
		{
			base.Attributes["onclick"] = "javascript:" + value;
		}
	}

	public BuilderButton(bool dynamic)
	{
		Value = "...";
		base.Attributes["title"] = WebPartPageResource.GetString("BuilderToolTip");
		base.Attributes["tabindex"] = "0";
		base.Attributes["class"] = "ms-PropGridBuilderButton";
		if (dynamic)
		{
			if (Utility.BrowserIsIE60OrAbove(Context.Request.Browser))
			{
				base.Attributes["onfocusout"] = "this.style.display='none';";
			}
			else
			{
				base.Attributes["onblur"] = "this.style.display='none';";
			}
		}
		else
		{
			base.Style["display"] = "inline";
		}
	}

	internal static string GetBuilderVisibilityFunctionCall(string builderId)
	{
		return $"MSOPGrid_BuilderVisible({builderId})";
	}

	internal static string GetHidePrevBuilderFunctionCall()
	{
		return "MSOPGrid_HidePrevBuilder()";
	}

	internal static string GetBuilderFunctionCall(string builderUrl, string editorId, string dialogFeatures)
	{
		return $"MSOPGrid_doBuilder('{SPHttpUtility.EcmaScriptStringLiteralEncode(builderUrl)}?culture={Thread.CurrentThread.CurrentUICulture}', {SPHttpUtility.EcmaScriptStringLiteralEncode(editorId)}, '{dialogFeatures}')";
	}

	internal static string GetFPBuilderFunctionCall(string builderType, string builderArguments, string editorId)
	{
		return $"MSOPGrid_InvokeFPBuilder('{SPHttpUtility.EcmaScriptStringLiteralEncode(builderType)}', '{SPHttpUtility.EcmaScriptStringLiteralEncode(builderArguments)}', {SPHttpUtility.EcmaScriptStringLiteralEncode(editorId)})";
	}

	internal static bool DynamicBuilderButtons(HttpBrowserCapabilities browser)
	{
		if (!Utility.BrowserIsIE60OrAbove(browser))
		{
			return Utility.BrowserIsFF20OrAbove(browser);
		}
		return true;
	}
}
