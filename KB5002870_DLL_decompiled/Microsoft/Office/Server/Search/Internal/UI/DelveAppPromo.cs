using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.O365.ResourceDiscovery;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.UI.Pulse;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class DelveAppPromo : UnsecuredLayoutsPageBase
{
	private const string androidAppLink = "http://go.microsoft.com/fwlink/?LinkId=530145";

	private const string iosAppLink = "http://go.microsoft.com/fwlink/?LinkId=532905";

	private SPReliabilityMonitor pageMonitor;

	protected HtmlGenericControl scriptControl;

	protected override bool AllowAnonymousAccess => true;

	protected override bool AllowNullWeb => true;

	protected override string MobilePageUrl
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Site == null)
			{
				pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394249u), "Site is null");
				return string.Empty;
			}
			return MobileUtils.GetLayoutsFullPath(((UnsecuredLayoutsPageBase)this).Site, "DelveAppPromo.aspx");
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)this).OnUnload(e);
		pageMonitor.Success();
		pageMonitor.Dispose();
	}

	protected override void OnPreInit(EventArgs e)
	{
		pageMonitor = new SPReliabilityMonitor("DelveAppPromo-PageLifecycle", TaggingUtilities.ReserveTag(8394250u), TaggingUtilities.ReserveTag(8394251u), TaggingUtilities.ReserveTag(8394252u), (SPLogType)0);
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ResourceCatalogPackage resourceCatalogPackage = ResourceCatalogUtils.GetResourceCatalogPackage(((Page)this).Request);
		AddJsLinksToControl(scriptControl);
		AddResourceCatalogScript(resourceCatalogPackage, "pulseprereqs-nowebpack");
		AddResourceCatalogScript(resourceCatalogPackage, "pulsestrings", CultureInfo.CurrentUICulture);
		AddResourceCatalogScript(resourceCatalogPackage, "pulseapppromo");
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private void AddResourceCatalogScript(ResourceCatalogPackage resourceCatalog, string scriptName, CultureInfo cultureInfo)
	{
		try
		{
			AddExternalJsToControl(resourceCatalog.GetResourceUrl(scriptName, cultureInfo, ((Control)(object)this).Page), scriptControl);
		}
		catch (ArgumentException ex)
		{
			pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394253u), ex);
		}
	}

	private void AddResourceCatalogScript(ResourceCatalogPackage resourceCatalog, string scriptName)
	{
		AddResourceCatalogScript(resourceCatalog, scriptName, CultureInfo.InvariantCulture);
	}

	private static void AddExternalJsToControl(string url, Control c)
	{
		c.Controls.Add(new LiteralControl
		{
			Text = "<script src='" + SPHttpUtility.HtmlUrlAttributeEncode(url) + "'></script>"
		});
	}

	private void AddJsLinksToControl(Control c)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = false;
		string text = string.Empty;
		if (MobileUtils.IsAndroidRequest(((Page)this).Request))
		{
			flag2 = true;
			text = "http://go.microsoft.com/fwlink/?LinkId=530145";
		}
		else if (MobileUtils.IsIOSRequest(((Page)this).Request))
		{
			flag = true;
			text = "http://go.microsoft.com/fwlink/?LinkId=532905";
		}
		else
		{
			pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394254u), "Neither android nor iOS request.");
		}
		string text2 = string.Empty;
		if (((UnsecuredLayoutsPageBase)this).Site == null)
		{
			pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394255u), "Site is null.");
		}
		else
		{
			text2 = MobileUtils.GetLayoutsFullPath(((UnsecuredLayoutsPageBase)this).Site, "me.aspx");
		}
		ScriptBlock val = new ScriptBlock();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"var g_appLink = '{SPHttpUtility.EcmaScriptStringLiteralEncode(text)}';\r\n");
		stringBuilder.Append($"var g_delveWebUrl = '{SPHttpUtility.EcmaScriptStringLiteralEncode(text2)}';\r\n");
		stringBuilder.Append(string.Format("var g_isIOS = '{0}';\r\n", SPHttpUtility.EcmaScriptStringLiteralEncode(flag ? "1" : "0")));
		stringBuilder.Append(string.Format("var g_isAndroid = '{0}';\r\n", SPHttpUtility.EcmaScriptStringLiteralEncode(flag2 ? "1" : "0")));
		((Control)(object)val).Controls.Add(new LiteralControl
		{
			Text = stringBuilder.ToString()
		});
		c.Controls.Add((Control)(object)val);
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
