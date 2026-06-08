using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class ScsEndOfSupportNotificationBar : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			if (IfHybridSearchEnabled())
			{
				AddTheTip();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(506463368u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "An exception occured while registering the end of support notification bar script: {0}", new object[1] { ex.Message });
		}
	}

	private void AddTheTip()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SPEndOfSupportSeverityLevel endOfSupportSeverityLevel = (SPEndOfSupportSeverityLevel)0;
		string displayText = default(string);
		SPAdministrationWebApplication.Local.GetScsEndOfSupportMessage(true, ref endOfSupportSeverityLevel, ref displayText);
		SPPageContentManager.RegisterStartupScript(Page, typeof(ScsEndOfSupportNotificationBar), "ScsEndOfSupportNotificationBar", GetStatusBarScript(displayText, endOfSupportSeverityLevel));
	}

	private bool IfHybridSearchEnabled()
	{
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication val = (SearchServiceApplication)(object)((item is SearchServiceApplication) ? item : null);
			if (val.CloudIndex)
			{
				return true;
			}
		}
		return false;
	}

	private static string GetStatusBarScript(string displayText, SPEndOfSupportSeverityLevel endOfSupportSeverityLevel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (endOfSupportSeverityLevel - 2) switch
		{
			1 => "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addScsEndOfSupportNotificationDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'red', false, true);", 
			0 => "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addScsEndOfSupportNotificationDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'yellow', false, true)", 
			_ => "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addScsEndOfSupportNotificationDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'blue', false, true)", 
		} + "}, 'strings.js');";
	}
}
