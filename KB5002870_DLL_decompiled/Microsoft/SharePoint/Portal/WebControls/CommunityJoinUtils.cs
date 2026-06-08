using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class CommunityJoinUtils
{
	internal const string StrJoinSuccessNotificationJSKey = "__JoinSuccessNotificationJS_";

	internal static string GenerateJoinSuccessNotificationJS(SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8183), new object[1] { web.Title });
		stringBuilder.Append("\r\n                    function ShowCommunityNotification()\r\n                    {\r\n                        SP.UI.Notify.addNotification('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(text)) + "', false);\r\n                    }\r\n                    function CommunityDelayUntilCoreLoaded()\r\n                    {\r\n                        ExecuteOrDelayUntilScriptLoaded(ShowCommunityNotification, \"core.js\");\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('CommunityDelayUntilCoreLoaded');\r\n            ");
		return stringBuilder.ToString();
	}

	internal static void FollowAndNotify(SPWeb web)
	{
		try
		{
			ULS.SendTraceTag(791878u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "The user is successfully joined to the community.");
			CommunityUtils.AddToFollowedContent(web);
			FeedNotificationUtils.AddCommunityNewMemberNotification(web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2209878u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "Exception while making feed notification: {0}", ex.ToString());
		}
	}
}
