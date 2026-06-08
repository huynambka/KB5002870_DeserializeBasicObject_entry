using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class EndOfSupportNotificationBar : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			if (!SPAdministrationWebApplication.Local.EndOfSupportNotificationHidden && DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), SPConstants.EndOfSupportDate.AddYears(-2)) > 0)
			{
				AddTheTip();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(521447646u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "An exception occured while registering the end of support notification bar script: {0}", new object[1] { ex.Message });
		}
	}

	private void AddTheTip()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SPEndOfSupportSeverityLevel endOfSupportSeverityLevel = (SPEndOfSupportSeverityLevel)0;
		string displayText = default(string);
		SPAdministrationWebApplication.Local.GetEndOfSupportMessage(true, ref endOfSupportSeverityLevel, ref displayText);
		SPPageContentManager.RegisterStartupScript(Page, typeof(EndOfSupportNotificationBar), "EndOfSupportNotificationBar", GetStatusBarScript(displayText, endOfSupportSeverityLevel));
	}

	private static string GetStatusBarScript(string displayText, SPEndOfSupportSeverityLevel endOfSupportSeverityLevel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		return (endOfSupportSeverityLevel - 1) switch
		{
			2 => "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addEndOfSupportNotificationDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'red', false, true);", 
			1 => "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addEndOfSupportNotificationDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'yellow', false, true);", 
			_ => "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addEndOfSupportNotificationDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'blue', false, true);", 
		} + "}, 'strings.js');";
	}
}
