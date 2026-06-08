using System;
using System.Threading;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D69 RID: 11625
	internal sealed class BuilderButton : HtmlInputButton
	{
		// Token: 0x170092BF RID: 37567
		// (set) Token: 0x0601C2E4 RID: 115428 RVA: 0x0099A6F2 File Offset: 0x009988F2
		internal string EventHandler
		{
			set
			{
				base.Attributes["onclick"] = "javascript:" + value;
			}
		}

		// Token: 0x0601C2E5 RID: 115429 RVA: 0x0099A710 File Offset: 0x00998910
		public BuilderButton(bool dynamic)
		{
			this.Value = "...";
			base.Attributes["title"] = WebPartPageResource.GetString("BuilderToolTip");
			base.Attributes["tabindex"] = "0";
			base.Attributes["class"] = "ms-PropGridBuilderButton";
			if (!dynamic)
			{
				base.Style["display"] = "inline";
				return;
			}
			if (Utility.BrowserIsIE60OrAbove(this.Context.Request.Browser))
			{
				base.Attributes["onfocusout"] = "this.style.display='none';";
				return;
			}
			base.Attributes["onblur"] = "this.style.display='none';";
		}

		// Token: 0x0601C2E6 RID: 115430 RVA: 0x0099A7CD File Offset: 0x009989CD
		internal static string GetBuilderVisibilityFunctionCall(string builderId)
		{
			return string.Format("MSOPGrid_BuilderVisible({0})", builderId);
		}

		// Token: 0x0601C2E7 RID: 115431 RVA: 0x0099A7DA File Offset: 0x009989DA
		internal static string GetHidePrevBuilderFunctionCall()
		{
			return "MSOPGrid_HidePrevBuilder()";
		}

		// Token: 0x0601C2E8 RID: 115432 RVA: 0x0099A7E4 File Offset: 0x009989E4
		internal static string GetBuilderFunctionCall(string builderUrl, string editorId, string dialogFeatures)
		{
			return string.Format("MSOPGrid_doBuilder('{0}?culture={1}', {2}, '{3}')", new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(builderUrl),
				Thread.CurrentThread.CurrentUICulture,
				SPHttpUtility.EcmaScriptStringLiteralEncode(editorId),
				dialogFeatures
			});
		}

		// Token: 0x0601C2E9 RID: 115433 RVA: 0x0099A826 File Offset: 0x00998A26
		internal static string GetFPBuilderFunctionCall(string builderType, string builderArguments, string editorId)
		{
			return string.Format("MSOPGrid_InvokeFPBuilder('{0}', '{1}', {2})", SPHttpUtility.EcmaScriptStringLiteralEncode(builderType), SPHttpUtility.EcmaScriptStringLiteralEncode(builderArguments), SPHttpUtility.EcmaScriptStringLiteralEncode(editorId));
		}

		// Token: 0x0601C2EA RID: 115434 RVA: 0x0099A844 File Offset: 0x00998A44
		internal static bool DynamicBuilderButtons(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsIE60OrAbove(browser) || Utility.BrowserIsFF20OrAbove(browser);
		}

		// Token: 0x040177DA RID: 96218
		private const string BuilderVisibilityFunctionTemplate = "MSOPGrid_BuilderVisible({0})";

		// Token: 0x040177DB RID: 96219
		private const string DoBuilderFunctionTemplate = "MSOPGrid_doBuilder('{0}?culture={1}', {2}, '{3}')";

		// Token: 0x040177DC RID: 96220
		private const string FPBuilderFunctionTemplate = "MSOPGrid_InvokeFPBuilder('{0}', '{1}', {2})";

		// Token: 0x040177DD RID: 96221
		private const string HidePrevBuilderFunctionTemplate = "MSOPGrid_HidePrevBuilder()";
	}
}
